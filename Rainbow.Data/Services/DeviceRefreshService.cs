using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using NewLife;
using NewLife.Log;
using Rainbow.Entity;
using Rainbow.Entity.Models;

namespace Rainbow.Services;

/// <summary>设备刷新服务。按需触发本机信息注册和 ARP 表采集，与 DeviceHistoryTracker 定时追踪互补</summary>
public class DeviceRefreshService
{
    private readonly INetworkInterfaceManager _interfaceManager;
    private readonly IOSAdapter _adapter;
    private readonly HostnameEnricherService _hostnameEnricher;
    private readonly LinuxArpCollector? _linuxArp;
    private readonly WindowsArpScanner? _windowsArp;

    /// <summary>默认冷却时间。查询触发扫描时，在此时间内不重复扫描</summary>
    static readonly TimeSpan _defaultCooldown = TimeSpan.FromSeconds(30);
    private DateTime _lastRefreshTime = DateTime.MinValue;
    private readonly Object _refreshLock = new();

    /// <summary>构造设备刷新服务</summary>
    /// <param name="interfaceManager">网口管理接口</param>
    /// <param name="adapter">操作系统适配器</param>
    /// <param name="hostnameEnricher">主机名富化服务</param>
    public DeviceRefreshService(INetworkInterfaceManager interfaceManager, IOSAdapter adapter,
        HostnameEnricherService hostnameEnricher)
    {
        _interfaceManager = interfaceManager;
        _adapter = adapter;
        _hostnameEnricher = hostnameEnricher;

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            _linuxArp = new LinuxArpCollector();
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            _windowsArp = new WindowsArpScanner();
    }

    /// <summary>全量刷新：本机信息注册 + ARP 表采集</summary>
    public async Task RefreshAsync()
    {
        await RefreshLocalAsync();
        await RefreshArpAsync();
    }

    /// <summary>尝试触发全量刷新（受冷却时间限制）。如果距上次全量刷新未超过冷却时间则跳过</summary>
    /// <remarks>
    /// 普通查询（GET /api/devices）调用此方法，避免高频轮询反复触发 ARP 采集。
    /// 用户主动点击刷新（POST /api/devices/refresh）应继续调用 <see cref="RefreshAsync"/> 绕过冷却。
    /// </remarks>
    /// <param name="cooldown">冷却时间。默认 30 秒</param>
    /// <returns>是否实际执行了刷新</returns>
    public async Task<Boolean> TryRefreshAsync(TimeSpan? cooldown = null)
    {
        var cd = cooldown ?? _defaultCooldown;
        lock (_refreshLock)
        {
            if (DateTime.UtcNow - _lastRefreshTime < cd)
                return false;
            _lastRefreshTime = DateTime.UtcNow;
        }

        await RefreshArpAsync();
        await RefreshLocalAsync();
        return true;
    }

    /// <summary>采集本机网络信息并注册到 Device 表</summary>
    /// <remarks>
    /// 通过 INetworkInterfaceManager 获取本机所有网口信息，
    /// 选择主网口（首个有 IPv4 的物理网口，或回退到第一个非 lo 网口），
    /// 将其作为 Rainbow 服务器自身的设备记录 upsert 到 Device 表。
    /// </remarks>
    public async Task RefreshLocalAsync()
    {
        try
        {
            var interfaces = await _interfaceManager.GetInterfacesAsync();
            if (interfaces == null || interfaces.Count == 0) return;

            // 选择主网口：有 IPv4 的物理网口优先，否则取第一个非 lo 网口
            var primary = interfaces.FirstOrDefault(i =>
                i.IsPhysical &&
                i.IPv4Addresses.Count > 0 &&
                !i.Name.EqualIgnoreCase("lo")) ??
                interfaces.FirstOrDefault(i => !i.Name.EqualIgnoreCase("lo"));

            if (primary == null) return;

            var mac = primary.Mac;
            var ip = primary.IPv4Addresses.FirstOrDefault() ?? "";
            var hostName = Environment.MachineName;

            if (mac.IsNullOrEmpty()) return;

            // 按 MAC 查找已有设备
            var device = Device.FindByMac(mac);
            var isNew = false;

            if (device == null)
            {
                device = new Device
                {
                    Mac = mac,
                    Name = $"Rainbow 服务器 ({hostName})",
                    Kind = DeviceKinds.电脑,
                    Enable = true,
                };
                isNew = true;
            }

            device.IP = ip;
            device.HostName = hostName;
            device.Online = true;
            device.LastOnline = DateTime.Now;

            if (device.Name.IsNullOrEmpty())
                device.Name = $"Rainbow 服务器 ({hostName})";

            if (isNew)
                device.Insert();
            else
                device.Update();

            // 同时写入 DeviceOnline 表
            UpsertDeviceOnline(mac, ip, primary.Name, hostName, device.Id);
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("DeviceRefreshService.RefreshLocalAsync 异常: {0}", ex);
        }
    }

