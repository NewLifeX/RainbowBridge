using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Entity;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>DNS 规则管理 API</summary>
[ApiController]
[Route("api/dns")]
public class DnsController : ControllerBase
{
    private readonly DnsmasqManager _dnsmasqManager;

    /// <summary>构造 DNS 控制器</summary>
    /// <param name="dnsmasqManager">Dnsmasq 配置管理器</param>
    public DnsController(DnsmasqManager dnsmasqManager) => _dnsmasqManager = dnsmasqManager;

    // ── DNS 规则 CRUD ──

    /// <summary>获取所有 DNS 规则</summary>
    /// <returns>规则列表</returns>
    [HttpGet("rules")] public ActionResult<IList<DnsRule>> GetRules() => this.OkData(DnsRule.FindAll());

    /// <summary>新增 DNS 规则（劫持/屏蔽/白名单/上游）</summary>
    /// <param name="rule">规则信息</param>
    /// <returns>操作结果</returns>
    [HttpPost("rules")]
    public ActionResult AddRule([FromBody] DnsRule rule)
    {
        rule.Insert();
        return Ok(new { success = true, id = rule.Id });
    }

    /// <summary>更新 DNS 规则</summary>
    /// <param name="id">规则编号</param>
    /// <param name="rule">规则信息</param>
    /// <returns>操作结果</returns>
    [HttpPut("rules/{id}")]
    public ActionResult UpdateRule(Int32 id, [FromBody] DnsRule rule)
    {
        var entity = DnsRule.FindById(id);
        if (entity == null) return NotFound();
        entity.Domain = rule.Domain; entity.TargetIp = rule.TargetIp; entity.RuleKind = rule.RuleKind; entity.Enable = rule.Enable;
        entity.Update();
        return Ok(new { success = true });
    }

    /// <summary>删除 DNS 规则</summary>
    /// <param name="id">规则编号</param>
    /// <returns>操作结果</returns>
    [HttpDelete("rules/{id}")]
    public ActionResult DeleteRule(Int32 id)
    {
        var r = DnsRule.FindById(id);
        if (r == null) return NotFound();
        r.Delete();
        return Ok(new { success = true });
    }

    // ── 儿童模式 DNS 白名单 ──

    /// <summary>获取儿童模式状态。true=仅允许教育/学习域名</summary>
    /// <returns>儿童模式开关状态和白名单规则数</returns>
    [HttpGet("children-mode")]
    public ActionResult GetChildrenMode()
    {
        // 儿童模式通过检测白名单规则是否全部启用来判断
        var rules = DnsRule.FindAll(DnsRule._.RuleKind == Rainbow.Entity.Models.RuleKinds.白名单 & DnsRule._.Enable == true);
        var enabled = rules.Count > 0;
        return Ok(new { enabled, whitelistRuleCount = rules.Count });
    }

    /// <summary>切换儿童模式。启用时所有白名单规则生效，仅允许教育/学习域名</summary>
    /// <param name="dto">儿童模式开关参数</param>
    /// <returns>操作结果</returns>
    [HttpPost("children-mode")]
    public ActionResult ToggleChildrenMode([FromBody] ChildrenModeDto dto)
    {
        var rules = DnsRule.FindAll(DnsRule._.RuleKind == Rainbow.Entity.Models.RuleKinds.白名单);
        foreach (var rule in rules)
        {
            rule.Enable = dto.Enable;
            rule.Update();
        }
        return Ok(new { success = true, enabled = dto.Enable, affectedCount = rules.Count });
    }

    /// <summary>获取教育/学习域名白名单</summary>
    [HttpGet("whitelist")]
    public ActionResult<IList<DnsRule>> GetWhitelist()
    {
        var list = DnsRule.FindAll(DnsRule._.RuleKind == Rainbow.Entity.Models.RuleKinds.白名单);
        return this.OkData(list);
    }

    /// <summary>添加白名单域名（教育/学习类）</summary>
    [HttpPost("whitelist")]
    public ActionResult AddWhitelist([FromBody] DnsRule rule)
    {
        rule.RuleKind = Rainbow.Entity.Models.RuleKinds.白名单;
        rule.Enable = true;
        rule.Insert();
        return Ok(new { success = true, id = rule.Id });
    }

    /// <summary>批量应用 DNS 规则到系统。将当前 DB 中的 DNS 规则写入 dnsmasq 配置并重载服务</summary>
    /// <param name="dto">可选规则 ID 列表，不传则全量应用</param>
    /// <returns>操作结果</returns>
    [HttpPost("apply")]
    public async Task<ActionResult> ApplyRules([FromBody] ApplyDto? dto)
    {
        try
        {
            var ok = await _dnsmasqManager.ApplyAsync();
            if (ok)
            {
                // 批量更新 LastWriteTime
                var ids = dto?.Ids;
                var rules = ids != null && ids.Length > 0
                    ? DnsRule.FindAll().Where(r => ids.Contains(r.Id))
                    : DnsRule.FindAll();
                foreach (var rule in rules)
                {
                    rule.LastWriteTime = DateTime.Now;
                    rule.Update();
                }
                return Ok(new { success = true });
            }
            return BadRequest(new { error = "应用配置失败" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>尝试应用 dnsmasq 配置（最佳努力，失败不影响 API 返回）</summary>
    private void TryApplyDnsmasq()
    {
        _ = Task.Run(async () =>
        {
            try
            {
                await _dnsmasqManager.ApplyAsync();
            }
            catch { }
        });
    }
}

/// <summary>儿童模式开关 DTO</summary>
public class ChildrenModeDto
{
    /// <summary>是否启用</summary>
    public Boolean Enable { get; set; }
}

/// <summary>批量应用 DTO。传 IDs 则选择性应用，不传则全量</summary>
public class ApplyDto
{
    /// <summary>要应用的规则 ID 列表，null/空数组表示全量应用</summary>
    public Int32[]? Ids { get; set; }
}
