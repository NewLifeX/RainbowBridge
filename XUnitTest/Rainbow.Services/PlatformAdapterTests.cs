using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

/// <summary>跨平台适配器基础测试。验证构造、平台检测、基础功能不抛异常</summary>
public class PlatformAdapterTests
{
    // ── Linux 适配器 ──

    [Fact(DisplayName = "DebianAdapter_构造_创建成功")]
    public void DebianAdapter_Constructor()
    {
        var adapter = new DebianAdapter();
        Assert.NotNull(adapter);
        Assert.Equal("Linux", adapter.Platform);
    }

    [Fact(DisplayName = "DebianAdapter_GetSystemInfo_不抛异常")]
    public void DebianAdapter_GetSystemInfo()
    {
        var adapter = new DebianAdapter();
        var info = adapter.GetSystemInfo();
        Assert.NotNull(info);
    }

    [Fact(DisplayName = "DebianAdapter_GetCapabilities_返回能力表")]
    public void DebianAdapter_GetCapabilities()
    {
        var adapter = new DebianAdapter();
        var caps = adapter.GetCapabilities();
        Assert.NotNull(caps);
    }

    [Fact(DisplayName = "DebianAdapter_GetCpuUsage_不抛异常返回有效范围")]
    public void DebianAdapter_GetCpuUsage_ReturnsValidRange()
    {
        var adapter = new DebianAdapter();
        var cpu = adapter.GetCpuUsage();
        // 非 Linux 环境返回 0，Linux 环境 0-100
        Assert.InRange(cpu, 0, 100);
    }

    [Fact(DisplayName = "DebianAdapter_GetMemoryUsage_不抛异常返回有效范围")]
    public void DebianAdapter_GetMemoryUsage_ReturnsValidRange()
    {
        var adapter = new DebianAdapter();
        var mem = adapter.GetMemoryUsage();
        Assert.InRange(mem, 0, 100);
    }

    [Fact(DisplayName = "DebianAdapter_GetDiskUsage_不抛异常返回有效范围")]
    public void DebianAdapter_GetDiskUsage_ReturnsValidRange()
    {
        var adapter = new DebianAdapter();
        var disk = adapter.GetDiskUsage();
        Assert.InRange(disk, 0, 100);
    }

    [Fact(DisplayName = "DebianAdapter_GetUptimeSeconds_不抛异常返回非负数")]
    public void DebianAdapter_GetUptimeSeconds_ReturnsNonNegative()
    {
        var adapter = new DebianAdapter();
        var uptime = adapter.GetUptimeSeconds();
        Assert.True(uptime >= 0, $"运行时间应为非负数，实际: {uptime}");
    }

    [Fact(DisplayName = "DebianAdapter_GetConnectionCount_不抛异常返回非负数")]
    public void DebianAdapter_GetConnectionCount_ReturnsNonNegative()
    {
        var adapter = new DebianAdapter();
        var conn = adapter.GetConnectionCount();
        Assert.True(conn >= 0, $"连接数应为非负数，实际: {conn}");
    }

    // ── Windows 适配器 ──

    [Fact(DisplayName = "WindowsAdapter_构造_创建成功")]
    public void WindowsAdapter_Constructor()
    {
        var adapter = new WindowsAdapter();
        Assert.NotNull(adapter);
    }

    [Fact(DisplayName = "WindowsAdapter_GetSystemInfo_不抛异常")]
    public void WindowsAdapter_GetSystemInfo()
    {
        var adapter = new WindowsAdapter();
        var info = adapter.GetSystemInfo();
        Assert.NotNull(info);
    }

    [Fact(DisplayName = "WindowsAdapter_GetCapabilities_返回能力表")]
    public void WindowsAdapter_GetCapabilities()
    {
        var adapter = new WindowsAdapter();
        var caps = adapter.GetCapabilities();
        Assert.NotNull(caps);
    }

    // ── macOS 适配器 ──

    [Fact(DisplayName = "MacAdapter_构造_创建成功")]
    public void MacAdapter_Constructor()
    {
        var adapter = new MacAdapter();
        Assert.NotNull(adapter);
        Assert.Equal("macOS", adapter.Platform);
    }

    [Fact(DisplayName = "MacAdapter_GetSystemInfo_不抛异常")]
    public void MacAdapter_GetSystemInfo()
    {
        var adapter = new MacAdapter();
        var info = adapter.GetSystemInfo();
        Assert.NotNull(info);
    }

    [Fact(DisplayName = "MacAdapter_GetCapabilities_返回能力表")]
    public void MacAdapter_GetCapabilities()
    {
        var adapter = new MacAdapter();
        var caps = adapter.GetCapabilities();
        Assert.NotNull(caps);
    }

    // ── 防火墙适配器 ──

    [Fact(DisplayName = "IptablesAdapter_构造_创建成功")]
    public void IptablesAdapter_Constructor()
    {
        var shell = new ShellExecutor();
        var adapter = new IptablesAdapter(shell);
        Assert.NotNull(adapter);
    }

    [Fact(DisplayName = "NftablesAdapter_构造_创建成功")]
    public void NftablesAdapter_Constructor()
    {
        var shell = new ShellExecutor();
        var adapter = new NftablesAdapter(shell);
        Assert.NotNull(adapter);
    }

    // ── DNS/DHCP 适配器 ──

    [Fact(DisplayName = "DnsmasqAdapter_构造_创建成功")]
    public void DnsmasqAdapter_Constructor()
    {
        var shell = new ShellExecutor();
        var adapter = new DnsmasqAdapter(shell);
        Assert.NotNull(adapter);
    }

    [Fact(DisplayName = "SystemdNetworkdAdapter_构造_创建成功")]
    public void SystemdNetworkdAdapter_Constructor()
    {
        var shell = new ShellExecutor();
        var adapter = new SystemdNetworkdAdapter(shell);
        Assert.NotNull(adapter);
    }

    [Fact(DisplayName = "Bind9Adapter_构造_创建成功")]
    public void Bind9Adapter_Constructor()
    {
        var shell = new ShellExecutor();
        var adapter = new Bind9Adapter(shell);
        Assert.NotNull(adapter);
    }

    // ── Windows 平台适配器 ──

    [Fact(DisplayName = "WindowsFirewallAdapter_构造_创建成功")]
    public void WindowsFirewallAdapter_Constructor()
    {
        var adapter = new WindowsFirewallAdapter();
        Assert.NotNull(adapter);
    }

    [Fact(DisplayName = "WindowsDhcpDnsAdapter_构造_创建成功")]
    public void WindowsDhcpDnsAdapter_Constructor()
    {
        var adapter = new WindowsDhcpDnsAdapter();
        Assert.NotNull(adapter);
    }
}
