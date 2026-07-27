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

namespace Rainbow.Web.Areas.Network.Controllers;

/// <summary>终端设备。记录所有DHCP设备，含在线和历史，支持分组和策略</summary>
[Menu(140, true, Icon = "fa-table")]
[NetworkArea]
public class DeviceController : EntityController<Device>
{
    static DeviceController()
    {
        //LogOnChange = true;

        //ListFields.RemoveField("Id", "Creator");
        ListFields.RemoveCreateField().RemoveRemarkField();
        ListFields.RemoveField("IP2Int");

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
        //ListFields.TraceUrl("TraceId");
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
        var kind = (Rainbow.Entity.Models.DeviceKinds)p["kind"].ToInt(-1);
        var memberId = p["memberId"].ToInt(-1);
        var groupId = p["groupId"].ToInt(-1);
        var online = p["online"]?.ToBoolean();
        var enable = p["enable"]?.ToBoolean();
        var staticIP = p["staticIP"]?.ToBoolean();
        var updateTime = p["updateTime"].ToDateTime();

        var start = p["dtStart"].ToDateTime();
        var end = p["dtEnd"].ToDateTime();

        // IP排序改用IP2Int主排+IP字符串辅排，实现正确数字序
        if (p.Sort.EqualIgnoreCase("IP"))
            p.Sort = "IP2Int,IP";

        return Device.Search(kind, memberId, groupId, online, enable, updateTime, staticIP, start, end, p["Q"], p);
    }
}