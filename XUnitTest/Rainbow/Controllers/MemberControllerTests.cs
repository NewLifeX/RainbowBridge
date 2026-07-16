using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class MemberControllerTests
{
    [Fact(DisplayName = "Member_GetMembers_返回列表")]
    public void GetMembers_ReturnsList()
    {
        var controller = new MemberController();
        var result = controller.GetMembers().Result;

        Assert.NotNull(result);
    }

    [Fact(DisplayName = "Member_GetMemberCompare_返回对比")]
    public void GetMemberCompare_ReturnsOk()
    {
        var controller = new MemberController();
        var result = controller.GetMemberCompare(7) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "Member_Add_空名称返回BadRequest")]
    public void Add_EmptyName_ReturnsBadRequest()
    {
        var controller = new MemberController();
        var member = new Member { Name = "" };
        var result = controller.Add(member);

        // ActionResult<Member> 需要检查 .Result
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact(DisplayName = "Member_Update_不存在返回NotFound")]
    public void Update_NotFound()
    {
        var controller = new MemberController();
        var dto = new MemberUpdateDto { Name = "X" };
        var result = controller.Update(99999, dto);

        // ActionResult<Member> 需要检查 .Result
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact(DisplayName = "Member_Delete_不存在返回NotFound")]
    public void Delete_NotFound()
    {
        var controller = new MemberController();
        var result = controller.Delete(99999);

        Assert.IsType<NotFoundObjectResult>(result);
    }
}
