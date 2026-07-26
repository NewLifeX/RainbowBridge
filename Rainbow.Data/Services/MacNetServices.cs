using System.Diagnostics;
using NewLife;
using Rainbow.Entity;

namespace Rainbow.Services;

/// <summary>macOS 防火墙适配器。通过 pfctl + /etc/pf.conf 实现</summary>
public class MacFirewallAdapter : IFirewallAdapter
{
    /// <summary>适配器名称</summary>
    public String Name => "macos-pf";

    /// <summary>添加防火墙规则</summary>
    public async Task<Boolean> AddRuleAsync(String chain, String rule)
    {
        try
        {
            // macOS pf 不支持动态添加规则，追加到 pf.conf 并重载
            var cmd = $"echo \"{rule}\" | sudo tee -a /etc/pf.conf > /dev/null && sudo pfctl -f /etc/pf.conf";
            var (_, success) = await RunProcessAsync("sh", $"-c \"{cmd}\"");
            return success;
        }
        catch { return false; }
    }

    /// <summary>删除防火墙规则</summary>
    public async Task<Boolean> DeleteRuleAsync(String chain, String rule)
    {
        try
        {
            // 通过 pfctl -a anchor -F 清空规则
            var (_, success) = await RunProcessAsync("pfctl",
                $"-a anchor/{chain} -F rules");
            return success;
        }
        catch { return false; }
    }

    /// <summary>列出防火墙规则</summary>
    public async Task<String> ListRulesAsync(String? chain = null)
    {
        try
        {
            var args = chain != null ? $"-s -a anchor/{chain}" : "-s all";
            var (stdout, _) = await RunProcessAsync("pfctl", args);
            return stdout ?? "";
        }
        catch { return ""; }
    }

    /// <summary>保存规则</summary>
    public async Task<Boolean> SaveAsync()
    {
        try
        {
            // macOS pf 规则自动持久化 /etc/pf.conf
            var (_, success) = await RunProcessAsync("pfctl", "-f /etc/pf.conf");
            return success;
        }
        catch { return false; }
    }

    /// <summary>按 MAC 阻断（macOS pf 不支持 MAC 级过滤，返回 false）</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>始终 false（平台不支持）</returns>
    public Task<Boolean> BlockMacAsync(String mac) => Task.FromResult(false);

    /// <summary>解除 MAC 阻断（macOS pf 不支持 MAC 级过滤，返回 false）</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>始终 false（平台不支持）</returns>
    public Task<Boolean> UnblockMacAsync(String mac) => Task.FromResult(false);

    /// <summary>添加端口映射（rdr 规则）</summary>
    public async Task<Boolean> AddPortForwardAsync(String fromIp, Int32 fromPort, String toIp, Int32 toPort, String protocol = "tcp")
    {
        try
        {
            var proto = protocol == "udp" ? "udp" : "tcp";
            var rule = $"rdr on en0 inet proto {proto} from any to {fromIp} port {fromPort} -> {toIp} port {toPort}";
            var (_, success) = await RunProcessAsync("sh",
                $"-c \"echo '{rule}' | sudo pfctl -a anchor/rainbow -f -\"");
            return success;
        }
        catch { return false; }
    }

    /// <summary>添加 IP 到 pf 黑名单表</summary>
    public async Task<Boolean> BlockIpAsync(String ip)
    {
        try
        {
            var (_, success) = await RunProcessAsync("pfctl",
                $"-t rainbow_block -T add {ip}");
            return success;
        }
        catch { return false; }
    }

    /// <summary>从 pf 黑名单表删除 IP</summary>
    public async Task<Boolean> UnblockIpAsync(String ip)
    {
        try
        {
            var (_, success) = await RunProcessAsync("pfctl",
                $"-t rainbow_block -T delete {ip}");
            return success;
        }
        catch { return false; }
    }

    /// <summary>扫描系统防火墙规则（macOS pf 暂不支持结构化扫描返回空列表）</summary>
    /// <returns>空列表（平台暂不支持）</returns>
    public Task<IList<Rainbow.Entity.FirewallRule>> ScanRulesAsync() => Task.FromResult<IList<Rainbow.Entity.FirewallRule>>([]);

