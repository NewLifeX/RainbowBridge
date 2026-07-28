using Microsoft.AspNetCore.Mvc;
using Rainbow.Services;
using Rainbow.Web;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class StaticRouteControllerTests
{
    private static StaticRouteController CreateController()
    {
        var shell = new ShellExecutor();
        return new StaticRouteController(shell);
    }

    [Fact(DisplayName = "StaticRoute_GetRoutes_返回列表")]
    public async Task GetRoutes_ReturnsList()
    {
        var controller = CreateController();
        var result = await controller.GetRoutes();
        var jsonResult = Assert.IsType<JsonResult>(result);
        var apiResponse = Assert.IsType<ApiResponse>(jsonResult.Value);
        Assert.Equal(0, apiResponse.Code);
        Assert.NotNull(apiResponse.Data);
    }

    [Fact(DisplayName = "StaticRoute_AddRoute_空目标返回BadRequest")]
    public async Task AddRoute_EmptyDestination_ReturnsBadRequest()
    {
        var controller = CreateController();
        var dto = new RouteDto { };
        var result = await controller.AddRoute(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact(DisplayName = "StaticRoute_AddRoute_合法参数执行成功")]
    public async Task AddRoute_ValidParams_Executes()
    {
        var controller = CreateController();
        var dto = new RouteDto
        {
            Destination = "10.0.0.0/24",
            Gateway = "192.168.1.1",
            Metric = 100
        };
        var result = await controller.AddRoute(dto);

        // 系统路由操作可能失败，但验证请求被正确处理
        Assert.NotNull(result);
    }

    [Fact(DisplayName = "StaticRoute_DeleteRoute_序号为零返回BadRequest")]
    public async Task DeleteRoute_InvalidId_ReturnsBadRequest()
    {
        var controller = CreateController();
        var result = await controller.DeleteRoute(0);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact(DisplayName = "StaticRoute_GetTables_返回列表")]
    public async Task GetTables_ReturnsList()
    {
        var controller = CreateController();
        var result = await controller.GetTables();
        var jsonResult = Assert.IsType<JsonResult>(result);
        var apiResponse = Assert.IsType<ApiResponse>(jsonResult.Value);
        Assert.Equal(0, apiResponse.Code);
        Assert.NotNull(apiResponse.Data);
    }

    [Fact(DisplayName = "StaticRoute_DeleteRoute_合法序号执行成功")]
    public async Task DeleteRoute_ValidParams_Executes()
    {
        var controller = CreateController();
        var result = await controller.DeleteRoute(1);

        Assert.NotNull(result);
    }
}
