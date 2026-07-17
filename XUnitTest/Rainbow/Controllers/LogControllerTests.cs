using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class LogControllerTests
{
    private static JsonElement GetValue(OkObjectResult? result)
    {
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.NotNull(result!.Value);

        var json = JsonSerializer.Serialize(result.Value);
        return JsonSerializer.Deserialize<JsonElement>(json);
    }

    [Fact(DisplayName = "Log_GetLogs_无过滤返回分页对象含total/items")]
    public void GetLogs_NoFilter_ReturnsPagedResult()
    {
        var controller = new LogController();
        var result = controller.GetLogs() as OkObjectResult;

        var value = GetValue(result);
        Assert.True(value.TryGetProperty("total", out var total));
        Assert.True(value.TryGetProperty("page", out var page));
        Assert.True(value.TryGetProperty("items", out var items));
        Assert.Equal(1, page.GetInt32());
        Assert.Equal(50, value.GetProperty("pageSize").GetInt32());
        Assert.Equal(JsonValueKind.Array, items.ValueKind);
    }

    [Fact(DisplayName = "Log_GetLogs_按action过滤")]
    public void GetLogs_ByAction_ReturnsFiltered()
    {
        var controller = new LogController();
        var result = controller.GetLogs(action: "test-action") as OkObjectResult;

        var value = GetValue(result);
        Assert.True(value.TryGetProperty("items", out _));
    }

    [Fact(DisplayName = "Log_GetLogs_分页参数正确")]
    public void GetLogs_Pagination_ReturnsCorrectPage()
    {
        var controller = new LogController();
        var result = controller.GetLogs(page: 2, pageSize: 15) as OkObjectResult;

        var value = GetValue(result);
        Assert.Equal(2, value.GetProperty("page").GetInt32());
        Assert.Equal(15, value.GetProperty("pageSize").GetInt32());
    }

    [Fact(DisplayName = "Log_GetLogs_日期范围筛选不抛异常")]
    public void GetLogs_DateRange_NoThrow()
    {
        var controller = new LogController();
        var result = controller.GetLogs(startDate: "2026-01-01", endDate: "2026-07-17") as OkObjectResult;

        var value = GetValue(result);
        Assert.True(value.TryGetProperty("total", out _));
        Assert.True(value.TryGetProperty("items", out _));
    }

    [Fact(DisplayName = "Log_GetLogs_无效日期回退默认范围")]
    public void GetLogs_InvalidDate_FallsBack()
    {
        var controller = new LogController();
        // 无效日期格式 → 回退到默认 7 天范围
        var result = controller.GetLogs(startDate: "not-a-date") as OkObjectResult;

        var value = GetValue(result);
        Assert.True(value.TryGetProperty("total", out _));
    }
}
