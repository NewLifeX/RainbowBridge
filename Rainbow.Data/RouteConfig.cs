using System.ComponentModel;
using NewLife.Configuration;

namespace Rainbow;

/// <summary>静态路由配置</summary>
[Config("Route")]
public class RouteConfig : Config<RouteConfig>
{
    #region 属性
    /// <summary>IPv4 静态路由列表（JSON数组：[{Network, Netmask, Gateway, Interface, Metric}]）</summary>
    [Description("IPv4 静态路由列表")]
    public String IPv4Routes { get; set; } = "[]";

    /// <summary>IPv6 静态路由列表（JSON数组：[{Network, PrefixLength, Gateway, Interface, Metric}]）</summary>
    [Description("IPv6 静态路由列表")]
    public String IPv6Routes { get; set; } = "[]";

    /// <summary>策略路由规则（JSON数组：[{Fwmark, Table, Priority}]）</summary>
    [Description("策略路由规则")]
    public String PolicyRules { get; set; } = "[]";
    #endregion
}
