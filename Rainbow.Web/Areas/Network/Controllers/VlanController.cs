using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;
using Rainbow.Services;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>VLAN 管理控制器</summary>
[DisplayName("VLAN管理")]
[NetworkArea]
[Menu(60, true, Icon = "fa-sitemap")]
public class VlanController : Controller
{
    /// <summary>VLAN 管理主页</summary>
    public ActionResult Index()
    {
        return View();
    }
}
