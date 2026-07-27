using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using NewLife;
using NewLife.Log;
using Rainbow.Entity;

namespace Rainbow.Services;

/// <summary>主机名富化服务。通过 DHCP 租约 + mDNS/Avahi + NetBIOS 三种策略自动发现局域网设备的主机名</summary>
public class HostnameEnricherService
{
    private readonly DnsmasqManager _dnsmasqManager;
    private readonly ShellExecutor _shell;

    /// <summary>构造主机名富化服务</summary>
    /// <param name="dnsmasqManager">Dnsmasq 管理器，提供 DHCP 租约数据</param>
    /// <param name="shell">Shell 执行器，用于 mDNS/NetBIOS 命令</param>
    public HostnameEnricherService(DnsmasqManager dnsmasqManager, ShellExecutor shell)
    {
        _dnsmasqManager = dnsmasqManager ?? throw new ArgumentNullException(nameof(dnsmasqManager));
        _shell = shell ?? throw new ArgumentNullException(nameof(shell));
    }

    /// <summary>对所有缺少主机名的在线设备执行全量富化</summary>
    /// <remarks>
    /// 策略优先级：
    /// 1. DHCP 租约（最快，本地文件读取，覆盖所有 DHCP 客户端）
    /// 2. mDNS/Avahi（零配置网络，覆盖 Apple/Linux/IoT 设备）
    /// 3. NetBIOS（Windows 设备）
    /// 
    /// DHCP 租约同步是同步执行的（本地文件，快速）；
    /// mDNS 和 NetBIOS 因涉及网络查询，在后台执行。
    /// </remarks>
    public async Task EnrichAllAsync()
    {
        // 第一步：从 DHCP 租约批量同步（本地文件，快速）
        await EnrichFromDhcpLeasesAsync();

        // 第二步：剩余设备走网络查询（低速，后台执行）
        var remaining = DeviceOnline.FindAll(DeviceOnline._.IsOnline == true &
            (DeviceOnline._.HostName == null | DeviceOnline._.HostName == ""));
        if (remaining.Count == 0) return;

        _ = Task.Run(async () =>
        {
            try
            {
                await EnrichFromMdnsAsync(remaining);
                await EnrichFromNetbiosAsync(remaining);
                await EnrichFromReverseDnsAsync(remaining);
            }
            catch (Exception ex)
            {
                XTrace.WriteException(ex);
            }
        });
    }

    // ── DHCP 租约方案 ──

    /// <summary>从 DHCP 租约文件批量同步主机名到 DeviceOnline</summary>
    /// <remarks>
    /// dnsmasq 租约文件（/var/lib/misc/dnsmasq.leases）记录了每个 DHCP 客户端
    /// 在租约协商时发送的 Option 12（Host Name），是最直接、最可靠的主机名来源。
    /// 覆盖所有通过 DHCP 获取 IP 的设备，包括手机、电脑、IoT 等。
    /// </remarks>
    private async Task EnrichFromDhcpLeasesAsync()
    {
        try
        {
            var leases = await _dnsmasqManager.GetLeasesAsync();
            if (leases == null || leases.Count == 0) return;

            foreach (var lease in leases)
            {
                if (lease.Hostname.IsNullOrEmpty()) continue;

                var online = DeviceOnline.FindByIP(lease.Ip);
                if (online == null) continue;
                // 仅在现有主机名为空或为 MAC 占位时覆盖
                if (!online.HostName.IsNullOrEmpty() && online.HostName != online.Mac) continue;

                online.HostName = lease.Hostname;
                online.Update();

                // 同步更新 Device 表
                SyncDeviceHostname(online.DeviceId, lease.Hostname);
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("HostnameEnricherService.DHCP 租约同步异常: {0}", ex);
        }
    }

    // ── mDNS/Avahi 方案 ──

    /// <summary>通过 mDNS/Avahi 批量解析主机名</summary>
    /// <remarks>
    /// mDNS（多播 DNS，RFC 6762）是零配置网络的核心协议，Apple Bonjour 和 Linux Avahi 均基于此。
    /// 设备在局域网内广播自己的主机名（如 "iPhone-12"、"ubuntu-pc"、"raspberrypi"），
    /// 路由器可通过 avahi-resolve-address 命令查询。
    /// 要求：系统中已安装 avahi-daemon 和 avahi-utils（avahi-resolve-address 命令）。
    /// </remarks>
    private async Task EnrichFromMdnsAsync(IList<DeviceOnline> remaining)
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) return;

