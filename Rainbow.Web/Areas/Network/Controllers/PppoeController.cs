using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;
using Rainbow.Services;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>PPPoE 拨号管理控制器</summary>
[DisplayName("PPPoE管理")]
[NetworkArea]
[Menu(10, true, Icon = "fa-plug")]
public class PppoeController : Controller
{
    private readonly PppManager _pppManager;

    /// <summary>实例化 PPPoE 控制器</summary>
    public PppoeController(PppManager pppManager)
    {
        _pppManager = pppManager;
    }

    /// <summary>PPPoE 管理主页</summary>
    public ActionResult Index()
    {
        return View();
    }

    /// <summary>PPPoE 拨号</summary>
    [HttpPost]
    public async Task<ActionResult> Connect()
    {
        var result = await _pppManager.ConnectAsync();
        return Json(new { success = result.Success, message = result.Success ? "拨号成功" : result.Stderr });
    }

    /// <summary>PPPoE 断线</summary>
    [HttpPost]
    public async Task<ActionResult> Disconnect()
    {
        var result = await _pppManager.DisconnectAsync();
        return Json(new { success = result.Success, message = result.Success ? "已断线" : result.Stderr });
    }

    /// <summary>获取 PPPoE 连接状态</summary>
    [HttpGet]
    public async Task<ActionResult> GetStatus()
    {
        var status = await _pppManager.GetStatusAsync();
        return Json(status);
    }
}
