using Rainbow;
using Xunit;

namespace XUnitTest.Rainbow;

/// <summary>DTO 模型单元测试</summary>
public class DtoModelsTests
{
    [Fact]
    [DisplayName("PppoeStatus_默认构造_所有属性为默认值")]
    public void PppoeStatus_DefaultConstructor_AllPropertiesDefault()
    {
        var status = new PppoeStatus();

        Assert.False(status.IsConnected);
        Assert.Equal("", status.PublicIp);
        Assert.Equal(0L, status.ConnectedSeconds);
        Assert.Equal("", status.LocalIp);
        Assert.Equal("", status.RemoteIp);
    }

    [Fact]
    [DisplayName("PppoeStatus_设置已连接状态_属性正确赋值")]
    public void PppoeStatus_ConnectedState_PropertiesAssigned()
    {
        var status = new PppoeStatus
        {
            IsConnected = true,
            PublicIp = "1.2.3.4",
            ConnectedSeconds = 3600,
            LocalIp = "10.0.0.1",
            RemoteIp = "10.0.0.2"
        };

        Assert.True(status.IsConnected);
        Assert.Equal("1.2.3.4", status.PublicIp);
        Assert.Equal(3600L, status.ConnectedSeconds);
        Assert.Equal("10.0.0.1", status.LocalIp);
        Assert.Equal("10.0.0.2", status.RemoteIp);
    }

    [Fact]
    [DisplayName("NetworkStats_默认构造_RxSpeed和TxSpeed为零")]
    public void NetworkStats_DefaultConstructor_SpeedsAreZero()
    {
        var stats = new NetworkStats();

        Assert.Equal("", stats.InterfaceName);
        Assert.Equal(0L, stats.RxBytes);
        Assert.Equal(0L, stats.TxBytes);
        Assert.Equal(0L, stats.RxSpeed);
        Assert.Equal(0L, stats.TxSpeed);
    }

    [Fact]
    [DisplayName("NetworkStats_设置接口流量_速率正确")]
    public void NetworkStats_SetTrafficData_SpeedsCorrect()
    {
        var stats = new NetworkStats
        {
            InterfaceName = "eth0",
            RxBytes = 1024000,
            TxBytes = 512000,
            RxSpeed = 102400,
            TxSpeed = 51200
        };

        Assert.Equal("eth0", stats.InterfaceName);
        Assert.Equal(1024000L, stats.RxBytes);
        Assert.Equal(512000L, stats.TxBytes);
        Assert.Equal(102400L, stats.RxSpeed);
        Assert.Equal(51200L, stats.TxSpeed);
    }

    [Fact]
    [DisplayName("SystemInfo_默认构造_CPU和连接数为零")]
    public void SystemInfo_DefaultConstructor_ResourceUsageIsZero()
    {
        var info = new SystemInfo();

        Assert.Equal(0.0, info.CpuUsage);
        Assert.Equal(0L, info.MemoryTotal);
        Assert.Equal(0L, info.MemoryUsed);
        Assert.Equal(0L, info.DiskTotal);
        Assert.Equal(0L, info.DiskUsed);
        Assert.Equal(0L, info.UptimeSeconds);
        Assert.Equal(0, info.ConnectionCount);
    }

    [Fact]
    [DisplayName("SystemInfo_设置系统资源_值正确保留")]
    public void SystemInfo_SetResourceValues_ValuesPreserved()
    {
        var info = new SystemInfo
        {
            CpuUsage = 45.5,
            MemoryTotal = 8_589_934_592,
            MemoryUsed = 4_294_967_296,
            DiskTotal = 256_000_000_000,
            DiskUsed = 128_000_000_000,
            UptimeSeconds = 86400,
            ConnectionCount = 150
        };

        Assert.Equal(45.5, info.CpuUsage);
        Assert.Equal(8_589_934_592L, info.MemoryTotal);
        Assert.Equal(4_294_967_296L, info.MemoryUsed);
        Assert.Equal(256_000_000_000L, info.DiskTotal);
        Assert.Equal(128_000_000_000L, info.DiskUsed);
        Assert.Equal(86400L, info.UptimeSeconds);
        Assert.Equal(150, info.ConnectionCount);
    }
}
