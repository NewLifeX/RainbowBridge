using System;
using System.ComponentModel;
using Xunit;

namespace XUnitTest;

/// <summary>配置类基础测试</summary>
public class ConfigTests
{
    [Fact]
    [DisplayName("AppConfig 默认值正确")]
    public void AppConfig_DefaultValues()
    {
        var config = new Rainbow.AppConfig();

        Assert.True(config.Debug);
        Assert.Equal(8080, config.WebPort);
        Assert.Equal(5, config.MonitorInterval);
        Assert.Equal(30, config.ShellTimeout);
    }

    [Fact]
    [DisplayName("PppoeConfig 默认值正确")]
    public void PppoeConfig_DefaultValues()
    {
        var config = new Rainbow.PppoeConfig();

        Assert.True(config.AutoReconnect);
        Assert.Equal("eth0", config.InterfaceName);
        Assert.Equal(30, config.ReconnectDelay);
    }

    [Fact]
    [DisplayName("DhcpConfig 默认值正确")]
    public void DhcpConfig_DefaultValues()
    {
        var config = new Rainbow.DhcpConfig();

        Assert.Equal("192.168.1.0", config.Subnet);
        Assert.Equal("255.255.255.0", config.Netmask);
        Assert.Equal("192.168.1.100", config.RangeStart);
        Assert.Equal("192.168.1.200", config.RangeEnd);
        Assert.Equal(86400, config.LeaseTime);
    }

    [Fact]
    [DisplayName("DeviceLease 默认构造正确")]
    public void DeviceLease_DefaultConstruction()
    {
        var lease = new Rainbow.DeviceLease
        {
            MacAddress = "AA:BB:CC:DD:EE:FF",
            IpAddress = "192.168.1.100",
            HostName = "my-device",
            Alias = "孩子的平板"
        };

        Assert.Equal("AA:BB:CC:DD:EE:FF", lease.MacAddress);
        Assert.Equal("192.168.1.100", lease.IpAddress);
        Assert.Equal("孩子的平板", lease.Alias);
    }
}
