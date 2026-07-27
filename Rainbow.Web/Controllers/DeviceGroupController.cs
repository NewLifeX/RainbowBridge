using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;

namespace Rainbow.Web.Controllers;

/// <summary>设备分组管理 API。管理树形分组结构，支持新增/编辑/删除</summary>
[ApiController]
[Route("api/device-groups")]
public class DeviceGroupController : ControllerBase
{
    /// <summary>获取所有分组列表（树形结构）</summary>
    /// <returns>分组列表</returns>
    [HttpGet] public ActionResult<IList<DeviceGroup>> GetGroups() => this.OkData(DeviceGroup.FindAll());

    /// <summary>新增分组</summary>
    /// <param name="group">分组信息</param>
    /// <returns>操作结果</returns>
    [HttpPost] public ActionResult Add([FromBody] DeviceGroup group) { group.Insert(); return Ok(new { success = true }); }

    /// <summary>更新分组</summary>
    /// <param name="id">分组编号</param>
    /// <param name="group">分组信息</param>
    /// <returns>操作结果</returns>
    [HttpPut("{id}")]
    public ActionResult Update(Int32 id, [FromBody] DeviceGroup group)
    {
        var entity = DeviceGroup.FindById(id);
        if (entity == null) return NotFound();
        entity.Name = group.Name; entity.Description = group.Description; entity.Icon = group.Icon; entity.ParentId = group.ParentId;
        entity.Update();
        return Ok(new { success = true });
    }

    /// <summary>删除分组</summary>
    /// <param name="id">分组编号</param>
    /// <returns>操作结果</returns>
    [HttpDelete("{id}")] public ActionResult Delete(Int32 id) { var e = DeviceGroup.FindById(id); if (e == null) return NotFound(); e.Delete(); return Ok(new { success = true }); }
}
