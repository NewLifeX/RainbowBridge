using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>DHCP 设备管理控制器</summary>
[DisplayName("DHCP管理")]
[NetworkArea]
[Menu(20, true, Icon = "fa-list-alt")]
public class DhcpController : Controller
{
    /// <summary>DHCP 管理主页</summary>
    public ActionResult Index()
    {
        return View();
    }
}
