using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;
using NewLife;
using Rainbow.Entity;
using Rainbow.Entity.Models;

namespace Rainbow.Services;

/// <summary>网口角色</summary>
public enum InterfaceRole
{
    /// <summary>未知</summary>
    Unknown = 0,
    /// <summary>WAN — 有默认路由出互联网</summary>
    Wan = 1,
    /// <summary>LAN — 本地局域网</summary>
    Lan = 2,
    /// <summary>管理口 — 仅用于访问管理界面</summary>
    Management = 3,
}

/// <summary>网口详细信息 DTO</summary>
public class InterfaceDetail
{
    /// <summary>网口名</summary>
    public String Name { get; set; } = "";
    /// <summary>显示名称。用户自定义别名，为空时显示Name</summary>
    public String? DisplayName { get; set; }
    /// <summary>MAC 地址</summary>
    public String Mac { get; set; } = "";
    /// <summary>状态 Up/Down</summary>
    public String Status { get; set; } = "Unknown";
    /// <summary>速率 Mbps</summary>
    public Int64 SpeedMbps { get; set; }
    /// <summary>是否物理网卡</summary>
    public Boolean IsPhysical { get; set; }
    /// <summary>角色 WAN/LAN</summary>
    public InterfaceRole Role { get; set; }
    /// <summary>IPv4 地址列表</summary>
    public List<String> IPv4Addresses { get; set; } = [];
    /// <summary>IPv6 地址列表</summary>
    public List<String> IPv6Addresses { get; set; } = [];
    /// <summary>网关</summary>
    public String? Gateway { get; set; }
    /// <summary>DNS 服务器列表</summary>
    public List<String> DnsServers { get; set; } = [];
    /// <summary>DHCP 是否启用</summary>
    public Boolean DhcpEnabled { get; set; }
    /// <summary>DHCP 服务器地址</summary>
    public String? DhcpServer { get; set; }
    /// <summary>DHCP 租约获取时间</summary>
    public String? DhcpLeaseObtained { get; set; }
    /// <summary>DHCP 租约过期时间</summary>
    public String? DhcpLeaseExpires { get; set; }
    /// <summary>累计接收字节</summary>
    public Int64 RxBytes { get; set; }
    /// <summary>累计发送字节</summary>
    public Int64 TxBytes { get; set; }
    /// <summary>接收速率 字节/秒</summary>
    public Int64 RxSpeed { get; set; }
    /// <summary>发送速率 字节/秒</summary>
    public Int64 TxSpeed { get; set; }
}

/// <summary>网络概览 DTO</summary>
public class NetworkOverview
{
    /// <summary>网口列表</summary>
    public List<InterfaceDetail> Interfaces { get; set; } = [];
    /// <summary>路由表</summary>
    public List<RouteInfo> Routes { get; set; } = [];
    /// <summary>主机名</summary>
    public String? HostName { get; set; }
    /// <summary>DNS 解析器列表</summary>
    public List<String> DnsResolvers { get; set; } = [];
}

/// <summary>网络概览服务。聚合 Windows 网卡/DHCP/DNS/路由/流量信息，提供统一网络视图</summary>
public class NetworkOverviewService
{
    private readonly INetworkInterfaceManager _interfaceManager;
    private readonly INetworkRouteManager _routeManager;
    private readonly MonitorCollector _monitor;

    /// <summary>构造网络概览服务</summary>
    public NetworkOverviewService(
        INetworkInterfaceManager interfaceManager,
        INetworkRouteManager routeManager,
        MonitorCollector monitor)
    {
        _interfaceManager = interfaceManager;
        _routeManager = routeManager;
        _monitor = monitor;
    }

