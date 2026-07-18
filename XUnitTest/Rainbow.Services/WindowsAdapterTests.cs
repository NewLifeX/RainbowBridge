using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

/// <summary>Windows 平台适配器测试。仅在 Windows 系统上运行</summary>
[Trait("Category", "WindowsAdapter")]
public class WindowsAdapterTests
{
    // ── WindowsAdapter 系统信息采集 ──

    [WindowsOnlyFact(DisplayName = "CROSS-5a: WindowsAdapter_GetCpuUsage_返回数值")]
    public void WindowsAdapter_GetCpuUsage()
    {
        var adapter = new WindowsAdapter();
        var cpu = adapter.GetCpuUsage();
        Assert.InRange(cpu, 0, 100);
    }

    [WindowsOnlyFact(DisplayName = "CROSS-5b: WindowsAdapter_GetMemoryUsed_返回正值")]
    public void WindowsAdapter_GetMemoryUsed()
    {
        var adapter = new WindowsAdapter();
        var mem = adapter.GetMemoryUsed();
        Assert.True(mem > 0);
    }

    [WindowsOnlyFact(DisplayName = "CROSS-5b: WindowsAdapter_GetMemoryTotal_返回正值")]
    public void WindowsAdapter_GetMemoryTotal()
    {
        var adapter = new WindowsAdapter();
        var total = adapter.GetMemoryTotal();
        Assert.True(total > 0);
        Assert.True(total > adapter.GetMemoryUsed());
    }

    [WindowsOnlyFact(DisplayName = "CROSS-5c: WindowsAdapter_GetDiskUsage_返回数值")]
    public void WindowsAdapter_GetDiskUsage()
    {
        var adapter = new WindowsAdapter();
        var disk = adapter.GetDiskUsage();
        Assert.InRange(disk, 0, 100);
    }

    [WindowsOnlyFact(DisplayName = "CROSS-5d: WindowsAdapter_GetConnectionCount_返回非负数")]
    public void WindowsAdapter_GetConnectionCount()
    {
        var adapter = new WindowsAdapter();
        var count = adapter.GetConnectionCount();
        Assert.True(count >= 0);
    }

    [WindowsOnlyFact(DisplayName = "CROSS-5e: WindowsAdapter_GetCapabilities_返回能力表")]
    public void WindowsAdapter_GetCapabilities()
    {
        var adapter = new WindowsAdapter();
        var caps = adapter.GetCapabilities();
        Assert.NotNull(caps);
        Assert.True(caps.ContainsKey("dhcp"));
        Assert.True(caps.ContainsKey("pppoe"));
        Assert.True(caps.ContainsKey("iptables"));
    }

    [WindowsOnlyFact(DisplayName = "CROSS-5a: WindowsAdapter_GetSystemInfo_返回完整信息")]
    public void WindowsAdapter_GetSystemInfo()
    {
        var adapter = new WindowsAdapter();
        var info = adapter.GetSystemInfo();
        Assert.NotNull(info);
        Assert.InRange(info.CpuUsage, 0, 100);
        Assert.True(info.MemoryTotal > 0);
        Assert.True(info.UptimeSeconds > 0);
    }

    // ── WindowsNetworkInterfaceManager 网口采集 ──

    [WindowsOnlyFact(DisplayName = "CROSS-5f: WindowsNetworkInterfaceManager_GetInterfacesAsync_返回网口列表")]
    public async Task WindowsNetworkInterfaceManager_GetInterfacesAsync()
    {
        var mgr = new WindowsNetworkInterfaceManager();
        var list = await mgr.GetInterfacesAsync();
        Assert.NotNull(list);
        Assert.NotEmpty(list);
        Assert.Contains(list, i => !String.IsNullOrEmpty(i.Name));
    }

    [WindowsOnlyFact(DisplayName = "CROSS-5g: WindowsNetworkInterfaceManager_网口含状态和速率")]
    public async Task WindowsNetworkInterfaceManager_InterfaceHasStatus()
    {
        var mgr = new WindowsNetworkInterfaceManager();
        var list = await mgr.GetInterfacesAsync();
        foreach (var item in list)
        {
            Assert.NotNull(item.Status);
            Assert.True(item.Speed >= 0);
            Assert.NotNull(item.Mac);
        }
    }

    // ── WindowsRouteManager 路由表 ──

    [WindowsOnlyFact(DisplayName = "CROSS-5m: WindowsRouteManager_GetRoutesAsync_返回路由表")]
    public async Task WindowsRouteManager_GetRoutesAsync()
    {
        var mgr = new WindowsRouteManager();
        var routes = await mgr.GetRoutesAsync();
        Assert.NotNull(routes);
        Assert.NotEmpty(routes);
    }

