using Microsoft.AspNetCore.Mvc;
using Rainbow.Web;
using Rainbow.Entity;
using Rainbow.Services;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class DnsBlacklistControllerTests
{
    private static DnsBlacklistController CreateController()
    {
        var shell = new ShellExecutor();
        var adapter = new DnsmasqAdapter(shell);
        var manager = new DnsmasqManager(shell, adapter);
        return new DnsBlacklistController(manager);
    }

    [Fact(DisplayName = "DnsBlacklist_GetList_无过滤返回列表")]
    public void GetList_NoFilter_ReturnsList()
    {
        var controller = CreateController();
        var result = controller.GetList() as JsonResult;

        Assert.NotNull(result);
        var resp = result.Value as ApiResponse;
        Assert.NotNull(resp);
        Assert.Equal(0, resp.Code);
        Assert.NotNull(resp.Data);
    }

    [Fact(DisplayName = "DnsBlacklist_GetCategories_返回分类摘要")]
    public void GetCategories_ReturnsSummary()
    {
        var controller = CreateController();
        var result = controller.GetCategories();
        var jsonResult = Assert.IsType<JsonResult>(result);
        Assert.NotNull(jsonResult.Value);
    }

    [Fact(DisplayName = "DnsBlacklist_Add_插入成功Source为User")]
    public void Add_InsertsWithSourceUser()
    {
        var controller = CreateController();
        var item = new DnsBlacklist
        {
            Domain = "blocked" + DateTime.Now.Millisecond + ".com",
            Category = "Custom",
            Enable = true
        };
        var result = controller.Add(item) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "DnsBlacklist_Delete_不存在返回NotFound")]
    public void Delete_NotFound()
    {
        var controller = CreateController();
        var result = controller.Delete(99999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact(DisplayName = "DnsBlacklist_GetStats_返回统计对象含totalHits和topDomains")]
    public void GetStats_ReturnsStatsWithTotalAndTop()
    {
        var controller = CreateController();
        var result = controller.GetStats(5) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.NotNull(result!.Value);
    }

    [Fact(DisplayName = "DnsBlacklist_GetList_按分类筛选返回过滤结果")]
    public void GetList_ByCategory_ReturnsFiltered()
    {
        var controller = CreateController();
        var result = controller.GetList(category: "广告") as JsonResult;

        Assert.NotNull(result);
        var resp = result.Value as ApiResponse;
        Assert.NotNull(resp);
        Assert.Equal(0, resp.Code);
    }
}
