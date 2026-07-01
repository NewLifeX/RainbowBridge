using System.ComponentModel;
using NewLife.Configuration;

namespace Rainbow;

/// <summary>DNS 服务配置</summary>
[Config("DNS")]
public class DnsConfig : Config<DnsConfig>
{
    #region 属性
    /// <summary>上游 DNS 服务器（逗号分隔）。默认阿里DNS</summary>
    [Description("上游 DNS 服务器（逗号分隔）。默认阿里DNS")]
    public String UpstreamServers { get; set; } = "223.5.5.5,223.6.6.6";

    /// <summary>域名劫持列表（JSON数组：[{Domain, TargetIp}]）</summary>
    [Description("域名劫持列表（JSON数组：[{Domain, TargetIp}]）")]
    public String HostOverrides { get; set; } = "[]";

    /// <summary>广告/恶意域名黑名单（每行一个域名）</summary>
    [Description("广告/恶意域名黑名单（每行一个域名）")]
    public String BlockedDomains { get; set; } = "";

    /// <summary>儿童模式白名单（每行一个域名，仅允许解析这些域名）</summary>
    [Description("儿童模式白名单（每行一个域名，仅允许解析这些域名）")]
    public String ChildrenWhitelist { get; set; } = "";
    #endregion
}
