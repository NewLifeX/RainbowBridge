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

    /// <summary>实例化</summary>
    public WanController(WanManager wanManager)
    {
        _wanManager = wanManager;
    }

    /// <summary>获取所有 WAN 口</summary>
    [HttpGet]
    public ActionResult<IList<WanInterface>> GetWanInterfaces()
    {
        var list = WanInterface.FindAllWithCache();
        return Ok(list);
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
