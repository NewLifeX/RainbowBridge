using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>WAN 管理 API</summary>
[ApiController]
[Route("api/wan")]
public class WanController : ControllerBase
{
    private readonly WanManager _wanManager;
    private readonly MonitorCollector _monitor;

    /// <summary>实例化</summary>
    public WanController(WanManager wanManager, MonitorCollector monitor)
    {
        _wanManager = wanManager;
        _monitor = monitor;
    }

    /// <summary>获取所有 WAN 口及其实时速率</summary>
    [HttpGet]
    public async Task<ActionResult> GetWanInterfaces()
    {
        var list = WanInterface.FindAllWithCache();
        var netStats = await _monitor.GetNetworkStatsAsync();

        var result = list.Select(wan =>
        {
            var stats = netStats.FirstOrDefault(n => n.InterfaceName == wan.Name);
            return new
            {
                wan.Id,
                wan.Name,
                wan.Type,
                ipv4 = wan.IPv4,
                ipv6 = wan.IPv6,
                wan.Gateway,
                wan.Weight,
                wan.RouteTable,
                wan.IsDefault,
                wan.IsEnabled,
                rxSpeed = stats?.RxSpeed ?? wan.RxSpeed,
                txSpeed = stats?.TxSpeed ?? wan.TxSpeed,
                totalRx = stats?.RxBytes ?? wan.TotalRx,
                totalTx = stats?.TxBytes ?? wan.TotalTx
            };
        });
        return Ok(result);
    }

    /// <summary>添加 WAN 口</summary>
    [HttpPost]
    public ActionResult Add([FromBody] WanInterface wan)
    {
        wan.Insert();
        return Ok(new { success = true, id = wan.Id });
    }

    /// <summary>更新 WAN 口</summary>
    [HttpPut("{id}")]
    public ActionResult Update(Int32 id, [FromBody] WanInterface wan)
    {
        var entity = WanInterface.FindById(id);
        if (entity == null) return NotFound();

        entity.Name = wan.Name;
        entity.Type = wan.Type;
        entity.IPv4 = wan.IPv4;
        entity.Gateway = wan.Gateway;
        entity.Weight = wan.Weight;
        entity.IsEnabled = wan.IsEnabled;
        entity.Update();

        return Ok(new { success = true });
    }

    /// <summary>删除 WAN 口</summary>
    [HttpDelete("{id}")]
    public ActionResult Delete(Int32 id)
    {
        var entity = WanInterface.FindById(id);
        if (entity == null) return NotFound();

        entity.Delete();
        return Ok(new { success = true });
    }
}
