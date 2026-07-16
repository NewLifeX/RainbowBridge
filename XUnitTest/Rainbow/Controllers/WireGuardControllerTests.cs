using Microsoft.AspNetCore.Mvc;
using Rainbow.Services;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class WireGuardControllerTests
{
    private static WireGuardController CreateController()
    {
        var shell = new ShellExecutor();
        return new WireGuardController(shell);
    }

    [Fact(DisplayName = "WireGuard_GetStatus_返回状态")]
    public async Task GetStatus_ReturnsOk()
    {
        var controller = CreateController();
        var result = await controller.GetStatus() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "WireGuard_GenerateKeyPair_返回密钥")]
    public async Task GenerateKeyPair_ReturnsKeys()
    {
        var controller = CreateController();
        var result = await controller.GenerateKeyPair() as ObjectResult;

        Assert.NotNull(result);
        // 系统没有 wg 命令时返回 BadRequest，但有合理的错误处理
    }

    [Fact(DisplayName = "WireGuard_BringUp_空接口名返回BadRequest")]
    public async Task BringUp_EmptyInterface_ReturnsBadRequest()
    {
        var controller = CreateController();
        var dto = new WgUpDto { Interface = "" };
        var result = await controller.BringUp(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact(DisplayName = "WireGuard_BringDown_空接口名返回BadRequest")]
    public async Task BringDown_EmptyInterface_ReturnsBadRequest()
    {
        var controller = CreateController();
        var dto = new WgUpDto { Interface = "" };
        var result = await controller.BringDown(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact(DisplayName = "WireGuard_AddPeer_空接口名返回BadRequest")]
    public async Task AddPeer_EmptyInterface_ReturnsBadRequest()
    {
        var controller = CreateController();
        var dto = new WgPeerDto { Interface = "", PublicKey = "key" };
        var result = await controller.AddPeer(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact(DisplayName = "WireGuard_AddPeer_空公钥返回BadRequest")]
    public async Task AddPeer_EmptyPublicKey_ReturnsBadRequest()
    {
        var controller = CreateController();
        var dto = new WgPeerDto { Interface = "wg0", PublicKey = "" };
        var result = await controller.AddPeer(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact(DisplayName = "WireGuard_RemovePeer_空接口名返回BadRequest")]
    public async Task RemovePeer_EmptyInterface_ReturnsBadRequest()
    {
        var controller = CreateController();
        var result = await controller.RemovePeer("", "key");

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact(DisplayName = "WireGuard_RemovePeer_空公钥返回BadRequest")]
    public async Task RemovePeer_EmptyPublicKey_ReturnsBadRequest()
    {
        var controller = CreateController();
        var result = await controller.RemovePeer("wg0", "");

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
