using System.ComponentModel;
using NewLife.Configuration;

namespace Rainbow;

/// <summary>多 WAN 接入配置</summary>
[Config("WAN")]
public class WanConfig : Config<WanConfig>
{
    #region 属性
    /// <summary>WAN 口列表（JSON数组：[{Name, Type, IPv4, Gateway, Weight}]）</summary>
    [Description("WAN 口列表")]
    public String Interfaces { get; set; } = "[]";

    /// <summary>负载均衡模式：roundrobin/weighted/hash。默认roundrobin</summary>
    [Description("负载均衡模式。默认roundrobin")]
    public String LoadBalanceMode { get; set; } = "roundrobin";

    /// <summary>故障检测启用。默认true</summary>
    [Description("故障检测启用。默认true")]
    public Boolean FailoverEnabled { get; set; } = true;

    /// <summary>故障检测间隔（秒）。默认10</summary>
    [Description("故障检测间隔（秒）。默认10")]
    public Int32 FailoverInterval { get; set; } = 10;

    /// <summary>故障检测目标 IP（ping 检测）。默认 8.8.8.8</summary>
    [Description("故障检测目标 IP。默认 8.8.8.8")]
    public String FailoverTarget { get; set; } = "8.8.8.8";
    #endregion
}
