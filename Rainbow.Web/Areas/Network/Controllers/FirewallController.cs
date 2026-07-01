using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>防火墙/NAT 管理控制器</summary>
[DisplayName("防火墙管理")]
[NetworkArea]
[Menu(40, true, Icon = "fa-shield")]
public class FirewallController : Controller
{
    /// <summary>防火墙管理主页</summary>
    public ActionResult Index()
    {
        return View();
    }
}
