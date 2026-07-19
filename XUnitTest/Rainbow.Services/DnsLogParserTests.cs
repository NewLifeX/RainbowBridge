using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

/// <summary>DnsLogParser 单元测试。覆盖日志解析、域名匹配、通配/正则模式</summary>
public class DnsLogParserTests
{
    [Fact(DisplayName = "DnsLogParser_构造_创建成功")]
    public void Constructor_Success()
    {
        var parser = new DnsLogParser();
        Assert.NotNull(parser);
    }

    [Fact(DisplayName = "DnsLogParser_StartStop_不抛异常")]
    public void StartStop_NoException()
    {
        var parser = new DnsLogParser();
        // Start 和 Stop 不会抛出异常（即使日志文件不存在）
        parser.Start();
        parser.Stop();
    }

    [Fact(DisplayName = "DnsLogParser_重复Start_不抛异常")]
    public void StartTwice_NoException()
    {
        var parser = new DnsLogParser();
        parser.Start();
        parser.Start(); // 第二次调用应跳过
        parser.Stop();
    }

    // ── ExtractQueriedDomains 日志解析 ──

    [Fact(DisplayName = "DnsLogParser_ExtractQueriedDomains_解析A记录")]
    public void ExtractQueriedDomains_ParsesARecord()
    {
        var lines = new List<String>
        {
            "Jul 20 10:00:01 dnsmasq[1234]: query[A] example.com from 192.168.1.100"
        };
        var domains = DnsLogParser.ExtractQueriedDomains(lines);
        Assert.Contains("example.com", domains);
    }

    [Fact(DisplayName = "DnsLogParser_ExtractQueriedDomains_解析AAAA记录")]
    public void ExtractQueriedDomains_ParsesAAAARecord()
    {
        var lines = new List<String>
        {
            "Jul 20 10:00:01 dnsmasq[1234]: query[AAAA] ipv6.example.com from 192.168.1.100"
        };
        var domains = DnsLogParser.ExtractQueriedDomains(lines);
        Assert.Contains("ipv6.example.com", domains);
    }

    [Fact(DisplayName = "DnsLogParser_ExtractQueriedDomains_解析MX记录")]
    public void ExtractQueriedDomains_ParsesMXRecord()
    {
        var lines = new List<String>
        {
            "Jul 20 10:00:01 dnsmasq[1234]: query[MX] mail.example.com from 192.168.1.100"
        };
        var domains = DnsLogParser.ExtractQueriedDomains(lines);
        Assert.Contains("mail.example.com", domains);
    }

    [Fact(DisplayName = "DnsLogParser_ExtractQueriedDomains_多行日志")]
    public void ExtractQueriedDomains_MultipleLines()
    {
        var lines = new List<String>
        {
            "Jul 20 10:00:01 dnsmasq[1234]: query[A] example.com from 192.168.1.100",
            "Jul 20 10:00:02 dnsmasq[1234]: query[A] google.com from 192.168.1.101",
            "Jul 20 10:00:03 dnsmasq[1234]: cached example.org is 1.2.3.4",
            "Jul 20 10:00:04 dnsmasq[1234]: query[AAAA] youtube.com from 192.168.1.102",
        };
        var domains = DnsLogParser.ExtractQueriedDomains(lines);
        Assert.Equal(3, domains.Count);
        Assert.Contains("example.com", domains);
        Assert.Contains("google.com", domains);
        Assert.Contains("youtube.com", domains);
    }

    [Fact(DisplayName = "DnsLogParser_ExtractQueriedDomains_空输入返回空")]
    public void ExtractQueriedDomains_EmptyInput()
    {
        var domains = DnsLogParser.ExtractQueriedDomains([]);
        Assert.Empty(domains);
    }

    [Fact(DisplayName = "DnsLogParser_ExtractQueriedDomains_无效行跳过")]
    public void ExtractQueriedDomains_SkipsInvalidLines()
    {
        var lines = new List<String>
        {
            "not a dnsmasq log line",
            "dnsmasq[1234]: some other message",
            "random text with query[A] but no from",
        };
        var domains = DnsLogParser.ExtractQueriedDomains(lines);
        Assert.Empty(domains);
    }

    // ── IsWildcardMatch 通配匹配 ──

    [Theory(DisplayName = "DnsLogParser_IsWildcardMatch_精确匹配")]
    [InlineData("example.com", "example.com", true)]
    [InlineData("example.com", "EXAMPLE.COM", true)]
    [InlineData("example.com", "Example.Com", true)]
    [InlineData("example.com", "other.com", false)]
    [InlineData("example.com", "sub.example.com", true)]  // EndsWith .example.com
    public void IsWildcardMatch_Exact(String pattern, String domain, Boolean expected)
    {
        Assert.Equal(expected, DnsLogParser.IsWildcardMatch(pattern, domain));
    }

