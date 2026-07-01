using System.ComponentModel;
using NewLife.Configuration;

namespace Rainbow;

/// <summary>DHCP 服务配置</summary>
[Config("DHCP")]
public class DhcpConfig : Config<DhcpConfig>
{
    #region 属性
    /// <summary>子网地址。如192.168.1.0</summary>
    [Description("子网地址。如192.168.1.0")]
    public String Subnet { get; set; } = "192.168.1.0";

    /// <summary>子网掩码。如255.255.255.0</summary>
    [Description("子网掩码。如255.255.255.0")]
    public String Netmask { get; set; } = "255.255.255.0";

    /// <summary>地址池起始 IP</summary>
    [Description("地址池起始 IP")]
    public String RangeStart { get; set; } = "192.168.1.100";

    /// <summary>地址池结束 IP</summary>
    [Description("地址池结束 IP")]
    public String RangeEnd { get; set; } = "192.168.1.200";

    /// <summary>默认网关</summary>
    [Description("默认网关")]
    public String Gateway { get; set; } = "192.168.1.1";

    /// <summary>租约时间（秒）。默认86400（24小时）</summary>
    [Description("租约时间（秒）。默认86400（24小时）")]
    public Int32 LeaseTime { get; set; } = 86400;

    /// <summary>下发的 DNS 服务器（逗号分隔）</summary>
    [Description("下发的 DNS 服务器（逗号分隔）")]
    public String DnsServers { get; set; } = "223.5.5.5,223.6.6.6";

    /// <summary>静态绑定列表（JSON数组：[{Mac, Ip, HostName}]）</summary>
    [Description("静态绑定列表（JSON数组：[{Mac, Ip, HostName}]）")]
    public String StaticLeases { get; set; } = "[]";
    #endregion
}
