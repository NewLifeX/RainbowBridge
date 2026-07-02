using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;

namespace Rainbow.Web.Controllers;

[ApiController]
[Route("api/dns")]
public class DnsController : ControllerBase
{
    [HttpGet("rules")] public ActionResult<IList<DnsRule>> GetRules() => Ok(DnsRule.FindAllWithCache());

    [HttpPost("rules")] public ActionResult AddRule([FromBody] DnsRule rule) { rule.Insert(); return Ok(new { success = true, id = rule.Id }); }

    [HttpPut("rules/{id}")]
    public ActionResult UpdateRule(Int32 id, [FromBody] DnsRule rule)
    {
        var entity = DnsRule.FindById(id);
        if (entity == null) return NotFound();
        entity.Domain = rule.Domain; entity.TargetIp = rule.TargetIp; entity.RuleKind = rule.RuleKind; entity.Enable = rule.Enable;
        entity.Update();
        return Ok(new { success = true });
    }

    [HttpDelete("rules/{id}")] public ActionResult DeleteRule(Int32 id) { var r = DnsRule.FindById(id); if (r == null) return NotFound(); r.Delete(); return Ok(new { success = true }); }
}
