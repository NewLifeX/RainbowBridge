using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>PPPoE 拨号管理控制器</summary>
[DisplayName("PPPoE管理")]
[NetworkArea]
[Menu(10, true, Icon = "fa-plug")]
public class PppoeController : Controller
{
    /// <summary>PPPoE 管理主页</summary>
    public ActionResult Index()
    {
        return View();
    }
}
