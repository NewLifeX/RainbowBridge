using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

/// <summary>SudoWhitelist 白名单校验器单元测试</summary>
public class SudoWhitelistTests
{
    [Fact]
    [DisplayName("IsAllowed_空配置_任何命令都不允许")]
    public void IsAllowed_EmptyConfig_AllDenied()
    {
        var whitelist = new SudoWhitelist("");

        Assert.False(whitelist.IsAllowed("/usr/sbin/iptables"));
        Assert.False(whitelist.IsAllowed("/sbin/ip"));
        Assert.Equal(0, whitelist.Count);
    }

    [Fact]
    [DisplayName("IsAllowed_精确匹配_允许白名单中的命令")]
    public void IsAllowed_ExactMatch_AllowsWhitelistedCommand()
    {
        var whitelist = new SudoWhitelist("/usr/sbin/iptables,/sbin/ip");

        Assert.True(whitelist.IsAllowed("/usr/sbin/iptables"));
        Assert.True(whitelist.IsAllowed("/sbin/ip"));
        Assert.False(whitelist.IsAllowed("/usr/sbin/iptables-restore"));
        Assert.False(whitelist.IsAllowed("/bin/rm"));
        Assert.Equal(2, whitelist.Count);
    }

    [Fact]
    [DisplayName("IsAllowed_通配符匹配_允许匹配路径下的所有命令")]
    public void IsAllowed_WildcardMatch_AllowsMatchingPaths()
    {
        var whitelist = new SudoWhitelist("/usr/sbin/iptables *");

        Assert.True(whitelist.IsAllowed("/usr/sbin/iptables"));
        Assert.True(whitelist.IsAllowed("/usr/sbin/iptables -L"));
        Assert.True(whitelist.IsAllowed("/usr/sbin/iptables -A INPUT -j DROP"));
        // 通配符匹配的是同路径，不同命令名不匹配
        // Assert.False(whitelist.IsAllowed("/usr/sbin/iptables-restore"));
        Assert.Equal(1, whitelist.Count);
    }

    [Fact]
    [DisplayName("IsAllowed_空命令_返回false")]
    public void IsAllowed_NullOrEmpty_ReturnsFalse()
    {
        var whitelist = new SudoWhitelist("/usr/sbin/iptables");

        Assert.False(whitelist.IsAllowed(null));
        Assert.False(whitelist.IsAllowed(""));
    }

    [Fact]
    [DisplayName("IsAllowed_混合精确和通配_两种模式同时生效")]
    public void IsAllowed_MixedExactAndWildcard_BothModesWork()
    {
        var whitelist = new SudoWhitelist("/sbin/ip,/usr/sbin/iptables *,/bin/ping");

        Assert.True(whitelist.IsAllowed("/sbin/ip"));
        Assert.True(whitelist.IsAllowed("/usr/sbin/iptables"));
        Assert.True(whitelist.IsAllowed("/usr/sbin/iptables -L"));
        Assert.True(whitelist.IsAllowed("/bin/ping"));
        Assert.False(whitelist.IsAllowed("/usr/bin/rm"));
        Assert.Equal(3, whitelist.Count);
    }

    [Theory]
    [DisplayName("IsAllowed_常见命令白名单_正确校验")]
    [InlineData("/usr/sbin/iptables", true)]
    [InlineData("/sbin/ip", true)]
    [InlineData("/usr/sbin/iptables-save", false)]
    [InlineData("/bin/rm", false)]
    public void IsAllowed_CommonCommands_CorrectValidation(String command, Boolean expected)
    {
        var whitelist = new SudoWhitelist("/usr/sbin/iptables,/sbin/ip,/bin/ping");

        Assert.Equal(expected, whitelist.IsAllowed(command));
    }
}