    /// <summary>采集 ARP 表并写入 DeviceOnline 表</summary>
    /// <remarks>
    /// Linux 通过 /proc/net/arp，Windows 通过 arp -a 命令采集。
    /// 将当前活跃的 IP↔MAC 映射写入 DeviceOnline 表，
    /// DeviceHistoryTracker 随后会自动处理这些记录创建/更新 Device。
    /// </remarks>
    public async Task RefreshArpAsync()
    {
        try
        {
            List<ArpEntry> entries = [];

            if (_linuxArp != null)
                entries = _linuxArp.GetArpTable();
            else if (_windowsArp != null)
                entries = await _windowsArp.GetArpTableAsync();
            else
                return;

            var now = DateTime.Now;

            foreach (var entry in entries)
            {
                if (entry.Ip.IsNullOrEmpty() || entry.Mac.IsNullOrEmpty())
                    continue;

                UpsertDeviceOnline(entry.Mac, entry.Ip, entry.Interface, null, 0);
            }

            // ARP 采集完成后，触发主机名富化（DHCP 租约 + mDNS + NetBIOS）
            await _hostnameEnricher.EnrichAllAsync();
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("DeviceRefreshService.RefreshArpAsync 异常: {0}", ex);
        }
    }

    /// <summary>获取本机 Device 记录。如不存在则先触发采集</summary>
    /// <returns>本机 Device 记录，未找到返回 null</returns>
    public Device? GetSelfDevice()
    {
        // 尝试通过固定名称查找
        var hostName = Environment.MachineName;
        var self = Device.FindAll(Device._.Name.StartsWith("Rainbow 服务器")).FirstOrDefault();

        if (self == null)
        {
            // 回退：通过本机 MAC 查找
            try
            {
                var interfaces = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces();
                foreach (var ni in interfaces)
                {
                    if (ni.OperationalStatus != System.Net.NetworkInformation.OperationalStatus.Up) continue;
                    var mac = ni.GetPhysicalAddress().ToString();
                    if (mac.IsNullOrEmpty()) continue;
                    // 格式化为 AA:BB:CC:DD:EE:FF
                    mac = String.Join(":", Enumerable.Range(0, 6)
                        .Select(i => mac.Substring(i * 2, 2)));
                    self = Device.FindByMac(mac);
                    if (self != null) break;
                }
            }
            catch { }
        }

        return self;
    }

    /// <summary>写入或更新 DeviceOnline 记录</summary>
    private static void UpsertDeviceOnline(String mac, String ip, String? iface, String? hostName, Int32 deviceId)
    {
        var now = DateTime.Now;
        var online = DeviceOnline.FindByIP(ip);

        if (online == null)
        {
            online = new DeviceOnline
            {
                IP = ip,
                Mac = mac,
                Interface = iface ?? "",
                HostName = hostName ?? "",
                DeviceId = deviceId,
                FirstSeen = now,
                LastSeen = now,
                IsOnline = true,
            };
            online.Insert();
        }
        else
        {
            // 检测 MAC 是否变化（IP 漂移）
            if (!online.Mac.IsNullOrEmpty() && !online.Mac.EqualIgnoreCase(mac))
            {
                online.PrevMac = online.Mac;
                online.PrevDeviceId = online.DeviceId;
                online.MacChangedTime = now;
            }

            online.Mac = mac;
            online.Interface = iface ?? online.Interface;
            online.HostName = hostName ?? online.HostName;
            online.DeviceId = deviceId > 0 ? deviceId : online.DeviceId;
            online.LastSeen = now;
            online.IsOnline = true;

            if (online.FirstSeen.Year <= 2000)
                online.FirstSeen = now;

            online.Update();
        }
    }
}
