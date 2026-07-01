using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using NewLife;

namespace Rainbow.Services;

/// <summary>系统监控数据采集器。从 /proc 文件系统采集 CPU、内存、网络、连接等实时指标</summary>
/// <remarks>
/// 供仪表盘 Dashboard 和 MonitorController 使用。
/// 开发环境（非 Linux）返回模拟数据。
/// </remarks>
public class MonitorCollector
{
    #region 属性
    /// <summary>上次采集的网络统计数据（用于计算速率）</summary>
    private Dictionary<String, NetworkStats> _lastStats = new();

    /// <summary>上次采集时间</summary>
    private DateTime _lastCollectTime = DateTime.MinValue;
    #endregion

    #region 系统资源
    /// <summary>获取 CPU 使用率（%）</summary>
    public Double GetCpuUsage()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            return 0;

        try
        {
            var lines = File.ReadAllLines("/proc/stat");
            if (lines.Length == 0) return 0;

            foreach (var line in lines)
            {
                if (!line.StartsWith("cpu ")) continue;

                var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 8) return 0;

                // user(1) + nice(2) + system(3) + idle(4) + iowait(5) + irq(6) + softirq(7) + steal(8)
                var user = Double.Parse(parts[1]);
                var nice = Double.Parse(parts[2]);
                var system = Double.Parse(parts[3]);
                var idle = Double.Parse(parts[4]);
                var iowait = parts.Length > 5 ? Double.Parse(parts[5]) : 0;
                var irq = parts.Length > 6 ? Double.Parse(parts[6]) : 0;
                var softirq = parts.Length > 7 ? Double.Parse(parts[7]) : 0;
                var steal = parts.Length > 8 ? Double.Parse(parts[8]) : 0;

                var total = user + nice + system + idle + iowait + irq + softirq + steal;
                var used = total - idle - iowait;

                if (total > 0)
                    return Math.Round(used / total * 100, 1);

                return 0;
            }

