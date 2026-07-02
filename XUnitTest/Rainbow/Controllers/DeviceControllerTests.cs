using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class DeviceControllerTests
{
    [Fact(DisplayName = "Device_GetDevices_返回设备列表")]
    public void GetDevices_ReturnsList()
    {
        var controller = new DeviceController();
        var result = controller.GetDevices().Result as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Device_GetDevice_不存在返回NotFound")]
    public void GetDevice_NotFound()
    {
        var controller = new DeviceController();
        var result = controller.GetDevice(99999).Result;

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact(DisplayName = "Device_GetOnlineDevices_返回在线列表")]
    public void GetOnlineDevices_ReturnsList()
    {
        var controller = new DeviceController();
        var result = controller.GetOnlineDevices().Result as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Device_GetByOwner_空参数返回BadRequest")]
    public void GetByOwner_EmptyOwner_ReturnsBadRequest()
    {
        var controller = new DeviceController();
        var result = controller.GetByOwner("").Result;

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact(DisplayName = "Device_UpdateName_不存在返回NotFound")]
    public void UpdateName_NotFound()
    {
        var controller = new DeviceController();
        var result = controller.UpdateName("ZZ:ZZ:ZZ:ZZ:ZZ:ZZ", new NameDto { Name = "test" });

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact(DisplayName = "Device_UpdateDetail_不存在返回NotFound")]
    public void UpdateDetail_NotFound()
    {
        var controller = new DeviceController();
        var result = controller.UpdateDetail(99999, new DeviceDetailDto { Remark = "test" });

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact(DisplayName = "Device_Block_不存在返回NotFound")]
    public void Block_NotFound()
    {
        var controller = new DeviceController();
        var result = controller.BlockDevice("ZZ:ZZ:ZZ:ZZ:ZZ:ZZ");

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact(DisplayName = "Device_Unblock_不存在返回NotFound")]
    public void Unblock_NotFound()
    {
        var controller = new DeviceController();
        var result = controller.UnblockDevice("ZZ:ZZ:ZZ:ZZ:ZZ:ZZ");

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact(DisplayName = "Device_GetPolicies_不存在返回NotFound")]
    public void GetPolicies_NotFound()
    {
        var controller = new DeviceController();
        var result = controller.GetPolicies(99999);

        Assert.IsType<NotFoundObjectResult>(result);
    }
}
