using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Entity;
using XCode;

namespace Rainbow.Web.Controllers;

/// <summary>流量统计 API。提供设备/成员流量趋势数据，支持时间范围/分组/成员筛选</summary>
[ApiController]
[Route("api/stats")]
public class StatsController : ControllerBase
{
    /// <summary>获取设备流量趋势数据</summary>
    /// <remarks>
    /// 返回指定设备（或分组/成员下所有设备）的 Rx/Tx 时间序列表。
    /// 粒度自动选择：range=今天 → 小时级，range=7d/30d → 天级。
    /// </remarks>
    /// <param name="deviceId">设备编号，null=全部</param>
    /// <param name="groupId">分组编号，null=全部</param>
    /// <param name="memberId">成员编号，null=全部</param>
    /// <param name="range">时间范围：today/7d/30d</param>
    /// <returns>多设备时间序列</returns>
    [HttpGet("devices")]
    public ActionResult GetDeviceStats(
        [FromQuery] Int32? deviceId = null,
        [FromQuery] Int32? groupId = null,
        [FromQuery] Int32? memberId = null,
        [FromQuery] String? range = "today")
    {
        // 确定时间范围和粒度
        var now = DateTime.Now;
        DateTime start;
        Boolean useHourGranularity;

        switch (range?.ToLower())
        {
            case "7d":
                start = now.AddDays(-7).Date;
                useHourGranularity = false;
                break;
            case "30d":
                start = now.AddDays(-30).Date;
                useHourGranularity = false;
                break;
            default: // today
                start = now.Date;
                useHourGranularity = true;
                break;
        }

        // 确定筛选的设备 ID 列表
        var deviceIds = ResolveDeviceIds(deviceId, groupId, memberId);
        if (deviceIds.Count == 0)
            return this.OkData(Array.Empty<Object>());

        // 查询设备信息（名称映射）
        var devices = Device.FindAll(Device._.Id.In(deviceIds));
        var deviceNames = devices.ToDictionary(d => d.Id, d => d.Name ?? d.HostName ?? d.Mac ?? $"设备#{d.Id}");

        // 按粒度查询
        List<Object> series;
        if (useHourGranularity)
        {
            series = QueryHourlySeries(deviceIds, deviceNames, start, now);
        }
        else
        {
            series = QueryDailySeries(deviceIds, deviceNames, start, now);
        }

        return this.OkData(series);
    }

    /// <summary>解析设备 ID 列表（支持 deviceId/groupId/memberId 三种筛选）</summary>
    private static List<Int32> ResolveDeviceIds(Int32? deviceId, Int32? groupId, Int32? memberId)
    {
        if (deviceId.HasValue && deviceId.Value > 0)
            return [deviceId.Value];

        // 没有任何筛选 → 返回所有已识别设备
        if (!groupId.HasValue && !memberId.HasValue)
        {
            return Device.FindAll()
                .Where(d => !d.Mac.IsNullOrEmpty())
                .Select(d => d.Id)
                .ToList();
        }

        var exp = new WhereExpression();

        if (groupId.HasValue && groupId.Value > 0)
            exp &= Device._.GroupId == groupId.Value;

        if (memberId.HasValue && memberId.Value > 0)
            exp &= Device._.MemberId == memberId.Value;

        return Device.FindAll(exp).Select(d => d.Id).ToList();
    }

    /// <summary>查询小时级时间序列（用于 today 范围）</summary>
    private static List<Object> QueryHourlySeries(
        List<Int32> deviceIds,
        Dictionary<Int32, String> deviceNames,
        DateTime start,
        DateTime end)
    {
        // 批量查询该时间范围内所有设备的小时统计
        var stats = DeviceHourStat.FindAll(
            DeviceHourStat._.DeviceId.In(deviceIds) &
            DeviceHourStat._.StatHour >= start &
            DeviceHourStat._.StatHour < end);

        // 按 DeviceId 分组
        var groups = stats.GroupBy(s => s.DeviceId);

        var result = new List<Object>();
        foreach (var g in groups)
        {
            var deviceId = g.Key;
            var data = g
                .OrderBy(s => s.StatHour)
                .Select(s => new
                {
                    time = s.StatHour.ToString("yyyy-MM-dd HH:mm"),
                    rxBytes = s.RxBytes,
                    txBytes = s.TxBytes,
                    rxBytesMax = s.RxBytesMax,
                    txBytesMax = s.TxBytesMax,
                })
                .ToList();

            result.Add(new
            {
                deviceId,
                deviceName = deviceNames.GetValueOrDefault(deviceId, $"设备#{deviceId}"),
                data,
            });
        }

        return result;
    }

    /// <summary>查询天级时间序列（用于 7d/30d 范围）</summary>
    private static List<Object> QueryDailySeries(
        List<Int32> deviceIds,
        Dictionary<Int32, String> deviceNames,
        DateTime start,
        DateTime end)
    {
        var stats = DeviceDayStat.FindAll(
            DeviceDayStat._.DeviceId.In(deviceIds) &
            DeviceDayStat._.StatDay >= start &
            DeviceDayStat._.StatDay < end);

        var groups = stats.GroupBy(s => s.DeviceId);

        var result = new List<Object>();
        foreach (var g in groups)
        {
            var deviceId = g.Key;
            var data = g
                .OrderBy(s => s.StatDay)
                .Select(s => new
                {
                    time = s.StatDay.ToString("yyyy-MM-dd"),
                    rxBytes = s.RxBytes,
                    txBytes = s.TxBytes,
                    rxBytesMax = s.RxBytesMax,
                    txBytesMax = s.TxBytesMax,
                })
                .ToList();

            result.Add(new
            {
                deviceId,
                deviceName = deviceNames.GetValueOrDefault(deviceId, $"设备#{deviceId}"),
                data,
            });
        }

        return result;
    }
}
