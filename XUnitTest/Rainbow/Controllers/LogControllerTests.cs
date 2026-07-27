using Microsoft.AspNetCore.Mvc;
using Rainbow.Web;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class LogControllerTests
{
    [Fact(DisplayName = "Log_GetLogs_无过滤返回分页对象含data/page")]
    public void GetLogs_NoFilter_ReturnsPagedResult()
    {
        var controller = new LogController();
        var result = controller.GetLogs() as JsonResult;

        Assert.NotNull(result);
        var resp = result.Value as ApiResponse;
        Assert.NotNull(resp);
        Assert.Equal(0, resp.Code);
        Assert.NotNull(resp.Pagination);
        Assert.Equal(1, resp.Pagination.PageIndex);
        Assert.Equal(50, resp.Pagination.PageSize);
        Assert.NotNull(resp.Data);
    }

    [Fact(DisplayName = "Log_GetLogs_按action过滤")]
    public void GetLogs_ByAction_ReturnsFiltered()
    {
        var controller = new LogController();
        var result = controller.GetLogs(action: "test-action") as JsonResult;

        Assert.NotNull(result);
        var resp = result.Value as ApiResponse;
        Assert.NotNull(resp);
        Assert.Equal(0, resp.Code);
    }

    [Fact(DisplayName = "Log_GetLogs_分页参数正确")]
    public void GetLogs_Pagination_ReturnsCorrectPage()
    {
        var controller = new LogController();
        var result = controller.GetLogs(pageIndex: 2, pageSize: 15) as JsonResult;

        var resp = result?.Value as ApiResponse;
        Assert.NotNull(resp);
        Assert.NotNull(resp.Pagination);
        Assert.Equal(2, resp.Pagination.PageIndex);
        Assert.Equal(15, resp.Pagination.PageSize);
    }

    [Fact(DisplayName = "Log_GetLogs_日期范围筛选不抛异常")]
    public void GetLogs_DateRange_NoThrow()
    {
        var controller = new LogController();
        var result = controller.GetLogs(startDate: "2026-01-01", endDate: "2026-07-17") as JsonResult;

        Assert.NotNull(result);
        var resp = result.Value as ApiResponse;
        Assert.NotNull(resp);
        Assert.NotNull(resp.Data);
    }

    [Fact(DisplayName = "Log_GetLogs_无效日期回退默认范围")]
    public void GetLogs_InvalidDate_FallsBack()
    {
        var controller = new LogController();
        // 无效日期格式 → 回退到默认 7 天范围
        var result = controller.GetLogs(startDate: "not-a-date") as JsonResult;

        Assert.NotNull(result);
        var resp = result.Value as ApiResponse;
        Assert.NotNull(resp);
        Assert.NotNull(resp.Data);
    }
}
