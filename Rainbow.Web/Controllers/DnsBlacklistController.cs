using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Entity;
using XCode;

namespace Rainbow.Web.Controllers;

[ApiController]
[Route("api/dns/blacklist")]
public class DnsBlacklistController : ControllerBase
{
    [HttpGet]
    public ActionResult<IList<DnsBlacklist>> GetList([FromQuery] String category = null, [FromQuery] String source = null)
    {
        var exp = new WhereExpression();
        if (!category.IsNullOrEmpty()) exp &= DnsBlacklist._.Category == category;
        if (!source.IsNullOrEmpty()) exp &= DnsBlacklist._.Source == source;
        exp &= DnsBlacklist._.Enable == true;
        return Ok(DnsBlacklist.FindAll(exp, DnsBlacklist._.Id.Asc(), null, 0, 500));
    }

    [HttpGet("categories")]
    public ActionResult GetCategories()
    {
        var all = DnsBlacklist.FindAllWithCache();
        return Ok(all.GroupBy(b => b.Category).Select(g => new { category = g.Key, count = g.Count(), totalHits = g.Sum(b => (Int64)b.Hits) }));
    }

    [HttpPost] public ActionResult Add([FromBody] DnsBlacklist item) { item.Source = "User"; item.Insert(); return Ok(new { success = true }); }

    [HttpDelete("{id}")] public ActionResult Delete(Int32 id) { var e = DnsBlacklist.FindById(id); if (e == null) return NotFound(); e.Delete(); return Ok(new { success = true }); }
}
