using System;
using NewLife.Data;

namespace Rainbow;

/// <summary>设备租约记录</summary>
public class DeviceLease
{
    /// <summary>MAC 地址</summary>
    public String MacAddress { get; set; } = "";

    /// <summary>分配 IP 地址</summary>
    public String IpAddress { get; set; } = "";

    /// <summary>主机名</summary>
    public String HostName { get; set; } = "";

    /// <summary>备注别名</summary>
    public String Alias { get; set; } = "";

    /// <summary>首次出现时间</summary>
    public DateTime FirstSeen { get; set; }

    /// <summary>最后在线时间</summary>
    public DateTime LastSeen { get; set; }

    /// <summary>今日在线秒数</summary>
    public Int64 DailyOnlineSeconds { get; set; }

    /// <summary>今日流量（字节）</summary>
    public Int64 DailyTrafficBytes { get; set; }
}

/// <summary>网络统计信息</summary>
public class NetworkStats
{
    /// <summary>网口名称</summary>
    public String InterfaceName { get; set; } = "";

    /// <summary>接收字节数</summary>
    public Int64 RxBytes { get; set; }

    /// <summary>发送字节数</summary>
    public Int64 TxBytes { get; set; }

    /// <summary>接收速率（字节/秒）</summary>
    public Int64 RxSpeed { get; set; }

    /// <summary>发送速率（字节/秒）</summary>
    public Int64 TxSpeed { get; set; }
}

/// <summary>系统资源信息</summary>
public class SystemInfo
{
    /// <summary>CPU 使用率（%）</summary>
    public Double CpuUsage { get; set; }

    /// <summary>内存总量（字节）</summary>
    public Int64 MemoryTotal { get; set; }

    /// <summary>内存已用（字节）</summary>
    public Int64 MemoryUsed { get; set; }

    /// <summary>磁盘总量（字节）</summary>
    public Int64 DiskTotal { get; set; }

    /// <summary>磁盘已用（字节）</summary>
    public Int64 DiskUsed { get; set; }

    /// <summary>系统运行时间（秒）</summary>
    public Int64 UptimeSeconds { get; set; }

    /// <summary>网络连接追踪数</summary>
    public Int32 ConnectionCount { get; set; }
}

/// <summary>PPPoE 状态信息</summary>
public class PppoeStatus
{
    /// <summary>是否已连接</summary>
    public Boolean IsConnected { get; set; }

    /// <summary>公网 IPv4 地址</summary>
    public String PublicIp { get; set; } = "";

    /// <summary>连接持续时间（秒）</summary>
    public Int64 ConnectedSeconds { get; set; }

    /// <summary>本地 IP</summary>
    public String LocalIp { get; set; } = "";

    /// <summary>远端 IP（网关）</summary>
    public String RemoteIp { get; set; } = "";
}