    [WindowsOnlyFact(DisplayName = "CROSS-5n: WindowsRouteManager_默认路由存在")]
    public async Task WindowsRouteManager_DefaultRouteExists()
    {
        var mgr = new WindowsRouteManager();
        var routes = await mgr.GetRoutesAsync();
        var defaultRoute = routes.FirstOrDefault(r => r.IsDefault);
        Assert.NotNull(defaultRoute);
        Assert.False(String.IsNullOrEmpty(defaultRoute.Gateway));
    }

    // ── WindowsDnsConfig DNS 配置 ──

    [WindowsOnlyFact(DisplayName = "CROSS-5q: WindowsDnsConfig_获取当前DNS")]
    public async Task WindowsDnsConfig_GetDnsServers()
    {
        var config = new WindowsDnsConfig();
        var dns = await config.GetDnsServersAsync("以太网");
        // 不管返回什么，不应该抛异常
        Assert.NotNull(dns);
    }

    // ── WindowsArpScanner ARP 表 ──

    [WindowsOnlyFact(DisplayName = "CROSS-5t: WindowsArpScanner_GetArpTableAsync_返回ARP表")]
    public async Task WindowsArpScanner_GetArpTableAsync()
    {
        var scanner = new WindowsArpScanner();
        var entries = await scanner.GetArpTableAsync();
        Assert.NotNull(entries);
        // ARP 表通常至少含网关条目
        Assert.NotEmpty(entries);
    }

    [WindowsOnlyFact(DisplayName = "CROSS-5t: WindowsArpScanner_ARP条目含IP和MAC")]
    public async Task WindowsArpScanner_ArpEntryHasIpAndMac()
    {
        var scanner = new WindowsArpScanner();
        var entries = await scanner.GetArpTableAsync();
        foreach (var entry in entries)
        {
            Assert.False(String.IsNullOrEmpty(entry.Ip));
            Assert.False(String.IsNullOrEmpty(entry.Mac));
            Assert.NotEqual("00:00:00:00:00:00", entry.Mac);
        }
    }

    // ── WindowsFirewallAdapter 防火墙 ──

    [WindowsOnlyFact(DisplayName = "CROSS-5i: WindowsFirewallAdapter_Name_返回windows-fw")]
    public void WindowsFirewallAdapter_Name()
    {
        var adapter = new WindowsFirewallAdapter();
        Assert.Equal("windows-fw", adapter.Name);
    }

    [WindowsOnlyFact(DisplayName = "CROSS-5i: WindowsFirewallAdapter_ListRulesAsync_返回规则列表")]
    public async Task WindowsFirewallAdapter_ListRulesAsync()
    {
        var adapter = new WindowsFirewallAdapter();
        var rules = await adapter.ListRulesAsync();
        Assert.NotNull(rules);
        Assert.NotEmpty(rules);
    }

    // ── WindowsDhcpDnsAdapter DHCP/DNS ──

    [WindowsOnlyFact(DisplayName = "CROSS-5p: WindowsDhcpDnsAdapter_Name_返回windows-dhcp")]
    public void WindowsDhcpDnsAdapter_Name()
    {
        var adapter = new WindowsDhcpDnsAdapter();
        Assert.Equal("windows-dhcp", adapter.Name);
    }

    [WindowsOnlyFact(DisplayName = "CROSS-5p: WindowsDhcpDnsAdapter_GetStatusAsync_不抛异常")]
    public async Task WindowsDhcpDnsAdapter_GetStatusAsync()
    {
        var adapter = new WindowsDhcpDnsAdapter();
        var status = await adapter.GetStatusAsync();
        Assert.NotNull(status);
    }

    // ── WindowsNetworkStatProvider 流量统计 ──

    [WindowsOnlyFact(DisplayName = "CROSS-5r: WindowsNetworkStatProvider_GetInterfaceStatsAsync_返回统计")]
    public async Task WindowsNetworkStatProvider_GetInterfaceStatsAsync()
    {
        var provider = new WindowsNetworkStatProvider();
        var stats = await provider.GetInterfaceStatsAsync();
        Assert.NotNull(stats);
        // 至少有一个活动的网口
        if (stats.Count > 0)
        {
            var first = stats[0];
            Assert.False(String.IsNullOrEmpty(first.Name));
        }
    }

    // ── WindowsPortProxyManager 端口映射 ──

    [Fact(DisplayName = "CROSS-5j: WindowsPortProxyManager_ListPortForwardsAsync_不抛异常")]
    public async Task WindowsPortProxyManager_ListPortForwardsAsync()
    {
        var mgr = new WindowsPortProxyManager();
        var list = await mgr.ListPortForwardsAsync();
        Assert.NotNull(list);
    }

    // ── WindowsPppManager PPPoE ──

    [WindowsOnlyFact(DisplayName = "CROSS-5v: WindowsPppManager_构造_创建成功")]
    public void WindowsPppManager_Constructor()
    {
        var mgr = new WindowsPppManager();
        Assert.NotNull(mgr);
    }
}
