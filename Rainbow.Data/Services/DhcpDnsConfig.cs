namespace Rainbow.Services;

/// <summary>上游 DNS 配置项。含地址和协议类型</summary>
public class DnsUpstreamConfig
{
    /// <summary>DNS 服务器地址。明文：IP 或 主机:端口；DOH：https:// URL；DOT：tls:// 主机</summary>
    public String Address { get; set; } = "";

    /// <summary>协议类型。Plain / DOH / DOT</summary>
    public Rainbow.Entity.Models.DnsUpstreamProtocol Protocol { get; set; }

    /// <summary>是否合法</summary>
    public Boolean IsValid => !String.IsNullOrEmpty(Address);
}

/// <summary>DHCP/DNS 结构化配置对象</summary>
public class DhcpDnsConfig
{
    /// <summary>地址池列表</summary>
    public List<DhcpPoolConfig> Pools { get; set; } = [];

    /// <summary>静态绑定列表</summary>
    public List<DhcpBindingConfig> Bindings { get; set; } = [];

    /// <summary>DNS 上游服务器列表（兼容旧版字符串格式）</summary>
    public List<String> UpstreamDns { get; set; } = [];

    /// <summary>DNS 上游服务器详细配置（含协议类型）</summary>
    public List<DnsUpstreamConfig> UpstreamDnsConfigs { get; set; } = [];

    /// <summary>DNS 劫持规则列表（domain → ip）</summary>
    public List<DnsHijackRule> HijackRules { get; set; } = [];

    /// <summary>DNS 黑名单域名列表</summary>
    public List<String> BlacklistDomains { get; set; } = [];

    /// <summary>已授权设备 MAC 列表（用于差异化策略）</summary>
    public List<String> AuthorizedMacs { get; set; } = [];
}

/// <summary>DHCP 地址池配置项</summary>
public class DhcpPoolConfig
{
    /// <summary>网口名称</summary>
    public String Interface { get; set; } = "";

    /// <summary>地址范围起始</summary>
    public String RangeStart { get; set; } = "";

    /// <summary>地址范围结束</summary>
    public String RangeEnd { get; set; } = "";

    /// <summary>子网掩码</summary>
    public String Netmask { get; set; } = "255.255.255.0";

    /// <summary>网关</summary>
    public String Gateway { get; set; } = "";

    /// <summary>租约时间（秒）</summary>
    public Int32 LeaseTime { get; set; } = 86400;

    /// <summary>DNS 服务器（逗号分隔）</summary>
    public String DnsServers { get; set; } = "";
}

/// <summary>DHCP 静态绑定配置项</summary>
public class DhcpBindingConfig
{
    /// <summary>MAC 地址</summary>
    public String Mac { get; set; } = "";

    /// <summary>IP 地址</summary>
    public String Ip { get; set; } = "";

    /// <summary>主机名（可选）</summary>
    public String? Hostname { get; set; }

    /// <summary>是否已授权设备</summary>
    public Boolean IsAuthorized { get; set; }
}

/// <summary>DNS 劫持规则</summary>
public class DnsHijackRule
{
    /// <summary>域名</summary>
    public String Domain { get; set; } = "";

    /// <summary>劫持目标 IP</summary>
    public String TargetIp { get; set; } = "";
}

/// <summary>DHCP 租约信息</summary>
public class DhcpLeaseInfo
{
    /// <summary>MAC 地址</summary>
    public String Mac { get; set; } = "";

    /// <summary>IP 地址</summary>
    public String Ip { get; set; } = "";

    /// <summary>主机名</summary>
    public String? Hostname { get; set; }

    /// <summary>过期时间（Unix 时间戳）</summary>
    public Int64 ExpiryTime { get; set; }
}

/// <summary>DNS 统计信息</summary>
public class DnsStats
{
    /// <summary>总查询数</summary>
    public Int64 TotalQueries { get; set; }

    /// <summary>拦截数（黑名单命中）</summary>
    public Int64 BlockedQueries { get; set; }

    /// <summary>缓存命中数</summary>
    public Int64 CacheHits { get; set; }

    /// <summary>缓存命中率（0-1）</summary>
    public Double CacheHitRate => TotalQueries > 0 ? (Double)CacheHits / TotalQueries : 0;
}