    [Theory(DisplayName = "DnsLogParser_IsWildcardMatch_星点前缀")]
    [InlineData("*.example.com", "sub.example.com", true)]
    [InlineData("*.example.com", "deep.sub.example.com", true)]
    [InlineData("*.example.com", "example.com", true)]
    [InlineData("*.example.com", "other.org", false)]
    public void IsWildcardMatch_StarDot(String pattern, String domain, Boolean expected)
    {
        Assert.Equal(expected, DnsLogParser.IsWildcardMatch(pattern, domain));
    }

    [Theory(DisplayName = "DnsLogParser_IsWildcardMatch_点前缀")]
    [InlineData(".example.com", "sub.example.com", true)]
    [InlineData(".example.com", "deep.sub.example.com", true)]
    [InlineData(".example.com", "example.com", false)]  // 点前缀不匹配裸域名
    [InlineData(".example.com", "other.com", false)]
    public void IsWildcardMatch_DotPrefix(String pattern, String domain, Boolean expected)
    {
        Assert.Equal(expected, DnsLogParser.IsWildcardMatch(pattern, domain));
    }

    [Theory(DisplayName = "DnsLogParser_IsWildcardMatch_边界条件")]
    [InlineData("", "example.com", false)]
    [InlineData("example.com", "", false)]
    [InlineData(null, "example.com", false)]
    [InlineData("example.com", null, false)]
    public void IsWildcardMatch_EdgeCases(String pattern, String domain, Boolean expected)
    {
        Assert.Equal(expected, DnsLogParser.IsWildcardMatch(pattern, domain));
    }

    // ── s_queryRegex 正则验证 ──

    [Fact(DisplayName = "DnsLogParser_QueryRegex_匹配各种记录类型")]
    public void QueryRegex_MatchesAllRecordTypes()
    {
        var recordTypes = new[] { "A", "AAAA", "MX", "TXT", "CNAME", "NS", "SOA", "SRV", "PTR" };
        foreach (var rtype in recordTypes)
        {
            var line = $"Jul 20 10:00:00 dnsmasq[1]: query[{rtype}] test.com from 10.0.0.1";
            var match = DnsLogParser.s_queryRegex.Match(line);
            Assert.True(match.Success, $"Should match {rtype}");
            Assert.Equal("test.com", match.Groups[1].Value);
        }
    }

    [Fact(DisplayName = "DnsLogParser_QueryRegex_不匹配非查询行")]
    public void QueryRegex_DoesNotMatchNonQueryLines()
    {
        var lines = new[]
        {
            "Jul 20 10:00:00 dnsmasq[1]: started, version 2.90 cachesize 1024",
            "Jul 20 10:00:01 dnsmasq[1]: compile time options: IPv6 GNU-getopt",
            "Jul 20 10:00:02 dnsmasq[1]: reading /etc/resolv.conf",
            "cached www.example.com is 1.2.3.4",
            "reply www.example.com is 1.2.3.4",
        };
        foreach (var line in lines)
        {
            var match = DnsLogParser.s_queryRegex.Match(line);
            Assert.False(match.Success, $"Should not match: {line}");
        }
    }

    // ── 多协议混合 ──

    [Fact(DisplayName = "DnsLogParser_ExtractQueriedDomains_多协议混合")]
    public void ExtractQueriedDomains_MixedProtocols()
    {
        var lines = new List<String>
        {
            "Jul 20 10:00:00 dnsmasq[1]: query[A] a.com from 10.0.0.1",
            "Jul 20 10:00:01 dnsmasq[1]: query[AAAA] b.com from 10.0.0.2",
            "Jul 20 10:00:02 dnsmasq[1]: query[TXT] c.com from 10.0.0.3",
            "Jul 20 10:00:03 dnsmasq[1]: query[CNAME] d.com from 10.0.0.4",
        };
        var domains = DnsLogParser.ExtractQueriedDomains(lines);
        Assert.Equal(4, domains.Count);
    }

    // ── 域名去重 ──

    [Fact(DisplayName = "DnsLogParser_ExtractQueriedDomains_保留重复域名")]
    public void ExtractQueriedDomains_PreservesDuplicates()
    {
        // 解析器不做去重，保留所有查询
        var lines = new List<String>
        {
            "Jul 20 10:00:00 dnsmasq[1]: query[A] example.com from 10.0.0.1",
            "Jul 20 10:00:01 dnsmasq[1]: query[A] example.com from 10.0.0.2",
            "Jul 20 10:00:02 dnsmasq[1]: query[A] example.com from 10.0.0.3",
        };
        var domains = DnsLogParser.ExtractQueriedDomains(lines);
        Assert.Equal(3, domains.Count);
        Assert.All(domains, d => Assert.Equal("example.com", d));
    }
}
