using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using NewLife.Cube;
using Rainbow.Services;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>防火墙/NAT 管理控制器</summary>
[DisplayName("防火墙管理")]
[NetworkArea]
[Menu(40, true, Icon = "fa-shield")]
public class FirewallController : Controller
{
    private readonly FirewallManager _firewall;

    /// <summary>实例化防火墙控制器</summary>
    public FirewallController(FirewallManager firewall)
    {
        _firewall = firewall;
    }

    /// <summary>防火墙管理主页</summary>
    public async Task<ActionResult> Index()
    {
        var summary = await _firewall.GetSummaryAsync();
        return View(summary);
    }

    /// <summary>保存并持久化规则</summary>
    [HttpPost]
    public async Task<ActionResult> SaveRules()
    {
        var result = await _firewall.SaveRulesAsync();
        return Json(new { success = result.Success, message = result.Success ? "规则已持久化" : result.Stderr });
    }
}
