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
}

public class IPv6ToggleDto
{
    public Boolean Enable { get; set; }
}
