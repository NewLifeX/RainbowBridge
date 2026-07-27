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
    /// <param name="scope">显示范围。auto=智能过滤，all=全部，physical=仅物理</param>
    /// <returns>网络概览数据</returns>
    [HttpGet("overview")]
    public async Task<ActionResult<NetworkOverview>> GetOverview([FromQuery] String scope = "auto")
    {
        var overview = await _overview.GetOverviewAsync(scope);
        return Ok(overview);
    }

    /// <summary>获取网口列表（含角色分类 WAN/LAN、状态、IP、网关、DNS、DHCP、流量）</summary>
    /// <param name="scope">显示范围。auto=智能过滤，all=全部，physical=仅物理</param>
    /// <returns>网口详细信息列表</returns>
    [HttpGet("interfaces")]
    public async Task<ActionResult> GetInterfaces([FromQuery] String scope = "auto")
    {
        var overview = await _overview.GetOverviewAsync(scope);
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
    /// <param name="scope">显示范围。auto=智能过滤，all=全部，physical=仅物理</param>
    /// <returns>网口流量数据</returns>
    [HttpGet("traffic")]
    public async Task<ActionResult> GetTraffic([FromQuery] String scope = "auto")
    {
        var stats = await _monitor.GetNetworkStatsAsync();

        // auto 模式过滤掉非物理、无 IP、无流量的虚拟接口
        if (scope != "all")
        {
            // 获取物理网口列表作为过滤依据
            var interfaces = await _interfaceManager.GetInterfacesAsync();
            var nameSet = new System.Collections.Generic.HashSet<String>(System.StringComparer.OrdinalIgnoreCase);
            foreach (var iface in interfaces)
            {
                var include = iface.IsPhysical ||
                    iface.IPv4Addresses.Count > 0 ||
                    (iface.RxBytes > 0 || iface.TxBytes > 0);
                if (include) nameSet.Add(iface.Name);
            }
            stats = stats.Where(s => nameSet.Contains(s.InterfaceName)).ToList();
        }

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
