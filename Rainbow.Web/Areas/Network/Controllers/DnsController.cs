using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>DNS 服务管理控制器</summary>
[DisplayName("DNS管理")]
[NetworkArea]
[Menu(30, true, Icon = "fa-globe")]
public class DnsController : Controller
{
    /// <summary>DNS 管理主页</summary>
    public ActionResult Index()
    {
        return View();
    }
}
