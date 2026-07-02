using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Rainbow.Services;

/// <summary>系统监控数据采集器</summary>
public class MonitorCollector
{
    private Dictionary<String, NetworkStats> _lastStats = new();
    private DateTime _lastCollectTime = DateTime.MinValue;

    public Double GetCpuUsage()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) return 0;
        try { var lines = File.ReadAllLines("/proc/stat"); foreach (var line in lines) { if (!line.StartsWith("cpu ")) continue; var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); if (parts.Length < 8) return 0; var total = Double.Parse(parts[1]) + Double.Parse(parts[2]) + Double.Parse(parts[3]) + Double.Parse(parts[4]) + (parts.Length > 5 ? Double.Parse(parts[5]) : 0) + (parts.Length > 6 ? Double.Parse(parts[6]) : 0) + (parts.Length > 7 ? Double.Parse(parts[7]) : 0) + (parts.Length > 8 ? Double.Parse(parts[8]) : 0); var used = total - Double.Parse(parts[4]); if (total > 0) return Math.Round(used / total * 100, 1); } } catch { }
        return 0;
    }

    public Double GetMemoryUsage()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) return 0;
        try { var lines = File.ReadAllLines("/proc/meminfo"); Int64 total = 0, available = 0; foreach (var line in lines) { if (line.StartsWith("MemTotal:")) total = ParseKB(line); else if (line.StartsWith("MemAvailable:")) available = ParseKB(line); } if (total > 0) return Math.Round((1 - (Double)available / total) * 100, 1); } catch { }
        return 0;
    }

    public Double GetDiskUsage()
    {
        try { var drives = DriveInfo.GetDrives(); var root = drives.FirstOrDefault(d => d.IsReady && d.Name == "/") ?? drives.FirstOrDefault(d => d.IsReady && d.Name == "C:\\"); if (root != null && root.TotalSize > 0) return Math.Round((1 - (Double)root.AvailableFreeSpace / root.TotalSize) * 100, 1); } catch { }
        return 0;
    }

    public SystemInfo GetSystemInfo() => new() { CpuUsage = GetCpuUsage(), UptimeSeconds = GetUptimeSeconds(), ConnectionCount = GetConnectionCount() };

    public Int64 GetUptimeSeconds()
    {
        try { if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) { var text = File.ReadAllText("/proc/uptime"); var idx = text.IndexOf(' '); if (idx > 0) return (Int64)Double.Parse(text.Substring(0, idx)); } } catch { }
        return NewLife.Runtime.TickCount64 / 1000;
    }

    public Int32 GetConnectionCount()
    {
        try { if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) { var path = "/proc/sys/net/netfilter/nf_conntrack_count"; if (File.Exists(path) && Int32.TryParse(File.ReadAllText(path).Trim(), out var c)) return c; } } catch { }
        return 0;
    }

    public async Task<List<NetworkStats>> GetNetworkStatsAsync()
    {
        var result = new List<NetworkStats>();
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) return result;
        try
        {
            var lines = await Task.Run(() => File.ReadAllLines("/proc/net/dev"));
            var now = DateTime.Now; var elapsed = _lastCollectTime != DateTime.MinValue ? (now - _lastCollectTime).TotalSeconds : 1;
            for (var i = 2; i < lines.Length; i++) { var line = lines[i].Trim(); var idx = line.IndexOf(':'); if (idx < 0) continue; var ifName = line.Substring(0, idx).Trim(); var parts = line.Substring(idx + 1).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); if (parts.Length < 10) continue; var stats = new NetworkStats { InterfaceName = ifName, RxBytes = Int64.Parse(parts[0]), TxBytes = Int64.Parse(parts[8]) }; if (_lastStats.TryGetValue(ifName, out var last)) { stats.RxSpeed = (Int64)((stats.RxBytes - last.RxBytes) / elapsed); stats.TxSpeed = (Int64)((stats.TxBytes - last.TxBytes) / elapsed); } result.Add(stats); _lastStats[ifName] = stats; }
            _lastCollectTime = now;
        }
        catch { }
        return result;
    }

    private static Int64 ParseKB(String line) { var idx = line.IndexOf(':'); if (idx < 0) return 0; var val = line.Substring(idx + 1).Replace("kB", "").Trim(); return Int64.TryParse(val, out var kb) ? kb : 0; }
}
