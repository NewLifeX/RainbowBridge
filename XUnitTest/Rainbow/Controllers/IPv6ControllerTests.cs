using Microsoft.AspNetCore.Mvc;
using Rainbow.Services;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class IPv6ControllerTests
{
    private static IPv6Controller CreateController()
    {
        var shell = new ShellExecutor();
        return new IPv6Controller(shell);
    }

    [Fact(DisplayName = "IPv6_GetInfo_返回地址信息")]
    public async Task GetInfo_ReturnsOk()
    {
        var controller = CreateController();
        var result = await controller.GetInfo() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "IPv6_GetStatus_返回状态")]
    public async Task GetStatus_ReturnsOk()
    {
        var controller = CreateController();
        var result = await controller.GetStatus() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "IPv6_ToggleIPv6_启用")]
    public async Task ToggleIPv6_Enable_Executes()
    {
        var controller = CreateController();
        var dto = new IPv6ToggleDto { Enable = true };
        var result = await controller.ToggleIPv6(dto) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "IPv6_ToggleIPv6_禁用")]
    public async Task ToggleIPv6_Disable_Executes()
    {
        var controller = CreateController();
        var dto = new IPv6ToggleDto { Enable = false };
        var result = await controller.ToggleIPv6(dto) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "IPv6_GetFirewall_返回防火墙规则")]
    public async Task GetFirewall_ReturnsOk()
    {
        var controller = CreateController();
        var result = await controller.GetFirewall() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }
}