    private static async Task<(String? stdout, Boolean success)> RunProcessAsync(String fileName, String arguments)
    {
        try
        {
            var psi = new ProcessStartInfo(fileName, arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = new Process { StartInfo = psi };
            process.Start();
            var stdout = await process.StandardOutput.ReadToEndAsync();
            var exited = process.WaitForExit(15_000);
            return (stdout?.Trim(), exited && process.ExitCode == 0);
        }
        catch { return (null, false); }
    }
}

/// <summary>macOS 路由管理器。通过 route 命令实现</summary>
public class MacRouteManager : INetworkRouteManager
{
    /// <summary>获取路由表</summary>
    public async Task<List<RouteInfo>> GetRoutesAsync()
    {
        var result = new List<RouteInfo>();
        try
        {
            var (stdout, _) = await RunProcessAsync("netstat", "-rn -f inet");
            if (String.IsNullOrEmpty(stdout)) return result;

            var lines = stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            var inTable = false;
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (trimmed.Contains("Destination")) { inTable = true; continue; }
                if (!inTable || String.IsNullOrEmpty(trimmed)) continue;

                var parts = trimmed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 4)
                {
                    result.Add(new RouteInfo
                    {
                        Network = parts[0],
                        Gateway = parts[1],
                        InterfaceName = parts.Length > 3 ? parts[3] : "",
                        IsDefault = parts[0] == "default" || parts[0] == "0.0.0.0/0",
                    });
                }
            }
        }
        catch { }
        return result;
    }

    /// <summary>获取默认路由</summary>
    public async Task<RouteInfo?> GetDefaultRouteAsync()
    {
        var routes = await GetRoutesAsync();
        return routes.FirstOrDefault(r => r.IsDefault);
    }

    /// <summary>添加路由</summary>
    public async Task<Boolean> AddRouteAsync(String network, String gateway, String? interfaceName = null, Int32 metric = 0)
    {
        try
        {
            var iface = !String.IsNullOrEmpty(interfaceName) ? $"-interface {interfaceName}" : "";
            var (_, success) = await RunProcessAsync("route",
                $"add -net {network} {gateway} {iface}".Trim());
            return success;
        }
        catch { return false; }
    }

    /// <summary>删除路由</summary>
    public async Task<Boolean> DeleteRouteAsync(String network, String? gateway = null)
    {
        try
    {
            var gw = !String.IsNullOrEmpty(gateway) ? gateway : "";
            var (_, success) = await RunProcessAsync("route",
                $"delete -net {network} {gw}".Trim());
            return success;
        }
        catch { return false; }
    }

    /// <summary>设置默认路由</summary>
    public async Task<Boolean> SetDefaultRouteAsync(String gateway, Int32 metric = 0)
    {
        try
        {
            // macOS: route change default <gateway>
            var (_, success) = await RunProcessAsync("route",
                $"change default {gateway}");
            return success;
        }
        catch { return false; }
    }

    /// <summary>故障检测：ping 网关</summary>
    public async Task<Boolean> PingGatewayAsync(String gateway, Int32 timeout = 3000)
    {
        try
        {
            var (_, success) = await RunProcessAsync("ping",
                $"-c 1 -t {timeout / 1000} {gateway}");
            return success;
        }
        catch { return false; }
    }

    private static async Task<(String? stdout, Boolean success)> RunProcessAsync(String fileName, String arguments)
    {
        try
        {
            var psi = new ProcessStartInfo(fileName, arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = new Process { StartInfo = psi };
            process.Start();
            var stdout = await process.StandardOutput.ReadToEndAsync();
            var exited = process.WaitForExit(15_000);
            return (stdout?.Trim(), exited && process.ExitCode == 0);
        }
        catch { return (null, false); }
    }
}

/// <summary>macOS DHCP/DNS 适配器。通过 bootpd + networksetup 实现</summary>
public class MacDhcpDnsAdapter : IDhcpDnsAdapter
{
    /// <summary>适配器名称</summary>
    public String Name => "macos-dhcp";

    /// <summary>配置文件路径</summary>
    public String ConfigPath => "/etc/bootpd.plist";

    /// <summary>Rainbow 自定义配置路径</summary>
    public String RainbowConfigPath => "/etc/bootpd.plist";

    /// <summary>重启 DHCP 服务</summary>
    public async Task<Boolean> RestartAsync()
    {
        try
        {
            var (_, success) = await RunProcessAsync("sh",
                "-c \"sudo launchctl unload /System/Library/LaunchDaemons/bootps.plist 2>/dev/null; " +
                "sudo launchctl load /System/Library/LaunchDaemons/bootps.plist\"");
            return success;
        }
        catch { return false; }
    }

    /// <summary>获取服务状态</summary>
    public async Task<String> GetStatusAsync()
    {
        try
        {
            var (stdout, _) = await RunProcessAsync("sh",
                "-c \"sudo launchctl list | grep bootp\"");
            return stdout ?? "";
        }
        catch { return ""; }
    }

    /// <summary>读取配置</summary>
    public async Task<String> ReadConfigAsync()
    {
        try
        {
            var (stdout, _) = await RunProcessAsync("cat", "/etc/bootpd.plist");
            return stdout ?? "";
        }
        catch { return ""; }
    }

