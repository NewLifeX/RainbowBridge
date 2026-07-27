using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

/// <summary>主机名富化服务单元测试</summary>
public class HostnameEnricherServiceTests
{
    // ── IsLanIp 局域网地址判断 ──

    [Fact(DisplayName = "Hostname_IsLanIp_10网段返回true")]
    public void IsLanIp_10Range()
    {
        Assert.True(HostnameEnricherService.IsLanIp("10.0.0.1"));
        Assert.True(HostnameEnricherService.IsLanIp("10.255.255.255"));
        Assert.True(HostnameEnricherService.IsLanIp("10.168.1.100"));
    }

    [Fact(DisplayName = "Hostname_IsLanIp_172.16-31网段返回true")]
    public void IsLanIp_172Range()
    {
        Assert.True(HostnameEnricherService.IsLanIp("172.16.0.1"));
        Assert.True(HostnameEnricherService.IsLanIp("172.31.255.255"));
        Assert.True(HostnameEnricherService.IsLanIp("172.20.1.100"));
        // 172.15 不是私有网段
        Assert.False(HostnameEnricherService.IsLanIp("172.15.0.1"));
        // 172.32 不是私有网段
        Assert.False(HostnameEnricherService.IsLanIp("172.32.0.1"));
    }

    [Fact(DisplayName = "Hostname_IsLanIp_192.168网段返回true")]
    public void IsLanIp_192168Range()
    {
        Assert.True(HostnameEnricherService.IsLanIp("192.168.0.1"));
        Assert.True(HostnameEnricherService.IsLanIp("192.168.255.255"));
        Assert.True(HostnameEnricherService.IsLanIp("192.168.1.100"));
    }

    [Fact(DisplayName = "Hostname_IsLanIp_公网地址返回false")]
    public void IsLanIp_PublicIp_ReturnsFalse()
    {
        Assert.False(HostnameEnricherService.IsLanIp("8.8.8.8"));
        Assert.False(HostnameEnricherService.IsLanIp("114.114.114.114"));
        Assert.False(HostnameEnricherService.IsLanIp("1.1.1.1"));
        Assert.False(HostnameEnricherService.IsLanIp("203.0.113.1"));
    }

    [Fact(DisplayName = "Hostname_IsLanIp_169.254链路本地返回false")]
    public void IsLanIp_LinkLocal_ReturnsFalse()
    {
        Assert.False(HostnameEnricherService.IsLanIp("169.254.1.1"));
        Assert.False(HostnameEnricherService.IsLanIp("169.254.255.255"));
    }

    [Fact(DisplayName = "Hostname_IsLanIp_空或无效IP返回false")]
    public void IsLanIp_InvalidIp_ReturnsFalse()
    {
        Assert.False(HostnameEnricherService.IsLanIp(""));
        Assert.False(HostnameEnricherService.IsLanIp(null));
        Assert.False(HostnameEnricherService.IsLanIp("not-an-ip"));
        Assert.False(HostnameEnricherService.IsLanIp("256.1.1.1"));
        Assert.False(HostnameEnricherService.IsLanIp("::1")); // IPv6 回环地址
    }
}