            return 0;
        }
        catch { return 0; }
    }

    /// <summary>获取内存使用率（%）</summary>
    public Double GetMemoryUsage()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            return 0;

        try
        {
            var lines = File.ReadAllLines("/proc/meminfo");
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

            return 0;
        }
        catch { return 0; }
    }

    /// <summary>获取磁盘使用率（%），根分区</summary>
    public Double GetDiskUsage()
    {
        try
        {
            // 优先使用 / 分区的统计
            var rootDrive = DriveInfo.GetDrives()
                .FirstOrDefault(d => d.IsReady && (d.Name == "/" || d.Name.StartsWith("/")));

            if (rootDrive != null && rootDrive.TotalSize > 0)
                return Math.Round((1 - (Double)rootDrive.AvailableFreeSpace / rootDrive.TotalSize) * 100, 1);

            // Windows 开发环境：取 C 盘
            var cDrive = DriveInfo.GetDrives()
                .FirstOrDefault(d => d.IsReady && d.Name == "C:\\");
            if (cDrive != null && cDrive.TotalSize > 0)
                return Math.Round((1 - (Double)cDrive.AvailableFreeSpace / cDrive.TotalSize) * 100, 1);

            return 0;
        }
        catch { return 0; }
    }

    /// <summary>获取系统信息</summary>
    public SystemInfo GetSystemInfo()
    {
        var info = new SystemInfo
        {
            CpuUsage = GetCpuUsage(),
            MemoryTotal = GetMemoryTotal(),
            MemoryUsed = GetMemoryUsed(),
            DiskTotal = GetDiskTotal(),
            DiskUsed = GetDiskUsed(),
            UptimeSeconds = GetUptimeSeconds(),
            ConnectionCount = GetConnectionCount()
        };

        return info;
    }

    private static Int64 GetMemoryTotal()
    {
        try
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) return 0;
            foreach (var line in File.ReadAllLines("/proc/meminfo"))
            {
                if (line.StartsWith("MemTotal:"))
                    return ParseKB(line) * 1024; // KB → bytes
            }
        }
        catch { }
        return 0;
    }

    private static Int64 GetMemoryUsed()
    {
        try
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) return 0;
            Int64 total = 0, available = 0;
            foreach (var line in File.ReadAllLines("/proc/meminfo"))
            {
                if (line.StartsWith("MemTotal:"))
                    total = ParseKB(line);
                else if (line.StartsWith("MemAvailable:"))
                    available = ParseKB(line);
            }
            return (total - available) * 1024;
        }
        catch { }
        return 0;
    }

    private static Int64 GetDiskTotal()
    {
        try
        {
            var drive = DriveInfo.GetDrives().FirstOrDefault(d => d.IsReady && d.Name == "/")
                        ?? DriveInfo.GetDrives().FirstOrDefault(d => d.IsReady && d.Name == "C:\\");
            return drive?.TotalSize ?? 0;
        }
        catch { return 0; }
    }

    private static Int64 GetDiskUsed()
    {
        try
        {
            var drive = DriveInfo.GetDrives().FirstOrDefault(d => d.IsReady && d.Name == "/")
                        ?? DriveInfo.GetDrives().FirstOrDefault(d => d.IsReady && d.Name == "C:\\");
            if (drive != null)
                return drive.TotalSize - drive.AvailableFreeSpace;
        }
        catch { }
        return 0;
    }

    /// <summary>获取系统运行时间（秒）</summary>
    public Int64 GetUptimeSeconds()
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                var text = File.ReadAllText("/proc/uptime");
                var idx = text.IndexOf(' ');
                if (idx > 0)
                    return (Int64)Double.Parse(text.Substring(0, idx));
            }

            // Windows：使用 Runtime.TickCount64（NewLife 封装的毫秒级运行时间）
            return NewLife.Runtime.TickCount64 / 1000;
        }
        catch
        {
            return NewLife.Runtime.TickCount64 / 1000;
        }
    }

    /// <summary>获取连接追踪数（conntrack）</summary>
    public Int32 GetConnectionCount()
    {
        try
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) return 0;

            // /proc/sys/net/netfilter/nf_conntrack_count
            var path = "/proc/sys/net/netfilter/nf_conntrack_count";
            if (File.Exists(path))
            {
                var text = File.ReadAllText(path).Trim();
                if (Int32.TryParse(text, out var count))
                    return count;
            }

            return 0;
        }
        catch { return 0; }
    }
    #endregion

    #region 网络统计
    /// <summary>获取所有网络接口的流量统计</summary>
    public async Task<List<NetworkStats>> GetNetworkStatsAsync()
    {
        var result = new List<NetworkStats>();

        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            return result;

        try
        {
            var lines = await Task.Run(() => File.ReadAllLines("/proc/net/dev"));
            var now = DateTime.Now;
            var elapsed = _lastCollectTime != DateTime.MinValue
                ? (now - _lastCollectTime).TotalSeconds
                : 1;

            // 跳过前两行（表头）
            for (var i = 2; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                var idx = line.IndexOf(':');
                if (idx < 0) continue;

                var ifName = line.Substring(0, idx).Trim();
                var parts = line.Substring(idx + 1).Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 10) continue;

                var rxBytes = Int64.Parse(parts[0]);
                var txBytes = Int64.Parse(parts[8]);

                var stats = new NetworkStats
                {
                    InterfaceName = ifName,
                    RxBytes = rxBytes,
                    TxBytes = txBytes
                };

                // 计算速率
                if (_lastStats.TryGetValue(ifName, out var last))
                {
                    stats.RxSpeed = (Int64)((rxBytes - last.RxBytes) / elapsed);
                    stats.TxSpeed = (Int64)((txBytes - last.TxBytes) / elapsed);
                }

                result.Add(stats);
                _lastStats[ifName] = stats;
            }

            _lastCollectTime = now;
        }
        catch { }

        return result;
    }
    #endregion

    #region 辅助
    private static Int64 ParseKB(String line)
    {
        var idx = line.IndexOf(':');
        if (idx < 0) return 0;
        var val = line.Substring(idx + 1).Replace("kB", "").Trim();
        return Int64.TryParse(val, out var kb) ? kb : 0;
    }
    #endregion
}
