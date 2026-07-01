using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;
using Rainbow.Services;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>多 WAN 接入管理控制器</summary>
[DisplayName("多WAN管理")]
[NetworkArea]
[Menu(5, true, Icon = "fa-random")]
public class WanController : Controller
{
    private readonly WanManager _wanManager;

    /// <summary>实例化 WAN 控制器</summary>
    public WanController(WanManager wanManager)
    {
        _wanManager = wanManager;
    }

    /// <summary>多 WAN 管理主页</summary>
    public ActionResult Index()
    {
        return View();
    }

    /// <summary>获取 WAN 口状态（JSON API）</summary>
    [HttpGet]
    public async Task<ActionResult> GetWanStatus()
    {
        var statuses = await _wanManager.GetWanStatusAsync();
        return Json(statuses);
    }
}
