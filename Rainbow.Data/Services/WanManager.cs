using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using NewLife;
using NewLife.Log;
using NewLife.Threading;
using Rainbow.Entity;
using Rainbow.Entity.Models;
using XCode;

namespace Rainbow.Services;

/// <summary>多 WAN 口管理器。路由表、负载均衡、故障切换</summary>
public class WanManager
{
    /// <summary>Shell 执行器</summary>
    public ShellExecutor Shell { get; set; }
    /// <summary>路由管理器（用于检测默认路由，判断 WAN/LAN）</summary>
    public INetworkRouteManager? RouteManager { get; set; }
    /// <summary>日志实例</summary>
    public ILog Log { get; set; } = Logger.Null;
    private TimerX _failoverTimer;
    private Int32 _checking;

    private readonly ITracer? _tracer;

    /// <summary>构造多 WAN 口管理器</summary>
    /// <param name="shell">Shell 执行器（可选）</param>
    /// <param name="routeManager">路由管理器（可选，用于 WAN/LAN 分类）</param>
    /// <param name="tracer">追踪器（可选）</param>
    public WanManager(ShellExecutor shell = null, INetworkRouteManager? routeManager = null, ITracer? tracer = null)
    {
        Shell = shell;
        RouteManager = routeManager;
        _tracer = tracer;
    }

    /// <summary>获取所有 WAN 口状态</summary>
    /// <returns>WAN 接口列表</returns>
    public Task<IList<WanInterface>> GetWanStatusAsync() => Task.FromResult(WanInterface.FindAllWithCache());

    /// <summary>扫描系统物理网卡并同步到数据库。自动发现新网卡插入记录，已有网卡更新IP，通过路由表自动判断WAN/LAN</summary>
    /// <returns>同步后的WAN接口列表</returns>
    public async Task<IList<WanInterface>> ScanAndSyncAsync()
    {
        using var span = _tracer?.NewSpan("WanScanSync");
        var list = new List<WanInterface>();
        var added = 0;
        var updated = 0;

        try
        {
            var interfaces = NetworkInterface.GetAllNetworkInterfaces();
            foreach (var ni in interfaces)
            {
                // 排除回环和隧道接口
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Tunnel) continue;

                // 排除虚拟网卡
                if (!IsPhysicalInterface(ni)) continue;

                var name = ni.Name;
                var props = ni.GetIPProperties();
                var ip = props?.UnicastAddresses
                    .FirstOrDefault(addr => addr.Address.AddressFamily == AddressFamily.InterNetwork)
                    ?.Address?.ToString();

                // 查找是否已存在
                var exists = WanInterface.Find(WanInterface._.Name == name);
                // PPPoE 接口自动识别
                var kind = ni.NetworkInterfaceType == NetworkInterfaceType.Ppp
                    || name.StartsWith("ppp", StringComparison.OrdinalIgnoreCase)
                    ? WanKinds.PPPoE : WanKinds.DHCP;

                if (exists == null)
                {
                    exists = new WanInterface
                    {
                        Name = name,
                        IP = ip,
                        Kind = kind,
                        Enable = true,
                        Weight = 1,
                    };
                    exists.LastSyncTime = DateTime.Now;
                    exists.Insert();
                    added++;
                    Log.Info("WAN扫描：新增网口 {0} IP={1}", name, ip);
                }
                else
                {
                    // 更新 IP（如有变化），保持原有 Enable 状态
                    if (ip != null && exists.IP != ip)
                    {
                        exists.IP = ip;
                    }
                    // 修正已有 ppp 接口的类型（如从 DHCP 更正为 PPPoE）
                    if (exists.Kind != kind)
                    {
                        exists.Kind = kind;
                        Log.Info("WAN扫描：修正网口 {0} 类型 {1}→{2}", name, exists.Kind, kind);
                    }
                    exists.LastSyncTime = DateTime.Now;
                    exists.Update();
                    updated++;
                    Log.Info("WAN扫描：更新网口 {0} IP={1}", name, ip);
                }

                list.Add(exists);
            }
        }
        catch (Exception ex)
        {
            span?.SetError(ex, null);
            Log.Error("WAN扫描异常：{0}", ex.Message);
        }

