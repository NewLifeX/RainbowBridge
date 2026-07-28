using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using NewLife;
using NewLife.Log;
using Rainbow.Entity;

namespace Rainbow.Services;

/// <summary>主机名富化服务。通过 DHCP 租约 + 反向 DNS + DNS 客户端缓存等多种策略自动发现局域网设备的主机名</summary>
/// <remarks>
/// 策略优先级（按平台自适应）：
/// Windows: DHCP租约 → DNS客户端缓存(Get-DnsClientCache) → 反向DNS(Dns.GetHostEntryAsync)
/// Linux:   DHCP租约 → mDNS/Avahi → NetBIOS → 反向DNS(arp -a)
/// 其他:    DHCP租约 → 反向DNS(Dns.GetHostEntryAsync)
/// </remarks>
public class HostnameEnricherService
{
    private readonly DnsmasqManager _dnsmasqManager;
    private readonly ShellExecutor _shell;

    // 单次富化周期内的 IP→主机名缓存，避免重复查询同一 IP
    private readonly ConcurrentDictionary<String, String> _ipCache = new(StringComparer.OrdinalIgnoreCase);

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
    /// 按平台自适应策略优先级：
    /// Windows: DHCP租约 → DNS客户端缓存 → 反向DNS(Dns.GetHostEntryAsync)
    /// Linux:   DHCP租约 → mDNS/Avahi → NetBIOS → 反向DNS(arp -a)
    /// 其他:    DHCP租约 → 反向DNS(Dns.GetHostEntryAsync)
    /// 
    /// DHCP 租约同步是同步执行的（本地文件，快速）；
    /// 网络查询类在后台线程执行，不阻塞调用方。
    /// </remarks>
    public async Task EnrichAllAsync()
    {
        // 清空单次富化周期的 IP 缓存
        _ipCache.Clear();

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
                var isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
                var isLinux = RuntimeInformation.IsOSPlatform(OSPlatform.Linux);

                if (isWindows)
                {
                    // Windows 策略：DNS 客户端缓存优先，反向 DNS 兜底
                    await EnrichFromWindowsDnsClientCacheAsync(remaining);
                    await EnrichFromReverseDnsDotnetAsync(remaining);
                }
                else if (isLinux)
                {
                    // Linux 策略：保持原有顺序
                    await EnrichFromMdnsAsync(remaining);
                    await EnrichFromNetbiosAsync(remaining);
                    await EnrichFromReverseDnsAsync(remaining);
                }
                else
                {
                    // 其他平台（macOS 等）：仅尝试跨平台反向 DNS
                    await EnrichFromReverseDnsDotnetAsync(remaining);
                }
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
        if (!CommandExists("avahi-resolve-address")) return;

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
        if (!CommandExists("nmblookup")) return;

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

    // ── Windows DNS 客户端缓存方案 ──

    /// <summary>通过 Windows DNS 客户端缓存批量解析主机名</summary>
    /// <remarks>
    /// Windows DNS 客户端服务（Dnscache）缓存所有 DNS 解析结果，包括反向查询（PTR）记录。
    /// 通过 PowerShell Get-DnsClientCache 读取缓存中的 PTR 记录，直接获取 IP→主机名映射。
    /// 速度快（本地内存读取），无网络开销。覆盖所有近期被反向解析过的设备。
    /// 支持 Windows 8+/Windows Server 2012+。
    /// </remarks>
    private async Task EnrichFromWindowsDnsClientCacheAsync(IList<DeviceOnline> remaining)
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return;
        if (remaining.Count == 0) return;

        try
        {
            var (stdout, success) = await RunPowerShellAsync(
                "Get-DnsClientCache -Type Ptr | ForEach-Object { $_.Name + '|' + $_.Data }");

            if (!success || stdout.IsNullOrEmpty()) return;

            // 解析每行 "hostname|ip" 格式输出
            var localCache = new Dictionary<String, String>(StringComparer.OrdinalIgnoreCase);
            foreach (var line in stdout.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var trimmed = line.Trim();
                if (trimmed.IsNullOrEmpty()) continue;

                var parts = trimmed.Split('|', 2);
                if (parts.Length < 2) continue;

                var hostname = parts[0].Trim();
                var ip = parts[1].Trim();

                if (hostname.IsNullOrEmpty() || ip.IsNullOrEmpty()) continue;
                if (!IsLanIp(ip)) continue;
                if (_ipCache.ContainsKey(ip)) continue;

                localCache[ip] = hostname;
            }

            if (localCache.Count == 0) return;

            foreach (var online in remaining)
            {
                if (online.IP.IsNullOrEmpty()) continue;
                if (!online.HostName.IsNullOrEmpty() && online.HostName != online.Mac) continue;

                if (!localCache.TryGetValue(online.IP, out var hostname)) continue;

                _ipCache[online.IP] = hostname;
                online.HostName = hostname;
                online.Update();
                SyncDeviceHostname(online.DeviceId, hostname);
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("HostnameEnricherService Windows DNS 客户端缓存异常: {0}", ex);
        }
    }

    // ── 跨平台反向 DNS 方案 ──

    /// <summary>通过 .NET Dns.GetHostEntryAsync 反向 DNS 批量解析主机名</summary>
    /// <remarks>
    /// 使用 System.Net.Dns.GetHostEntryAsync 向系统配置的 DNS 服务器查询 PTR 记录。
    /// 跨平台方案，Windows/Linux/macOS 均适用。
    /// 如果路由器/DHCP 服务器将客户端主机名注册到 DNS（如 dnsmasq 的 PTR 记录），
    /// 此方法能解析出主机名。效果等同于 nslookup <ip>。
    /// </remarks>
    private async Task EnrichFromReverseDnsDotnetAsync(IList<DeviceOnline> remaining)
    {
        if (remaining.Count == 0) return;

        foreach (var online in remaining)
        {
            if (online.IP.IsNullOrEmpty()) continue;
            if (!online.HostName.IsNullOrEmpty() && online.HostName != online.Mac) continue;
            if (_ipCache.ContainsKey(online.IP)) continue;

            var hostname = await ResolveFromReverseDnsDotnetAsync(online.IP);
            if (hostname.IsNullOrEmpty()) continue;

            _ipCache[online.IP] = hostname;
            online.HostName = hostname;
            online.Update();
            SyncDeviceHostname(online.DeviceId, hostname);
        }
    }

    /// <summary>通过 Dns.GetHostEntryAsync 解析单个 IP 的主机名</summary>
    /// <param name="ip">IP 地址</param>
    /// <returns>主机名，未找到返回 null</returns>
    private static async Task<String?> ResolveFromReverseDnsDotnetAsync(String ip)
    {
        if (ip.IsNullOrEmpty() || !IsLanIp(ip)) return null;

        try
        {
            // 3 秒超时，避免 DNS 服务器无响应时长时间阻塞
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            var entry = await System.Net.Dns.GetHostEntryAsync(ip).WaitAsync(cts.Token);

            if (entry == null) return null;

            var hostname = entry.HostName;
            if (hostname.IsNullOrEmpty()) return null;

            // 去掉末尾的点（完全限定域名的标准表示法）
            if (hostname.EndsWith('.'))
                hostname = hostname[..^1];

            // 如果是 IP 格式返回，说明未解析到主机名
            if (IPAddress.TryParse(hostname, out _)) return null;

            return hostname;
        }
        catch
        {
            return null;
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

    /// <summary>检查 Linux 命令是否存在（在常见路径下搜索）</summary>
    /// <param name="name">命令名称</param>
    /// <returns>存在返回 true</returns>
    private static Boolean CommandExists(String name)
    {
        var paths = new[] { "/usr/bin", "/usr/sbin", "/bin", "/sbin" };
        foreach (var dir in paths)
        {
            if (File.Exists(Path.Combine(dir, name)))
                return true;
        }
        return false;
    }

    /// <summary>判断 IP 是否为局域网私有地址</summary>
    /// <param name="ip">IP 地址</param>
    /// <returns>true 表示是局域网地址</returns>
    internal static Boolean IsLanIp(String? ip)
    {
        if (ip.IsNullOrEmpty()) return false;

        if (!IPAddress.TryParse(ip, out var addr)) return false;
        if (addr.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork) return false;

        var bytes = addr.GetAddressBytes();
        var first = bytes[0];

        // 10.0.0.0/8
        if (first == 10) return true;
        // 172.16.0.0/12
        if (first == 172 && bytes[1] >= 16 && bytes[1] <= 31) return true;
        // 192.168.0.0/16
        if (first == 192) return true;
        // 169.254.0.0/16（链路本地，排除）
        if (first == 169 && bytes[1] == 254) return false;

        return false;
    }

    /// <summary>执行 PowerShell 命令并返回输出</summary>
    /// <param name="command">PowerShell 命令</param>
    /// <returns>(标准输出, 是否成功)</returns>
    private static async Task<(String? stdout, Boolean success)> RunPowerShellAsync(String command)
    {
        try
        {
            var psi = new ProcessStartInfo("powershell")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            psi.ArgumentList.Add("-Command");
            psi.ArgumentList.Add(command);

            using var process = new Process { StartInfo = psi };
            process.Start();
            var stdout = await process.StandardOutput.ReadToEndAsync();
            await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(10));
            return (stdout, process.ExitCode == 0);
        }
        catch
        {
            return (null, false);
        }
    }
}
