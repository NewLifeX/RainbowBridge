using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;
using NewLife;

namespace Rainbow.Services;

/// <summary>Linux 网口管理器。基于 System.Net.NetworkInformation 采集网口信息，ip link 控制启停</summary>
public class LinuxNetworkInterfaceManager : INetworkInterfaceManager
{
    /// <summary>获取所有网口信息（排除回环）</summary>
    /// <returns>网口信息列表</returns>
    public Task<List<NetworkInterfaceInfo>> GetInterfacesAsync()
    {
        var list = new List<NetworkInterfaceInfo>();
        try
        {
            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                list.Add(BuildInfo(ni));
            }
        }
        catch { }
        return Task.FromResult(list);
    }

    /// <summary>获取指定网口信息</summary>
    /// <param name="name">网口名称</param>
    /// <returns>网口信息，未找到返回 null</returns>
    public Task<NetworkInterfaceInfo?> GetInterfaceAsync(String name)
    {
        if (name.IsNullOrEmpty()) return Task.FromResult<NetworkInterfaceInfo?>(null);
        try
        {
            var ni = NetworkInterface.GetAllNetworkInterfaces()
                .FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(ni == null ? null : BuildInfo(ni));
        }
        catch { return Task.FromResult<NetworkInterfaceInfo?>(null); }
    }

    /// <summary>启用网口（sudo ip link set dev {name} up）</summary>
    /// <param name="name">网口名称</param>
    /// <returns>是否成功</returns>
    public Task<Boolean> EnableAsync(String name) =>
        LinuxCommandRunner.RunSudoAsync("ip", "link", "set", "dev", name, "up");

    /// <summary>禁用网口（sudo ip link set dev {name} down）</summary>
    /// <param name="name">网口名称</param>
    /// <returns>是否成功</returns>
    public Task<Boolean> DisableAsync(String name) =>
        LinuxCommandRunner.RunSudoAsync("ip", "link", "set", "dev", name, "down");

    /// <summary>从 NetworkInterface 构建 DTO，补充速率、状态、IP 与累计流量</summary>
    private static NetworkInterfaceInfo BuildInfo(NetworkInterface ni)
    {
        var info = new NetworkInterfaceInfo
        {
            Name = ni.Name,
            Mac = FormatMac(ni.GetPhysicalAddress().GetAddressBytes()),
            Status = ni.OperationalStatus == OperationalStatus.Up ? "Up" : "Down",
            IsPhysical = IsPhysical(ni),
            // NetworkInterface.Speed 单位 bps，转 Mbps；-1/0 表示未知
            Speed = ni.Speed > 0 ? ni.Speed / 1_000_000 : 0,
        };

        try
        {
            var props = ni.GetIPProperties();
            foreach (var addr in props.UnicastAddresses)
            {
                if (addr.Address.AddressFamily == AddressFamily.InterNetwork)
                    info.IPv4Addresses.Add(addr.Address.ToString());
                else if (addr.Address.AddressFamily == AddressFamily.InterNetworkV6)
                    info.IPv6Addresses.Add(addr.Address.ToString());
            }
        }
        catch { }

        try
        {
            var stats = ni.GetIPStatistics();
            info.RxBytes = stats.BytesReceived;
            info.TxBytes = stats.BytesSent;
        }
        catch { }

        return info;
    }

    /// <summary>判断是否物理网口。排除隧道及常见虚拟接口前缀</summary>
    private static Boolean IsPhysical(NetworkInterface ni)
    {
        if (ni.NetworkInterfaceType is NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel)
            return false;

        var name = ni.Name.ToLowerInvariant();
        String[] virtualPrefixes = ["veth", "docker", "br-", "virbr", "vnet", "tun", "tap", "wg", "ppp"];
        foreach (var prefix in virtualPrefixes)
        {
            if (name.StartsWith(prefix)) return false;
        }
        return true;
    }

    /// <summary>格式化 MAC 地址为冒号分隔大写十六进制</summary>
    private static String FormatMac(Byte[] bytes)
    {
        if (bytes == null || bytes.Length == 0) return "";
        return String.Join(":", bytes.Select(b => b.ToString("X2")));
    }
}

