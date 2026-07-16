using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Entity;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>系统信息 API</summary>
[ApiController]
[Route("api/system")]
public class SystemController : ControllerBase
{
    private readonly MonitorCollector _monitor;
    private readonly IOSAdapter _adapter;

    /// <summary>实例化</summary>
    public SystemController(MonitorCollector monitor, IOSAdapter adapter)
    {
        _monitor = monitor;
        _adapter = adapter;
    }

    /// <summary>获取系统实时统计（CPU/内存/磁盘/连接数/流量速率）</summary>
    /// <returns>系统实时统计数据</returns>
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var sysInfo = _adapter.GetSystemInfo();
        var netStats = await _monitor.GetNetworkStatsAsync();

        // 汇总所有非 lo 接口的流量速率
        var totalRx = 0L;
        var totalTx = 0L;
        foreach (var ns in netStats)
        {
            if (ns.InterfaceName != "lo")
            {
                totalRx += ns.RxSpeed;
                totalTx += ns.TxSpeed;
            }
        }

        return Ok(new
        {
            cpuUsage = sysInfo.CpuUsage,
            memoryUsage = _adapter.GetMemoryUsage(),
            diskUsage = _adapter.GetDiskUsage(),
            uptimeSeconds = sysInfo.UptimeSeconds,
            connectionCount = sysInfo.ConnectionCount,
            memoryTotal = sysInfo.MemoryTotal,
            memoryUsed = sysInfo.MemoryUsed,
            rxSpeed = totalRx,
            txSpeed = totalTx
        });
    }

    /// <summary>获取各网口实时流量速率</summary>
    /// <returns>各网口 Rx/Tx 速率和累计流量</returns>
    [HttpGet("traffic")]
    public async Task<IActionResult> GetTraffic()
    {
        var netStats = await _monitor.GetNetworkStatsAsync();
        var result = netStats
            .Where(n => n.InterfaceName != "lo")
            .Select(n => new
            {
                name = n.InterfaceName,
                rxSpeed = n.RxSpeed,
                txSpeed = n.TxSpeed,
                rxBytes = n.RxBytes,
                txBytes = n.TxBytes
            });
        return Ok(result);
    }

    /// <summary>获取系统基本信息（主机名/OS/.NET版本/运行时间/平台能力）</summary>
    /// <returns>系统基本信息</returns>
    [HttpGet("info")]
    public IActionResult GetInfo()
    {
        var isLinux = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(
            System.Runtime.InteropServices.OSPlatform.Linux);

        return Ok(new
        {
            hostName = Environment.MachineName,
            osVersion = Environment.OSVersion.VersionString,
            dotNetVersion = Environment.Version.ToString(),
            startTime = DateTime.Now.AddMilliseconds(-Environment.TickCount64),
            isLinux,
            platform = _adapter.Platform,
            capabilities = _adapter.GetCapabilities()
        });
    }

    /// <summary>Ping 连通性测试</summary>
    [HttpGet("ping")]
    public async Task<IActionResult> Ping([FromQuery] String host)
    {
        if (String.IsNullOrWhiteSpace(host))
            return BadRequest(new { error = "host 不能为空" });

        // 简单防注入：仅允许域名和 IP 字符
        if (host.Any(c => !Char.IsLetterOrDigit(c) && c != '.' && c != '-' && c != ':'))
            return BadRequest(new { error = "无效的主机地址" });

        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "ping",
                Arguments = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(
                    System.Runtime.InteropServices.OSPlatform.Windows) ? $"-n 4 {host}" : $"-c 4 {host}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            using var process = System.Diagnostics.Process.Start(psi);
            if (process == null) return Ok(new { output = "无法启动 ping 进程" });

            var output = await process.StandardOutput.ReadToEndAsync();
            await process.WaitForExitAsync();

            return Ok(new { output = output.Trim(), exitCode = process.ExitCode });
        }
        catch (Exception ex)
        {
            return Ok(new { output = $"诊断失败: {ex.Message}" });
        }
    }

    /// <summary>Traceroute 路由追踪</summary>
    [HttpGet("traceroute")]
    public async Task<IActionResult> Traceroute([FromQuery] String host)
    {
        if (String.IsNullOrWhiteSpace(host))
            return BadRequest(new { error = "host 不能为空" });

        // 简单防注入：仅允许域名和 IP 字符
        if (host.Any(c => !Char.IsLetterOrDigit(c) && c != '.' && c != '-' && c != ':'))
            return BadRequest(new { error = "无效的主机地址" });

        try
        {
            var isWindows = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(
                System.Runtime.InteropServices.OSPlatform.Windows);
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = isWindows ? "tracert" : "traceroute",
                Arguments = isWindows ? $"-d -h 30 {host}" : $"-n -m 30 {host}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            using var process = System.Diagnostics.Process.Start(psi);
            if (process == null) return Ok(new { output = "无法启动 traceroute 进程" });

            var output = await process.StandardOutput.ReadToEndAsync();
            await process.WaitForExitAsync();

            return Ok(new { output = output.Trim(), exitCode = process.ExitCode });
        }
        catch (Exception ex)
        {
            return Ok(new { output = $"诊断失败: {ex.Message}" });
        }
    }
}
