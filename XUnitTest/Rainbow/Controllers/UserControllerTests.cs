using Microsoft.AspNetCore.Mvc;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class UserControllerTests
{
    [Fact(DisplayName = "User_GetProfile_未设置HttpContext抛异常")]
    public void GetProfile_NoHttpContext_Throws()
    {
        var controller = new UserController();

        // 未设置 HttpContext 时访问 User 属性会抛 NullReferenceException
        Assert.Throws<NullReferenceException>(() => controller.GetProfile());
    }
}
