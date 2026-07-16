using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class DhcpDnsConfigTests
{
    [Fact(DisplayName = "DhcpDnsConfig_构造_默认值正确")]
    public void Constructor_DefaultValues()
    {
        var config = new DhcpDnsConfig();
        Assert.NotNull(config.Pools);
        Assert.NotNull(config.Bindings);
        Assert.NotNull(config.UpstreamDns);
        Assert.NotNull(config.HijackRules);
        Assert.NotNull(config.BlacklistDomains);
        Assert.NotNull(config.AuthorizedMacs);
    }

    [Fact(DisplayName = "DhcpPoolConfig_构造_默认值正确")]
    public void DhcpPoolConfig_DefaultValues()
    {
        var pool = new DhcpPoolConfig();
        Assert.Empty(pool.Interface);
        Assert.Equal("255.255.255.0", pool.Netmask);
        Assert.Empty(pool.RangeStart);
        Assert.Empty(pool.RangeEnd);
        Assert.Empty(pool.Gateway);
        Assert.Equal(86400, pool.LeaseTime);
    }

    [Fact(DisplayName = "DhcpBindingConfig_构造_默认值正确")]
    public void DhcpBindingConfig_DefaultValues()
    {
        var binding = new DhcpBindingConfig();
        Assert.Empty(binding.Mac);
        Assert.Empty(binding.Ip);
        Assert.False(binding.IsAuthorized);
    }

    [Fact(DisplayName = "DhcpLeaseInfo_构造_默认值正确")]
    public void DhcpLeaseInfo_DefaultValues()
    {
        var lease = new DhcpLeaseInfo();
        Assert.Empty(lease.Mac);
        Assert.Empty(lease.Ip);
        Assert.Null(lease.Hostname);
        Assert.Equal(0, lease.ExpiryTime);
    }

    [Fact(DisplayName = "DnsStats_构造_默认值正确")]
    public void DnsStats_DefaultValues()
    {
        var stats = new DnsStats();
        Assert.Equal(0, stats.TotalQueries);
        Assert.Equal(0, stats.BlockedQueries);
    }

    [Fact(DisplayName = "DnsHijackRule_构造_默认值正确")]
    public void DnsHijackRule_DefaultValues()
    {
        var rule = new DnsHijackRule();
        Assert.Empty(rule.Domain);
        Assert.Empty(rule.TargetIp);
    }
}
