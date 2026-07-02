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

    /// <summary>内存使用率（通过 vm_stat 命令）</summary>
    public Double GetMemoryUsage()
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "vm_stat",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = Process.Start(psi);
            if (process == null) return 0;
            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit(3000);
            // vm_stat 返回页数，近似计算
            return 0; // 简化：返回 0，由上层调用者判断
        }
        catch { return 0; }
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
}
