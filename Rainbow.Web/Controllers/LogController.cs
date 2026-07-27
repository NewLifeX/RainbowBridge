using System.Text;
using Microsoft.AspNetCore.Mvc;
using NewLife;
using NewLife.Web;
using Rainbow.Entity;
using XCode;

namespace Rainbow.Web.Controllers;

/// <summary>网络操作日志 API。遵循 Cube WebAPI 统一响应格式</summary>
[ApiController]
[Route("api/logs")]
public class LogController : ControllerBase
{
    /// <summary>查询操作日志。支持按操作类型、日期范围筛选，分页返回。遵循 Cube WebAPI 统一响应格式</summary>
    /// <param name="pageIndex">页码，从 1 开始，默认 1</param>
    /// <param name="pageSize">每页条数，默认 50，最大 200</param>
    /// <param name="action">按操作类型筛选（如 Shell/Backup）</param>
    /// <param name="startDate">起始日期（含，格式 yyyy-MM-dd，默认 7 天前）</param>
    /// <param name="endDate">结束日期（含，格式 yyyy-MM-dd，默认今天）</param>
    /// <returns>统一格式的 API 响应 { code, data, page }</returns>
    [HttpGet]
    public ActionResult GetLogs(
        [FromQuery] Int32 pageIndex = 1,
        [FromQuery] Int32 pageSize = 50,
        [FromQuery] String action = null,
        [FromQuery] String startDate = null,
        [FromQuery] String endDate = null)
    {
        if (pageSize > 200) pageSize = 200;
        if (pageIndex < 1) pageIndex = 1;

        var now = DateTime.Now.Date;

        var start = now.AddDays(-7);
        if (!startDate.IsNullOrEmpty() && DateTime.TryParse(startDate, out var sd))
            start = sd.Date;

        var end = now.AddDays(1);
        if (!endDate.IsNullOrEmpty() && DateTime.TryParse(endDate, out var ed))
            end = ed.Date.AddDays(1);

        var exp = new WhereExpression();
        if (!action.IsNullOrEmpty())
            exp &= NetworkLog._.Action == action;
        exp &= NetworkLog._.CreateTime >= start & NetworkLog._.CreateTime < end;

        var pager = new Pager { PageIndex = pageIndex, PageSize = pageSize, Sort = "CreateTime", Desc = true, RetrieveTotalCount = true };
        var list = NetworkLog.FindAll(exp, pager);

        return this.OkPage(list, pager);
    }

    /// <summary>导出日志为 CSV</summary>
    [HttpGet("export")]
    public ActionResult ExportCsv(
        [FromQuery] String action = null,
        [FromQuery] Int32 days = 7,
        [FromQuery] String format = "csv")
    {
        var exp = new WhereExpression();
        if (!action.IsNullOrEmpty())
            exp &= NetworkLog._.Action == action;
        exp &= NetworkLog._.CreateTime > DateTime.Now.AddDays(-days);

        var list = NetworkLog.FindAll(exp, NetworkLog._.CreateTime.Desc(), null, 0, 10000);

        if (format == "json")
            return Ok(list);

        // CSV 格式
        var sb = new StringBuilder();
        sb.AppendLine("时间,操作,命令,参数,耗时ms,成功,退出码");
        foreach (var log in list)
        {
            sb.AppendLine($"{log.CreateTime:yyyy-MM-dd HH:mm:ss},{EscapeCsv(log.Action)},{EscapeCsv(log.Command)},{EscapeCsv(log.Arguments)},{log.Elapsed},{log.Success},{log.ExitCode}");
        }

        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", $"rainbow_logs_{DateTime.Now:yyyyMMdd}.csv");
    }

    private static String EscapeCsv(String? value)
    {
        if (value.IsNullOrEmpty()) return "";
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
