using Microsoft.AspNetCore.Mvc;
using NewLife.Log;
using NewLife.Web;
using Rainbow.Web;
using Rainbow.Entity;
using Rainbow.Services;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

class StubOsAdapter : IOSAdapter
{
    public String Platform => "test";
    public SystemInfo GetSystemInfo() => new();
    public Dictionary<String, Boolean> GetCapabilities() => [];
    public Double GetCpuUsage() => 0;
    public Double GetMemoryUsage() => 0;
    public Double GetDiskUsage() => 0;
    public Int64 GetUptimeSeconds() => 0;
    public Int32 GetConnectionCount() => 0;
}

public class DeviceControllerTests
{
    private static ShellExecutor CreateShell() => new(new SudoWhitelist(""), new ShellAuditLogger());
    private static IDhcpDnsAdapter CreateDnsAdapter() => new DnsmasqAdapter(CreateShell());

    private static DeviceController CreateController() =>
        new(new DeviceBlockService(new FakeFirewallAdapter()), new OuiLookupService(),
            new DeviceRefreshService(new StubNetworkInterfaceManager(), new StubOsAdapter(),
                new HostnameEnricherService(new DnsmasqManager(CreateShell(), CreateDnsAdapter()), CreateShell())),
            new StubNetworkInterfaceManager());
    [Fact(DisplayName = "Device_GetDevices_返回设备列表")]
    public void GetDevices_ReturnsList()
    {
        var controller = CreateController();
        var result = controller.GetDevices(new Pager()) as JsonResult;

        Assert.NotNull(result);
        var resp = result.Value as ApiResponse;
        Assert.NotNull(resp);
        Assert.Equal(0, resp.Code);
    }

    [Fact(DisplayName = "Device_GetDevice_不存在返回NotFound")]
    public void GetDevice_NotFound()
    {
        var controller = CreateController();
        var result = controller.GetDevice(99999).Result;

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact(DisplayName = "Device_GetOnlineDevices_返回在线列表")]
    public void GetOnlineDevices_ReturnsList()
    {
        var controller = CreateController();
        var result = controller.GetOnlineDevices().Result;
        var jsonResult = Assert.IsType<JsonResult>(result);
        var apiResponse = Assert.IsType<ApiResponse>(jsonResult.Value);
        Assert.Equal(0, apiResponse.Code);
        Assert.NotNull(apiResponse.Data);
    }

    [Fact(DisplayName = "Device_GetByOwner_空参数返回BadRequest")]
    public void GetByOwner_EmptyOwner_ReturnsBadRequest()
    {
        var controller = CreateController();
        var result = controller.GetByOwner("").Result;

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact(DisplayName = "Device_UpdateName_不存在返回NotFound")]
    public void UpdateName_NotFound()
    {
        var controller = CreateController();
        var result = controller.UpdateName("ZZ:ZZ:ZZ:ZZ:ZZ:ZZ", new NameDto { Name = "test" });

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact(DisplayName = "Device_UpdateDetail_不存在返回NotFound")]
    public void UpdateDetail_NotFound()
    {
        var controller = CreateController();
        var result = controller.UpdateDetail(99999, new DeviceDetailDto { Remark = "test" });

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact(DisplayName = "Device_Block_非法MAC返回BadRequest")]
    public async Task Block_InvalidMac_ReturnsBadRequest()
    {
        var controller = CreateController();
        var result = await controller.BlockDevice("ZZ:ZZ:ZZ:ZZ:ZZ:ZZ");

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact(DisplayName = "Device_Block_合法MAC但设备不存在返回NotFound")]
    public async Task Block_ValidMac_NotFound()
    {
        var controller = CreateController();
        var result = await controller.BlockDevice("AB:CD:EF:01:23:45");

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact(DisplayName = "Device_Unblock_非法MAC返回BadRequest")]
    public async Task Unblock_InvalidMac_ReturnsBadRequest()
    {
        var controller = CreateController();
        var result = await controller.UnblockDevice("ZZ:ZZ:ZZ:ZZ:ZZ:ZZ");

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact(DisplayName = "Device_Unblock_合法MAC但设备不存在返回NotFound")]
    public async Task Unblock_ValidMac_NotFound()
    {
        var controller = CreateController();
        var result = await controller.UnblockDevice("AB:CD:EF:01:23:45");

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact(DisplayName = "Device_GetPolicies_不存在返回NotFound")]
    public void GetPolicies_NotFound()
    {
        var controller = CreateController();
        var result = controller.GetPolicies(99999);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact(DisplayName = "Device_GetSelfDevice_返回本机设备")]
    public async Task GetSelfDevice_ReturnsDevice()
    {
        var controller = CreateController();
        var result = await controller.GetSelfDevice();

        var objResult = result.Result as OkObjectResult;
        Assert.NotNull(objResult);
        Assert.Equal(200, objResult.StatusCode);
    }

    [Fact(DisplayName = "Device_Refresh_触发全量刷新返回列表")]
    public async Task RefreshDevices_ReturnsDeviceList()
    {
        var controller = CreateController();
        var result = await controller.RefreshDevices(new Pager()) as JsonResult;

        Assert.NotNull(result);
        var resp = result.Value as ApiResponse;
        Assert.NotNull(resp);
        Assert.Equal(0, resp.Code);
    }
}
