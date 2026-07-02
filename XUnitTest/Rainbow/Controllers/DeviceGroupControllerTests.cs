using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class DeviceGroupControllerTests
{
    [Fact(DisplayName = "DeviceGroup_GetGroups_返回分组列表")]
    public void GetGroups_ReturnsList()
    {
        var controller = new DeviceGroupController();
        var result = controller.GetGroups().Result as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.IsAssignableFrom<IList<DeviceGroup>>(result.Value);
    }

    [Fact(DisplayName = "DeviceGroup_Add_插入成功返回success")]
    public void Add_InsertsSuccessfully()
    {
        var controller = new DeviceGroupController();
        var group = new DeviceGroup { Name = "TestGroup" + DateTime.Now.Millisecond, Description = "测试分组", Enable = true };
        var result = controller.Add(group) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "DeviceGroup_Update_不存在返回NotFound")]
    public void Update_NotFound()
    {
        var controller = new DeviceGroupController();
        var result = controller.Update(99999, new DeviceGroup { Name = "X" });

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact(DisplayName = "DeviceGroup_Delete_不存在返回NotFound")]
    public void Delete_NotFound()
    {
        var controller = new DeviceGroupController();
        var result = controller.Delete(99999);

        Assert.IsType<NotFoundResult>(result);
    }
}
