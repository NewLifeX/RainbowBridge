using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Entity;
using Rainbow.Services;
using XCode;

namespace Rainbow.Web.Controllers;

/// <summary>用户档案管理 API</summary>
[ApiController]
[Route("api/members")]
public class MemberController : ControllerBase
{
    /// <summary>获取所有用户档案列表</summary>
    /// <returns>用户列表</returns>
    [HttpGet]
    public ActionResult<IList<Member>> GetMembers()
    {
        var list = Member.FindAll();
        return this.OkData(list);
    }

    /// <summary>用户对比统计（上网时长/流量/拦截数）</summary>
    [HttpGet("compare")]
    public ActionResult GetMemberCompare([FromQuery] Int32 days = 30)
    {
        var members = Member.FindAll();
        var startDay = DateTime.Today.AddDays(-days);

        var result = new List<Object>();
        foreach (var m in members)
        {
            // 查询该用户在指定天数内的日统计汇总
            var stats = MemberDayStat.FindAll(
                MemberDayStat._.MemberId == m.Id &
                MemberDayStat._.StatDay >= startDay);

            var totalRx = stats.Sum(s => (Int64)s.RxBytes);
            var totalTx = stats.Sum(s => (Int64)s.TxBytes);
            var totalOnline = stats.Sum(s => s.OnlineSeconds);
            var totalBlocked = stats.Sum(s => s.BlockedCount);
            var maxDevices = stats.Any() ? stats.Max(s => s.DeviceCount) : 0;

            // 查询该用户的设备数
            var deviceCount = Device.FindCount(Device._.MemberId == m.Id);

            result.Add(new
            {
                memberId = m.Id,
                name = m.Name,
                displayName = m.DisplayName ?? m.Name,
                role = m.Role,
                totalRxBytes = totalRx,
                totalTxBytes = totalTx,
                totalOnlineSeconds = totalOnline,
                totalBlockedCount = totalBlocked,
                maxDeviceCount = maxDevices,
                deviceCount,
                monthlyQuota = m.MonthlyQuota
            });
        }

        return Ok(result);
    }

    /// <summary>添加用户</summary>
    /// <param name="member">用户信息（Name 为必填）</param>
    /// <returns>创建后的用户对象</returns>
    [HttpPost]
    public ActionResult<Member> Add([FromBody] Member member)
    {
        if (member.Name.IsNullOrEmpty())
            return BadRequest(new { error = "姓名为必填" });

        member.Enable = true;
        member.Insert();
        return Ok(member);
    }

    /// <summary>更新用户信息</summary>
    /// <param name="id">用户编号</param>
    /// <param name="dto">要更新的字段（仅非空值被更新）</param>
    /// <returns>更新后的用户对象</returns>
    [HttpPut("{id}")]
    public ActionResult<Member> Update(Int32 id, [FromBody] MemberUpdateDto dto)
    {
        var entity = Member.FindById(id);
        if (entity == null) return NotFound(new { error = "用户不存在" });

        if (!dto.Name.IsNullOrEmpty()) entity.Name = dto.Name;
        if (dto.DisplayName != null) entity.DisplayName = dto.DisplayName;
        if (dto.Mobile != null) entity.Mobile = dto.Mobile;
        if (dto.Role != null) entity.Role = dto.Role;
        if (dto.MonthlyQuota.HasValue) entity.MonthlyQuota = dto.MonthlyQuota.Value;

        entity.Update();
        return Ok(entity);
    }

    /// <summary>删除用户</summary>
    [HttpDelete("{id}")]
    public ActionResult Delete(Int32 id)
    {
        var entity = Member.FindById(id);
        if (entity == null) return NotFound(new { error = "用户不存在" });
        entity.Delete();
        return Ok(new { success = true });
    }
}

/// <summary>用户更新 DTO</summary>
public class MemberUpdateDto
{
    /// <summary>姓名</summary>
    public String? Name { get; set; }
    /// <summary>显示名</summary>
    public String? DisplayName { get; set; }
    /// <summary>手机号</summary>
    public String? Mobile { get; set; }
    /// <summary>角色</summary>
    public String? Role { get; set; }
    /// <summary>月度流量配额</summary>
    public Int64? MonthlyQuota { get; set; }
}
