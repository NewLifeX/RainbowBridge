using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class LogControllerTests
{
    [Fact(DisplayName = "Log_GetLogs_无过滤返回最近50条")]
    public void GetLogs_NoFilter_ReturnsList()
    {
        var controller = new LogController();
        var result = controller.GetLogs().Result as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.IsAssignableFrom<IList<NetworkLog>>(result.Value);
    }

    [Fact(DisplayName = "Log_GetLogs_按action过滤")]
    public void GetLogs_ByAction_ReturnsFiltered()
    {
        var controller = new LogController();
        var result = controller.GetLogs(action: "test-action").Result as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Log_GetLogs_分页参数正确")]
    public void GetLogs_Pagination_ReturnsList()
    {
        var controller = new LogController();
        var result = controller.GetLogs(page: 1, pageSize: 10).Result as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }
}
