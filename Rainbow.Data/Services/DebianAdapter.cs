using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Rainbow.Services;

/// <summary>Debian/Ubuntu Linux 适配器。通过 /proc /sys 采集系统信息</summary>
public class DebianAdapter : IOSAdapter
{
    /// <summary>平台名称</summary>
    public String Platform => "Linux";

    /// <summary>获取系统信息</summary>
    public SystemInfo GetSystemInfo() => new()
    {
        CpuUsage = GetCpuUsage(),
        UptimeSeconds = GetUptimeSeconds(),
        ConnectionCount = GetConnectionCount(),
    };

    /// <summary>检测指定命令是否存在（在常见路径下搜索）</summary>
    private static Boolean CommandExists(String name)
    {
        var paths = new[] { "/usr/bin", "/usr/sbin", "/bin", "/sbin" };
        foreach (var dir in paths)
        {
            if (File.Exists(Path.Combine(dir, name)))
                return true;
        }
        return false;
    }

    /// <summary>获取功能支持度</summary>
    public Dictionary<String, Boolean> GetCapabilities() => new()
    {
        // 网络基础组件 — 全部运行时检测
        ["pppoe"] = CommandExists("pppd") || CommandExists("pon"),
        ["dhcp"] = CommandExists("dnsmasq") || CommandExists("dhcpd"),
        ["dnsmasq"] = CommandExists("dnsmasq"),
        ["iptables"] = CommandExists("iptables"),
        ["iproute2"] = CommandExists("ip"),
        ["wireguard"] = CommandExists("wg"),
        ["vlan"] = CommandExists("ip") || CommandExists("vconfig"),
        // 预留能力
        ["dpi"] = false,
        ["ids"] = false,
        // 主机名发现组件
        ["avahi"] = CommandExists("avahi-resolve-address"),
        ["nmblookup"] = CommandExists("nmblookup"),
    };

    /// <summary>获取 CPU 使用率</summary>
    public Double GetCpuUsage()
    {
        try
        {
            var lines = File.ReadAllLines("/proc/stat");
            foreach (var line in lines)
            {
                if (!line.StartsWith("cpu ")) continue;
                var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 8) return 0;
                var total = 0d;
                for (var i = 1; i < parts.Length; i++)
                    total += Double.Parse(parts[i]);
                var idle = Double.Parse(parts[4]);
                if (total > 0) return Math.Round((total - idle) / total * 100, 1);
            }
        }
        catch { }
        return 0;
    }

    /// <summary>获取内存使用率</summary>
    public Double GetMemoryUsage()
    {
        try
        {
            var lines = File.ReadAllLines("/proc/meminfo");
            Int64 total = 0, available = 0;
            foreach (var line in lines)
            {
                if (line.StartsWith("MemTotal:")) total = ParseKB(line);
                else if (line.StartsWith("MemAvailable:")) available = ParseKB(line);
            }
            if (total > 0) return Math.Round((1 - (Double)available / total) * 100, 1);
        }
        catch { }
        return 0;
    }

    /// <summary>获取磁盘使用率</summary>
    public Double GetDiskUsage()
    {
        try
        {
            var drives = DriveInfo.GetDrives();
            var root = drives.FirstOrDefault(d => d.IsReady && (d.Name == "/" || d.Name.StartsWith("/")));
            if (root != null && root.TotalSize > 0)
                return Math.Round((1 - (Double)root.AvailableFreeSpace / root.TotalSize) * 100, 1);
        }
        catch { }
        return 0;
    }

    /// <summary>获取系统运行时间</summary>
    public Int64 GetUptimeSeconds()
    {
        try
        {
            var text = File.ReadAllText("/proc/uptime");
            var idx = text.IndexOf(' ');
            if (idx > 0) return (Int64)Double.Parse(text.Substring(0, idx));
        }
        catch { }
        return NewLife.Runtime.TickCount64 / 1000;
    }

    /// <summary>获取网络连接数（conntrack）</summary>
    public Int32 GetConnectionCount()
    {
        try
        {
            var path = "/proc/sys/net/netfilter/nf_conntrack_count";
            if (File.Exists(path) && Int32.TryParse(File.ReadAllText(path).Trim(), out var c))
                return c;
        }
        catch { }
        return 0;
    }

    private static Int64 ParseKB(String line)
    {
        var idx = line.IndexOf(':');
        if (idx < 0) return 0;
        var val = line.Substring(idx + 1).Replace("kB", "").Trim();
        return Int64.TryParse(val, out var kb) ? kb : 0;
    }
}
