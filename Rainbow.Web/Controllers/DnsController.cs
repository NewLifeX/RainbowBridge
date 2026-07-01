using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;

namespace Rainbow.Web.Controllers;

/// <summary>DNS 规则 API</summary>
[ApiController]
[Route("api/dns")]
public class DnsController : ControllerBase
{
    /// <summary>获取所有 DNS 规则</summary>
    [HttpGet("rules")]
    public ActionResult<IList<DnsRule>> GetRules()
    {
        var list = DnsRule.FindAllWithCache();
        return Ok(list);
    }

    /// <summary>添加 DNS 规则</summary>
    [HttpPost("rules")]
    public ActionResult AddRule([FromBody] DnsRule rule)
    {
        rule.Insert();
        return Ok(new { success = true, id = rule.Id });
    }

    /// <summary>更新 DNS 规则</summary>
    [HttpPut("rules/{id}")]
    public ActionResult UpdateRule(Int32 id, [FromBody] DnsRule rule)
    {
        var entity = DnsRule.FindById(id);
        if (entity == null) return NotFound();

        entity.Domain = rule.Domain;
        entity.TargetIp = rule.TargetIp;
        entity.RuleType = rule.RuleType;
        entity.IsEnabled = rule.IsEnabled;
        entity.Update();

        return Ok(new { success = true });
    }

    /// <summary>删除 DNS 规则</summary>
    [HttpDelete("rules/{id}")]
    public ActionResult DeleteRule(Int32 id)
    {
        var rule = DnsRule.FindById(id);
        if (rule == null) return NotFound();

        rule.Delete();
        return Ok(new { success = true });
    }
}