/// <summary>Linux 路由管理器。解析 ip route 实现路由表增删查</summary>
public class LinuxRouteManager : INetworkRouteManager
{
    /// <summary>获取所有路由条目。解析 `ip route show`</summary>
    /// <returns>路由信息列表</returns>
    public async Task<List<RouteInfo>> GetRoutesAsync()
    {
        var result = new List<RouteInfo>();
        var output = await LinuxCommandRunner.RunReadAsync("ip", "route", "show");
        if (output.IsNullOrEmpty()) return result;

        foreach (var raw in output.Split('\n'))
        {
            var line = raw.Trim();
            if (line.IsNullOrEmpty()) continue;

            var route = ParseRouteLine(line);
            if (route != null) result.Add(route);
        }
        return result;
    }

    /// <summary>获取默认路由</summary>
    /// <returns>默认路由信息，无默认路由返回 null</returns>
    public async Task<RouteInfo?> GetDefaultRouteAsync()
    {
        var routes = await GetRoutesAsync();
        return routes.FirstOrDefault(r => r.IsDefault);
    }

    /// <summary>添加路由（sudo ip route add）</summary>
    /// <param name="network">目标网段（CIDR 格式）</param>
    /// <param name="gateway">网关地址</param>
    /// <param name="interfaceName">出接口名称，可选</param>
    /// <param name="metric">路由 metric，默认 0</param>
    /// <returns>是否成功</returns>
    public Task<Boolean> AddRouteAsync(String network, String gateway, String? interfaceName = null, Int32 metric = 0)
    {
        var args = new List<String> { "route", "add", network };
        if (!gateway.IsNullOrEmpty()) { args.Add("via"); args.Add(gateway); }
        if (!interfaceName.IsNullOrEmpty()) { args.Add("dev"); args.Add(interfaceName!); }
        if (metric > 0) { args.Add("metric"); args.Add(metric.ToString()); }
        return LinuxCommandRunner.RunSudoAsync("ip", [.. args]);
    }

    /// <summary>删除路由（sudo ip route del）</summary>
    /// <param name="network">目标网段</param>
    /// <param name="gateway">网关地址，可选</param>
    /// <returns>是否成功</returns>
    public Task<Boolean> DeleteRouteAsync(String network, String? gateway = null)
    {
        var args = new List<String> { "route", "del", network };
        if (!gateway.IsNullOrEmpty()) { args.Add("via"); args.Add(gateway!); }
        return LinuxCommandRunner.RunSudoAsync("ip", [.. args]);
    }

    /// <summary>修改默认路由（sudo ip route replace default）</summary>
    /// <param name="gateway">新网关地址</param>
    /// <param name="metric">路由 metric</param>
    /// <returns>是否成功</returns>
    public Task<Boolean> SetDefaultRouteAsync(String gateway, Int32 metric = 0)
    {
        var args = new List<String> { "route", "replace", "default", "via", gateway };
        if (metric > 0) { args.Add("metric"); args.Add(metric.ToString()); }
        return LinuxCommandRunner.RunSudoAsync("ip", [.. args]);
    }

    /// <summary>解析单行 ip route 输出为 RouteInfo</summary>
    /// <remarks>
    /// 样例：
    ///   default via 192.168.1.1 dev eth0 proto dhcp metric 100
    ///   192.168.1.0/24 dev eth0 proto kernel scope link src 192.168.1.100 metric 100
    /// 仅解析 IPv4 目标，跳过 IPv6/多播等非常规行。
    /// </remarks>
    private static RouteInfo? ParseRouteLine(String line)
    {
        var tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0) return null;

        var network = tokens[0];
        var isDefault = network.Equals("default", StringComparison.OrdinalIgnoreCase);
        if (isDefault) network = "0.0.0.0/0";

        // 跳过 IPv6 与非 IP 目标（如 broadcast/multicast/unreachable）
        if (!isDefault && !network.Contains('.') && !network.Contains('/')) return null;

        var route = new RouteInfo
        {
            Network = network,
            IsDefault = isDefault,
            Source = "kernel",
        };

