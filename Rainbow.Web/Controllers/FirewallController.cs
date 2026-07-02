using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

[ApiController]
[Route("api/firewall")]
public class FirewallController : ControllerBase
{
    private readonly FirewallManager _firewall;

    public FirewallController(FirewallManager firewall) { _firewall = firewall; }

    [HttpGet("rules")] public ActionResult<IList<FirewallRule>> GetRules() => Ok(FirewallRule.FindAllWithCache());

    [HttpPost("rules")] public ActionResult AddRule([FromBody] FirewallRule rule) { rule.Insert(); return Ok(new { success = true }); }

    [HttpDelete("rules/{id}")] public ActionResult DeleteRule(Int32 id) { var r = FirewallRule.FindById(id); if (r == null) return NotFound(); r.Delete(); return Ok(new { success = true }); }

    [HttpPost("save")] public async Task<ActionResult> SaveRules() { var r = await _firewall.SaveRulesAsync(); return Ok(new { success = r.Success }); }

    [HttpPost("schedule/{id}")]
    public ActionResult SetSchedule(Int32 id, [FromBody] ScheduleDto dto)
    {
        var rule = FirewallRule.FindById(id);
        if (rule == null) return NotFound(new { error = "规则不存在" });
        _firewall.SetSchedule(id, dto.StartTime, dto.EndTime, dto.WeekDays);
        return Ok(new { success = true });
    }

    [HttpGet("schedules")]
    public ActionResult GetSchedules() => Ok(_firewall.GetSchedules().Select(kv => new { ruleId = kv.Key, startTime = kv.Value.StartTime, endTime = kv.Value.EndTime, weekDays = kv.Value.WeekDays }));
}

public class ScheduleDto { public String StartTime { get; set; } = ""; public String EndTime { get; set; } = ""; public Int32 WeekDays { get; set; } = 127; }
