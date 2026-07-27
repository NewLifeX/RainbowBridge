using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>防火墙与 NAT 管理 API。管理端口映射(DNAT)、源地址转换(SNAT)、IP/MAC 过滤、时间段规则</summary>
[ApiController]
[Route("api/firewall")]
public class FirewallController : ControllerBase
{
    private readonly FirewallManager _firewall;

    /// <summary>构造防火墙控制器</summary>
    /// <param name="firewall">防火墙管理器</param>
    public FirewallController(FirewallManager firewall) { _firewall = firewall; }

    /// <summary>获取所有防火墙规则</summary>
    /// <returns>规则列表</returns>
    [HttpGet("rules")] public ActionResult<IList<FirewallRule>> GetRules() => this.OkData(FirewallRule.FindAll());

    /// <summary>新增防火墙规则</summary>
    /// <param name="rule">规则信息</param>
    /// <returns>操作结果</returns>
    [HttpPost("rules")] public ActionResult AddRule([FromBody] FirewallRule rule) { rule.Insert(); return Ok(new { success = true }); }

    /// <summary>删除防火墙规则</summary>
    /// <param name="id">规则编号</param>
    /// <returns>操作结果</returns>
    [HttpDelete("rules/{id}")] public ActionResult DeleteRule(Int32 id) { var r = FirewallRule.FindById(id); if (r == null) return NotFound(); r.Delete(); return Ok(new { success = true }); }

    /// <summary>持久化当前防火墙规则到系统</summary>
    /// <returns>操作结果</returns>
    [HttpPost("save")] public async Task<ActionResult> SaveRules() { var r = await _firewall.SaveRulesAsync(); return Ok(new { success = r.Success }); }

    /// <summary>设置规则的时间段调度</summary>
    /// <param name="id">规则编号</param>
    /// <param name="dto">时间段配置</param>
    /// <returns>操作结果</returns>
    [HttpPost("schedule/{id}")]
    public ActionResult SetSchedule(Int32 id, [FromBody] ScheduleDto dto)
    {
        var rule = FirewallRule.FindById(id);
        if (rule == null) return NotFound(new { error = "规则不存在" });
        _firewall.SetSchedule(id, dto.StartTime, dto.EndTime, dto.WeekDays);
        return Ok(new { success = true });
    }

    /// <summary>获取所有时间段调度配置</summary>
    /// <returns>调度列表</returns>
    [HttpGet("schedules")]
    public ActionResult GetSchedules() => this.OkData(_firewall.GetSchedules().Select(kv => new { ruleId = kv.Key, startTime = kv.Value.StartTime, endTime = kv.Value.EndTime, weekDays = kv.Value.WeekDays }));

    /// <summary>扫描系统当前防火墙规则并入库。异步操作，将 iptables/nftables 当前规则解析后存入 FirewallRule 表</summary>
    /// <returns>扫描结果</returns>
    [HttpPost("scan")]
    public async Task<ActionResult<FirewallScanResult>> ScanAsync()
    {
        var result = await _firewall.ScanAndSaveAsync();
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }

    /// <summary>获取最近一次扫描的结果状态</summary>
    /// <returns>扫描状态（从未扫描过返回 404）</returns>
    [HttpGet("scan/status")]
    public ActionResult<FirewallScanResult> GetScanStatus()
    {
        var result = _firewall.GetLastScanResult();
        if (result == null)
            return NotFound(new { message = "尚未执行过扫描" });
        return Ok(result);
    }
}

/// <summary>时间段调度 DTO。StartTime/EndTime 格式 HH:mm，WeekDays 位标记(周日=1...周六=64)</summary>
public class ScheduleDto
{
    /// <summary>开始时间，格式 HH:mm（如 08:00）</summary>
    public String StartTime { get; set; } = "";
    /// <summary>结束时间，格式 HH:mm（如 22:00）</summary>
    public String EndTime { get; set; } = "";
    /// <summary>星期位标记（周日=1，周一=2，周二=4，周三=8，周四=16，周五=32，周六=64；默认 127 表示每天）</summary>
    public Int32 WeekDays { get; set; } = 127;
}
