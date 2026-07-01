using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>实时监控 API 控制器（JSON 数据接口）</summary>
[DisplayName("监控数据")]
[NetworkArea]
[Menu(50, true, Icon = "fa-bar-chart")]
public class MonitorController : Controller
{
    /// <summary>监控主页</summary>
    public ActionResult Index()
    {
        return View();
    }
}
