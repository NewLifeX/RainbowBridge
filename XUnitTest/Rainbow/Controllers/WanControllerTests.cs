using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Entity.Models;
using Rainbow.Services;
using Rainbow.Web;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class WanControllerTests : IDisposable
{
    private static WanManager CreateWanManager() => new(new ShellExecutor());
    private static MonitorCollector CreateMonitor() => new(AdapterFactory.Create());

    // 跟踪测试中插入的实体 ID，Dispose 时清理
    private readonly List<(Type, Int32)> _inserted = [];

    [Fact(DisplayName = "WAN_GetWanInterfaces_返回接口列表")]
    public async Task GetWanInterfaces_ReturnsList()
    {
        var controller = new WanController(CreateWanManager(), CreateMonitor());
        var result = await controller.GetWanInterfaces();
        var jsonResult = Assert.IsType<JsonResult>(result);
        var apiResponse = Assert.IsType<ApiResponse>(jsonResult.Value);
        Assert.Equal(0, apiResponse.Code);
        Assert.NotNull(apiResponse.Data);
    }

    [Fact(DisplayName = "WAN_Add_插入成功返回id")]
    public void Add_InsertsSuccessfully()
    {
        var controller = new WanController(CreateWanManager(), CreateMonitor());
        var wan = new WanInterface
        {
            Name = "eth" + DateTime.Now.Millisecond,
            Kind = WanKinds.DHCP,
            IP = "192.168.1.1",
            Gateway = "192.168.1.254",
            Weight = 1,
            Enable = true
        };
        var result = controller.Add(wan) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);

        // 记录插入的实体 ID 以便清理
        _inserted.Add((typeof(WanInterface), wan.Id));
    }

    [Fact(DisplayName = "WAN_Update_不存在返回NotFound")]
    public void Update_NotFound()
    {
        var controller = new WanController(CreateWanManager(), CreateMonitor());
        var result = controller.Update(99999, new WanInterface { Name = "X" });

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact(DisplayName = "WAN_Delete_不存在返回NotFound")]
    public void Delete_NotFound()
    {
        var controller = new WanController(CreateWanManager(), CreateMonitor());
        var result = controller.Delete(99999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact(DisplayName = "WAN_SetupRoutes_返回结果")]
    public async Task SetupRoutes_ReturnsResult()
    {
        var controller = new WanController(CreateWanManager(), CreateMonitor());
        var result = await controller.SetupRoutes() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "WAN_SetBalance_返回结果")]
    public async Task SetBalance_ReturnsResult()
    {
        var controller = new WanController(CreateWanManager(), CreateMonitor());
        var result = await controller.SetBalance("roundrobin") as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "WAN_CheckFailover_返回结果")]
    public async Task CheckFailover_ReturnsResult()
    {
        var controller = new WanController(CreateWanManager(), CreateMonitor());
        var result = await controller.CheckFailover() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "WAN_StartFailover_返回success")]
    public void StartFailover_ReturnsSuccess()
    {
        var controller = new WanController(CreateWanManager(), CreateMonitor());
        var result = controller.StartFailover(10) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "WAN_StopFailover_返回success")]
    public void StopFailover_ReturnsSuccess()
    {
        var controller = new WanController(CreateWanManager(), CreateMonitor());
        var result = controller.StopFailover() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    public void Dispose()
    {
        // 清理测试中插入的数据
        foreach (var (type, id) in _inserted)
        {
            try
            {
                if (type == typeof(WanInterface))
                {
                    var entity = WanInterface.FindById(id);
                    entity?.Delete();
                }
            }
            catch
            {
                // 忽略清理错误
            }
        }
        _inserted.Clear();
    }
}