    /// <summary>获取网络概览（所有网口详情 + 路由表 + DNS）</summary>
    /// <param name="scope">显示范围。auto=智能过滤（物理+有IP的虚拟），all=全部，physical=仅物理</param>
    public async Task<NetworkOverview> GetOverviewAsync(String scope = "auto")
    {
        var overview = new NetworkOverview
        {
            HostName = Environment.MachineName,
        };

        var interfaces = await _interfaceManager.GetInterfacesAsync();
        var routes = await _routeManager.GetRoutesAsync();
        var traffic = await _monitor.GetNetworkStatsAsync();
        var defaultRoute = routes.FirstOrDefault(r => r.IsDefault);

        overview.Routes = routes;

        // 从 ipconfig /all 解析 DHCP/DNS 详情
        var ipConfigDetails = await ParseIpConfigAsync();

        // 加载 WanInterface 的显示名称映射 (Name → DisplayName)
        var wanDisplayNames = WanInterface.FindAll()
            .Where(w => !w.DisplayName.IsNullOrEmpty())
            .ToDictionary(w => w.Name, w => w.DisplayName, StringComparer.OrdinalIgnoreCase);

        foreach (var iface in interfaces)
        {
            var detail = new InterfaceDetail
            {
                Name = iface.Name,
                DisplayName = wanDisplayNames.TryGetValue(iface.Name, out var dn) ? dn : null,
                Mac = iface.Mac,
                Status = iface.Status,
                SpeedMbps = iface.Speed,
                IsPhysical = iface.IsPhysical,
                IPv4Addresses = iface.IPv4Addresses,
                IPv6Addresses = iface.IPv6Addresses,
                RxBytes = iface.RxBytes,
                TxBytes = iface.TxBytes,
            };

            // 角色判断
            if (defaultRoute != null)
            {
                if (!defaultRoute.InterfaceName.IsNullOrEmpty() &&
                    String.Equals(iface.Name, defaultRoute.InterfaceName, StringComparison.OrdinalIgnoreCase))
                {
                    detail.Role = InterfaceRole.Wan;
                    detail.Gateway = defaultRoute.Gateway;
                }
                else if (iface.IPv4Addresses.Any(IsPrivateIp))
                {
                    detail.Role = InterfaceRole.Lan;
                }
            }
            else
            {
                // 旁路由模式：全部为 LAN
                if (iface.IPv4Addresses.Any(IsPrivateIp))
                    detail.Role = InterfaceRole.Lan;
            }

            // 流量速率
            var ts = traffic.FirstOrDefault(t =>
                String.Equals(t.InterfaceName, iface.Name, StringComparison.OrdinalIgnoreCase));
            if (ts != null)
            {
                detail.RxSpeed = ts.RxSpeed;
                detail.TxSpeed = ts.TxSpeed;
            }

            // DHCP/DNS 详情（从 ipconfig /all 匹配）
            if (ipConfigDetails.TryGetValue(iface.Name, out var cfg))
            {
                detail.DhcpEnabled = cfg.DhcpEnabled;
                detail.DhcpServer = cfg.DhcpServer;
                detail.DhcpLeaseObtained = cfg.LeaseObtained;
                detail.DhcpLeaseExpires = cfg.LeaseExpires;
                detail.DnsServers = cfg.DnsServers;
                if (detail.Gateway.IsNullOrEmpty())
                    detail.Gateway = cfg.Gateway;
            }

            overview.Interfaces.Add(detail);
        }

        // 根据 scope 过滤接口列表
        overview.Interfaces = FilterInterfaces(overview.Interfaces, scope);

        // 排序：WAN → LAN → 未知 → Management；同角色按下载量 RxBytes 降序
        var roleOrder = new Dictionary<InterfaceRole, Int32> { [InterfaceRole.Wan] = 0, [InterfaceRole.Lan] = 1, [InterfaceRole.Unknown] = 2, [InterfaceRole.Management] = 3 };
        overview.Interfaces = [.. overview.Interfaces.OrderBy(i => roleOrder.GetValueOrDefault(i.Role, 99)).ThenByDescending(i => i.RxBytes)];

        // Linux：DHCP 检测 + DNS 解析器
        if (OperatingSystem.IsLinux())
        {
            // 组合策略检测 DHCP（路由推断 > systemd-networkd lease > dhclient lease）
            await DetectLinuxDhcpAsync(overview.Interfaces, routes);

            // 从 /etc/resolv.conf 补全全局 DNS 解析器
            var resolvers = new List<String>();
            try
            {
                if (File.Exists("/etc/resolv.conf"))
                {
                    foreach (var raw in File.ReadAllLines("/etc/resolv.conf"))
                    {
                        var line = raw.Trim();
                        if (!line.StartsWith("nameserver", StringComparison.OrdinalIgnoreCase)) continue;
                        var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 2 && !resolvers.Contains(parts[1])) resolvers.Add(parts[1]);
                    }
                }
            }
            catch { }

            overview.DnsResolvers = resolvers;
            var wan = overview.Interfaces.FirstOrDefault(i => i.Role == InterfaceRole.Wan);
            if (wan != null && wan.DnsServers.Count == 0) wan.DnsServers = resolvers;
        }

