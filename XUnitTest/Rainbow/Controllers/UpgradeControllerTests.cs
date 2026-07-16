using Microsoft.AspNetCore.Mvc;
using Rainbow.Services;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class UpgradeControllerTests
{
    private static UpgradeController CreateController()
    {
        var upgrade = new UpgradeService();
        return new UpgradeController(upgrade);
    }

    [Fact(DisplayName = "Upgrade_GetStatus_返回状态")]
    public void GetStatus_ReturnsOk()
    {
        var controller = CreateController();
        var result = controller.GetStatus() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Upgrade_Check_执行检查")]
    public async Task Check_Executes()
    {
        var controller = CreateController();
        var result = await controller.Check();

        // Check 可能返回 Conflict（检查中）或 200（有/无更新）
        Assert.NotNull(result);
    }
}
