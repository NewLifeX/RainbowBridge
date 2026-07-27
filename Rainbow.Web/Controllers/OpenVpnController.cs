using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>OpenVPN 管理 API。通过 systemctl 管理 OpenVPN 服务</summary>
[ApiController]
[Route("api/openvpn")]
public class OpenVpnController : ControllerBase
{
    private readonly ShellExecutor _shell;

    /// <summary>构造 OpenVPN 控制器</summary>
    /// <param name="shell">Shell 执行器</param>
    public OpenVpnController(ShellExecutor shell) => _shell = shell;

    /// <summary>获取 OpenVPN 服务状态。解析 systemctl status 和配置文件，匹配前端 OpenVpnStatus 类型</summary>
    /// <returns>服务运行状态（enabled/clients/port/protocol）</returns>
    [HttpGet]
    public async Task<ActionResult> GetStatus()
    {
        var statusResult = await _shell.ExecuteAsync("systemctl", "is-active openvpn");
        var enabled = statusResult.Success && statusResult.Stdout?.Trim() == "active";

        // 尝试读取 OpenVPN 配置文件获取端口和协议
        var port = 1194;
        var protocol = "udp";
        var clientResult = await _shell.ExecuteAsync("cat", "/etc/openvpn/server.conf 2>/dev/null || cat /etc/openvpn/openvpn.conf 2>/dev/null || echo ''");
        if (clientResult.Success && !clientResult.Stdout.IsNullOrEmpty())
        {
            foreach (var line in clientResult.Stdout.Split('\n'))
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith("port ") && Int32.TryParse(trimmed["port ".Length..], out var p))
                    port = p;
                else if (trimmed.StartsWith("proto "))
                    protocol = trimmed["proto ".Length..];
            }
        }

        // 估算客户端数（从 status 输出中查找 "Connected" 或 "client-instance" 行数）
        var clients = 0;
        var statusOutput = await _shell.ExecuteAsync("systemctl", "status openvpn");
        if (statusOutput.Success && !statusOutput.Stdout.IsNullOrEmpty())
        {
            foreach (var line in statusOutput.Stdout.Split('\n'))
            {
                if (line.Contains("Connected") || line.Contains("client-instance"))
                    clients++;
            }
        }

        return Ok(new { enabled, clients, port, protocol });
    }

    /// <summary>启动 OpenVPN 服务</summary>
    /// <returns>操作结果</returns>
    [HttpPost("start")]
    public async Task<ActionResult> Start()
    {
        var result = await _shell.ExecuteAsync("systemctl", "start openvpn", true);
        return Ok(new { success = result.Success, message = result.Success ? "已启动" : result.Stderr });
    }

    /// <summary>停止 OpenVPN 服务</summary>
    /// <returns>操作结果</returns>
    [HttpPost("stop")]
    public async Task<ActionResult> Stop()
    {
        var result = await _shell.ExecuteAsync("systemctl", "stop openvpn", true);
        return Ok(new { success = result.Success });
    }

    /// <summary>重启 OpenVPN 服务</summary>
    /// <returns>操作结果</returns>
    [HttpPost("restart")]
    public async Task<ActionResult> Restart()
    {
        var result = await _shell.ExecuteAsync("systemctl", "restart openvpn", true);
        return Ok(new { success = result.Success });
    }

    /// <summary>切换 OpenVPN 服务启停。enable=true 启动，false 停止</summary>
    /// <param name="dto">切换参数</param>
    /// <returns>操作结果</returns>
    [HttpPost("toggle")]
    public async Task<ActionResult> Toggle([FromBody] OpenVpnToggleDto dto)
    {
        if (dto.Enable)
        {
            var result = await _shell.ExecuteAsync("systemctl", "start openvpn", true);
            return Ok(new { success = result.Success, enabled = true, message = result.Success ? "已启动" : (result.Stderr ?? "启动失败") });
        }
        else
        {
            var result = await _shell.ExecuteAsync("systemctl", "stop openvpn", true);
            return Ok(new { success = result.Success, enabled = false, message = result.Success ? "已停止" : (result.Stderr ?? "停止失败") });
        }
    }
}

/// <summary>OpenVPN 启停切换 DTO</summary>
public class OpenVpnToggleDto
{
    /// <summary>是否启用</summary>
    public Boolean Enable { get; set; }
}
