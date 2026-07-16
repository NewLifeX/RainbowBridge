using Microsoft.AspNetCore.Mvc;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class UserControllerTests
{
    [Fact(DisplayName = "User_GetProfile_无HttpContext返回游客信息")]
    public void GetProfile_NoHttpContext_ReturnsGuest()
    {
        var controller = new UserController();

        // 未设置 HttpContext 时 ManageProvider.User 为 null，应返回游客信息
        var result = controller.GetProfile();
        var okResult = Assert.IsType<OkObjectResult>(result);
        var obj = okResult.Value;

        // 检查 isGuest 标记为 true
        var prop = obj?.GetType().GetProperty("isGuest");
        Assert.NotNull(prop);
        var val = prop.GetValue(obj);
        Assert.Equal(true, val);
    }
}
