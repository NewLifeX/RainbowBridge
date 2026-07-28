using Microsoft.AspNetCore.Mvc;
using NewLife;
using NewLife.Threading;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>家庭管控 API。定时断网、立即断网/恢复、临时奖励，均联动真实防火墙</summary>
[ApiController]
[Route("api/family")]
public class FamilyController : ControllerBase
{
    private readonly DeviceBlockService _blockService;
    private readonly FamilyScheduleService _scheduleService;

    /// <summary>构造家庭管控控制器</summary>
    /// <param name="blockService">设备阻断服务</param>
    /// <param name="scheduleService">家庭定时断网调度服务</param>
    public FamilyController(DeviceBlockService blockService, FamilyScheduleService scheduleService)
    {
        _blockService = blockService;
        _scheduleService = scheduleService;
    }

    /// <summary>设置定时断网（每日时间段，格式 HH:mm-HH:mm，支持跨零点）</summary>
    /// <param name="dto">定时断网参数</param>
    /// <returns>操作结果</returns>
    [HttpPost("schedule")]
    public ActionResult SetSchedule([FromBody] FamilyScheduleDto dto)
    {
        if (dto.DeviceMac.IsNullOrEmpty() || !DeviceBlockService.IsValidMac(dto.DeviceMac))
            return BadRequest(new { error = "设备 MAC 非法" });

        var parts = (dto.Schedule ?? "").Split('-');
        if (parts.Length != 2)
            return BadRequest(new { error = "时间段格式应为 HH:mm-HH:mm" });

        var weekDays = dto.WeekDays > 0 ? dto.WeekDays : 127;
        _scheduleService.SetSchedule(dto.DeviceMac, parts[0].Trim(), parts[1].Trim(), weekDays);
        return Ok(new { success = true, message = "定时断网已设置", deviceMac = dto.DeviceMac, schedule = dto.Schedule, weekDays });
    }

    /// <summary>获取定时断网配置</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>配置信息</returns>
    [HttpGet("schedule/{mac}")]
    public ActionResult GetSchedule(String mac)
    {
        var sch = _scheduleService.GetSchedule(mac);
        return Ok(new { deviceMac = mac, hasSchedule = sch != null, start = sch?.Start, end = sch?.End, weekDays = sch?.WeekDays ?? 127 });
    }

    /// <summary>移除定时断网配置</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>操作结果</returns>
    [HttpDelete("schedule/{mac}")]
    public ActionResult RemoveSchedule(String mac)
    {
        _scheduleService.RemoveSchedule(mac);
        return Ok(new { success = true });
    }

    /// <summary>立即断网（指定 MAC）</summary>
    /// <param name="dto">断网参数</param>
    /// <returns>操作结果</returns>
    [HttpPost("block")]
    public async Task<ActionResult> BlockDevice([FromBody] FamilyBlockDto dto)
    {
        if (dto.DeviceMac.IsNullOrEmpty() || !DeviceBlockService.IsValidMac(dto.DeviceMac))
            return BadRequest(new { error = "设备 MAC 非法" });

        var ok = await _blockService.BlockAsync(dto.DeviceMac);
        return Ok(new { success = ok, message = ok ? "已断网" : "断网未生效（非 Linux 或权限不足）" });
    }

    /// <summary>恢复网络（指定 MAC）</summary>
    /// <param name="dto">恢复参数</param>
    /// <returns>操作结果</returns>
    [HttpPost("unblock")]
    public async Task<ActionResult> UnblockDevice([FromBody] FamilyBlockDto dto)
    {
        if (dto.DeviceMac.IsNullOrEmpty() || !DeviceBlockService.IsValidMac(dto.DeviceMac))
            return BadRequest(new { error = "设备 MAC 非法" });

        var ok = await _blockService.UnblockAsync(dto.DeviceMac);
        return Ok(new { success = ok, message = ok ? "已恢复" : "恢复未生效（非 Linux 或权限不足）" });
    }

    /// <summary>临时奖励（先恢复网络，N 分钟后自动断网）</summary>
    /// <param name="dto">奖励参数</param>
    /// <returns>操作结果</returns>
    [HttpPost("reward")]
    public async Task<ActionResult> Reward([FromBody] FamilyRewardDto dto)
    {
        if (dto.DeviceMac.IsNullOrEmpty() || !DeviceBlockService.IsValidMac(dto.DeviceMac))
            return BadRequest(new { error = "设备 MAC 非法" });

        var minutes = dto.Minutes > 0 ? dto.Minutes : 30;

        // 立即恢复网络
        await _blockService.UnblockAsync(dto.DeviceMac);

        // N 分钟后自动断网（一次性定时器，period=0）
        var mac = dto.DeviceMac;
        _ = new TimerX(_ => _blockService.BlockAsync(mac).GetAwaiter().GetResult(), null, minutes * 60_000, 0);

        return Ok(new { success = true, message = $"已开通 {minutes} 分钟奖励时间", deviceMac = dto.DeviceMac });
    }
}

public class FamilyScheduleDto
{
    public String DeviceMac { get; set; } = "";
    public String Schedule { get; set; } = "";
    /// <summary>星期位标记（周日=1，周一=2，周二=4，周三=8，周四=16，周五=32，周六=64；默认127=每天）</summary>
    public Int32 WeekDays { get; set; } = 127;
}

public class FamilyBlockDto
{
    public String DeviceMac { get; set; } = "";
}

public class FamilyRewardDto
{
    public String DeviceMac { get; set; } = "";
    public Int32 Minutes { get; set; } = 30;
}
