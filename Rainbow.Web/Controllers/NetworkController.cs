using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>网络概览 API。提供跨平台的网卡/DHCP/DNS/路由/流量统一视图，Windows/Linux 通用</summary>
[ApiController]
[Route("api/network")]
public class NetworkController : ControllerBase
{
    private readonly NetworkOverviewService _overview;
    private readonly INetworkRouteManager _routeManager;
    private readonly MonitorCollector _monitor;
    private readonly INetworkInterfaceManager _interfaceManager;

    /// <summary>构造网络概览控制器</summary>
    public NetworkController(
        NetworkOverviewService overview,
        INetworkRouteManager routeManager,
        MonitorCollector monitor,
        INetworkInterfaceManager interfaceManager)
    {
        _overview = overview;
        _routeManager = routeManager;
        _monitor = monitor;
        _interfaceManager = interfaceManager;
    }

    /// <summary>获取网络概览（所有网口 + DHCP + DNS + 路由 + 流量一站式视图）</summary>
    /// <returns>网络概览数据</returns>
    [HttpGet("overview")]
    public async Task<ActionResult<NetworkOverview>> GetOverview()
    {
        var overview = await _overview.GetOverviewAsync();
        return Ok(overview);
    }

    /// <summary>获取网口列表（含角色分类 WAN/LAN、状态、IP、网关、DNS、DHCP、流量）</summary>
    /// <returns>网口详细信息列表</returns>
    [HttpGet("interfaces")]
    public async Task<ActionResult> GetInterfaces()
    {
        var overview = await _overview.GetOverviewAsync();
        return Ok(overview.Interfaces);
    }

    /// <summary>获取系统路由表</summary>
    /// <returns>路由条目列表</returns>
    [HttpGet("routes")]
    public async Task<ActionResult> GetRoutes()
    {
        var routes = await _routeManager.GetRoutesAsync();
        return Ok(routes);
    }

    /// <summary>获取各网口实时流量速率</summary>
    /// <returns>网口流量数据</returns>
    [HttpGet("traffic")]
    public async Task<ActionResult> GetTraffic()
    {
        var stats = await _monitor.GetNetworkStatsAsync();
        return Ok(stats.Where(s => s.InterfaceName != "lo"));
    }

    /// <summary>获取网口详细信息（支持指定名称）</summary>
    /// <param name="name">网口名，可选</param>
    /// <returns>网口详细信息</returns>
    [HttpGet("interfaces/{name}")]
    public async Task<ActionResult> GetInterface(String name)
    {
        if (name.IsNullOrEmpty())
            return BadRequest(new { error = "网口名不能为空" });

        var iface = await _interfaceManager.GetInterfaceAsync(name);
        if (iface == null)
            return NotFound(new { error = $"网口 {name} 不存在" });

        return Ok(iface);
    }
}
