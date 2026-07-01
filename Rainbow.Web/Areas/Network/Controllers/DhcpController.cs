using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;
using Rainbow.Services;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>DHCP 设备管理控制器</summary>
[DisplayName("DHCP管理")]
[NetworkArea]
[Menu(20, true, Icon = "fa-list-alt")]
public class DhcpController : Controller
{
    private readonly DnsmasqManager _dnsmasq;

    /// <summary>实例化 DHCP 控制器</summary>
    public DhcpController(DnsmasqManager dnsmasq)
    {
        _dnsmasq = dnsmasq;
    }

    /// <summary>DHCP 管理主页</summary>
    public async Task<ActionResult> Index()
    {
        var leases = await _dnsmasq.GetLeasesAsync();
        return View(leases);
    }

    /// <summary>获取在线设备列表（JSON）</summary>
    [HttpGet]
    public async Task<ActionResult> GetLeases()
    {
        var leases = await _dnsmasq.GetLeasesAsync();
        return Json(leases);
    }
}
