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
    public async Task<IActionResult> GetStats()
    {
        var sysInfo = _monitor.GetSystemInfo();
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
            memoryUsage = _monitor.GetMemoryUsage(),
            diskUsage = _monitor.GetDiskUsage(),
            uptimeSeconds = sysInfo.UptimeSeconds,
            connectionCount = sysInfo.ConnectionCount,
            memoryTotal = sysInfo.MemoryTotal,
            memoryUsed = sysInfo.MemoryUsed,
            rxSpeed = totalRx,
            txSpeed = totalTx
        });
    }

    /// <summary>获取各网口流量速率</summary>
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

    /// <summary>获取系统基本信息</summary>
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
            capabilities = new
            {
                pppoe = isLinux,
                dhcp = isLinux,
                dnsmasq = isLinux,
                iptables = isLinux,
                iproute2 = isLinux,
                wireguard = isLinux,
                vlan = isLinux
            }
        });
    }
}
