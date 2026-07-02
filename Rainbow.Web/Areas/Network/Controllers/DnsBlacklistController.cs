using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using NewLife;
using NewLife.Cube;
using NewLife.Cube.Extensions;
using NewLife.Cube.ViewModels;
using NewLife.Log;
using NewLife.Web;
using XCode.Membership;
using static Rainbow.Entity.DnsBlacklist;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>DNS黑名单。分类域名黑名单，内置+自定义</summary>
[Menu(80, true, Icon = "fa-table")]
[NetworkArea]
public class DnsBlacklistController : EntityController<DnsBlacklist>
{
    static DnsBlacklistController()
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
        //    df.DataVisible = e => (e as DnsBlacklist).Devices > 0;
        //    df.Target = "_frame";
        //}
        //{
        //    var df = ListFields.GetField("Kind") as ListField;
        //    df.GetValue = e => ((Int32)(e as DnsBlacklist).Kind).ToString("X4");
        //}
        //ListFields.TraceUrl("TraceId");
    }

    //private readonly ITracer _tracer;

    //public DnsBlacklistController(ITracer tracer)
    //{
    //    _tracer = tracer;
    //}

    /// <summary>高级搜索。列表页查询、导出Excel、导出Json、分享页等使用</summary>
    /// <param name="p">分页器。包含分页排序参数，以及Http请求参数</param>
    /// <returns></returns>
    protected override IEnumerable<DnsBlacklist> Search(Pager p)
    {
        var category = p["category"];
        var source = p["source"];
        var hits = p["hits"].ToLong(-1);
        var enable = p["enable"]?.ToBoolean();
        var kind = (Rainbow.Entity.Models.MatchKinds)p["kind"].ToInt(-1);

        var start = p["dtStart"].ToDateTime();
        var end = p["dtEnd"].ToDateTime();

        return DnsBlacklist.Search(category, source, hits, enable, kind, start, end, p["Q"], p);
    }
}