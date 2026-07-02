using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using NewLife;
using NewLife.Cube;
using NewLife.Cube.Extensions;
using NewLife.Cube.ViewModels;
using NewLife.Log;
using NewLife.Web;
using XCode.Membership;
using static Rainbow.Entity.DeviceHistory;

namespace Rainbow.Web.Areas.Rainbow.Controllers;

/// <summary>设备历史。记录设备上下线和IP/MAC变更等生命周期事件，是AI分析设备行为模式的核心数据源</summary>
[Menu(100, true, Icon = "fa-table")]
[RainbowArea]
public class DeviceHistoryController : EntityController<DeviceHistory>
{
    static DeviceHistoryController()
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
        //    df.DataVisible = e => (e as DeviceHistory).Devices > 0;
        //    df.Target = "_frame";
        //}
        //{
        //    var df = ListFields.GetField("Kind") as ListField;
        //    df.GetValue = e => ((Int32)(e as DeviceHistory).Kind).ToString("X4");
        //}
        //ListFields.TraceUrl("TraceId");
    }

    //private readonly ITracer _tracer;

    //public DeviceHistoryController(ITracer tracer)
    //{
    //    _tracer = tracer;
    //}

    /// <summary>高级搜索。列表页查询、导出Excel、导出Json、分享页等使用</summary>
    /// <param name="p">分页器。包含分页排序参数，以及Http请求参数</param>
    /// <returns></returns>
    protected override IEnumerable<DeviceHistory> Search(Pager p)
    {
        var deviceId = p["deviceId"].ToInt(-1);
        var mac = p["mac"];
        var ip = p["ip"];
        var action = p["action"];
        var time = p["time"].ToDateTime();

        var start = p["dtStart"].ToDateTime();
        var end = p["dtEnd"].ToDateTime();

        return DeviceHistory.Search(deviceId, mac, ip, action, time, start, end, p["Q"], p);
    }
}