        return overview;
    }

    /// <summary>Linux DHCP 组合检测。路由 proto dhcp → systemd-networkd lease → dhclient lease</summary>
    /// <param name="interfaces">网口详情列表</param>
    /// <param name="routes">路由表</param>
    private static async Task DetectLinuxDhcpAsync(List<InterfaceDetail> interfaces, List<RouteInfo> routes)
    {
        if (!OperatingSystem.IsLinux()) return;

        // 策略 1：路由推断 — 检查是否有 proto dhcp 的路由条目
        var dhcpRoutes = routes.Where(r => r.Source == "dhcp").ToList();
        if (dhcpRoutes.Count > 0)
        {
            foreach (var iface in interfaces)
            {
                if (iface.DhcpEnabled) continue;
                if (dhcpRoutes.Any(r =>
                    !r.InterfaceName.IsNullOrEmpty() &&
                    String.Equals(r.InterfaceName, iface.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    iface.DhcpEnabled = true;
                }
            }
            // 路由推断已覆盖，不再尝试后续策略
            return;
        }

        // 策略 2：systemd-networkd lease 文件（/run/systemd/netif/leases/*）
        try
        {
            var leasesDir = "/run/systemd/netif/leases";
            if (Directory.Exists(leasesDir))
            {
                foreach (var leaseFile in Directory.GetFiles(leasesDir, "*", SearchOption.TopDirectoryOnly))
                {
                    try
                    {
                        var text = await File.ReadAllTextAsync(leaseFile);
                        // systemd-networkd lease 文件是 JSON 格式
                        var json = System.Text.Json.JsonDocument.Parse(text);
                        var root = json.RootElement;

                        // 提取接口名（文件名即 ifindex，需匹配）
                        if (!root.TryGetProperty("ifindex", out var ifindexEl)) continue;
                        // systemd 的 ifindex 匹配不直观，通过 DNS/DHCP server 信息辅助匹配
                        // 更可靠的方式：匹配 DHCP server 地址与网关
                        if (root.TryGetProperty("dhcp4", out var dhcp4) && dhcp4.TryGetProperty("serverAddress", out var srv))
                        {
                            var serverAddr = srv.GetString();
                            if (!serverAddr.IsNullOrEmpty())
                            {
                                foreach (var iface in interfaces)
                                {
                                    if (iface.DhcpEnabled || iface.DhcpServer != null) continue;
                                    // 通过 DHCP 服务器 IP 匹配（同一子网的接口）
                                    if (iface.Gateway == serverAddr || (iface.IPv4Addresses.Count > 0 &&
                                        IsSameSubnet(iface.IPv4Addresses[0], serverAddr)))
                                    {
                                        iface.DhcpEnabled = true;
                                        iface.DhcpServer = serverAddr;
                                        // 尝试提取租约时间
                                        if (dhcp4.TryGetProperty("leaseTime", out var lease) && lease.TryGetInt32(out var leaseSec))
                                        {
                                            iface.DhcpLeaseObtained = DateTime.UtcNow.AddSeconds(-leaseSec / 2).ToString("yyyy-MM-dd HH:mm:ss");
                                            iface.DhcpLeaseExpires = DateTime.UtcNow.AddSeconds(leaseSec / 2).ToString("yyyy-MM-dd HH:mm:ss");
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch { }
                }
            }
        }
        catch { }

        // 策略 3：dhclient lease 文件（/var/lib/dhcp/dhclient*.leases）
        if (interfaces.Any(i => !i.DhcpEnabled))
        {
            try
            {
                var dhclientDir = "/var/lib/dhcp";
                if (Directory.Exists(dhclientDir))
                {
                    foreach (var leaseFile in Directory.GetFiles(dhclientDir, "dhclient*.leases", SearchOption.TopDirectoryOnly))
                    {
                        try
                        {
                            var text = await File.ReadAllTextAsync(leaseFile);
                            ParseDhclientLeases(text, interfaces);
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }
    }

    /// <summary>根据 scope 过滤接口列表</summary>
    /// <param name="interfaces">接口列表</param>
    /// <param name="scope">显示范围。auto=智能过滤（物理+有IP的虚拟），all=全部，physical=仅物理</param>
    /// <returns>过滤后的接口列表</returns>
    private static List<InterfaceDetail> FilterInterfaces(List<InterfaceDetail> interfaces, String scope)
    {
        if (scope.IsNullOrEmpty() || scope == "all") return interfaces;

        return scope switch
        {
            "physical" => interfaces.Where(i => i.IsPhysical).ToList(),
            _ => interfaces.Where(i => i.IsPhysical ||
                                       i.IPv4Addresses.Count > 0 ||
                                       (i.RxSpeed > 0 || i.TxSpeed > 0) ||
                                       i.Role == InterfaceRole.Wan).ToList(),
        };
    }

    /// <summary>判断两个 IP 是否在同一子网（/24 简化判断）</summary>
    private static Boolean IsSameSubnet(String ip1, String ip2)
    {
        var p1 = ip1.Split('.');
        var p2 = ip2.Split('.');
        if (p1.Length != 4 || p2.Length != 4) return false;
        return p1[0] == p2[0] && p1[1] == p2[1] && p1[2] == p2[2];
    }

    /// <summary>解析 dhclient lease 文本，匹配网口并回填 DHCP 信息</summary>
    /// <param name="text">dhclient lease 文件内容</param>
    /// <param name="interfaces">网口详情列表</param>
    private static void ParseDhclientLeases(String text, List<InterfaceDetail> interfaces)
    {
        // dhclient.leases 格式：
        // lease {
        //   interface "eth0";
        //   fixed-address 192.168.1.105;
        //   option subnet-mask 255.255.255.0;
        //   option dhcp-lease-time 86400;
        //   option dhcp-server-identifier 192.168.1.1;
        //   renew 6 2024/01/01 12:00:00;
        //   rebind 6 2024/01/01 18:00:00;
        //   expire 6 2024/01/02 12:00:00;
        // }
        var leaseBlocks = text.Split("lease {", StringSplitOptions.RemoveEmptyEntries);
        foreach (var block in leaseBlocks)
        {
            if (!block.Contains('}')) continue;

            var content = block[..block.IndexOf('}')];
            var lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            String? ifaceName = null;
            String? fixedAddr = null;
            String? dhcpServer = null;
            String? expireTime = null;

            foreach (var raw in lines)
            {
                var line = raw.Trim().TrimEnd(';');
                if (line.StartsWith("interface "))
                    ifaceName = ExtractQuotedValue(line);
                else if (line.StartsWith("fixed-address "))
                    fixedAddr = line["fixed-address ".Length..].Trim();
                else if (line.StartsWith("option dhcp-server-identifier "))
                    dhcpServer = line["option dhcp-server-identifier ".Length..].Trim();
                else if (line.StartsWith("expire "))
                    expireTime = line["expire ".Length..].Trim();
            }

            if (ifaceName.IsNullOrEmpty()) continue;

            foreach (var iface in interfaces)
            {
                if (iface.DhcpEnabled || !String.Equals(iface.Name, ifaceName, StringComparison.OrdinalIgnoreCase))
                    continue;

                iface.DhcpEnabled = true;
                if (!dhcpServer.IsNullOrEmpty() && iface.DhcpServer == null)
                    iface.DhcpServer = dhcpServer;
                if (!expireTime.IsNullOrEmpty() && iface.DhcpLeaseExpires == null)
                    iface.DhcpLeaseExpires = expireTime;
                break;
            }
        }
    }

    /// <summary>提取引号内的值（如 interface "eth0" → eth0）</summary>
    private static String? ExtractQuotedValue(String line)
    {
        var firstQuote = line.IndexOf('"');
        if (firstQuote < 0) return null;
        var secondQuote = line.IndexOf('"', firstQuote + 1);
        if (secondQuote < 0) return null;
        return line.Substring(firstQuote + 1, secondQuote - firstQuote - 1);
    }

    /// <summary>解析 ipconfig /all 获取 DHCP/DNS 详细配置</summary>
    private static async Task<Dictionary<String, IpConfigInfo>> ParseIpConfigAsync()
    {
        var result = new Dictionary<String, IpConfigInfo>(StringComparer.OrdinalIgnoreCase);

        // ipconfig /all 仅 Windows 可用；其他平台直接返回空，DNS 详情由上层从 resolv.conf 补全
        if (!OperatingSystem.IsWindows()) return result;

        try
        {
            var psi = new ProcessStartInfo("ipconfig", "/all")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = System.Text.Encoding.UTF8,
            };
            using var proc = Process.Start(psi);
            if (proc == null) return result;

            var output = await proc.StandardOutput.ReadToEndAsync();
            await proc.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(10));

            // 逐段解析 ipconfig /all 输出
            IpConfigInfo? current = null;
            String currentAdapter = "";

            foreach (var line in output.Split('\n'))
            {
                var trimmed = line.Trim();

                // 适配器标题行：Windows 中文/英文
                if (trimmed.StartsWith("以太网适配器", StringComparison.Ordinal) ||
                    trimmed.StartsWith("Ethernet adapter", StringComparison.OrdinalIgnoreCase) ||
                    trimmed.StartsWith("无线局域网适配器", StringComparison.Ordinal) ||
                    trimmed.StartsWith("Wireless LAN adapter", StringComparison.OrdinalIgnoreCase))
                {
                    if (current != null && !currentAdapter.IsNullOrEmpty())
                        result[currentAdapter] = current;

                    current = new IpConfigInfo();
                    // 提取适配器名（冒号前的部分）
                    var colonIdx = trimmed.LastIndexOf(':');
                    currentAdapter = colonIdx > 0
                        ? trimmed.Substring(0, colonIdx).Trim()
                        : trimmed;
                    continue;
                }

                if (current == null) continue;

                if (trimmed.Contains("默认网关") || trimmed.Contains("Default Gateway"))
                {
                    var val = ExtractValue(trimmed);
                    if (!val.IsNullOrEmpty() && val != ":" && current.Gateway.IsNullOrEmpty())
                        current.Gateway = val;
                }
                else if (trimmed.Contains("DHCP 已启用") || trimmed.Contains("DHCP Enabled"))
                {
                    current.DhcpEnabled = ExtractValue(trimmed)?.ToUpper() == "YES" ||
                                          ExtractValue(trimmed) == "是";
                }
                else if (trimmed.Contains("DHCP 服务器") || trimmed.Contains("DHCP Server"))
                {
                    var val = ExtractValue(trimmed);
                    if (!val.IsNullOrEmpty() && val != ":" && val != "255.255.255.255")
                        current.DhcpServer = val;
                }
                else if (trimmed.Contains("租约获得时间") || trimmed.Contains("Lease Obtained"))
                {
                    var val = ExtractValue(trimmed);
                    if (!val.IsNullOrEmpty()) current.LeaseObtained = val;
                }
                else if (trimmed.Contains("租约过期时间") || trimmed.Contains("Lease Expires"))
                {
                    var val = ExtractValue(trimmed);
                    if (!val.IsNullOrEmpty()) current.LeaseExpires = val;
                }
                else if (trimmed.Contains("DNS 服务器") || trimmed.Contains("DNS Servers"))
                {
                    var val = ExtractValue(trimmed);
                    if (!val.IsNullOrEmpty() && !current.DnsServers.Contains(val))
                        current.DnsServers.Add(val);
                }
            }

            if (current != null && !currentAdapter.IsNullOrEmpty())
                result[currentAdapter] = current;
        }
        catch { }

        return result;
    }

    /// <summary>提取冒号后的值</summary>
    private static String? ExtractValue(String line)
    {
        var colonIdx = line.IndexOf(':');
        if (colonIdx < 0) return null;
        var val = line.Substring(colonIdx + 1).Trim().TrimEnd('\r');
        return val.IsNullOrEmpty() ? null : val;
    }

    /// <summary>判断是否为私有 IP 地址</summary>
    private static Boolean IsPrivateIp(String ip)
    {
        if (ip.StartsWith("192.168.")) return true;
        if (ip.StartsWith("10.")) return true;
        if (ip.StartsWith("172."))
        {
            var parts = ip.Split('.');
            if (parts.Length >= 2 && Int32.TryParse(parts[1], out var second))
                return second >= 16 && second <= 31;
        }
        return false;
    }

    private class IpConfigInfo
    {
        public Boolean DhcpEnabled { get; set; }
        public String? DhcpServer { get; set; }
        public String? LeaseObtained { get; set; }
        public String? LeaseExpires { get; set; }
        public String? Gateway { get; set; }
        public List<String> DnsServers { get; set; } = [];
    }
}
