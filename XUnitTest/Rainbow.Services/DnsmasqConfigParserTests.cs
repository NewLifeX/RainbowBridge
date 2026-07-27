using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class DnsmasqConfigParserTests
{
    [Fact(DisplayName = "ParsePools_解析dhcp-range含接口名")]
    public void ParsePools_WithInterface()
    {
        var config = "dhcp-range=eth0,192.168.1.100,192.168.1.200,255.255.255.0,86400s\n";
        var pools = DnsmasqConfigParser.ParsePools(config);

        Assert.Single(pools);
        Assert.Equal("eth0", pools[0].Interface);
        Assert.Equal("192.168.1.100", pools[0].RangeStart);
        Assert.Equal("192.168.1.200", pools[0].RangeEnd);
        Assert.Equal("255.255.255.0", pools[0].Netmask);
        Assert.Equal(86400, pools[0].LeaseTime);
    }

    [Fact(DisplayName = "ParsePools_解析dhcp-range无接口名")]
    public void ParsePools_WithoutInterface()
    {
        var config = "dhcp-range=192.168.1.100,192.168.1.200,12h\n";
        var pools = DnsmasqConfigParser.ParsePools(config);

        Assert.Single(pools);
        Assert.Equal("", pools[0].Interface);
        Assert.Equal(43200, pools[0].LeaseTime);
    }

    [Fact(DisplayName = "ParsePools_解析tag格式")]
    public void ParsePools_WithTag()
    {
        var config = "dhcp-range=tag:!authorized,192.168.1.100,192.168.1.200,255.255.255.0,86400s\n";
        var pools = DnsmasqConfigParser.ParsePools(config);

        Assert.Single(pools);
        Assert.Equal("", pools[0].Interface);
        Assert.Equal("192.168.1.100", pools[0].RangeStart);
    }

    [Fact(DisplayName = "ParsePools_忽略注释和空行")]
    public void ParsePools_IgnoresComments()
    {
        var config = "# \u8fd9\u662f\u4e00\u6761\u6ce8\u91ca\n\ndhcp-range=eth0,10.0.0.2,10.0.0.254\n";
        var pools = DnsmasqConfigParser.ParsePools(config);

        Assert.Single(pools);
        Assert.Equal("eth0", pools[0].Interface);
    }

    [Fact(DisplayName = "ParsePools_空配置返回空列表")]
    public void ParsePools_EmptyConfig()
    {
        Assert.Empty(DnsmasqConfigParser.ParsePools(""));
    }

    [Fact(DisplayName = "ParseBindings_解析dhcp-host含授权标签")]
    public void ParseBindings_WithAuth()
    {
        var config = "dhcp-host=AA:BB:CC:DD:EE:FF,192.168.1.100,my-pc,set:authorized\n";
        var bindings = DnsmasqConfigParser.ParseBindings(config);

        Assert.Single(bindings);
        Assert.Equal("AA:BB:CC:DD:EE:FF", bindings[0].Mac);
        Assert.Equal("192.168.1.100", bindings[0].Ip);
        Assert.Equal("my-pc", bindings[0].Hostname);
        Assert.True(bindings[0].IsAuthorized);
    }

    [Fact(DisplayName = "ParseBindings_解析dhcp-host无授权")]
    public void ParseBindings_WithoutAuth()
    {
        var config = "dhcp-host=11:22:33:44:55:66,10.0.0.50\n";
        var bindings = DnsmasqConfigParser.ParseBindings(config);

        Assert.Single(bindings);
        Assert.Equal("11:22:33:44:55:66", bindings[0].Mac);
        Assert.Equal("10.0.0.50", bindings[0].Ip);
        Assert.False(bindings[0].IsAuthorized);
    }

    [Fact(DisplayName = "ParseBindings_无效MAC跳过")]
    public void ParseBindings_InvalidMac()
    {
        var config = "dhcp-host=invalid-mac,192.168.1.1\ndhcp-host=AA:BB:CC:DD:EE:FF,10.0.0.1\n";
        var bindings = DnsmasqConfigParser.ParseBindings(config);

        Assert.Single(bindings);
    }

    [Fact(DisplayName = "ParseBindings_忽略非dhcp-host行")]
    public void ParseBindings_IgnoresOtherLines()
    {
        var config = "server=8.8.8.8\ndhcp-host=AA:BB:CC:DD:EE:FF,192.168.1.100\naddress=/example.com/0.0.0.0\n";
        var bindings = DnsmasqConfigParser.ParseBindings(config);

        Assert.Single(bindings);
    }
}
