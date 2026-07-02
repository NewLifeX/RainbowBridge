using System;
using System.IO;

namespace Rainbow.Services;

/// <summary>Windows 适配器。基础 CRUD 能力，系统信息采集用 .NET 内置 API</summary>
public class WindowsAdapter : IOSAdapter
{
    /// <summary>平台名称</summary>
    public String Platform => "Windows";

    /// <summary>获取系统信息</summary>
    public SystemInfo GetSystemInfo() => new()
    {
        CpuUsage = GetCpuUsage(),
        UptimeSeconds = GetUptimeSeconds(),
        ConnectionCount = GetConnectionCount(),
    };

    /// <summary>获取功能支持度。Windows 不支持 PPPoE/DHCP/DNS/防火墙等 Linux 网络功能</summary>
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

    /// <summary>CPU 使用率。Windows netstandard2.0 下不可用系统级 PerformanceCounter</summary>
    public Double GetCpuUsage() => 0;

    /// <summary>内存使用率。netstandard2.0 下不可用</summary>
    public Double GetMemoryUsage() => 0;

    /// <summary>磁盘使用率</summary>
    public Double GetDiskUsage()
    {
        try
        {
            var drives = DriveInfo.GetDrives();
            var root = drives.FirstOrDefault(d => d.IsReady && d.Name == "C:\\");
            if (root != null && root.TotalSize > 0)
                return Math.Round((1 - (Double)root.AvailableFreeSpace / root.TotalSize) * 100, 1);
        }
        catch { }
        return 0;
    }

    /// <summary>运行时间。使用 Environment.TickCount64</summary>
    public Int64 GetUptimeSeconds() => NewLife.Runtime.TickCount64 / 1000;

    /// <summary>连接数。Windows 不做 conntrack 连接跟踪</summary>
    public Int32 GetConnectionCount() => 0;
}
