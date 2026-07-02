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

    public IPv6Controller(ShellExecutor shell) => _shell = shell;

    /// <summary>获取 IPv6 地址和路由信息</summary>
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
