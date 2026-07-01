using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;

namespace Rainbow.Web.Controllers;

/// <summary>DHCP 静态绑定 API</summary>
[ApiController]
[Route("api/dhcp-bindings")]
public class DhcpBindingController : ControllerBase
{
    /// <summary>获取所有绑定</summary>
    [HttpGet]
    public ActionResult<IList<DhcpBinding>> GetBindings()
    {
        var list = DhcpBinding.FindAllWithCache();
        return Ok(list);
    }

    /// <summary>添加绑定</summary>
    [HttpPost]
    public ActionResult Add([FromBody] DhcpBinding binding)
    {
        binding.Insert();
        return Ok(new { success = true, id = binding.Id });
    }

    /// <summary>删除绑定</summary>
    [HttpDelete("{id}")]
    public ActionResult Delete(Int32 id)
    {
        var entity = DhcpBinding.FindById(id);
        if (entity == null) return NotFound();
        entity.Delete();
        return Ok(new { success = true });
    }
}
