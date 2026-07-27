using Microsoft.AspNetCore.Mvc;
using NewLife;
using NewLife.Web;
using Rainbow.Entity;
using Rainbow.Services;
using XCode;

namespace Rainbow.Web.Controllers;

/// <summary>DNS 黑名单管理 API</summary>
[ApiController]
[Route("api/dns/blacklist")]
public class DnsBlacklistController : ControllerBase
{
    private readonly DnsmasqManager _dnsmasqManager;

    /// <summary>构造 DNS 黑名单控制器</summary>
    /// <param name="dnsmasqManager">Dnsmasq 配置管理器</param>
    public DnsBlacklistController(DnsmasqManager dnsmasqManager) => _dnsmasqManager = dnsmasqManager;

    /// <summary>获取黑名单域名列表。支持按分类和来源筛选。遵循 Cube WebAPI 统一响应格式</summary>
    /// <param name="pageIndex">页码，从 1 开始，默认 1</param>
    /// <param name="pageSize">每页大小，默认 20，最大 200</param>
    /// <param name="category">分类筛选（广告/追踪/恶意/成人/自定义）</param>
    /// <param name="source">来源筛选（BuiltIn/User）</param>
    /// <returns>统一格式的 API 响应 { code, data, page }</returns>
    [HttpGet]
    public ActionResult GetList(
        [FromQuery] Int32 pageIndex = 1,
        [FromQuery] Int32 pageSize = 20,
        [FromQuery] String category = null,
        [FromQuery] String source = null)
    {
        if (pageIndex < 1) pageIndex = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 200) pageSize = 200;

        var exp = new WhereExpression();
        if (!category.IsNullOrEmpty()) exp &= DnsBlacklist._.Category == category;
        if (!source.IsNullOrEmpty()) exp &= DnsBlacklist._.Source == source;
        exp &= DnsBlacklist._.Enable == true;

        var pager = new Pager { PageIndex = pageIndex, PageSize = pageSize, Sort = "Id", Desc = false, RetrieveTotalCount = true };
        var list = DnsBlacklist.FindAll(exp, pager);
        return this.OkPage(list, pager);
    }

    /// <summary>获取拦截分类统计（含命中次数）</summary>
    /// <returns>各分类的规则数和命中次数</returns>
    [HttpGet("categories")]
    public ActionResult GetCategories()
    {
        var all = DnsBlacklist.FindAll();
        return this.OkData(all.GroupBy(b => b.Category).Select(g => new { category = g.Key, count = g.Count(), totalHits = g.Sum(b => (Int64)b.Hits) }));
    }

    /// <summary>获取拦截详细统计（总览 + Top 域名 + 趋势）</summary>
    [HttpGet("stats")]
    public ActionResult GetStats([FromQuery] Int32 top = 10)
    {
        var all = DnsBlacklist.FindAll().Where(b => b.Enable).ToList();
        var totalHits = all.Sum(b => (Int64)b.Hits);
        var totalRules = all.Count;

        // 按分类汇总
        var categories = all.GroupBy(b => b.Category)
            .Select(g => new { category = g.Key, ruleCount = g.Count(), hitCount = g.Sum(b => (Int64)b.Hits) })
            .OrderByDescending(g => g.hitCount)
            .ToList();

        // Top 命中域名
        var topDomains = all.Where(b => b.Hits > 0)
            .OrderByDescending(b => b.Hits)
            .Take(top)
            .Select(b => new { domain = b.Domain, category = b.Category, hits = b.Hits })
            .ToList();

        return Ok(new
        {
            totalHits,
            totalRules,
            categories,
            topDomains
        });
    }

    /// <summary>新增黑名单域名</summary>
    /// <param name="item">黑名单记录</param>
    /// <returns>操作结果</returns>
    [HttpPost]
    public ActionResult Add([FromBody] DnsBlacklist item)
    {
        item.Source = "User";
        item.Insert();
        return Ok(new { success = true });
    }

    /// <summary>删除黑名单域名</summary>
    /// <param name="id">记录编号</param>
    /// <returns>操作结果</returns>
    [HttpDelete("{id}")]
    public ActionResult Delete(Int32 id)
    {
        var e = DnsBlacklist.FindById(id);
        if (e == null) return NotFound();
        e.Delete();
        return Ok(new { success = true });
    }

    /// <summary>尝试应用 dnsmasq 配置（最佳努力）</summary>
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
