using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Services;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class QosControllerTests
{
    private static QosController CreateController()
    {
        var shell = new ShellExecutor();
        var qos = new QosManager(shell);
        return new QosController(qos);
    }

    [Fact(DisplayName = "QoS_GetRules_返回规则列表")]
    public void GetRules_ReturnsList()
    {
        var controller = CreateController();
        var result = controller.GetRules().Result;

        Assert.NotNull(result);
    }

    [Fact(DisplayName = "QoS_GetRule_不存在返回NotFound")]
    public void GetRule_NotFound()
    {
        var controller = CreateController();
        var result = controller.GetRule(99999);

        // ActionResult<QosRule> 需要检查 .Result
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact(DisplayName = "QoS_ApplyRules_执行应用")]
    public async Task ApplyRules_Executes()
    {
        var controller = CreateController();
        var result = await controller.ApplyRules() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "QoS_ClearRules_执行清除")]
    public async Task ClearRules_Executes()
    {
        var controller = CreateController();
        var result = await controller.ClearRules() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }
}
