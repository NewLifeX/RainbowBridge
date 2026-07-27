using Microsoft.AspNetCore.Mvc;
using Rainbow.Services;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

/// <summary>网络概览控制器单元测试</summary>
public class NetworkControllerTests
{
    private static MonitorCollector CreateMonitor() => new(AdapterFactory.Create());
    private static INetworkRouteManager CreateRouteManager() => new StubNetworkRouteManager();
    private static INetworkInterfaceManager CreateInterfaceManager() => new StubNetworkInterfaceManager();

    private static NetworkController CreateController()
    {
        var overview = new NetworkOverviewService(CreateInterfaceManager(), CreateRouteManager(), CreateMonitor());
        return new NetworkController(overview, CreateRouteManager(), CreateMonitor(), CreateInterfaceManager());
    }

    [Fact(DisplayName = "Network_GetOverview_返回网络概览")]
    public async Task GetOverview_ReturnsOverview()
    {
        var controller = CreateController();
        var result = await controller.GetOverview();

        Assert.NotNull(result);
        var objResult = result.Result as OkObjectResult;
        Assert.NotNull(objResult);
        Assert.Equal(200, objResult.StatusCode);
    }

    [Fact(DisplayName = "Network_GetInterfaces_返回网口列表")]
    public async Task GetInterfaces_ReturnsList()
    {
        var controller = CreateController();
        var result = await controller.GetInterfaces() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Network_GetRoutes_返回路由表")]
    public async Task GetRoutes_ReturnsRoutes()
    {
        var controller = CreateController();
        var result = await controller.GetRoutes() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Network_GetTraffic_返回流量速率")]
    public async Task GetTraffic_ReturnsTraffic()
    {
        var controller = CreateController();
        var result = await controller.GetTraffic() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Network_GetInterface_空名称返回BadRequest")]
    public async Task GetInterface_EmptyName_ReturnsBadRequest()
    {
        var controller = CreateController();
        var result = await controller.GetInterface("") as BadRequestObjectResult;

        Assert.NotNull(result);
        Assert.Equal(400, result.StatusCode);
    }

    [Fact(DisplayName = "Network_GetInterface_合法名称返回信息")]
    public async Task GetInterface_ValidName_ReturnsInterface()
    {
        var controller = CreateController();
        var result = await controller.GetInterface("eth0") as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }
}
