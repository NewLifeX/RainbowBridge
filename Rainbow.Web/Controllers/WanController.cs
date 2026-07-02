using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

[ApiController]
[Route("api/wan")]
public class WanController : ControllerBase
{
    private readonly WanManager _wanManager;
    private readonly MonitorCollector _monitor;

    public WanController(WanManager wanManager, MonitorCollector monitor)
    {
        _wanManager = wanManager;
        _monitor = monitor;
    }

    [HttpGet]
    public async Task<ActionResult> GetWanInterfaces()
    {
        var list = WanInterface.FindAllWithCache();
        var netStats = await _monitor.GetNetworkStatsAsync();
        var result = list.Select(wan =>
        {
            var stats = netStats.FirstOrDefault(n => n.InterfaceName == wan.Name);
            return new { wan.ID, wan.Name, wan.Kind, ip = wan.IP, gateway = wan.Gateway, wan.Weight, wan.RouteTable, wan.IsDefault, wan.Enable, rxSpeed = stats?.RxSpeed ?? wan.RxSpeed, txSpeed = stats?.TxSpeed ?? wan.TxSpeed };
        });
        return Ok(result);
    }

    [HttpPost]
    public ActionResult Add([FromBody] WanInterface wan) { wan.Insert(); return Ok(new { success = true, id = wan.ID }); }

    [HttpPut("{id}")]
    public ActionResult Update(Int32 id, [FromBody] WanInterface wan)
    {
        var entity = WanInterface.FindByID(id);
        if (entity == null) return NotFound();
        entity.Name = wan.Name; entity.Kind = wan.Kind; entity.IP = wan.IP; entity.Gateway = wan.Gateway; entity.Weight = wan.Weight; entity.Enable = wan.Enable;
        entity.Update();
        return Ok(new { success = true });
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(Int32 id) { var e = WanInterface.FindByID(id); if (e == null) return NotFound(); e.Delete(); return Ok(new { success = true }); }

    [HttpPost("routes")]
    public async Task<ActionResult> SetupRoutes() { var r = await _wanManager.SetupRoutingTablesAsync(); return Ok(new { success = r.Success, message = r.Success ? "路由表已配置" : r.Stderr }); }

    [HttpPost("balance")]
    public async Task<ActionResult> SetBalance([FromQuery] String mode = "roundrobin") { var r = await _wanManager.SetLoadBalanceModeAsync(mode); return Ok(new { success = r.Success }); }

    [HttpPost("failover/check")] public async Task<ActionResult> CheckFailover() { var r = await _wanManager.CheckFailoverAsync(); return Ok(new { success = r.Success }); }

    [HttpPost("failover/start")] public ActionResult StartFailover([FromQuery] Int32 interval = 10) { _wanManager.StartFailoverDetection(interval); return Ok(new { success = true }); }

    [HttpPost("failover/stop")] public ActionResult StopFailover() { _wanManager.StopFailoverDetection(); return Ok(new { success = true }); }
}
