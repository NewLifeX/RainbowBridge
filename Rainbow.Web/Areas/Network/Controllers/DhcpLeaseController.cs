using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using NewLife;
using NewLife.Cube;
using NewLife.Cube.Extensions;
using NewLife.Cube.ViewModels;
using NewLife.Log;
using NewLife.Web;
using XCode.Membership;
using static Rainbow.Entity.DhcpLease;

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>DHCP租约。设备DHCP租约持久化记录</summary>
[Menu(60, true, Icon = "fa-table")]
[NetworkArea]
public class DhcpLeaseController : EntityController<DhcpLease>
{
    static DhcpLeaseController()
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
        //    df.DataVisible = e => (e as DhcpLease).Devices > 0;
        //    df.Target = "_frame";
        //}
        //{
        //    var df = ListFields.GetField("Kind") as ListField;
        //    df.GetValue = e => ((Int32)(e as DhcpLease).Kind).ToString("X4");
        //}
        //ListFields.TraceUrl("TraceId");
    }

    //private readonly ITracer _tracer;

    //public DhcpLeaseController(ITracer tracer)
    //{
    //    _tracer = tracer;
    //}

    /// <summary>高级搜索。列表页查询、导出Excel、导出Json、分享页等使用</summary>
    /// <param name="p">分页器。包含分页排序参数，以及Http请求参数</param>
    /// <returns></returns>
    protected override IEnumerable<DhcpLease> Search(Pager p)
    {
        var ip = p["ip"];
        var expiryTime = p["expiryTime"].ToDateTime();
        var isOnline = p["isOnline"]?.ToBoolean();
        var updateTime = p["updateTime"].ToDateTime();
        var deviceId = p["deviceId"].ToInt(-1);

        var start = p["dtStart"].ToDateTime();
        var end = p["dtEnd"].ToDateTime();

        return DhcpLease.Search(ip, expiryTime, isOnline, updateTime, deviceId, start, end, p["Q"], p);
    }
}