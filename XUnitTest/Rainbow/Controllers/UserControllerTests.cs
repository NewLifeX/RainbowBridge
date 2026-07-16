using Microsoft.AspNetCore.Mvc;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class UserControllerTests
{
    [Fact(DisplayName = "User_GetProfile_未认证返回401")]
    public void GetProfile_Unauthenticated_Returns401()
    {
        var controller = new UserController();
        var result = controller.GetProfile();

        // 未认证时返回 401 Unauthorized
        Assert.IsType<UnauthorizedResult>(result);
    }
}
