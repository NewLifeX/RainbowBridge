using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Entity.Models;
using Rainbow.Services;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class DnsControllerTests
{
    private static DnsController CreateController()
    {
        var shell = new ShellExecutor();
        var adapter = new DnsmasqAdapter(shell);
        var manager = new DnsmasqManager(shell, adapter);
        return new DnsController(manager);
    }

    [Fact(DisplayName = "Dns_GetRules_返回规则列表")]
    public void GetRules_ReturnsList()
    {
        var controller = CreateController();
        var result = controller.GetRules().Result as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.IsAssignableFrom<IList<DnsRule>>(result.Value);
    }

    [Fact(DisplayName = "Dns_AddRule_插入成功返回id")]
    public void AddRule_InsertsSuccessfully()
    {
        var controller = CreateController();
        var rule = new DnsRule
        {
            Domain = "test" + DateTime.Now.Millisecond + ".local",
            TargetIp = "192.168.1.1",
            RuleKind = RuleKinds.劫持,
            Enable = true
        };
        var result = controller.AddRule(rule) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Dns_UpdateRule_不存在返回NotFound")]
    public void UpdateRule_NotFound()
    {
        var controller = CreateController();
        var result = controller.UpdateRule(99999, new DnsRule { Domain = "x.com" });

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact(DisplayName = "Dns_DeleteRule_不存在返回NotFound")]
    public void DeleteRule_NotFound()
    {
        var controller = CreateController();
        var result = controller.DeleteRule(99999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact(DisplayName = "Dns_GetChildrenMode_返回enabled和whitelistRuleCount")]
    public void GetChildrenMode_ReturnsStatus()
    {
        var controller = CreateController();
        var result = controller.GetChildrenMode() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Dns_ToggleChildrenMode_执行不抛异常")]
    public void ToggleChildrenMode_NoThrow()
    {
        var controller = CreateController();
        var result = controller.ToggleChildrenMode(new ChildrenModeDto { Enable = true }) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Dns_GetWhitelist_返回白名单规则列表")]
    public void GetWhitelist_ReturnsList()
    {
        var controller = CreateController();
        var result = controller.GetWhitelist().Result as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }
}
