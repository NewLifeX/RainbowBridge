using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;

namespace Rainbow.Web.Areas.Admin.Controllers;

/// <summary>仪表盘首页控制器</summary>
[DisplayName("仪表盘")]
[AdminArea]
[Menu(0, true, Icon = "fa-dashboard")]
public class HomeController : Controller
{
    /// <summary>仪表盘首页</summary>
    public ActionResult Index()
    {
        return View();
    }
}
