using Microsoft.AspNetCore.Mvc;
using Rainbow.Services;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class FamilyControllerTests
{
    private static FamilyController CreateController()
    {
        var blockService = new DeviceBlockService(new FakeFirewallAdapter());
        var scheduleService = new FamilyScheduleService(blockService);
        return new FamilyController(blockService, scheduleService);
    }

    [Fact(DisplayName = "Family_SetSchedule_空MAC返回BadRequest")]
    public void SetSchedule_EmptyMac_ReturnsBadRequest()
    {
        var controller = CreateController();
        var dto = new FamilyScheduleDto { DeviceMac = "" };
        var result = controller.SetSchedule(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact(DisplayName = "Family_SetSchedule_合法参数返回Ok")]
    public void SetSchedule_Valid_ReturnsOk()
    {
        var controller = CreateController();
        var dto = new FamilyScheduleDto { DeviceMac = "AA:BB:CC:DD:EE:FF", Schedule = "08:00-18:00" };
        var result = controller.SetSchedule(dto) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Family_GetSchedule_返回Ok")]
    public void GetSchedule_ReturnsOk()
    {
        var controller = CreateController();
        var result = controller.GetSchedule("AA:BB:CC:DD:EE:FF") as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Family_BlockDevice_空MAC返回BadRequest")]
    public async Task BlockDevice_EmptyMac_ReturnsBadRequest()
    {
        var controller = CreateController();
        var dto = new FamilyBlockDto { DeviceMac = "" };
        var result = await controller.BlockDevice(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact(DisplayName = "Family_UnblockDevice_空MAC返回BadRequest")]
    public async Task UnblockDevice_EmptyMac_ReturnsBadRequest()
    {
        var controller = CreateController();
        var dto = new FamilyBlockDto { DeviceMac = "" };
        var result = await controller.UnblockDevice(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact(DisplayName = "Family_Reward_空MAC返回BadRequest")]
    public async Task Reward_EmptyMac_ReturnsBadRequest()
    {
        var controller = CreateController();
        var dto = new FamilyRewardDto { DeviceMac = "" };
        var result = await controller.Reward(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
