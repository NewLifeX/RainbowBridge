using Microsoft.AspNetCore.Mvc;
using NewLife;
using NewLife.Web;
using Rainbow.Entity;

namespace Rainbow.Web.Controllers;

/// <summary>DNS 查询日志 API。分页查询 dnsmasq 日志记录</summary>
[ApiController]
[Route("api/dns/query-logs")]
public class DnsQueryLogController : ControllerBase
{
    /// <summary>分页查询 DNS 查询日志</summary>
    /// <param name="pager">分页参数</param>
    /// <param name="start">开始时间</param>
    /// <param name="end">结束时间</param>
    /// <param name="clientIp">客户端 IP（模糊匹配）</param>
    /// <param name="domain">域名（模糊匹配）</param>
    /// <returns>分页结果</returns>
    [HttpGet]
    public ActionResult GetQueryLogs(
        [FromQuery] Pager pager,
        [FromQuery] DateTime? start = null,
        [FromQuery] DateTime? end = null,
        [FromQuery] String? clientIp = null,
        [FromQuery] String? domain = null)
    {
        if (pager.PageIndex < 1) pager.PageIndex = 1;
        if (pager.PageSize < 1) pager.PageSize = 50;
        if (pager.PageSize > 200) pager.PageSize = 200;
        pager.RetrieveTotalCount = true;

        var list = DnsQueryLog.Search(start, end, clientIp, domain, pager.PageIndex, pager.PageSize);
        var total = DnsQueryLog.SearchCount(start, end, clientIp, domain);
        pager.TotalCount = total;

        return this.OkPage(list, pager);
    }
}