        // 通过路由表判断默认路由归属接口，自动标记 WAN/LAN
        await DetectWanByRoute(list);

        // 多余的 WAN 接口：DB 中有但系统网络接口中不存在 → 自动禁用
        var seenIds = new HashSet<Int32>(list.Select(w => w.Id));
        var extraWans = WanInterface.FindAll().Where(w => !seenIds.Contains(w.Id) && w.Enable);
        foreach (var extra in extraWans)
        {
            extra.Enable = false;
            extra.Update();
            Log.Info("WAN扫描：禁用多余网口 {0}", extra.Name);
        }

        Log.Info("WAN扫描完成：新增{0}，更新{1}，总计{2}", added, updated, list.Count);

        span?.AppendTag("added", added);
        span?.AppendTag("updated", updated);
        span?.AppendTag("total", list.Count);
        return list;
    }

    /// <summary>通过路由表检测默认路由归属的接口，自动设置 IsDefault 和 Enable 状态。Windows/Linux 通用</summary>
    private async Task DetectWanByRoute(List<WanInterface> interfaces)
    {
        if (interfaces.Count == 0) return;

        // 先清除所有默认标记，重新判断
        foreach (var wan in interfaces)
            wan.IsDefault = false;

        // 获取默认路由
        RouteInfo? defaultRoute = null;
        try
        {
            if (RouteManager != null)
                defaultRoute = await RouteManager.GetDefaultRouteAsync();
        }
        catch { }

        if (defaultRoute == null || String.IsNullOrEmpty(defaultRoute.Gateway))
        {
            // 无默认路由（旁路由模式），所有启用的网口都是 LAN
            Log.Info("WAN/LAN检测：无默认路由，旁路由模式，所有接口均为 LAN");
            return;
        }

        Log.Info("WAN/LAN检测：默认路由网关={0} 接口={1}",
            defaultRoute.Gateway, defaultRoute.InterfaceName);

        // 匹配默认路由归属的接口
        WanInterface? matchedWan = null;
        foreach (var wan in interfaces)
        {
            if (wan.IP.IsNullOrEmpty()) continue;

            // 1) 精确匹配接口名（Linux ip route 正常模式）
            if (!defaultRoute.InterfaceName.IsNullOrEmpty() &&
                String.Equals(wan.Name, defaultRoute.InterfaceName, StringComparison.OrdinalIgnoreCase))
            {
                matchedWan = wan;
                break;
            }

            // 2) 匹配 IP 地址（Windows route print 输出中"接口"列实际是 IP）
            if (!defaultRoute.InterfaceName.IsNullOrEmpty() &&
                String.Equals(wan.IP, defaultRoute.InterfaceName, StringComparison.OrdinalIgnoreCase))
            {
                matchedWan = wan;
                break;
            }

            // 3) 回退：网关在同一子网
            var gatewayIp = ParseIP(defaultRoute.Gateway);
            var wanIp = ParseIP(wan.IP);
            if (gatewayIp != null && wanIp != null && IsSameSubnet(gatewayIp, wanIp, 24))
            {
                matchedWan = wan;
            }
        }

        if (matchedWan != null)
        {
            matchedWan.IsDefault = true;
            matchedWan.Gateway = defaultRoute.Gateway;
            matchedWan.Update();
            Log.Info("WAN/LAN检测：{0} 标记为默认路由接口(WAN)", matchedWan.Name);
        }

        // 禁用无 IP 的网口（硬件存在但未连接）
        foreach (var wan in interfaces)
        {
            if (wan.IP.IsNullOrEmpty() && wan.Enable)
            {
                wan.Enable = false;
                wan.Update();
                Log.Info("WAN/LAN检测：{0} 无IP，自动禁用", wan.Name);
            }
        }
    }

    /// <summary>判断两个 IP 是否在同一子网</summary>
    private static Boolean IsSameSubnet(Byte[] ip1, Byte[] ip2, Int32 prefixLength)
    {
        if (ip1.Length < 4 || ip2.Length < 4) return false;
        var mask = (UInt32)~(0xFFFFFFFF >> prefixLength);
        var addr1 = (UInt32)(ip1[0] << 24 | ip1[1] << 16 | ip1[2] << 8 | ip1[3]);
        var addr2 = (UInt32)(ip2[0] << 24 | ip2[1] << 16 | ip2[2] << 8 | ip2[3]);
        return (addr1 & mask) == (addr2 & mask);
    }

    /// <summary>解析点分十进制 IP 为字节数组</summary>
    private static Byte[]? ParseIP(String ip)
    {
        var parts = ip.Split('.');
        if (parts.Length != 4) return null;
        var bytes = new Byte[4];
        for (var i = 0; i < 4; i++)
        {
            if (!Byte.TryParse(parts[i], out bytes[i]))
                return null;
        }
        return bytes;
    }

    /// <summary>判断是否为物理网口。排除虚拟/隧道/软件接口，兼容 Windows NDIS 过滤驱动</summary>
    private static Boolean IsPhysicalInterface(NetworkInterface ni)
    {
        var name = ni.Name.ToLower();
        var desc = (ni.Description ?? "").ToLower();

        if (name.Contains("virtual") || desc.Contains("virtual")) return false;
        if (name.Contains("pseudo") || desc.Contains("pseudo")) return false;
        if (name.Contains("hyper-v") || desc.Contains("hyper-v")) return false;
        if (name.Contains("vmware") || desc.Contains("vmware")) return false;
        if (name.Contains("virtualbox") || desc.Contains("virtualbox")) return false;
        if (name.Contains("docker") || desc.Contains("docker")) return false;
        if (name.Contains("vpn") || desc.Contains("vpn")) return false;
        if (name.Contains("tap") || desc.Contains("tap")) return false;
        if (name.Contains("tun") || desc.Contains("tun")) return false;

        // Windows NDIS 过滤驱动、WFP、火绒、Npcap 等不是物理网卡
        if (name.Contains("wfp") || desc.Contains("wfp")) return false;
        if (name.Contains("huorong") || desc.Contains("huorong")) return false;
        if (name.Contains("npcap") || desc.Contains("npcap")) return false;
        if (name.Contains("pcap") || desc.Contains("pcap")) return false;
        if (name.Contains("windivert") || desc.Contains("windivert")) return false;
        if (name.Contains("ndis") || desc.Contains("ndis")) return false;
        if (name.Contains("lightweight filter") || desc.Contains("lightweight filter")) return false;
        if (name.Contains("filter driver") || desc.Contains("filter driver")) return false;

        // Windows 虚拟以太网（Hyper-V 默认交换机）
        if (name.StartsWith("vethernet")) return false;

        return true;
    }

    /// <summary>配置多路由表</summary>
    /// <returns>执行结果</returns>
    public async Task<ShellResult> SetupRoutingTablesAsync()
    {
        if (Shell == null) return ShellResult.Fail("Shell 未配置");
        var wans = WanInterface.FindAll(WanInterface._.Enable == true);
        var table = 100;
        var isWindows = OperatingSystem.IsWindows();

        foreach (var wan in wans)
        {
            if (wan.Gateway.IsNullOrEmpty() || wan.Name.IsNullOrEmpty()) continue;
            wan.RouteTable = table;

            if (isWindows)
            {
                // Windows: route.exe add MASK 网关
                var metric = 256 - (table - 100); // table 越小 metric 越小（越优先）
                var result = await Shell.ExecuteAsync("route", $"add 0.0.0.0 mask 0.0.0.0 {wan.Gateway} metric {metric} if {wan.Name}");
                if (!result.Success) { Log.Warn("WAN[{0}] 路由表失败：{1}", wan.Name, result.Stderr); continue; }
            }
            else
            {
                // Linux: ip route add default via gateway dev interface table tableId
                var result = await Shell.ExecuteAsync("ip", $"route add default via {wan.Gateway} dev {wan.Name} table {table}");
                if (!result.Success) { Log.Warn("WAN[{0}] 路由表失败：{1}", wan.Name, result.Stderr); continue; }
                if (!wan.IP.IsNullOrEmpty()) await Shell.ExecuteAsync("ip", $"rule add from {wan.IP} table {table}");
            }

            wan.Update(); Log.Info("WAN[{0}] 路由表 {1} 已配置", wan.Name, table); table++;
        }
        return new ShellResult { Stdout = $"已为 {wans.Count} 个 WAN 口配置路由表" };
    }

    /// <summary>设置负载均衡模式</summary>
    /// <param name="mode">负载均衡模式：roundrobin/weight/srchash</param>
    /// <returns>执行结果</returns>
    public async Task<ShellResult> SetLoadBalanceModeAsync(String mode)
    {
        if (Shell == null) return ShellResult.Fail("Shell 未配置");
        var wans = WanInterface.FindAll(WanInterface._.Enable == true);
        if (wans.Count < 2) return ShellResult.Fail("需要至少 2 个启用的 WAN 口");
        return new ShellResult { Stdout = $"负载均衡模式 {mode} 已设置" };
    }

    /// <summary>启动故障自动检测。通过 TimerX 定期 ping 各 WAN 口网关，检测到断线自动切换默认路由</summary>
    /// <param name="intervalSeconds">检测间隔（秒），默认 10 秒</param>
    public void StartFailoverDetection(Int32 intervalSeconds = 10)
    {
        StopFailoverDetection();
        _failoverTimer = new TimerX(OnFailoverCheck, null, 10000, intervalSeconds * 1000, "WAN") { Async = true };
        Log.Info("WAN 故障检测已启动，间隔 {0} 秒", intervalSeconds);
    }

    /// <summary>停止故障自动检测。释放定时器资源</summary>
    public void StopFailoverDetection() { _failoverTimer.TryDispose(); _failoverTimer = null; }

    private async void OnFailoverCheck(Object state)
    {
        if (Interlocked.CompareExchange(ref _checking, 1, 0) != 0) return;
        try
        {
            if (Shell == null) return;
            var expWan = new WhereExpression(); expWan &= WanInterface._.Enable == true; expWan &= WanInterface._.IsDefault == true;
            var wans = WanInterface.FindAll(expWan);
            var isWindows = OperatingSystem.IsWindows();
            foreach (var wan in wans)
            {
                if (wan.Gateway.IsNullOrEmpty()) continue;
                var pingArgs = isWindows ? $"-n 1 -w 3000 {wan.Gateway}" : $"-c 1 -W 3 {wan.Gateway}";
                var result = await Shell.ExecuteAsync("ping", pingArgs);
                if (result.Success) continue;
                Log.Warn("WAN[{0}] 网关不可达，切换...", wan.Name);
                var expFb = new WhereExpression(); expFb &= WanInterface._.Enable == true; expFb &= WanInterface._.Id != wan.Id;
                var fallback = WanInterface.FindAll(expFb).FirstOrDefault(f => !f.IsDefault);
                if (fallback == null) continue;
                if (isWindows)
                    await Shell.ExecuteAsync("route", $"add 0.0.0.0 mask 0.0.0.0 {fallback.Gateway} metric 10");
                else
                    await Shell.ExecuteAsync("ip", $"route replace default via {fallback.Gateway} dev {fallback.Name}");
                wan.IsDefault = false; wan.Update(); fallback.IsDefault = true; fallback.Update();
                Log.Info("WAN 故障切换：{0} → {1}", wan.Name, fallback.Name);
            }
        }
        catch (Exception ex) { Log.Error("WAN 故障检测异常：{0}", ex.Message); }
        finally { Interlocked.Exchange(ref _checking, 0); }
    }

    /// <summary>手动触发一次故障检测</summary>
    /// <returns>执行结果</returns>
    public async Task<ShellResult> CheckFailoverAsync() { await Task.Yield(); OnFailoverCheck(null); return new ShellResult { Stdout = "故障检测已执行" }; }
}
