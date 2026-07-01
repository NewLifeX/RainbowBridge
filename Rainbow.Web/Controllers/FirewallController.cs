using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>防火墙 API</summary>
[ApiController]
[Route("api/firewall")]
public class FirewallController : ControllerBase
{
    private readonly FirewallManager _firewall;

    /// <summary>实例化</summary>
    public FirewallController(FirewallManager firewall)
    {
        _firewall = firewall;
    }

    /// <summary>获取所有防火墙规则</summary>
    [HttpGet("rules")]
    public ActionResult<IList<FirewallRule>> GetRules()
    {
        var list = FirewallRule.FindAllWithCache();
        return Ok(list);
    }

    /// <summary>添加防火墙规则</summary>
    [HttpPost("rules")]
    public ActionResult AddRule([FromBody] FirewallRule rule)
    {
        rule.Insert();
        return Ok(new { success = true, id = rule.Id });
    }

    /// <summary>删除防火墙规则</summary>
    [HttpDelete("rules/{id}")]
    public ActionResult DeleteRule(Int32 id)
    {
        var rule = FirewallRule.FindById(id);
        if (rule == null) return NotFound();

        rule.Delete();
        return Ok(new { success = true });
    }

    /// <summary>持久化规则</summary>
    [HttpPost("save")]
    public async Task<ActionResult> SaveRules()
    {
        var result = await _firewall.SaveRulesAsync();
        return Ok(new { success = result.Success, message = result.Success ? "已持久化" : result.Stderr });
    }
}
