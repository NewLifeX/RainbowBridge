using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using NewLife;
using NewLife.Cube;
using NewLife.Cube.Extensions;
using NewLife.Cube.ViewModels;
using NewLife.Log;
using NewLife.Web;
using XCode.Membership;
using static Rainbow.Entity.Device;

namespace Rainbow.Web.Areas.Rainbow.Controllers;

/// <summary>终端设备。记录所有DHCP设备，含在线和历史，支持分组和策略</summary>
[Menu(110, true, Icon = "fa-table")]
[RainbowArea]
public class DeviceController : EntityController<Device>
{
    static DeviceController()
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
        //    df.DataVisible = e => (e as Device).Devices > 0;
        //    df.Target = "_frame";
        //}
        //{
        //    var df = ListFields.GetField("Kind") as ListField;
        //    df.GetValue = e => ((Int32)(e as Device).Kind).ToString("X4");
        //}
        ListFields.TraceUrl("TraceId");
    }

    //private readonly ITracer _tracer;

    //public DeviceController(ITracer tracer)
    //{
    //    _tracer = tracer;
    //}

    /// <summary>高级搜索。列表页查询、导出Excel、导出Json、分享页等使用</summary>
    /// <param name="p">分页器。包含分页排序参数，以及Http请求参数</param>
    /// <returns></returns>
    protected override IEnumerable<Device> Search(Pager p)
    {
        var ownerName = p["ownerName"];
        var deviceType = p["deviceType"];
        var groupId = p["groupId"].ToInt(-1);
        var lastSeen = p["lastSeen"].ToDateTime();
        var isOnline = p["isOnline"]?.ToBoolean();
        var isBlocked = p["isBlocked"]?.ToBoolean();
        var enable = p["enable"]?.ToBoolean();

        var start = p["dtStart"].ToDateTime();
        var end = p["dtEnd"].ToDateTime();

        return Device.Search(ownerName, deviceType, groupId, lastSeen, isOnline, isBlocked, enable, start, end, p["Q"], p);
    }
}