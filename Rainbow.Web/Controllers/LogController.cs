using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Entity;
using XCode;

namespace Rainbow.Web.Controllers;

/// <summary>网络操作日志 API</summary>
[ApiController]
[Route("api/logs")]
public class LogController : ControllerBase
{
    /// <summary>查询操作日志（最近 50 条）</summary>
    [HttpGet]
    public ActionResult<IList<NetworkLog>> GetLogs(
        [FromQuery] String action = null,
        [FromQuery] Int32 page = 1,
        [FromQuery] Int32 pageSize = 50)
    {
        var exp = new WhereExpression();
        if (!action.IsNullOrEmpty())
            exp &= NetworkLog._.Action == action;
        exp &= NetworkLog._.CreateTime > DateTime.Now.AddDays(-7);

        var list = NetworkLog.FindAll(exp, NetworkLog._.CreateTime.Desc(), null, (page - 1) * pageSize, pageSize);
        return Ok(list);
    }
}
