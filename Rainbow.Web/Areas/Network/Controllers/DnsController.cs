using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;
using Rainbow.Services;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>DNS 服务管理控制器</summary>
[DisplayName("DNS管理")]
[NetworkArea]
[Menu(30, true, Icon = "fa-globe")]
public class DnsController : Controller
{
    private readonly DnsmasqManager _dnsmasq;

    /// <summary>实例化 DNS 控制器</summary>
    public DnsController(DnsmasqManager dnsmasq)
    {
        _dnsmasq = dnsmasq;
    }

    /// <summary>DNS 管理主页</summary>
    public ActionResult Index()
    {
        return View();
    }

    /// <summary>重启 dnsmasq 服务</summary>
    [HttpPost]
    public async Task<ActionResult> Restart()
    {
        var result = await _dnsmasq.RestartServiceAsync();
        return Json(new { success = result.Success, message = result.Success ? "服务已重启" : result.Stderr });
    }
}
