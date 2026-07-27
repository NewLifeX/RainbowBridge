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

    /// <summary>获取 WireGuard 接口状态。解析 wg show all 输出为结构化 JSON，匹配前端 WireGuardStatus 类型</summary>
    /// <returns>WireGuard 接口状态和 Peer 列表</returns>
    [HttpGet]
    public async Task<ActionResult> GetStatus()
    {
        var result = await _shell.ExecuteAsync("wg", "show all");
        if (!result.Success || result.Stdout.IsNullOrEmpty())
            return Ok(new { enabled = false, @interface = "", listenPort = 0, publicKey = "", peers = Array.Empty<Object>() });

        // 解析 wg show all 输出
        var enabled = true;
        var interfaceName = "";
        var listenPort = 0;
        var publicKey = "";
        var peers = new List<Object>();
        WireGuardPeerDto? currentPeer = null;

        foreach (var line in result.Stdout.Split('\n'))
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith("interface: "))
            {
                interfaceName = trimmed["interface: ".Length..];
            }
            else if (trimmed.StartsWith("public key: "))
            {
                publicKey = trimmed["public key: ".Length..];
            }
            else if (trimmed.StartsWith("listening port: "))
            {
                Int32.TryParse(trimmed["listening port: ".Length..], out listenPort);
            }
            else if (trimmed.StartsWith("peer: "))
            {
                if (currentPeer != null)
                    peers.Add(currentPeer);
                currentPeer = new WireGuardPeerDto { PublicKey = trimmed["peer: ".Length..] };
            }
            else if (currentPeer != null)
            {
                if (trimmed.StartsWith("endpoint: "))
                    currentPeer.Endpoint = trimmed["endpoint: ".Length..];
                else if (trimmed.StartsWith("allowed ips: "))
                    currentPeer.AllowedIPs = trimmed["allowed ips: ".Length..];
                else if (trimmed.StartsWith("latest handshake: "))
                    currentPeer.LatestHandshake = trimmed["latest handshake: ".Length..];
                else if (trimmed.StartsWith("transfer: "))
                {
                    var parts = trimmed["transfer: ".Length..].Split(',');
                    if (parts.Length >= 2)
                    {
                        currentPeer.TransferRx = ParseTraffic(parts[0].Trim());
                        currentPeer.TransferTx = ParseTraffic(parts[1].Trim());
                    }
                }
            }
        }
        if (currentPeer != null)
            peers.Add(currentPeer);

        return Ok(new
        {
            enabled,
            @interface = interfaceName,
            listenPort,
            publicKey,
            peers
        });
    }

    private static Int64 ParseTraffic(String text)
    {
        if (text.IsNullOrEmpty()) return 0;
        text = text.Replace("received", "").Replace("sent", "").Trim();
        var parts = text.Split(' ');
        if (parts.Length < 2) return 0;
        if (!Double.TryParse(parts[0], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var val))
            return 0;
        var unit = parts[1].ToUpperInvariant();
        return unit switch
        {
            "KIB" => (Int64)(val * 1024),
            "MIB" => (Int64)(val * 1024 * 1024),
            "GIB" => (Int64)(val * 1024 * 1024 * 1024),
            "KB" => (Int64)(val * 1000),
            "MB" => (Int64)(val * 1000 * 1000),
            "GB" => (Int64)(val * 1000 * 1000 * 1000),
            _ => (Int64)val,
        };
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

    /// <summary>切换 WireGuard 服务启停。enable=true 启 wg-quick up，enable=false 执行 wg-quick down</summary>
    /// <param name="dto">切换参数，含接口名和启停标志</param>
    /// <returns>操作结果</returns>
    [HttpPost("toggle")]
    public async Task<ActionResult> Toggle([FromBody] WgToggleDto dto)
    {
        var iface = dto.Interface;
        if (iface.IsNullOrEmpty()) iface = "wg0";

        if (dto.Enable)
        {
            var result = await _shell.ExecuteAsync("wg-quick", $"up {iface}");
            return Ok(new { success = result.Success, enabled = true, message = result.Success ? "已启动" : (result.Stderr ?? "启动失败") });
        }
        else
        {
            var result = await _shell.ExecuteAsync("wg-quick", $"down {iface}");
            return Ok(new { success = result.Success, enabled = false, message = result.Success ? "已停止" : (result.Stderr ?? "停止失败") });
        }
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

internal class WireGuardPeerDto
{
    public String PublicKey { get; set; } = "";
    public String AllowedIPs { get; set; } = "";
    public String Endpoint { get; set; } = "";
    public String LatestHandshake { get; set; } = "";
    public Int64 TransferRx { get; set; }
    public Int64 TransferTx { get; set; }
}

/// <summary>WireGuard 启停切换 DTO</summary>
public class WgToggleDto
{
    /// <summary>是否启用</summary>
    public Boolean Enable { get; set; }
    /// <summary>接口名，默认 wg0</summary>
    public String? Interface { get; set; }
}
