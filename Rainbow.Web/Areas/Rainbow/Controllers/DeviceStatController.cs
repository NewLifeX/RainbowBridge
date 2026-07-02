using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using NewLife;
using NewLife.Cube;
using NewLife.Cube.Extensions;
using NewLife.Cube.ViewModels;
using NewLife.Log;
using NewLife.Web;
using XCode.Membership;
using static Rainbow.Entity.DeviceStat;

namespace Rainbow.Web.Areas.Rainbow.Controllers;

/// <summary>设备分钟统计。每分钟从iptables/conntrack采集，按天分表。记录每台终端的上网行为和连接质量</summary>
[Menu(60, true, Icon = "fa-table")]
[RainbowArea]
public class DeviceStatController : EntityController<DeviceStat>
{
    static DeviceStatController()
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
        //    df.DataVisible = e => (e as DeviceStat).Devices > 0;
        //    df.Target = "_frame";
        //}
        //{
        //    var df = ListFields.GetField("Kind") as ListField;
        //    df.GetValue = e => ((Int32)(e as DeviceStat).Kind).ToString("X4");
        //}
        //ListFields.TraceUrl("TraceId");
    }

    //private readonly ITracer _tracer;

    //public DeviceStatController(ITracer tracer)
    //{
    //    _tracer = tracer;
    //}

    /// <summary>高级搜索。列表页查询、导出Excel、导出Json、分享页等使用</summary>
    /// <param name="p">分页器。包含分页排序参数，以及Http请求参数</param>
    /// <returns></returns>
    protected override IEnumerable<DeviceStat> Search(Pager p)
    {
        var deviceId = p["deviceId"].ToInt(-1);
        var ip = p["ip"];
        var statTime = p["statTime"].ToDateTime();

        var start = p["dtStart"].ToDateTime();
        var end = p["dtEnd"].ToDateTime();

        return DeviceStat.Search(deviceId, ip, statTime, start, end, p["Q"], p);
    }
}