using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;

namespace Rainbow.Web.Areas.Admin.Controllers;

/// <summary>系统设置控制器</summary>
[DisplayName("系统设置")]
[AdminArea]
[Menu(99, true, Icon = "fa-cog")]
public class SystemController : Controller
{
    /// <summary>系统设置主页</summary>
    public ActionResult Index()
    {
        return View();
    }
}
