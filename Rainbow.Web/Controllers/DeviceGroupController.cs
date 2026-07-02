using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;

namespace Rainbow.Web.Controllers;

[ApiController]
[Route("api/device-groups")]
public class DeviceGroupController : ControllerBase
{
    [HttpGet] public ActionResult<IList<DeviceGroup>> GetGroups() => Ok(DeviceGroup.FindAllWithCache());

    [HttpPost] public ActionResult Add([FromBody] DeviceGroup group) { group.Insert(); return Ok(new { success = true }); }

    [HttpPut("{id}")]
    public ActionResult Update(Int32 id, [FromBody] DeviceGroup group)
    {
        var entity = DeviceGroup.FindByID(id);
        if (entity == null) return NotFound();
        entity.Name = group.Name; entity.Description = group.Description; entity.Icon = group.Icon; entity.ParentID = group.ParentID;
        entity.Update();
        return Ok(new { success = true });
    }

    [HttpDelete("{id}")] public ActionResult Delete(Int32 id) { var e = DeviceGroup.FindByID(id); if (e == null) return NotFound(); e.Delete(); return Ok(new { success = true }); }
}
