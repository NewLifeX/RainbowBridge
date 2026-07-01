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

    /// <summary>实例化</summary>
    public SystemController(MonitorCollector monitor)
    {
        _monitor = monitor;
    }

    /// <summary>获取系统实时统计</summary>
    [HttpGet("stats")]
    public IActionResult GetStats()
    {
        var sysInfo = _monitor.GetSystemInfo();
        return Ok(new
        {
            cpuUsage = sysInfo.CpuUsage,
            memoryUsage = _monitor.GetMemoryUsage(),
            diskUsage = _monitor.GetDiskUsage(),
            uptimeSeconds = sysInfo.UptimeSeconds,
            connectionCount = sysInfo.ConnectionCount,
            memoryTotal = sysInfo.MemoryTotal,
            memoryUsed = sysInfo.MemoryUsed,
            rxSpeed = 0L,
            txSpeed = 0L
        });
    }

    /// <summary>获取系统基本信息</summary>
    [HttpGet("info")]
    public IActionResult GetInfo()
    {
        return Ok(new
        {
            hostName = Environment.MachineName,
            osVersion = Environment.OSVersion.VersionString,
            dotNetVersion = Environment.Version.ToString(),
            startTime = DateTime.Now.AddMilliseconds(-Environment.TickCount64),
            isLinux = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(
                System.Runtime.InteropServices.OSPlatform.Linux)
        });
    }
}
