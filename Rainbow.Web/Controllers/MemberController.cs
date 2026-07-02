using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Entity;
using XCode;

namespace Rainbow.Web.Controllers;

/// <summary>家庭成员管理 API</summary>
[ApiController]
[Route("api/members")]
public class MemberController : ControllerBase
{
    /// <summary>获取所有成员列表</summary>
    [HttpGet]
    public ActionResult<IList<Member>> GetMembers()
    {
        var list = Member.FindAllWithCache();
        return Ok(list);
    }

    /// <summary>添加成员</summary>
    [HttpPost]
    public ActionResult<Member> Add([FromBody] Member member)
    {
        if (member.Name.IsNullOrEmpty())
            return BadRequest(new { error = "姓名为必填" });

        member.Enable = true;
        member.Insert();
        return Ok(member);
    }

    /// <summary>更新成员</summary>
    [HttpPut("{id}")]
    public ActionResult<Member> Update(Int32 id, [FromBody] MemberUpdateDto dto)
    {
        var entity = Member.FindById(id);
        if (entity == null) return NotFound(new { error = "成员不存在" });

        if (!dto.Name.IsNullOrEmpty()) entity.Name = dto.Name;
        if (dto.DisplayName != null) entity.DisplayName = dto.DisplayName;
        if (dto.Mobile != null) entity.Mobile = dto.Mobile;
        if (dto.Role != null) entity.Role = dto.Role;
        if (dto.MonthlyQuota.HasValue) entity.MonthlyQuota = dto.MonthlyQuota.Value;

        entity.Update();
        return Ok(entity);
    }

    /// <summary>删除成员</summary>
    [HttpDelete("{id}")]
    public ActionResult Delete(Int32 id)
    {
        var entity = Member.FindById(id);
        if (entity == null) return NotFound(new { error = "成员不存在" });
        entity.Delete();
        return Ok(new { success = true });
    }
}

/// <summary>成员更新 DTO</summary>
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