    /// <summary>应用配置（macOS 暂不支持全量配置同步）</summary>
    public async Task<Boolean> ApplyConfigAsync(DhcpDnsConfig config)
    {
        // macOS bootpd 配置复杂，暂不实现全量配置同步
        await Task.CompletedTask;
        return false;
    }

    /// <summary>获取租约列表（macOS 通过 ARP 表近似）</summary>
    public async Task<List<DhcpLeaseInfo>> GetLeasesAsync()
    {
        var result = new List<DhcpLeaseInfo>();
        try
        {
            var (stdout, _) = await RunProcessAsync("arp", "-a");
            if (String.IsNullOrEmpty(stdout)) return result;

            // arp -a 格式: ? (192.168.1.1) at 00:11:22:33:44:55 on en0 ifscope [ethernet]
            foreach (var line in stdout.Split('\n'))
            {
                var trimmed = line.Trim();
                var match = System.Text.RegularExpressions.Regex.Match(trimmed,
                    @"\(([^)]+)\)\s+at\s+([0-9a-fA-F:]+)");
                if (match.Success)
                {
                    result.Add(new DhcpLeaseInfo
                    {
                        Ip = match.Groups[1].Value,
                        Mac = match.Groups[2].Value.ToUpperInvariant(),
                        Hostname = null,
                    });
                }
            }
        }
        catch { }
        return result;
    }

    /// <summary>添加静态绑定（macOS 不支持 DHCP 静态绑定）</summary>
    public Task<Boolean> AddStaticLeaseAsync(String mac, String ip, String? hostname = null)
        => Task.FromResult(false);

    /// <summary>删除静态绑定</summary>
    public Task<Boolean> RemoveStaticLeaseAsync(String mac)
        => Task.FromResult(false);

    /// <summary>获取 DNS 统计（macOS 无 DNS 服务器统计）</summary>
    public Task<DnsStats> GetStatsAsync()
        => Task.FromResult(new DnsStats());

    /// <summary>设置 DNS 服务器</summary>
    public async Task<Boolean> SetDnsServersAsync(String interfaceName, String primaryDns, String? secondaryDns = null)
    {
        try
        {
            var dnsServers = secondaryDns != null ? $"{primaryDns} {secondaryDns}" : primaryDns;
            var (_, success) = await RunProcessAsync("networksetup",
                $"-setdnsservers {interfaceName} {dnsServers}");
            return success;
        }
        catch { return false; }
    }

    /// <summary>重置 DNS 为 DHCP</summary>
    public async Task<Boolean> ResetDnsToDhcpAsync(String interfaceName)
    {
        try
        {
            var (_, success) = await RunProcessAsync("networksetup",
                $"-setdnsservers {interfaceName} empty");
            return success;
        }
        catch { return false; }
    }

    private static async Task<(String? stdout, Boolean success)> RunProcessAsync(String fileName, String arguments)
    {
        try
        {
            var psi = new ProcessStartInfo(fileName, arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = new Process { StartInfo = psi };
            process.Start();
            var stdout = await process.StandardOutput.ReadToEndAsync();
            var exited = process.WaitForExit(15_000);
            return (stdout?.Trim(), exited && process.ExitCode == 0);
        }
        catch { return (null, false); }
    }
}

/// <summary>macOS 流量统计提供者。通过 netstat -ib 解析</summary>
public class MacNetworkStatProvider : INetworkStatProvider
{
    /// <summary>获取网口流量统计</summary>
    public async Task<List<InterfaceStatData>> GetInterfaceStatsAsync()
    {
        var result = new List<InterfaceStatData>();
        try
        {
            var (stdout, _) = await RunProcessAsync("netstat", "-ib");
            if (String.IsNullOrEmpty(stdout)) return result;

            var lines = stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            var headerFound = false;
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith("Name")) { headerFound = true; continue; }
                if (!headerFound || String.IsNullOrEmpty(trimmed)) continue;

                var parts = trimmed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                // netstat -ib: Name Mtu Network Address Ipkts Ierrs Opkts Oerrs Coll Drop
                if (parts.Length >= 8)
                {
                    var name = parts[0].TrimEnd('*');
                    // 跳过 lo0 回环
                    if (name == "lo0" || name.StartsWith("vmnet")) continue;

                    if (Int64.TryParse(parts[5], out var ierrs) &&
                        Int64.TryParse(parts[7], out var oerrs))
                    {
                        result.Add(new InterfaceStatData
                        {
                            Name = name,
                            RxDropped = ierrs,
                            TxDropped = oerrs,
                        });
                    }
                }
            }
        }
        catch { }
        return result;
    }

    /// <summary>获取连接数（macOS 暂不实现）</summary>
    public Int32 GetConnectionCount() => 0;

    private static async Task<(String? stdout, Boolean success)> RunProcessAsync(String fileName, String arguments)
    {
        try
        {
            var psi = new ProcessStartInfo(fileName, arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = new Process { StartInfo = psi };
            process.Start();
            var stdout = await process.StandardOutput.ReadToEndAsync();
            var exited = process.WaitForExit(15_000);
            return (stdout?.Trim(), exited && process.ExitCode == 0);
        }
        catch { return (null, false); }
    }
}

