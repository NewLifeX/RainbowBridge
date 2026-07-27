using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Entity;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>WAN 口管理 API。管理多 WAN 接口、路由表、负载均衡与故障切换</summary>
[ApiController]
[Route("api/wan")]
public class WanController : ControllerBase
{
    private readonly WanManager _wanManager;
    private readonly MonitorCollector _monitor;

    /// <summary>构造 WAN 口控制器</summary>
    /// <param name="wanManager">多 WAN 管理器</param>
    /// <param name="monitor">监控采集器（用于获取实时网口速率）</param>
    public WanController(WanManager wanManager, MonitorCollector monitor)
    {
        _wanManager = wanManager;
        _monitor = monitor;
    }

    /// <summary>获取所有 WAN 接口列表（含实时速率）。只读返回；仅当库中无记录时惰性扫描一次</summary>
    /// <returns>WAN 接口列表</returns>
    [HttpGet]
    public async Task<ActionResult> GetWanInterfaces()
    {
        // 只读返回，避免每次轮询 GET 都触发全量扫描+写库（前端仪表盘 5 秒轮询）。
        // 首次库中无记录时才惰性扫描一次；后续显式调用 POST /api/wan/scan 刷新。
        var list = WanInterface.FindAll();
        if (list.Count == 0)
            list = await _wanManager.ScanAndSyncAsync();

        var netStats = await _monitor.GetNetworkStatsAsync();
        var result = list.Select(wan =>
        {
            var stats = netStats.FirstOrDefault(n => n.InterfaceName == wan.Name);
            return new { wan.Id, wan.Name, displayName = wan.DisplayName, wan.Kind, ip = wan.IP, gateway = wan.Gateway, wan.Weight, wan.RouteTable, wan.IsDefault, wan.Enable, rxSpeed = stats?.RxSpeed ?? 0L, txSpeed = stats?.TxSpeed ?? 0L };
        });
        return this.OkData(result);
    }

    /// <summary>手动扫描物理网卡并同步到数据库（自动发现新网口、更新 IP、通过路由表识别默认 WAN）</summary>
    /// <returns>扫描结果，含同步后的网口数量</returns>
    [HttpPost("scan")]
    public async Task<ActionResult> Scan()
    {
        var list = await _wanManager.ScanAndSyncAsync();
        return Ok(new { success = true, count = list.Count });
    }

    /// <summary>新增 WAN 接口</summary>
    /// <param name="wan">WAN 接口信息</param>
    /// <returns>操作结果，含新增记录编号</returns>
    [HttpPost]
    public ActionResult Add([FromBody] WanInterface wan) { wan.Insert(); return Ok(new { success = true, id = wan.Id }); }

    /// <summary>更新 WAN 接口</summary>
    /// <param name="id">接口编号</param>
    /// <param name="wan">WAN 接口信息</param>
    /// <returns>操作结果</returns>
    [HttpPut("{id}")]
    public ActionResult Update(Int32 id, [FromBody] WanInterface wan)
    {
        var entity = WanInterface.FindById(id);
        if (entity == null) return NotFound();
        entity.Name = wan.Name; entity.DisplayName = wan.DisplayName; entity.Kind = wan.Kind; entity.IP = wan.IP; entity.Ip6 = wan.Ip6; entity.Netmask = wan.Netmask; entity.Gateway = wan.Gateway; entity.Weight = wan.Weight; entity.RouteTable = wan.RouteTable; entity.IsDefault = wan.IsDefault; entity.Enable = wan.Enable;
        entity.Update();
        return Ok(new { success = true });
    }

    /// <summary>删除 WAN 接口</summary>
    /// <param name="id">接口编号</param>
    /// <returns>操作结果</returns>
    [HttpDelete("{id}")]
    public ActionResult Delete(Int32 id) { var e = WanInterface.FindById(id); if (e == null) return NotFound(); e.Delete(); return Ok(new { success = true }); }

    /// <summary>配置多路由表</summary>
    /// <returns>操作结果</returns>
    [HttpPost("routes")]
    public async Task<ActionResult> SetupRoutes() { var r = await _wanManager.SetupRoutingTablesAsync(); return Ok(new { success = r.Success, message = r.Success ? "路由表已配置" : r.Stderr }); }

    /// <summary>设置负载均衡模式</summary>
    /// <param name="mode">负载均衡模式：roundrobin/weight/srchash</param>
    /// <returns>操作结果</returns>
    [HttpPost("balance")]
    public async Task<ActionResult> SetBalance([FromQuery] String mode = "roundrobin") { var r = await _wanManager.SetLoadBalanceModeAsync(mode); return Ok(new { success = r.Success }); }

    /// <summary>手动触发故障检测</summary>
    /// <returns>检测结果</returns>
    [HttpPost("failover/check")] public async Task<ActionResult> CheckFailover() { var r = await _wanManager.CheckFailoverAsync(); return Ok(new { success = r.Success }); }

    /// <summary>启动故障自动检测</summary>
    /// <param name="interval">检测间隔（秒），默认 10 秒</param>
    /// <returns>操作结果</returns>
    [HttpPost("failover/start")] public ActionResult StartFailover([FromQuery] Int32 interval = 10) { _wanManager.StartFailoverDetection(interval); return Ok(new { success = true }); }

    /// <summary>停止故障自动检测</summary>
    /// <returns>操作结果</returns>
    [HttpPost("failover/stop")] public ActionResult StopFailover() { _wanManager.StopFailoverDetection(); return Ok(new { success = true }); }
}
