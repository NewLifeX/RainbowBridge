using System.ComponentModel;
using NewLife.Configuration;

namespace Rainbow;

/// <summary>VPN 服务配置</summary>
[Config("VPN")]
public class VpnConfig : Config<VpnConfig>
{
    #region 属性
    /// <summary>WireGuard 接口配置（JSON对象：{PrivateKey, Address, ListenPort, Peers[]}）</summary>
    [Description("WireGuard 接口配置")]
    public String WireGuardConfig { get; set; } = "{}";

    /// <summary>OpenVPN 服务端配置</summary>
    [Description("OpenVPN 服务端配置")]
    public String OpenVpnServerConfig { get; set; } = "";

    /// <summary>VPN 路由分流策略（JSON数组：[{Network, VpnType, Comment}]）</summary>
    [Description("VPN 路由分流策略")]
    public String SplitRoutes { get; set; } = "[]";
    #endregion
}
