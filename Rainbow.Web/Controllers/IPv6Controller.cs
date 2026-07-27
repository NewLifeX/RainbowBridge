using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>IPv6 双栈管理 API。管理 DHCPv6/RA/DHCPv6-PD/ip6tables</summary>
[ApiController]
[Route("api/ipv6")]
public class IPv6Controller : ControllerBase
{
    private readonly ShellExecutor _shell;

    /// <summary>构造 IPv6 控制器</summary>
    /// <param name="shell">Shell 执行器</param>
    public IPv6Controller(ShellExecutor shell) => _shell = shell;

    /// <summary>获取 IPv6 配置状态（enabled/WAN 地址/DHCPv6/RA/LAN 前缀）</summary>
    /// <returns>IPv6 配置状态</returns>
    /// <remarks>
    /// 前端 IPv6Page 调用此接口获取 IPv6 双栈配置状态。
    /// enabled 通过 sysctl 检测；wanAddresses 解析全局 IPv6 地址；
    /// dhcpv6Enabled/raEnabled 读取 dnsmasq 配置文件判断；
    /// lanPrefix 从 dnsmasq 配置中解析 PD 接口再提取地址前缀。
    /// </remarks>
    [HttpGet]
    public async Task<ActionResult> GetConfig()
    {
        // 1) enabled: sysctl net.ipv6.conf.all.disable_ipv6
        var sysctlResult = await _shell.ExecuteAsync("sysctl", "net.ipv6.conf.all.disable_ipv6");
        var enabled = sysctlResult.Success && !ParseSysctlDisableIPv6(sysctlResult.Stdout);

        // 2) wanAddresses: ip -6 addr show scope global
        var addrResult = await _shell.ExecuteAsync("ip", "-6 addr show scope global");
        var wanAddresses = ParseGlobalAddresses(addrResult.Stdout);

        // 3) 读取 dnsmasq 配置检测 DHCPv6/RA
        var dnsmasqConfig = "";
        var dnsmasqResult = await _shell.ExecuteAsync("cat", "/etc/dnsmasq.conf");
        if (dnsmasqResult.Success)
            dnsmasqConfig = dnsmasqResult.Stdout ?? "";

        var dhcpv6Enabled = DetectDhcpv6Enabled(dnsmasqConfig);
        var raEnabled = DetectRaEnabled(dnsmasqConfig);

        // 4) lanPrefix: 从 dnsmasq 配置解析 PD 接口，再从接口地址提取前缀
        var lanPrefix = await ParseLanPrefixAsync(dnsmasqConfig);

        return Ok(new
        {
            enabled,
            wanAddresses,
            lanPrefix = lanPrefix ?? "",
            dhcpv6Enabled,
            raEnabled
        });
    }

    /// <summary>获取 IPv6 地址和路由信息</summary>
    /// <returns>IPv6 地址和路由文本</returns>
    [HttpGet("info")]
    public async Task<ActionResult> GetInfo()
    {
        var addrResult = await _shell.ExecuteAsync("ip", "-6 addr show");
        var routeResult = await _shell.ExecuteAsync("ip", "-6 route show");

        return Ok(new
        {
            addresses = addrResult.Stdout,
            routes = routeResult.Stdout,
            hasIPv6 = addrResult.Success
        });
    }

