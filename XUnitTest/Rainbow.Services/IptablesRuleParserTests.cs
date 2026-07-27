using Rainbow.Entity;
using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class IptablesRuleParserTests
{
    [Fact(DisplayName = "Parse_解析filter表ACCEPT规则")]
    public void Parse_FilterTable_AcceptRule()
    {
        var raw = """
Chain INPUT (policy ACCEPT)
target     prot opt source               destination
ACCEPT     tcp  --  0.0.0.0/0            0.0.0.0/0            tcp dpt:22

Chain FORWARD (policy DROP)
target     prot opt source               destination
""";

        var rules = IptablesRuleParser.Parse(raw);

        Assert.Single(rules);
        Assert.Equal("INPUT", rules[0].Chain);
        Assert.Equal("ACCEPT", rules[0].Action);
        Assert.Equal("TCP", rules[0].Protocol);
        Assert.Equal(22, rules[0].ExtPort);
        Assert.True(rules[0].Enable);
    }

    [Fact(DisplayName = "Parse_解析nat表DNAT端口映射规则")]
    public void Parse_NatTable_DnatRule()
    {
        var raw = """
Chain PREROUTING (policy ACCEPT)
target     prot opt source               destination
DNAT       tcp  --  0.0.0.0/0            0.0.0.0/0            tcp dpt:8080 to:192.168.1.100:80

Chain POSTROUTING (policy ACCEPT)
target     prot opt source               destination
MASQUERADE  all  --  0.0.0.0/0            0.0.0.0/0
""";

        var rules = IptablesRuleParser.Parse(raw);

        Assert.Equal(2, rules.Count);

        // DNAT 规则
        var dnat = rules[0];
        Assert.Equal("PREROUTING", dnat.Chain);
        Assert.Equal("DNAT", dnat.Action);
        Assert.Equal("TCP", dnat.Protocol);
        Assert.Equal(8080, dnat.ExtPort);
        Assert.Equal("192.168.1.100", dnat.IntIp);
        Assert.Equal(80, dnat.IntPort);

        // MASQUERADE 规则
        var masq = rules[1];
        Assert.Equal("POSTROUTING", masq.Chain);
        Assert.Equal("MASQUERADE", masq.Action);
    }

    [Fact(DisplayName = "Parse_解析filter表DROP和REJECT规则")]
    public void Parse_FilterTable_DropAndReject()
    {
        var raw = """
Chain INPUT (policy ACCEPT)
target     prot opt source               destination
DROP       all  --  10.0.0.0/8           0.0.0.0/0
REJECT     tcp  --  0.0.0.0/0            0.0.0.0/0            tcp dpt:25 reject-with icmp-port-unreachable
""";

        var rules = IptablesRuleParser.Parse(raw);

        Assert.Equal(2, rules.Count);
        Assert.Equal("DROP", rules[0].Action);
        Assert.Equal("REJECT", rules[1].Action);
        Assert.Equal(25, rules[1].ExtPort);
    }

    [Fact(DisplayName = "Parse_空输入返回空列表")]
    public void Parse_EmptyInput_ReturnsEmpty()
    {
        Assert.Empty(IptablesRuleParser.Parse(""));
        Assert.Empty(IptablesRuleParser.Parse("# comment\n\n"));
    }

    [Fact(DisplayName = "Parse_混合多表输出全部解析")]
    public void Parse_MultiTable_AllParsed()
    {
        // 模拟依次扫描 filter/nat/mangle 三张表后合并的输出
        var raw = """
Chain INPUT (policy ACCEPT)
target     prot opt source               destination
ACCEPT     tcp  --  0.0.0.0/0            0.0.0.0/0            tcp dpt:22

Chain PREROUTING (policy ACCEPT)
target     prot opt source               destination
DNAT       tcp  --  0.0.0.0/0            0.0.0.0/0            tcp dpt:443 to:192.168.1.10:443

Chain POSTROUTING (policy ACCEPT)
target     prot opt source               destination
SNAT       tcp  --  192.168.1.0/24       0.0.0.0/0            to:203.0.113.1
""";

        var rules = IptablesRuleParser.Parse(raw);

        Assert.Equal(3, rules.Count);

        // filter INPUT: SSH
        Assert.Equal("INPUT", rules[0].Chain);
        Assert.Equal("ACCEPT", rules[0].Action);

        // nat PREROUTING: HTTPS DNAT
        Assert.Equal("PREROUTING", rules[1].Chain);
        Assert.Equal("DNAT", rules[1].Action);
        Assert.Equal(443, rules[1].ExtPort);
        Assert.Equal("192.168.1.10", rules[1].IntIp);

        // nat POSTROUTING: SNAT
        Assert.Equal("POSTROUTING", rules[2].Chain);
        Assert.Equal("SNAT", rules[2].Action);
    }

    [Fact(DisplayName = "Parse_跳过表头行")]
    public void Parse_SkipsHeaderLines()
    {
        // iptables -L -n 输出格式（无 --line-numbers 时不输出 num 列）
        var raw = """
Chain INPUT (policy ACCEPT)
target     prot opt source               destination
ACCEPT     tcp  --  0.0.0.0/0            0.0.0.0/0            tcp dpt:80
""";

        var rules = IptablesRuleParser.Parse(raw);

        Assert.Single(rules);
        Assert.Equal("ACCEPT", rules[0].Action);
        Assert.Equal(80, rules[0].ExtPort);
    }
}
