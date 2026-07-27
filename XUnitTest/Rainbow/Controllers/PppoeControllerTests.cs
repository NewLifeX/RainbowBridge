using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Services;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class PppoeControllerTests
{
    private static PppManager CreateManager() => new(new ShellExecutor());

    [Fact(DisplayName = "PPPoE_GetAccounts_返回账号列表")]
    public void GetAccounts_ReturnsList()
    {
        var controller = new PppoeController(CreateManager());
        var result = controller.GetAccounts().Result as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.IsAssignableFrom<IList<PppoeAccount>>(result.Value);
    }

    [Fact(DisplayName = "PPPoE_SaveAccount_新增成功")]
    public void SaveAccount_NewInsertsSuccessfully()
    {
        var controller = new PppoeController(CreateManager());
        var account = new PppoeAccount
        {
            Name = "test" + DateTime.Now.Millisecond,
            Password = "pass123",
            Interface = "ppp" + DateTime.Now.Millisecond,
            Enable = true
        };
        var result = controller.SaveAccount(account) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "PPPoE_DeleteAccount_不存在返回NotFound")]
    public void DeleteAccount_NotFound()
    {
        var controller = new PppoeController(CreateManager());
        var result = controller.DeleteAccount(99999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact(DisplayName = "PPPoE_GetStatus_返回状态对象")]
    public async Task GetStatus_ReturnsStatus()
    {
        var controller = new PppoeController(CreateManager());
        var result = await controller.GetStatus() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "PPPoE_Connect_返回结果")]
    public async Task Connect_ReturnsResult()
    {
        var controller = new PppoeController(CreateManager());
        var result = await controller.Connect() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "PPPoE_Disconnect_返回结果")]
    public async Task Disconnect_ReturnsResult()
    {
        var controller = new PppoeController(CreateManager());
        var result = await controller.Disconnect() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "PPPoE_Scan_返回扫描结果")]
    public async Task Scan_ReturnsResult()
    {
        var controller = new PppoeController(CreateManager());
        var result = await controller.Scan() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }
}
