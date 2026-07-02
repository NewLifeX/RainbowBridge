using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using NewLife;
using NewLife.Cube;
using NewLife.Cube.Extensions;
using NewLife.Cube.ViewModels;
using NewLife.Log;
using NewLife.Web;
using XCode.Membership;
using static Rainbow.Entity.DnsRule;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>DNS规则。上游DNS/域名劫持/广告屏蔽</summary>
[Menu(70, true, Icon = "fa-table")]
[NetworkArea]
public class DnsRuleController : EntityController<DnsRule>
{
    static DnsRuleController()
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
        //    df.DataVisible = e => (e as DnsRule).Devices > 0;
        //    df.Target = "_frame";
        //}
        //{
        //    var df = ListFields.GetField("Kind") as ListField;
        //    df.GetValue = e => ((Int32)(e as DnsRule).Kind).ToString("X4");
        //}
        //ListFields.TraceUrl("TraceId");
    }

    //private readonly ITracer _tracer;

    //public DnsRuleController(ITracer tracer)
    //{
    //    _tracer = tracer;
    //}

    /// <summary>高级搜索。列表页查询、导出Excel、导出Json、分享页等使用</summary>
    /// <param name="p">分页器。包含分页排序参数，以及Http请求参数</param>
    /// <returns></returns>
    protected override IEnumerable<DnsRule> Search(Pager p)
    {
        var ruleKind = (Rainbow.Entity.Models.RuleKinds)p["ruleKind"].ToInt(-1);
        var enable = p["enable"]?.ToBoolean();
        var kind = (Rainbow.Entity.Models.MatchKinds)p["kind"].ToInt(-1);

        var start = p["dtStart"].ToDateTime();
        var end = p["dtEnd"].ToDateTime();

        return DnsRule.Search(ruleKind, enable, kind, start, end, p["Q"], p);
    }
}