        foreach (var online in remaining)
        {
            if (online.IP.IsNullOrEmpty()) continue;
            if (!online.HostName.IsNullOrEmpty() && online.HostName != online.Mac) continue;

            var hostname = await ResolveFromMdnsAsync(online.IP);
            if (hostname.IsNullOrEmpty()) continue;

            online.HostName = hostname;
            online.Update();
            SyncDeviceHostname(online.DeviceId, hostname);
        }
    }

    /// <summary>通过 avahi-resolve-address 解析单个 IP 的主机名</summary>
    private async Task<String?> ResolveFromMdnsAsync(String ip)
    {
        try
        {
            // avahi-resolve-address 输出格式: "192.168.1.100\thostname.local"
            // 需要去掉 .local 后缀
            var result = await _shell.ExecuteAsync("avahi-resolve-address", ip, false);
            if (!result.Success || result.Stdout.IsNullOrEmpty()) return null;

            var line = result.Stdout.Trim();
            var parts = line.Split('\t', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) return null;

            var hostname = parts[1].Trim();
            // 去掉 .local 后缀
            if (hostname.EndsWith(".local", StringComparison.OrdinalIgnoreCase))
                hostname = hostname[..^6];

            return hostname;
        }
        catch
        {
            return null;
        }
    }

    // ── NetBIOS 方案 ──

    /// <summary>通过 NetBIOS 批量解析主机名</summary>
    /// <remarks>
    /// NetBIOS over TCP/IP（NBT）是 Windows 网络的基本名称解析协议，
    /// 监听 UDP 137 端口。通过 nmblookup 命令可查询 Windows 设备的 NetBIOS 名称。
    /// 要求：系统中已安装 samba-common 或 samba-client（nmblookup 命令）。
    /// </remarks>
    private async Task EnrichFromNetbiosAsync(IList<DeviceOnline> remaining)
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) return;

        foreach (var online in remaining)
        {
            if (online.IP.IsNullOrEmpty()) continue;
            if (!online.HostName.IsNullOrEmpty() && online.HostName != online.Mac) continue;

            var hostname = await ResolveFromNetbiosAsync(online.IP);
            if (hostname.IsNullOrEmpty()) continue;

            online.HostName = hostname;
            online.Update();
            SyncDeviceHostname(online.DeviceId, hostname);
        }
    }

    /// <summary>通过 nmblookup 解析单个 IP 的 NetBIOS 名称</summary>
    private async Task<String?> ResolveFromNetbiosAsync(String ip)
    {
        try
        {
            // nmblookup -A <ip> 输出格式：
            // Looking up status of 192.168.1.100
            //         HOSTNAME    <00> -  M <ACTIVE>
            //         HOSTNAME    <03> -  M <ACTIVE>
            //         WORKGROUP   <00> -  <GROUP> M <ACTIVE>
            // 提取第一个 <00> 类型且不含 <GROUP> 的 NetBIOS 名称
            var result = await _shell.ExecuteAsync("nmblookup", $"-A {ip}", false);
            if (!result.Success || result.Stdout.IsNullOrEmpty()) return null;

            foreach (var line in result.Stdout.Split('\n'))
            {
                var trimmed = line.Trim();
                if (trimmed.Contains("<00>") && !trimmed.Contains("<GROUP>"))
                {
                    var name = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
                    if (!name.IsNullOrEmpty())
                        return name;
                }
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    // ── 反向 DNS 方案 ──

    /// <summary>通过 arp -a 反向 DNS 批量解析主机名</summary>
    /// <remarks>
    /// arp -a 命令会对每个 ARP 条目执行反向 DNS 查询（getnameinfo），
    /// 返回路由器 DNS 已知的主机名（主要来自 dnsmasq DHCP 租约的 PTR 记录）。
    /// 作为兜底策略，覆盖 DHCP 租约文件不可读或 mDNS/NetBIOS 不可用时的场景。
    /// 仅在 Linux 上有效。
    /// </remarks>
    private async Task EnrichFromReverseDnsAsync(IList<DeviceOnline> remaining)
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) return;
        if (remaining.Count == 0) return;

        try
        {
            // 批量执行一次 arp -a，获取所有反向 DNS 主机名
            var result = await _shell.ExecuteAsync("arp", "-a", false);
            if (!result.Success || result.Stdout.IsNullOrEmpty()) return;

            // 解析 arp -a 输出，提取 hostname → IP 映射
            // 格式: "hostname (10.0.0.1) at aa:bb:cc:dd:ee:ff [ether] on eth0"
            // 或: "? (10.0.0.1) at <incomplete> on eth0"（hostname 为 ? 表示未知）
            var hostnameMap = new Dictionary<String, String>(StringComparer.OrdinalIgnoreCase);
            var regex = new Regex(@"^(\S+)\s+\(([^)]+)\)", RegexOptions.Multiline);

            foreach (Match match in regex.Matches(result.Stdout))
            {
                var hostname = match.Groups[1].Value;
                var ip = match.Groups[2].Value;

                // 跳过未知主机名和本地链路地址
                if (hostname == "?" || hostname.IsNullOrEmpty()) continue;
                if (ip.IsNullOrEmpty() || ip.StartsWith("169.254.")) continue;

                // 后出现的 IP 覆盖前者（最新的反向 DNS 结果优先）
                hostnameMap[ip] = hostname;
            }

            if (hostnameMap.Count == 0) return;

            foreach (var online in remaining)
            {
                if (online.IP.IsNullOrEmpty()) continue;
                if (!online.HostName.IsNullOrEmpty() && online.HostName != online.Mac) continue;

                if (!hostnameMap.TryGetValue(online.IP, out var hostname)) continue;
                if (hostname.IsNullOrEmpty()) continue;

                online.HostName = hostname;
                online.Update();
                SyncDeviceHostname(online.DeviceId, hostname);
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("HostnameEnricherService 反向 DNS 解析异常: {0}", ex);
        }
    }

    // ── 辅助方法 ──

    /// <summary>将主机名同步到 Device 表</summary>
    private static void SyncDeviceHostname(Int32 deviceId, String hostname)
    {
        if (deviceId <= 0 || hostname.IsNullOrEmpty()) return;

        try
        {
            var device = Device.FindById(deviceId);
            if (device != null && device.HostName.IsNullOrEmpty())
            {
                device.HostName = hostname;
                device.Update();
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("HostnameEnricherService 同步 Device 主机名异常: {0}", ex);
        }
    }
}
