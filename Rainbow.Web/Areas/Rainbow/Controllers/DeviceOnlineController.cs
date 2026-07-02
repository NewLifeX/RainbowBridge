using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using NewLife;
using NewLife.Cube;
using NewLife.Cube.Extensions;
using NewLife.Cube.ViewModels;
using NewLife.Log;
using NewLife.Web;
using XCode.Membership;
using static Rainbow.Entity.DeviceOnline;

namespace Rainbow.Web.Areas.Rainbow.Controllers;

/// <summary>设备在线快照。每分钟从ARP表同步，记录当前活跃IP与MAC映射，是统计映射的核心枢纽表</summary>
[Menu(110, true, Icon = "fa-table")]
[RainbowArea]
public class DeviceOnlineController : EntityController<DeviceOnline>
{
    static DeviceOnlineController()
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
        //    df.DataVisible = e => (e as DeviceOnline).Devices > 0;
        //    df.Target = "_frame";
        //}
        //{
        //    var df = ListFields.GetField("Kind") as ListField;
        //    df.GetValue = e => ((Int32)(e as DeviceOnline).Kind).ToString("X4");
        //}
        //ListFields.TraceUrl("TraceId");
    }

    //private readonly ITracer _tracer;

    //public DeviceOnlineController(ITracer tracer)
    //{
    //    _tracer = tracer;
    //}

    /// <summary>高级搜索。列表页查询、导出Excel、导出Json、分享页等使用</summary>
    /// <param name="p">分页器。包含分页排序参数，以及Http请求参数</param>
    /// <returns></returns>
    protected override IEnumerable<DeviceOnline> Search(Pager p)
    {
        var ip = p["ip"];
        var mac = p["mac"];
        var deviceId = p["deviceId"].ToInt(-1);
        var @interface = p["@interface"];
        var lastSeen = p["lastSeen"].ToDateTime();
        var isOnline = p["isOnline"]?.ToBoolean();

        var start = p["dtStart"].ToDateTime();
        var end = p["dtEnd"].ToDateTime();

        return DeviceOnline.Search(ip, mac, deviceId, @interface, lastSeen, isOnline, start, end, p["Q"], p);
    }
}