using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Entity.Models;
using Rainbow.Services;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class FirewallControllerTests
{
    private static FirewallManager CreateManager() => new(new ShellExecutor(), new ConfigBackup(), new FakeFirewallAdapter());

    [Fact(DisplayName = "Firewall_GetRules_返回规则列表")]
    public void GetRules_ReturnsList()
    {
        var controller = new FirewallController(CreateManager());
        var result = controller.GetRules().Result as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.IsAssignableFrom<IList<FirewallRule>>(result.Value);
    }

    [Fact(DisplayName = "Firewall_AddRule_插入成功")]
    public void AddRule_InsertsSuccessfully()
    {
        var controller = new FirewallController(CreateManager());
        var rule = new FirewallRule
        {
            Kind = FirewallKinds.DNAT,
            ExtPort = DateTime.Now.Millisecond + 10000,
            IntIp = "192.168.1." + (DateTime.Now.Millisecond % 200 + 10),
            IntPort = 80,
            Protocol = "TCP",
            Enable = true
        };
        var result = controller.AddRule(rule) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Firewall_DeleteRule_不存在返回NotFound")]
    public void DeleteRule_NotFound()
    {
        var controller = new FirewallController(CreateManager());
        var result = controller.DeleteRule(99999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact(DisplayName = "Firewall_SaveRules_返回结果")]
    public async Task SaveRules_ReturnsResult()
    {
        var controller = new FirewallController(CreateManager());
        var result = await controller.SaveRules() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Firewall_SetSchedule_不存在返回NotFound")]
    public void SetSchedule_NotFound()
    {
        var controller = new FirewallController(CreateManager());
        var result = controller.SetSchedule(99999, new ScheduleDto { StartTime = "08:00", EndTime = "18:00" });

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact(DisplayName = "Firewall_GetSchedules_返回字典")]
    public void GetSchedules_ReturnsList()
    {
        var controller = new FirewallController(CreateManager());
        var result = controller.GetSchedules() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Firewall_Scan_扫描系统规则入库")]
    public async Task Scan_ReturnsResult()
    {
        var controller = new FirewallController(CreateManager());
        var result = await controller.ScanAsync();

        var objResult = result.Result as OkObjectResult;
        Assert.NotNull(objResult);
        Assert.Equal(200, objResult.StatusCode);
    }

    [Fact(DisplayName = "Firewall_GetScanStatus_未扫描返回404")]
    public void GetScanStatus_NotScanned_ReturnsNotFound()
    {
        var controller = new FirewallController(CreateManager());
        var result = controller.GetScanStatus();

        // ActionResult<T> 在 .NET 10 中保持包装类型，需通过 Result 属性访问内部结果
        var objResult = result.Result;
        Assert.IsType<NotFoundObjectResult>(objResult);
    }
}
