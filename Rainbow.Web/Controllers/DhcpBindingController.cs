using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;

namespace Rainbow.Web.Controllers;

[ApiController]
[Route("api/dhcp-bindings")]
public class DhcpBindingController : ControllerBase
{
    [HttpGet] public ActionResult<IList<DhcpBinding>> GetBindings() => Ok(DhcpBinding.FindAllWithCache());

    [HttpPost] public ActionResult Add([FromBody] DhcpBinding binding) { binding.Insert(); return Ok(new { success = true }); }

    [HttpDelete("{id}")] public ActionResult Delete(Int32 id) { var e = DhcpBinding.FindById(id); if (e == null) return NotFound(); e.Delete(); return Ok(new { success = true }); }
}
