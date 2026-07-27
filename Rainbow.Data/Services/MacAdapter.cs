using System;
using System.Diagnostics;
using System.IO;

namespace Rainbow.Services;

/// <summary>macOS 适配器。通过 sysctl 采集系统信息，基础 CRUD 能力</summary>
public class MacAdapter : IOSAdapter
{
    /// <summary>平台名称</summary>
    public String Platform => "macOS";

    /// <summary>获取系统信息</summary>
    public SystemInfo GetSystemInfo() => new()
    {
        CpuUsage = GetCpuUsage(),
        MemoryUsed = GetMemoryUsed(),
        MemoryTotal = GetMemoryTotal(),
        UptimeSeconds = GetUptimeSeconds(),
        ConnectionCount = GetConnectionCount(),
    };

    /// <summary>获取功能支持度。macOS 不支持 PPPoE/DHCP/DNS/防火墙等 Linux 网络功能</summary>
    public Dictionary<String, Boolean> GetCapabilities() => new()
    {
        ["pppoe"] = false,
        ["dhcp"] = false,
        ["dnsmasq"] = false,
        ["iptables"] = false,
        ["iproute2"] = false,
        ["wireguard"] = false,
        ["vlan"] = false,
        ["dpi"] = false,
        ["ids"] = false,
        ["avahi"] = false,
        ["nmblookup"] = false,
    };

    /// <summary>CPU 使用率（通过 top 命令采样）</summary>
    public Double GetCpuUsage()
    {
        try
        {
            // macOS: top -l 1 -n 0 获取 CPU 使用率
            var psi = new ProcessStartInfo
            {
                FileName = "top",
                Arguments = "-l 1 -n 0",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = Process.Start(psi);
            if (process == null) return 0;
            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit(3000);

            // 简单解析 CPU usage 行
            foreach (var line in output.Split('\n'))
            {
                if (line.Contains("CPU usage:"))
                {
                    var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    for (var i = 0; i < parts.Length; i++)
                    {
                        if (parts[i].EndsWith("%") && Double.TryParse(parts[i].TrimEnd('%'), out var val))
                            return Math.Round(val, 1);
                    }
                }
            }
        }
        catch { }
        return 0;
    }

    /// <summary>内存使用率（通过 vm_stat 解析空闲+活跃+固定页占比）</summary>
    public Double GetMemoryUsage()
    {
        try
        {
            var (stdout, _) = RunCmd("vm_stat");
            if (stdout == null) return 0;

            var lines = stdout.Split('\n');
            Int64 totalPages = 0, freePages = 0, activePages = 0, wiredPages = 0;

            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith("Mach Virtual Memory Statistics")) continue;

                var kv = trimmed.Split(':', 2);
                if (kv.Length < 2) continue;

                var key = kv[0].Trim();
                var val = kv[1].Trim().Replace(".", "");
                if (!Int64.TryParse(val, out var num)) continue;

                switch (key)
                {
                    case "Pages free": freePages += num; break;
                    case "Pages active": activePages += num; break;
                    case "Pages wired down": wiredPages += num; break;
                    case "Pages speculative": freePages += num; break;
                    default: totalPages += num; break;
                }
            }

            totalPages = freePages + activePages + wiredPages;
            if (totalPages <= 0) return 0;

            var used = totalPages - freePages;
            return Math.Round((Double)used / totalPages * 100, 1);
        }
        catch { return 0; }
    }

    /// <summary>已用内存字节（vm_stat 活跃+固定+推测+压缩页 × 页大小）</summary>
    public Int64 GetMemoryUsed()
    {
        try
        {
            var (stdout, _) = RunCmd("vm_stat");
            if (stdout == null) return 0;

            Int64 pageSize = 4096, active = 0, wired = 0, speculative = 0, compressed = 0;
            foreach (var line in stdout.Split('\n'))
            {
                var kv = line.Trim().Split(':', 2);
                if (kv.Length < 2) continue;
                var key = kv[0].Trim();
                var val = kv[1].Trim().Replace(".", "");
                if (!Int64.TryParse(val, out var num)) continue;

                switch (key)
                {
                    case "page size of": pageSize = num; break;
                    case "Pages active": active = num; break;
                    case "Pages wired down": wired = num; break;
                    case "Pages speculative": speculative = num; break;
                    case "Pages occupied by compressor": compressed = num; break;
                }
            }
            return (active + wired + speculative + compressed) * pageSize;
        }
        catch { return 0; }
    }

    /// <summary>总内存（通过 sysctl hw.memsize 获取物理内存总量）</summary>
    public Int64 GetMemoryTotal()
    {
        try
        {
            var (stdout, ok) = RunCmd("sysctl", "-n", "hw.memsize");
            if (ok && stdout != null && Int64.TryParse(stdout.Trim(), out var total)) return total;
        }
        catch { }
        return 0;
    }

    /// <summary>磁盘使用率</summary>
    public Double GetDiskUsage()
    {
        try
        {
            var drives = DriveInfo.GetDrives();
            var root = drives.FirstOrDefault(d => d.IsReady);
            if (root != null && root.TotalSize > 0)
                return Math.Round((1 - (Double)root.AvailableFreeSpace / root.TotalSize) * 100, 1);
        }
        catch { }
        return 0;
    }

    /// <summary>运行时间（通过 sysctl kern.boottime）</summary>
    public Int64 GetUptimeSeconds()
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "sysctl",
                Arguments = "-n kern.boottime",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = Process.Start(psi);
            if (process == null) return NewLife.Runtime.TickCount64 / 1000;
            var output = process.StandardOutput.ReadToEnd().Trim();
            process.WaitForExit(3000);
            // kern.boottime 格式: { sec = 1234567890, ... }
            var eqIdx = output.IndexOf("sec = ");
            if (eqIdx >= 0)
            {
                var secStr = output.Substring(eqIdx + 6).Split(',')[0];
                if (Int64.TryParse(secStr, out var bootSec))
                    return DateTimeOffset.UtcNow.ToUnixTimeSeconds() - bootSec;
            }
        }
        catch { }
        return NewLife.Runtime.TickCount64 / 1000;
    }

    /// <summary>连接数（macOS 不做连接跟踪）</summary>
    public Int32 GetConnectionCount() => 0;

    /// <summary>执行 macOS 命令，返回 (stdout, success)</summary>
    private static (String? stdout, Boolean success) RunCmd(String fileName, params String[] args)
    {
        try
        {
            var psi = new ProcessStartInfo(fileName)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            foreach (var a in args) psi.ArgumentList.Add(a);
            using var proc = Process.Start(psi);
            if (proc == null) return (null, false);
            var stdout = proc.StandardOutput.ReadToEnd().Trim();
            var exited = proc.WaitForExit(5000);
            return (stdout.Length > 0 ? stdout : null, exited && proc.ExitCode == 0);
        }
        catch { return (null, false); }
    }
}
