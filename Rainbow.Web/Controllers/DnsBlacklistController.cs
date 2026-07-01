using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Entity;
using XCode;

namespace Rainbow.Web.Controllers;

/// <summary>DNS 黑名单 API</summary>
[ApiController]
[Route("api/dns/blacklist")]
public class DnsBlacklistController : ControllerBase
{
    /// <summary>获取黑名单列表</summary>
    [HttpGet]
    public ActionResult<IList<DnsBlacklist>> GetList(
        [FromQuery] String category = null,
        [FromQuery] String source = null)
    {
        var exp = new WhereExpression();
        if (!category.IsNullOrEmpty())
            exp &= DnsBlacklist._.Category == category;
        if (!source.IsNullOrEmpty())
            exp &= DnsBlacklist._.Source == source;
        exp &= DnsBlacklist._.IsEnabled == true;

        var list = DnsBlacklist.FindAll(exp, DnsBlacklist._.Id.Asc(), null, 0, 500);
        return Ok(list);
    }

    /// <summary>获取分类统计</summary>
    [HttpGet("categories")]
    public ActionResult GetCategories()
    {
        var all = DnsBlacklist.FindAllWithCache();
        var stats = all.GroupBy(b => b.Category)
            .Select(g => new { category = g.Key, count = g.Count(), totalHits = g.Sum(b => (Int64)b.HitCount) });
        return Ok(stats);
    }

    /// <summary>添加黑名单条目</summary>
    [HttpPost]
    public ActionResult Add([FromBody] DnsBlacklist item)
    {
        item.Source = "User";
        item.Insert();
        return Ok(new { success = true, id = item.Id });
    }

    /// <summary>删除黑名单条目</summary>
    [HttpDelete("{id}")]
    public ActionResult Delete(Int32 id)
    {
        var entity = DnsBlacklist.FindById(id);
        if (entity == null) return NotFound();
        entity.Delete();
        return Ok(new { success = true });
    }
}