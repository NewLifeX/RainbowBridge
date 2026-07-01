using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>VPN 管理控制器（WireGuard + OpenVPN）</summary>
[DisplayName("VPN管理")]
[NetworkArea]
[Menu(80, true, Icon = "fa-key")]
public class VpnController : Controller
{
    /// <summary>VPN 管理主页</summary>
    public ActionResult Index()
    {
        return View();
    }
}
