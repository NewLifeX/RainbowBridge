using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>WireGuard VPN 管理 API。通过 wg/wg-quick 管理隧道</summary>
[ApiController]
[Route("api/wireguard")]
public class WireGuardController : ControllerBase
{
    private readonly ShellExecutor _shell;

    /// <summary>构造 WireGuard 控制器</summary>
    /// <param name="shell">Shell 执行器</param>
    public WireGuardController(ShellExecutor shell) => _shell = shell;

    /// <summary>获取 WireGuard 接口状态</summary>
    /// <returns>WireGuard 接口列表和原始输出</returns>
    [HttpGet("status")]
    public async Task<ActionResult> GetStatus()
    {
        var result = await _shell.ExecuteAsync("wg", "show all");
        if (!result.Success)
            return Ok(new { interfaces = Array.Empty<Object>(), raw = "" });

        return Ok(new { raw = result.Stdout });
    }

    /// <summary>生成 WireGuard 密钥对</summary>
    /// <returns>私钥和公钥</returns>
    [HttpPost("genkey")]
    public async Task<ActionResult> GenerateKeyPair()
    {
        var privateResult = await _shell.ExecuteAsync("wg", "genkey");
        if (!privateResult.Success || privateResult.Stdout.IsNullOrEmpty())
            return BadRequest(new { error = "生成私钥失败" });

        var privateKey = privateResult.Stdout.Trim();
        var psi = new System.Diagnostics.ProcessStartInfo
        {
            FileName = "bash",
            Arguments = $"-c \"echo '{privateKey}' | wg pubkey\"",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        try
        {
            using var process = System.Diagnostics.Process.Start(psi);
            if (process == null) return BadRequest(new { error = "无法启动 wg pubkey" });
            var publicKey = process.StandardOutput.ReadToEnd().Trim();
            process.WaitForExit(3000);

            return Ok(new { privateKey, publicKey });
        }
        catch
        {
            return Ok(new { privateKey, publicKey = "" });
        }
    }

    /// <summary>启动接口</summary>
    [HttpPost("up")]
    public async Task<ActionResult> BringUp([FromBody] WgUpDto dto)
    {
        if (dto.Interface.IsNullOrEmpty())
            return BadRequest(new { error = "接口名为必填" });

        var result = await _shell.ExecuteAsync("wg-quick", $"up {dto.Interface}");
        if (!result.Success)
            return BadRequest(new { error = result.Stderr ?? "启动 WireGuard 失败" });

        return Ok(new { success = true, interfaceName = dto.Interface });
    }

    /// <summary>停止接口</summary>
    [HttpPost("down")]
    public async Task<ActionResult> BringDown([FromBody] WgUpDto dto)
    {
        if (dto.Interface.IsNullOrEmpty())
            return BadRequest(new { error = "接口名为必填" });

        var result = await _shell.ExecuteAsync("wg-quick", $"down {dto.Interface}");
        return Ok(new { success = result.Success, interfaceName = dto.Interface });
    }

    /// <summary>添加 Peer</summary>
    [HttpPost("peer")]
    public async Task<ActionResult> AddPeer([FromBody] WgPeerDto dto)
    {
        if (dto.Interface.IsNullOrEmpty() || dto.PublicKey.IsNullOrEmpty())
            return BadRequest(new { error = "接口名和公钥为必填" });

        var args = $"set {dto.Interface} peer {dto.PublicKey}";
        if (!dto.AllowedIPs.IsNullOrEmpty()) args += $" allowed-ips {dto.AllowedIPs}";
        if (!dto.Endpoint.IsNullOrEmpty()) args += $" endpoint {dto.Endpoint}";

        var result = await _shell.ExecuteAsync("wg", args);
        if (!result.Success)
            return BadRequest(new { error = result.Stderr ?? "添加 Peer 失败" });

        return Ok(new { success = true });
    }

    /// <summary>移除 Peer</summary>
    [HttpDelete("peer")]
    public async Task<ActionResult> RemovePeer([FromQuery] String interfaceName, [FromQuery] String publicKey)
    {
        if (interfaceName.IsNullOrEmpty() || publicKey.IsNullOrEmpty())
            return BadRequest(new { error = "接口名和公钥为必填" });

        var result = await _shell.ExecuteAsync("wg", $"set {interfaceName} peer {publicKey} remove");
        return Ok(new { success = result.Success });
    }
}

public class WgUpDto
{
    public String Interface { get; set; } = "";
}

public class WgPeerDto
{
    public String Interface { get; set; } = "";
    public String PublicKey { get; set; } = "";
    public String? AllowedIPs { get; set; }
    public String? Endpoint { get; set; }
}
