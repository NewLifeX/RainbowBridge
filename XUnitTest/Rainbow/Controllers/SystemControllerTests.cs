using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Rainbow.Services;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class SystemControllerTests
{
    private static MonitorCollector CreateMonitor() => new(AdapterFactory.Create());
    private static IOSAdapter CreateAdapter() => AdapterFactory.Create();
    private static ShellExecutor CreateShell() => new(new SudoWhitelist(""), new ShellAuditLogger());
    private static INetworkInterfaceManager CreateInterfaceManager() => new StubNetworkInterfaceManager();

    [Fact(DisplayName = "System_GetStats_返回统计信息")]
    public async Task GetStats_ReturnsStats()
    {
        var controller = new SystemController(CreateMonitor(), CreateAdapter(), CreateShell(), CreateInterfaceManager());
        var result = await controller.GetStats() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        var type = result.Value!.GetType();
        Assert.NotNull(type.GetProperty("cpuUsage"));
        Assert.NotNull(type.GetProperty("memoryUsage"));
        Assert.NotNull(type.GetProperty("rxSpeed"));
        Assert.NotNull(type.GetProperty("txSpeed"));
    }

    [Fact(DisplayName = "System_GetTraffic_返回网口流量列表")]
    public async Task GetTraffic_ReturnsList()
    {
        var controller = new SystemController(CreateMonitor(), CreateAdapter(), CreateShell(), CreateInterfaceManager());
        var result = await controller.GetTraffic() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "System_GetInfo_返回系统信息含平台能力")]
    public void GetInfo_ReturnsSystemInfo()
    {
        var controller = new SystemController(CreateMonitor(), CreateAdapter(), CreateShell(), CreateInterfaceManager());
        var result = controller.GetInfo() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        var type = result.Value!.GetType();
        Assert.NotNull(type.GetProperty("hostName"));
        Assert.NotNull(type.GetProperty("dotNetVersion"));
        Assert.NotNull(type.GetProperty("isLinux"));
        Assert.NotNull(type.GetProperty("capabilities"));
        Assert.NotNull(type.GetProperty("platform"));
    }

    [Fact(DisplayName = "System_Ping_空参数返回BadRequest")]
    public async Task Ping_EmptyHost_ReturnsBadRequest()
    {
        var controller = new SystemController(CreateMonitor(), CreateAdapter(), CreateShell(), CreateInterfaceManager());
        var result = await controller.Ping("") as BadRequestObjectResult;

        Assert.NotNull(result);
        Assert.Equal(400, result.StatusCode);
    }

    [Fact(DisplayName = "System_Ping_注入字符返回BadRequest")]
    public async Task Ping_InvalidChars_ReturnsBadRequest()
    {
        var controller = new SystemController(CreateMonitor(), CreateAdapter(), CreateShell(), CreateInterfaceManager());
        var result = await controller.Ping("example.com;rm -rf /") as BadRequestObjectResult;

        Assert.NotNull(result);
        Assert.Equal(400, result.StatusCode);
    }

    [Fact(DisplayName = "System_Ping_合法域名返回Ok")]
    public async Task Ping_ValidHost_ReturnsOk()
    {
        var controller = new SystemController(CreateMonitor(), CreateAdapter(), CreateShell(), CreateInterfaceManager());
        var result = await controller.Ping("127.0.0.1") as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "System_Traceroute_空参数返回BadRequest")]
    public async Task Traceroute_EmptyHost_ReturnsBadRequest()
    {
        var controller = new SystemController(CreateMonitor(), CreateAdapter(), CreateShell(), CreateInterfaceManager());
        var result = await controller.Traceroute("") as BadRequestObjectResult;

        Assert.NotNull(result);
        Assert.Equal(400, result.StatusCode);
    }

    [Fact(DisplayName = "System_Traceroute_注入字符返回BadRequest")]
    public async Task Traceroute_InvalidChars_ReturnsBadRequest()
    {
        var controller = new SystemController(CreateMonitor(), CreateAdapter(), CreateShell(), CreateInterfaceManager());
        var result = await controller.Traceroute("example.com|cat /etc/passwd") as BadRequestObjectResult;

        Assert.NotNull(result);
        Assert.Equal(400, result.StatusCode);
    }
}
