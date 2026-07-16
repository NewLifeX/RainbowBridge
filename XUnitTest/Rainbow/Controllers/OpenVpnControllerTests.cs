using Microsoft.AspNetCore.Mvc;
using Rainbow.Services;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class OpenVpnControllerTests
{
    private static OpenVpnController CreateController()
    {
        var shell = new ShellExecutor();
        return new OpenVpnController(shell);
    }

    [Fact(DisplayName = "OpenVPN_GetStatus_返回状态")]
    public async Task GetStatus_ReturnsOk()
    {
        var controller = CreateController();
        var result = await controller.GetStatus() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "OpenVPN_Start_执行启动")]
    public async Task Start_Executes()
    {
        var controller = CreateController();
        var result = await controller.Start() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "OpenVPN_Stop_执行停止")]
    public async Task Stop_Executes()
    {
        var controller = CreateController();
        var result = await controller.Stop() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "OpenVPN_Restart_执行重启")]
    public async Task Restart_Executes()
    {
        var controller = CreateController();
        var result = await controller.Restart() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }
}
