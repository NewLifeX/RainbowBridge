using Microsoft.AspNetCore.Mvc;
using NewLife;
using NewLife.Web;
using Rainbow.Entity;

namespace Rainbow.Web.Controllers;

/// <summary>DNS 解析表 API。域名→IP 映射管理</summary>
[ApiController]
[Route("api/dns/resolutions")]
public class DnsResolutionController : ControllerBase
{
    /// <summary>分页查询 DNS 解析记录</summary>
    /// <param name="pager">分页参数</param>
    /// <param name="domain">域名（模糊匹配）</param>
    /// <param name="ip">IP 地址（模糊匹配）</param>
    /// <returns>分页结果</returns>
    [HttpGet]
    public ActionResult GetResolutions(
        [FromQuery] Pager pager,
        [FromQuery] String? domain = null,
        [FromQuery] String? ip = null)
    {
        if (pager.PageIndex < 1) pager.PageIndex = 1;
        if (pager.PageSize < 1) pager.PageSize = 50;
        if (pager.PageSize > 200) pager.PageSize = 200;
        pager.RetrieveTotalCount = true;

        var list = DnsResolution.Search(domain, ip, pager.PageIndex, pager.PageSize);
        var total = DnsResolution.SearchCount(domain, ip);
        pager.TotalCount = total;

        return this.OkPage(list, pager);
    }
}
