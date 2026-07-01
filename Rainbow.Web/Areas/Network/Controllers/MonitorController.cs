using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;
using Rainbow;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>实时监控 API 控制器（JSON 数据接口）</summary>
[DisplayName("监控数据")]
[NetworkArea]
[Menu(50, true, Icon = "fa-bar-chart")]
public class MonitorController : Controller
{
    /// <summary>监控主页</summary>
    public ActionResult Index()
    {
        return View();
    }

    /// <summary>获取实时统计数据（仪表盘 Ajax 轮询）</summary>
    [HttpGet]
    public ActionResult GetStats()
    {
        var info = new
        {
            cpuUsage = GetCpuUsage(),
            memoryUsage = GetMemoryUsage(),
            diskUsage = GetDiskUsage(),
            rxSpeed = 0L,
            txSpeed = 0L,
            onlineDevices = 0,
            connectionCount = 0,
            uptimeSeconds = GetUptimeSeconds(),
            pppoeStatus = new { isConnected = false, publicIp = "" }
        };

        return Json(info);
    }

    #region 本地系统采集（Windows 开发环境可用，Linux 部署时精确采集）
    private static Double GetCpuUsage()
    {
        try
        {
            if (OperatingSystem.IsLinux())
            {
                // Linux: 读取 /proc/stat 计算 CPU 使用率
                var lines = System.IO.File.ReadAllLines("/proc/stat");
                if (lines.Length > 0 && lines[0].StartsWith("cpu "))
                {
                    var parts = lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 8)
                    {
                        var idle = Double.Parse(parts[4]);
                        var total = 0.0;
                        for (var i = 1; i < parts.Length; i++)
                            total += Double.Parse(parts[i]);
                        // 简单估算（非差值计算，仅作示例）
                        return Math.Round((1 - idle / total) * 100, 1);
                    }
                }
            }

            // 兜底返回 0
            return 0;
        }
        catch { return 0; }
    }

    private static Double GetMemoryUsage()
    {
        try
        {
            if (OperatingSystem.IsLinux())
            {
                var lines = System.IO.File.ReadAllLines("/proc/meminfo");
                Int64 total = 0, available = 0;
                foreach (var line in lines)
                {
                    if (line.StartsWith("MemTotal:"))
                        total = ParseKB(line);
                    else if (line.StartsWith("MemAvailable:"))
                        available = ParseKB(line);
                }
                if (total > 0)
                    return Math.Round((1 - (Double)available / total) * 100, 1);
            }

            return 0;
        }
        catch { return 0; }
    }

    private static Double GetDiskUsage()
    {
        try
        {
            var rootDrive = System.IO.DriveInfo.GetDrives()
                .FirstOrDefault(d => d.IsReady && d.Name == "/");
            if (rootDrive != null)
                return Math.Round((1 - (Double)rootDrive.AvailableFreeSpace / rootDrive.TotalSize) * 100, 1);

            return 0;
        }
        catch { return 0; }
    }

    private static Int64 GetUptimeSeconds()
    {
        return (Int64)(Environment.TickCount64 / 1000);
    }

    private static Int64 ParseKB(String line)
    {
        var idx = line.IndexOf(':');
        if (idx < 0) return 0;
        var val = line[(idx + 1)..].Replace("kB", "").Trim();
        return Int64.TryParse(val, out var kb) ? kb : 0;
    }
    #endregion
}
