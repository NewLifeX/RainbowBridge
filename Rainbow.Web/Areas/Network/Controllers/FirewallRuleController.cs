using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using NewLife;
using NewLife.Cube;
using NewLife.Cube.Extensions;
using NewLife.Cube.ViewModels;
using NewLife.Log;
using NewLife.Web;
using XCode.Membership;
using static Rainbow.Entity.FirewallRule;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>防火墙规则。iptables DNAT/SNAT/Filter</summary>
[Menu(60, true, Icon = "fa-table")]
[NetworkArea]
public class FirewallRuleController : EntityController<FirewallRule>
{
    static FirewallRuleController()
    {
        //LogOnChange = true;

        //ListFields.RemoveField("Id", "Creator");
        ListFields.RemoveCreateField().RemoveRemarkField();

        //{
        //    var df = ListFields.GetField("Code") as ListField;
        //    df.Url = "?code={Code}";
        //    df.Target = "_blank";
        //}
        //{
        //    var df = ListFields.AddListField("devices", null, "Onlines");
        //    df.DisplayName = "查看设备";
        //    df.Url = "Device?groupId={Id}";
        //    df.DataVisible = e => (e as FirewallRule).Devices > 0;
        //    df.Target = "_frame";
        //}
        //{
        //    var df = ListFields.GetField("Kind") as ListField;
        //    df.GetValue = e => ((Int32)(e as FirewallRule).Kind).ToString("X4");
        //}
        //ListFields.TraceUrl("TraceId");
    }

    //private readonly ITracer _tracer;

    //public FirewallRuleController(ITracer tracer)
    //{
    //    _tracer = tracer;
    //}

    /// <summary>高级搜索。列表页查询、导出Excel、导出Json、分享页等使用</summary>
    /// <param name="p">分页器。包含分页排序参数，以及Http请求参数</param>
    /// <returns></returns>
    protected override IEnumerable<FirewallRule> Search(Pager p)
    {
        var kind = (Rainbow.Entity.Models.FirewallKinds)p["kind"].ToInt(-1);
        var extPort = p["extPort"].ToInt(-1);
        var intPort = p["intPort"].ToInt(-1);
        var enable = p["enable"]?.ToBoolean();
        var chain = p["chain"];

        var start = p["dtStart"].ToDateTime();
        var end = p["dtEnd"].ToDateTime();

        return FirewallRule.Search(kind, extPort, intPort, enable, chain, start, end, p["Q"], p);
    }
}