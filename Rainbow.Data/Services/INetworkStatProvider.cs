using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rainbow.Services;

/// <summary>网口流量统计接口。各平台实现网口收发字节数和硬件错误指标的采集</summary>
public interface INetworkStatProvider
{
    /// <summary>获取所有网口的流量统计数据</summary>
    /// <returns>网口统计数据列表</returns>
    Task<List<InterfaceStatData>> GetInterfaceStatsAsync();

    /// <summary>获取当前系统总连接数</summary>
    /// <returns>连接数，不支持时返回 0</returns>
    Int32 GetConnectionCount();
}

/// <summary>网口流量统计数据 DTO</summary>
public class InterfaceStatData
{
    /// <summary>网口名称</summary>
    public String Name { get; set; } = String.Empty;

    /// <summary>接收字节数（累计）</summary>
    public Int64 RxBytes { get; set; }

    /// <summary>发送字节数（累计）</summary>
    public Int64 TxBytes { get; set; }

    /// <summary>接收包数（累计）</summary>
    public Int64 RxPackets { get; set; }

    /// <summary>发送包数（累计）</summary>
    public Int64 TxPackets { get; set; }

    /// <summary>接收错误数</summary>
    public Int64 RxErrors { get; set; }

    /// <summary>发送错误数</summary>
    public Int64 TxErrors { get; set; }

    /// <summary>接收丢弃数</summary>
    public Int64 RxDropped { get; set; }

    /// <summary>发送丢弃数</summary>
    public Int64 TxDropped { get; set; }

    /// <summary>采集时间（Unix 秒）</summary>
    public Int64 Timestamp { get; set; }
}
