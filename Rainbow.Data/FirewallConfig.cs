using System.ComponentModel;
using NewLife.Configuration;

namespace Rainbow;

/// <summary>防火墙配置</summary>
[Config("Firewall")]
public class FirewallConfig : Config<FirewallConfig>
{
    #region 属性
    /// <summary>端口映射规则（JSON数组：[{ExtPort, IntIp, IntPort, Protocol}]）</summary>
    [Description("端口映射规则（JSON数组：[{ExtPort, IntIp, IntPort, Protocol}]）")]
    public String PortForwards { get; set; } = "[]";

    /// <summary>MAC 黑名单（逗号分隔）</summary>
    [Description("MAC 黑名单（逗号分隔）")]
    public String BlacklistMacs { get; set; } = "";

    /// <summary>自定义 iptables 规则（每行一条）</summary>
    [Description("自定义 iptables 规则（每行一条）")]
    public String CustomRules { get; set; } = "";
    #endregion
}