        // 逐个解析 key value 对
        for (var i = 1; i < tokens.Length - 1; i++)
        {
            switch (tokens[i])
            {
                case "via": route.Gateway = tokens[i + 1]; break;
                case "dev": route.InterfaceName = tokens[i + 1]; break;
                case "metric": route.Metric = tokens[i + 1].ToInt(); break;
                case "proto": route.Source = tokens[i + 1]; break;
            }
        }
        return route;
    }
}

/// <summary>Linux 网口流量统计提供者。解析 /proc/net/dev 与 nf_conntrack</summary>
public class LinuxNetworkStatProvider : INetworkStatProvider
{
    /// <summary>获取所有网口流量统计（解析 /proc/net/dev）</summary>
    /// <returns>网口统计数据列表</returns>
    public Task<List<InterfaceStatData>> GetInterfaceStatsAsync()
    {
        var list = new List<InterfaceStatData>();
        try
        {
            if (!File.Exists("/proc/net/dev")) return Task.FromResult(list);

            var lines = File.ReadAllLines("/proc/net/dev");
            var ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            // 前两行为表头，从第三行开始解析
            for (var i = 2; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                var idx = line.IndexOf(':');
                if (idx < 0) continue;

                var name = line[..idx].Trim();
                if (name == "lo") continue;

                // Receive: bytes packets errs drop fifo frame compressed multicast
                // Transmit: bytes packets errs drop fifo colls carrier compressed
                var parts = line[(idx + 1)..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 16) continue;

                list.Add(new InterfaceStatData
                {
                    Name = name,
                    RxBytes = parts[0].ToLong(),
                    RxPackets = parts[1].ToLong(),
                    RxErrors = parts[2].ToLong(),
                    RxDropped = parts[3].ToLong(),
                    TxBytes = parts[8].ToLong(),
                    TxPackets = parts[9].ToLong(),
                    TxErrors = parts[10].ToLong(),
                    TxDropped = parts[11].ToLong(),
                    Timestamp = ts,
                });
            }
        }
        catch { }
        return Task.FromResult(list);
    }

    /// <summary>获取当前系统总连接数（读 nf_conntrack_count）</summary>
    /// <returns>连接数，不支持时返回 0</returns>
    public Int32 GetConnectionCount()
    {
        try
        {
            var path = "/proc/sys/net/netfilter/nf_conntrack_count";
            if (File.Exists(path) && Int32.TryParse(File.ReadAllText(path).Trim(), out var c))
                return c;
        }
        catch { }
        return 0;
    }
}

/// <summary>Linux 命令执行辅助。只读查询直接调用，写操作套 sudo，统一 10 秒超时</summary>
internal static class LinuxCommandRunner
{
    /// <summary>执行只读命令并返回标准输出（失败返回 null）</summary>
    /// <param name="fileName">可执行文件名</param>
    /// <param name="args">参数列表</param>
    /// <returns>标准输出，失败时 null</returns>
    public static async Task<String?> RunReadAsync(String fileName, params String[] args)
    {
        try
        {
            var psi = new ProcessStartInfo(fileName)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            foreach (var a in args) psi.ArgumentList.Add(a);

            using var proc = Process.Start(psi);
            if (proc == null) return null;

            var stdout = await proc.StandardOutput.ReadToEndAsync();
            await proc.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(10));
            return proc.ExitCode == 0 ? stdout : null;
        }
        catch { return null; }
    }

    /// <summary>执行写命令（sudo 前缀），返回是否成功</summary>
    /// <param name="fileName">被 sudo 调用的可执行文件名</param>
    /// <param name="args">参数列表</param>
    /// <returns>退出码为 0 返回 true</returns>
    public static async Task<Boolean> RunSudoAsync(String fileName, params String[] args)
    {
        try
        {
            var psi = new ProcessStartInfo("sudo")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            psi.ArgumentList.Add(fileName);
            foreach (var a in args) psi.ArgumentList.Add(a);

            using var proc = Process.Start(psi);
            if (proc == null) return false;

            await proc.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(10));
            return proc.ExitCode == 0;
        }
        catch { return false; }
    }
}
