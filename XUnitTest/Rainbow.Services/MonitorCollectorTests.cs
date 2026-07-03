using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class MonitorCollectorTests
{
    [Fact(DisplayName = "MonitorCollector_构造_成功创建")]
    public void Constructor_Success()
    {
        var monitor = new MonitorCollector(AdapterFactory.Create());
        Assert.NotNull(monitor);
    }

    [Fact(DisplayName = "MonitorCollector_GetCpuUsage_返回数值")]
    public void GetCpuUsage_ReturnsNumber()
    {
        var monitor = new MonitorCollector(AdapterFactory.Create());
        var cpu = monitor.GetCpuUsage();

        Assert.True(cpu >= 0);
        Assert.True(cpu <= 100);
    }

    [Fact(DisplayName = "MonitorCollector_GetMemoryUsage_返回数值")]
    public void GetMemoryUsage_ReturnsNumber()
    {
        var monitor = new MonitorCollector(AdapterFactory.Create());
        var mem = monitor.GetMemoryUsage();

        Assert.True(mem >= 0);
        Assert.True(mem <= 100);
    }

    [Fact(DisplayName = "MonitorCollector_GetDiskUsage_返回数值")]
    public void GetDiskUsage_ReturnsNumber()
    {
        var monitor = new MonitorCollector(AdapterFactory.Create());
        var disk = monitor.GetDiskUsage();

        Assert.True(disk >= 0);
        Assert.True(disk <= 100);
    }

    [Fact(DisplayName = "MonitorCollector_GetSystemInfo_返回含关键字段")]
    public void GetSystemInfo_ReturnsWithFields()
    {
        var monitor = new MonitorCollector(AdapterFactory.Create());
        var info = monitor.GetSystemInfo();

        Assert.NotNull(info);
        Assert.True(info.CpuUsage >= 0);
        Assert.True(info.UptimeSeconds >= 0);
    }

    [Fact(DisplayName = "MonitorCollector_GetNetworkStatsAsync_返回列表")]
    public async Task GetNetworkStatsAsync_ReturnsList()
    {
        var monitor = new MonitorCollector(AdapterFactory.Create());
        var stats = await monitor.GetNetworkStatsAsync();

        Assert.NotNull(stats);
    }

    [Fact(DisplayName = "MonitorCollector_GetUptimeSeconds_返回非负数")]
    public void GetUptimeSeconds_ReturnsNonNegative()
    {
        var monitor = new MonitorCollector(AdapterFactory.Create());
        var uptime = monitor.GetUptimeSeconds();

        Assert.True(uptime >= 0);
    }

    [Fact(DisplayName = "MonitorCollector_GetConnectionCount_返回非负数")]
    public void GetConnectionCount_ReturnsNonNegative()
    {
        var monitor = new MonitorCollector(AdapterFactory.Create());
        var count = monitor.GetConnectionCount();

        Assert.True(count >= 0);
    }
}
