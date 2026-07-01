using System.ComponentModel;
using NewLife.Configuration;

namespace Rainbow;

/// <summary>VLAN 管理配置</summary>
[Config("VLAN")]
public class VlanConfig : Config<VlanConfig>
{
    #region 属性
    /// <summary>VLAN 接口列表（JSON数组：[{VlanId, ParentInterface, IPv4, IPv6, DhcpEnabled}]）</summary>
    [Description("VLAN 接口列表")]
    public String VlanInterfaces { get; set; } = "[]";
    #endregion
}
