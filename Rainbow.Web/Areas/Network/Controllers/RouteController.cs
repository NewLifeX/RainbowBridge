using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>静态路由管理控制器</summary>
[DisplayName("路由管理")]
[NetworkArea]
[Menu(70, true, Icon = "fa-share-alt")]
public class RouteController : Controller
{
    /// <summary>路由管理主页</summary>
    public ActionResult Index()
    {
        return View();
    }
}
