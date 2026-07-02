using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class HealthControllerTests
{
    [Fact(DisplayName = "Health_Get_返回Ok含状态信息")]
    public void Get_ReturnsOk()
    {
        var controller = new HealthController();
        var result = controller.Get() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);

        var type = result.Value!.GetType();
        Assert.Equal("Rainbow", type.GetProperty("name")!.GetValue(result.Value));
        Assert.Equal("ok", type.GetProperty("status")!.GetValue(result.Value));
    }
}
