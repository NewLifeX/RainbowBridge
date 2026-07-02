using System;
using System.IO;

namespace Rainbow.Services;

/// <summary>Windows 适配器。通过 WMI 采集系统信息，基础 CRUD 能力</summary>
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

    /// <summary>获取功能支持度。Windows 不支持 PPPoE/DHCP/DNS/防火墙</summary>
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

    /// <summary>CPU 使用率（占位）</summary>
    public Double GetCpuUsage()
    {
        // Windows 环境下 /proc 不可用，预留 WMI 实现
        return 0;
    }

    /// <summary>内存使用率（占位）</summary>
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

    /// <summary>运行时间</summary>
    public Int64 GetUptimeSeconds() => NewLife.Runtime.TickCount64 / 1000;

    /// <summary>连接数（占位）</summary>
    public Int32 GetConnectionCount() => 0;
}
