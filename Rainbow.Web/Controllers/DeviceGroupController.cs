using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;

namespace Rainbow.Web.Controllers;

/// <summary>设备分组 API</summary>
[ApiController]
[Route("api/device-groups")]
public class DeviceGroupController : ControllerBase
{
    /// <summary>获取所有分组</summary>
    [HttpGet]
    public ActionResult<IList<DeviceGroup>> GetGroups()
    {
        var list = DeviceGroup.FindAllWithCache();
        return Ok(list);
    }

    /// <summary>添加分组</summary>
    [HttpPost]
    public ActionResult Add([FromBody] DeviceGroup group)
    {
        group.Insert();
        return Ok(new { success = true, id = group.Id });
    }

    /// <summary>更新分组</summary>
    [HttpPut("{id}")]
    public ActionResult Update(Int32 id, [FromBody] DeviceGroup group)
    {
        var entity = DeviceGroup.FindById(id);
        if (entity == null) return NotFound();
        entity.Name = group.Name;
        entity.Description = group.Description;
        entity.Icon = group.Icon;
        entity.ParentId = group.ParentId;
        entity.Update();
        return Ok(new { success = true });
    }

    /// <summary>删除分组</summary>
    [HttpDelete("{id}")]
    public ActionResult Delete(Int32 id)
    {
        var entity = DeviceGroup.FindById(id);
        if (entity == null) return NotFound();
        entity.Delete();
        return Ok(new { success = true });
    }
}
