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

    /// <summary>设置规则生效时段</summary>
    [HttpPost("schedule/{id}")]
    public ActionResult SetSchedule(Int32 id, [FromBody] ScheduleDto dto)
    {
        var rule = FirewallRule.FindById(id);
        if (rule == null) return NotFound(new { error = "规则不存在" });

        _firewall.SetSchedule(id, dto.StartTime, dto.EndTime, dto.WeekDays);
        return Ok(new { success = true, message = $"规则 {id} 时段已设置" });
    }

    /// <summary>获取所有时段规则</summary>
    [HttpGet("schedules")]
    public ActionResult GetSchedules()
    {
        var schedules = _firewall.GetSchedules();
        return Ok(schedules.Select(kv => new
        {
            ruleId = kv.Key,
            startTime = kv.Value.StartTime,
            endTime = kv.Value.EndTime,
            weekDays = kv.Value.WeekDays
        }));
    }
}

/// <summary>时段配置 DTO</summary>
public class ScheduleDto
{
    /// <summary>开始时间 HH:mm</summary>
    public String StartTime { get; set; } = "";

    /// <summary>结束时间 HH:mm</summary>
    public String EndTime { get; set; } = "";

    /// <summary>生效星期位掩码（1=周一,...,127=每天）</summary>
    public Int32 WeekDays { get; set; } = 127;
}