    /// <summary>获取 IPv6 结构化状态（WAN 口地址/前缀/网关/DNS）</summary>
    /// <returns>IPv6 结构化状态</returns>
    [HttpGet("status")]
    public async Task<ActionResult> GetStatus()
    {
        var addrResult = await _shell.ExecuteAsync("ip", "-6 addr show scope global");
        var routeResult = await _shell.ExecuteAsync("ip", "-6 route show default");
        var dnsResult = await _shell.ExecuteAsync("cat", "/etc/resolv.conf");

        // 解析全局 IPv6 地址
        var addrs = new List<String>();
        var lines = addrResult.Stdout?.Split('\n') ?? [];
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith("inet6 "))
            {
                var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2)
                    addrs.Add(parts[1].TrimEnd('/'));
            }
        }

        // 解析默认网关
        var gateways = new List<String>();
        var routeLines = routeResult.Stdout?.Split('\n') ?? [];
        foreach (var rline in routeLines)
        {
            var trimmed = rline.Trim();
            if (trimmed.StartsWith("default via "))
            {
                var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 3)
                    gateways.Add(parts[2]);
            }
        }

        // 解析 DNS 服务器（IPv6）
        var dnsServers = new List<String>();
        var dnsLines = dnsResult.Stdout?.Split('\n') ?? [];
        foreach (var dline in dnsLines)
        {
            var trimmed = dline.Trim();
            if (trimmed.StartsWith("nameserver ") && trimmed.Contains(':'))
            {
                var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2)
                    dnsServers.Add(parts[1]);
            }
        }

        return Ok(new
        {
            hasIPv6 = addrResult.Success && addrs.Count > 0,
            addresses = addrs,
            gateways = gateways,
            dnsServers = dnsServers,
            prefixLength = addrs.Count > 0 ? addrs[0].Contains('/') ? addrs[0].Split('/')[1] : "64" : null
        });
    }

    /// <summary>启用/禁用 IPv6（sysctl）</summary>
    [HttpPost("toggle")]
    public async Task<ActionResult> ToggleIPv6([FromBody] IPv6ToggleDto dto)
    {
        var val = dto.Enable ? "0" : "1"; // disable_ipv6=1 表示禁用
        var result = await _shell.ExecuteAsync("sysctl", $"-w net.ipv6.conf.all.disable_ipv6={val}", true);

        return Ok(new { success = result.Success, enabled = dto.Enable });
    }

    /// <summary>获取 IPv6 防火墙规则（ip6tables）</summary>
    [HttpGet("firewall")]
    public async Task<ActionResult> GetFirewall()
    {
        var result = await _shell.ExecuteAsync("ip6tables", "-L -n");
        return Ok(new { rules = result.Stdout });
    }

    #region 辅助方法

    /// <summary>解析 sysctl disable_ipv6 值。输出格式：net.ipv6.conf.all.disable_ipv6 = 1</summary>
    /// <param name="stdout">sysctl 标准输出</param>
    /// <returns>true 表示 IPv6 被禁用</returns>
    private static Boolean ParseSysctlDisableIPv6(String stdout)
    {
        if (stdout == null) return false;
        // "net.ipv6.conf.all.disable_ipv6 = 0" → false（启用）
        // "net.ipv6.conf.all.disable_ipv6 = 1" → true（禁用）
        var idx = stdout.LastIndexOf('=');
        return idx >= 0 && stdout[(idx + 1)..].Trim() == "1";
    }

    /// <summary>从 ip -6 addr 输出中提取全局地址列表（不含前缀长度）</summary>
    /// <param name="stdout">ip 命令标准输出</param>
    /// <returns>IPv6 地址列表</returns>
    private static List<String> ParseGlobalAddresses(String stdout)
    {
        var addrs = new List<String>();
        if (stdout == null) return addrs;

        var lines = stdout.Split('\n');
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (!trimmed.StartsWith("inet6 ")) continue;

            var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) continue;

            var addr = parts[1].TrimEnd('/');
            // 去掉前缀长度部分（如 fe80::1/64 → fe80::1）
            var slash = addr.IndexOf('/');
            if (slash >= 0) addr = addr[..slash];
            addrs.Add(addr);
        }
        return addrs;
    }

    /// <summary>从 dnsmasq 配置检测 DHCPv6 是否启用</summary>
    /// <param name="config">dnsmasq 配置文件内容</param>
    /// <returns>是否启用 DHCPv6</returns>
    private static Boolean DetectDhcpv6Enabled(String config)
    {
        if (config.IsNullOrEmpty()) return false;

        // 检查 dhcp-range 配置中包含 ::（表示 IPv6 范围）
        var lines = config.Split('\n');
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith("dhcp-range=") && trimmed.Contains("::"))
                return true;
        }
        return false;
    }

    /// <summary>从 dnsmasq 配置检测 RA（Router Advertisement）是否启用</summary>
    /// <param name="config">dnsmasq 配置文件内容</param>
    /// <returns>是否启用 RA</returns>
    private static Boolean DetectRaEnabled(String config)
    {
        if (config.IsNullOrEmpty()) return false;

        var lines = config.Split('\n');
        foreach (var line in lines)
        {
            if (line.Trim() == "enable-ra")
                return true;
        }
        return false;
    }

    /// <summary>从 dnsmasq 配置解析 PD 接口，再从接口地址提取 LAN 前缀</summary>
    /// <param name="dnsmasqConfig">dnsmasq 配置文件内容</param>
    /// <returns>LAN 前缀（如 240e:390:1234:5678::/64），未找到时返回 null</returns>
    private async Task<String> ParseLanPrefixAsync(String dnsmasqConfig)
    {
        // 1) 从 dnsmasq 配置中查找 constructor:<interface> 获取 PD 接口名
        var pdInterface = ParsePdInterfaceFromDnsmasq(dnsmasqConfig);
        if (pdInterface != null)
        {
            var prefix = await GetInterfacePrefixAsync(pdInterface);
            if (prefix != null) return prefix;
        }

        // 2) 兜底：尝试常见 LAN 接口名
        var fallbackInterfaces = new[] { "br-lan", "eth0", "eth1", "lan0" };
        foreach (var ifname in fallbackInterfaces)
        {
            var prefix = await GetInterfacePrefixAsync(ifname);
            if (prefix != null) return prefix;
        }

        return null;
    }

    /// <summary>从 dnsmasq 配置中解析 PD 接口名（constructor: 后的接口名）</summary>
    /// <param name="config">dnsmasq 配置文件内容</param>
    /// <returns>接口名，未找到时返回 null</returns>
    private static String ParsePdInterfaceFromDnsmasq(String config)
    {
        if (config.IsNullOrEmpty()) return null;

        var lines = config.Split('\n');
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (!trimmed.StartsWith("dhcp-range=") || !trimmed.Contains("::")) continue;

            // 查找 constructor:<interface>
            var consIdx = trimmed.IndexOf("constructor:", StringComparison.OrdinalIgnoreCase);
            if (consIdx < 0) continue;

            var afterCons = trimmed[(consIdx + "constructor:".Length)..];
            // 取到下一个逗号或行尾
            var endIdx = afterCons.IndexOf(',');
            var ifname = endIdx >= 0 ? afterCons[..endIdx] : afterCons;
            if (!ifname.IsNullOrEmpty()) return ifname.Trim();
        }
        return null;
    }

    /// <summary>获取指定接口的 IPv6 全局地址前缀</summary>
    /// <param name="interfaceName">接口名</param>
    /// <returns>/64 前缀（如 240e:390:1234:5678::/64），未找到时返回 null</returns>
    private async Task<String> GetInterfacePrefixAsync(String interfaceName)
    {
        var result = await _shell.ExecuteAsync("ip", $"-6 addr show dev {interfaceName} scope global");
        if (!result.Success || result.Stdout == null) return null;

        var lines = result.Stdout.Split('\n');
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (!trimmed.StartsWith("inet6 ")) continue;

            var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) continue;

            var addr = parts[1];
            var slash = addr.IndexOf('/');
            var prefixLen = slash >= 0 ? addr[(slash + 1)..] : "64";
            var addrOnly = slash >= 0 ? addr[..slash] : addr;

            // 仅处理 /64 前缀（IPv6 LAN 典型配置）
            if (prefixLen != "64") continue;

            // 格式化为网络前缀：取前 4 段
            var hexParts = addrOnly.Split(':');
            if (hexParts.Length >= 4)
            {
                // 确保每段补零到 4 位
                var p1 = hexParts[0].PadLeft(4, '0');
                var p2 = hexParts[1].PadLeft(4, '0');
                var p3 = hexParts[2].PadLeft(4, '0');
                var p4 = hexParts[3].PadLeft(4, '0');
                // 去掉前导零缩写
                return $"{TrimHex(p1)}:{TrimHex(p2)}:{TrimHex(p3)}:{TrimHex(p4)}::/{prefixLen}";
            }
        }
        return null;
    }

    /// <summary>简化十六进制段的前导零</summary>
    private static String TrimHex(String hex) => hex.TrimStart('0') switch
    {
        "" => "0",
        var trimmed => trimmed
    };

    #endregion
}

public class IPv6ToggleDto
{
    public Boolean Enable { get; set; }
}