/// <summary>macOS 网络接口管理器。通过 networksetup + ifconfig 实现</summary>
public class MacNetworkInterfaceManager : INetworkInterfaceManager
{
    /// <summary>获取所有网口信息</summary>
    public async Task<List<NetworkInterfaceInfo>> GetInterfacesAsync()
    {
        var result = new List<NetworkInterfaceInfo>();
        try
        {
            // 使用 networksetup 获取硬件端口列表
            var (stdout, _) = await RunProcessAsync("networksetup", "-listallhardwareports");
            if (String.IsNullOrEmpty(stdout)) return result;

            var lines = stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            String? currentPort = null;
            String? currentDevice = null;

            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith("Hardware Port:"))
                    currentPort = trimmed.Split(':').LastOrDefault()?.Trim();
                else if (trimmed.StartsWith("Device:"))
                    currentDevice = trimmed.Split(':').LastOrDefault()?.Trim();
                else if (trimmed.StartsWith("Ethernet Address:"))
                {
                    var mac = trimmed.Split(':').LastOrDefault()?.Trim();
                    if (currentDevice != null && !String.IsNullOrEmpty(mac))
                    {
                        // 获取 IP 地址
                        var ip = await GetInterfaceIpAsync(currentDevice);
                        result.Add(new NetworkInterfaceInfo
                        {
                            Name = currentDevice,
                            Mac = mac.ToUpperInvariant(),
                            IPv4Addresses = !String.IsNullOrEmpty(ip) ? [ip] : [],
                            Status = "Unknown",
                            IsPhysical = !currentDevice.StartsWith("lo"),
                        });
                    }
                    currentPort = null;
                    currentDevice = null;
                }
            }
        }
        catch { }
        return result;
    }

    /// <summary>获取指定网口信息</summary>
    public async Task<NetworkInterfaceInfo?> GetInterfaceAsync(String name)
    {
        var interfaces = await GetInterfacesAsync();
        return interfaces.FirstOrDefault(i => i.Name == name);
    }

    /// <summary>启用网口</summary>
    public Task<Boolean> EnableAsync(String name) => Task.FromResult(false);

    /// <summary>禁用网口</summary>
    public Task<Boolean> DisableAsync(String name) => Task.FromResult(false);

    private async Task<String?> GetInterfaceIpAsync(String interfaceName)
    {
        try
        {
            var (stdout, _) = await RunProcessAsync("ipconfig", $"getifaddr {interfaceName}");
            return stdout?.Trim();
        }
        catch { return null; }
    }

    private static async Task<(String? stdout, Boolean success)> RunProcessAsync(String fileName, String arguments)
    {
        try
        {
            var psi = new ProcessStartInfo(fileName, arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = new Process { StartInfo = psi };
            process.Start();
            var stdout = await process.StandardOutput.ReadToEndAsync();
            var exited = process.WaitForExit(15_000);
            return (stdout?.Trim(), exited && process.ExitCode == 0);
        }
        catch { return (null, false); }
    }
}

/// <summary>macOS WireGuard 管理器</summary>
public class MacWireGuardManager
{
    /// <summary>获取 WireGuard 状态</summary>
    public async Task<String?> GetStatusAsync()
    {
        try
        {
            var (stdout, _) = await RunProcessAsync("wg", "show");
            return stdout;
        }
        catch { return null; }
    }

    /// <summary>启用 WireGuard 接口</summary>
    public async Task<Boolean> UpAsync(String interfaceName)
    {
        try
        {
            var (_, success) = await RunProcessAsync("wg-quick", $"up {interfaceName}");
            return success;
        }
        catch { return false; }
    }

    /// <summary>停用 WireGuard 接口</summary>
    public async Task<Boolean> DownAsync(String interfaceName)
    {
        try
        {
            var (_, success) = await RunProcessAsync("wg-quick", $"down {interfaceName}");
            return success;
        }
        catch { return false; }
    }

    private static async Task<(String? stdout, Boolean success)> RunProcessAsync(String fileName, String arguments)
    {
        try
        {
            var psi = new ProcessStartInfo(fileName, arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = new Process { StartInfo = psi };
            process.Start();
            var stdout = await process.StandardOutput.ReadToEndAsync();
            var exited = process.WaitForExit(15_000);
            return (stdout?.Trim(), exited && process.ExitCode == 0);
        }
        catch { return (null, false); }
    }
}
