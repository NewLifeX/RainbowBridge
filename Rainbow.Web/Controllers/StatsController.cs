using Microsoft.AspNetCore.Mvc;
using NewLife;
using NewLife.Web;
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
    /// granularity 可选：auto（根据 range 自动选择）/minute/hour/day。
    /// </remarks>
    /// <param name="deviceId">设备编号，null=全部</param>
    /// <param name="groupId">分组编号，null=全部</param>
    /// <param name="memberId">成员编号，null=全部</param>
    /// <param name="range">时间范围：today/7d/30d</param>
    /// <param name="granularity">粒度：auto/minute/hour/day</param>
    /// <returns>多设备时间序列</returns>
    [HttpGet("devices")]
    public ActionResult GetDeviceStats(
        [FromQuery] Int32? deviceId = null,
        [FromQuery] Int32? groupId = null,
        [FromQuery] Int32? memberId = null,
        [FromQuery] String? range = "today",
        [FromQuery] String? granularity = "auto")
    {
        var (start, end, useGran) = ResolveTimeRange(range, granularity);

        // 确定筛选的设备 ID 列表
        var deviceIds = ResolveDeviceIds(deviceId, groupId, memberId);
        if (deviceIds.Count == 0)
            return this.OkData(Array.Empty<Object>());

        // 查询设备信息（名称映射）
        var devices = Device.FindAll(Device._.Id.In(deviceIds));
        var deviceNames = devices.ToDictionary(d => d.Id, d => d.Name ?? d.HostName ?? d.Mac ?? $"设备#{d.Id}");

        // 按粒度查询
        List<Object> series = useGran switch
        {
            "minute" => QueryMinuteSeries(deviceIds, deviceNames, start, end),
            "hour" => QueryHourlySeries(deviceIds, deviceNames, start, end),
            "day" => QueryDailySeries(deviceIds, deviceNames, start, end),
            _ => QueryHourlySeries(deviceIds, deviceNames, start, end),
        };

        return this.OkData(series);
    }

    /// <summary>解析时间范围和粒度</summary>
    private static (DateTime start, DateTime end, String granularity) ResolveTimeRange(String? range, String? granularity)
    {
        var now = DateTime.Now;
        DateTime start;
        String gran;

        switch (range?.ToLower())
        {
            case "7d":
                start = now.AddDays(-7).Date;
                break;
            case "30d":
                start = now.AddDays(-30).Date;
                break;
            default: // today
                start = now.Date;
                break;
        }

        // 用户指定粒度优先
        if (!granularity.IsNullOrEmpty() && granularity != "auto")
            gran = granularity.ToLower();
        else
        {
            // auto：根据时间范围自动选择
            gran = range?.ToLower() switch
            {
                "7d" => "day",
                "30d" => "day",
                _ => "hour", // today → 小时
            };
        }

        return (start, now, gran);
    }

    /// <summary>查询分钟级时间序列（粒度最细，适合查看短期细节）</summary>
    private static List<Object> QueryMinuteSeries(
        List<Int32> deviceIds,
        Dictionary<Int32, String> deviceNames,
        DateTime start,
        DateTime end)
    {
        var stats = DeviceStat.FindAll(
            DeviceStat._.DeviceId.In(deviceIds) &
            DeviceStat._.StatTime >= start &
            DeviceStat._.StatTime < end);

        var groups = stats.GroupBy(s => s.DeviceId);
        var result = new List<Object>();
        foreach (var g in groups)
        {
            var deviceId = g.Key;
            var data = g
                .OrderBy(s => s.StatTime)
                .Select(s => new
                {
                    time = s.StatTime.ToString("yyyy-MM-dd HH:mm"),
                    rxBytes = s.RxBytes,
                    txBytes = s.TxBytes,
                    rxPackets = s.RxPackets,
                    txPackets = s.TxPackets,
                    connCount = s.ConnCount,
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

    /// <summary>获取网卡流量趋势数据</summary>
    /// <remarks>
    /// 返回指定网口的 Rx/Tx 时间序列，包括字节/包/错误/丢包等多维指标。
    /// granularity 可选：auto（根据 range 自动选择）/minute/hour/day。
    /// </remarks>
    /// <param name="interfaceName">网口名，null=全部</param>
    /// <param name="range">时间范围：today/7d/30d</param>
    /// <param name="granularity">粒度：auto/minute/hour/day</param>
    /// <returns>多网口时间序列</returns>
    [HttpGet("interfaces")]
    public ActionResult GetInterfaceStats(
        [FromQuery] String? interfaceName = null,
        [FromQuery] String? range = "today",
        [FromQuery] String? granularity = "auto")
    {
        var (start, end, gran) = ResolveTimeRange(range, granularity);

        switch (gran)
        {
            case "minute":
                return this.OkData(QueryInterfaceMinuteSeries(interfaceName, start, end));
            case "hour":
                return this.OkData(QueryInterfaceHourSeries(interfaceName, start, end));
            case "day":
                return this.OkData(QueryInterfaceDaySeries(interfaceName, start, end));
            default:
                return this.OkData(QueryInterfaceHourSeries(interfaceName, start, end));
        }
    }

    /// <summary>查询网口分钟级时间序列</summary>
    private static List<Object> QueryInterfaceMinuteSeries(String? interfaceName, DateTime start, DateTime end)
    {
        var exp = InterfaceStat._.StatTime >= start & InterfaceStat._.StatTime < end;
        if (!interfaceName.IsNullOrEmpty())
            exp &= InterfaceStat._.InterfaceName == interfaceName;

        var stats = InterfaceStat.FindAll(exp);
        var groups = stats.GroupBy(s => s.InterfaceName ?? "");
        var result = new List<Object>();
        foreach (var g in groups)
        {
            var name = g.Key;
            if (name.IsNullOrEmpty()) continue;

            result.Add(new
            {
                interfaceName = name,
                data = g.OrderBy(s => s.StatTime).Select(s => new
                {
                    time = s.StatTime.ToString("yyyy-MM-dd HH:mm"),
                    rxBytes = s.RxBytes,
                    txBytes = s.TxBytes,
                    rxPackets = s.RxPackets,
                    txPackets = s.TxPackets,
                    rxErrors = s.RxErrors,
                    rxDropped = s.RxDropped,
                    txErrors = s.TxErrors,
                    txDropped = s.TxDropped,
                }).ToList(),
            });
        }
        return result;
    }

    /// <summary>查询网口小时级时间序列</summary>
    private static List<Object> QueryInterfaceHourSeries(String? interfaceName, DateTime start, DateTime end)
    {
        var exp = InterfaceHourStat._.StatHour >= start & InterfaceHourStat._.StatHour < end;
        if (!interfaceName.IsNullOrEmpty())
            exp &= InterfaceHourStat._.InterfaceName == interfaceName;

        var stats = InterfaceHourStat.FindAll(exp);
        var groups = stats.GroupBy(s => s.InterfaceName ?? "");
        var result = new List<Object>();
        foreach (var g in groups)
        {
            var name = g.Key;
            if (name.IsNullOrEmpty()) continue;

            result.Add(new
            {
                interfaceName = name,
                data = g.OrderBy(s => s.StatHour).Select(s => new
                {
                    time = s.StatHour.ToString("yyyy-MM-dd HH:mm"),
                    rxBytes = s.RxBytes,
                    txBytes = s.TxBytes,
                    rxPackets = s.RxPackets,
                    txPackets = s.TxPackets,
                    rxBytesMax = s.RxBytesMax,
                    txBytesMax = s.TxBytesMax,
                    rxPacketsMax = s.RxPacketsMax,
                    rxErrors = s.RxErrors,
                    rxDropped = s.RxDropped,
                    txErrors = s.TxErrors,
                    txDropped = s.TxDropped,
                    rxMulticast = s.RxMulticast,
                    offlineCount = s.OfflineCount,
                }).ToList(),
            });
        }
        return result;
    }

    /// <summary>查询网口天级时间序列</summary>
    private static List<Object> QueryInterfaceDaySeries(String? interfaceName, DateTime start, DateTime end)
    {
        var exp = InterfaceDayStat._.StatDay >= start & InterfaceDayStat._.StatDay < end;
        if (!interfaceName.IsNullOrEmpty())
            exp &= InterfaceDayStat._.InterfaceName == interfaceName;

        var stats = InterfaceDayStat.FindAll(exp);
        var groups = stats.GroupBy(s => s.InterfaceName ?? "");
        var result = new List<Object>();
        foreach (var g in groups)
        {
            var name = g.Key;
            if (name.IsNullOrEmpty()) continue;

            result.Add(new
            {
                interfaceName = name,
                data = g.OrderBy(s => s.StatDay).Select(s => new
                {
                    time = s.StatDay.ToString("yyyy-MM-dd"),
                    rxBytes = s.RxBytes,
                    txBytes = s.TxBytes,
                    rxBytesMax = s.RxBytesMax,
                    txBytesMax = s.TxBytesMax,
                    rxErrors = s.RxErrors,
                    rxDropped = s.RxDropped,
                    txErrors = s.TxErrors,
                    txDropped = s.TxDropped,
                    txCarrier = s.TxCarrier,
                    offlineCount = s.OfflineCount,
                }).ToList(),
            });
        }
        return result;
    }

    /// <summary>获取设备流量明细（分页列表）。支持排序、搜索、分页</summary>
    /// <param name="deviceId">设备编号</param>
    /// <param name="groupId">分组编号</param>
    /// <param name="memberId">成员编号</param>
    /// <param name="range">时间范围：today/7d/30d</param>
    /// <param name="granularity">粒度：auto/minute/hour/day</param>
    /// <param name="pageIndex">页码，从1开始</param>
    /// <param name="pageSize">每页条数</param>
    /// <param name="sort">排序字段</param>
    /// <param name="desc">是否降序</param>
    /// <param name="search">搜索关键字（设备名/IP）</param>
    [HttpGet("devices/detail")]
    public ActionResult GetDeviceStatsDetail(
        [FromQuery] Int32? deviceId = null,
        [FromQuery] Int32? groupId = null,
        [FromQuery] Int32? memberId = null,
        [FromQuery] String? range = "today",
        [FromQuery] String? granularity = "auto",
        [FromQuery] Int32 pageIndex = 1,
        [FromQuery] Int32 pageSize = 20,
        [FromQuery] String? sort = null,
        [FromQuery] Boolean desc = false,
        [FromQuery] String? search = null)
    {
        var (start, end, useGran) = ResolveTimeRange(range, granularity);

        // 确定筛选的设备 ID 列表
        var deviceIds = ResolveDeviceIds(deviceId, groupId, memberId);
        if (deviceIds.Count == 0)
            return this.OkPage(Array.Empty<Object>(), new Pager { PageIndex = pageIndex, PageSize = pageSize });

        // 查询设备信息
        var devices = Device.FindAll(Device._.Id.In(deviceIds));
        var deviceNames = devices.ToDictionary(d => d.Id, d => d.Name ?? d.HostName ?? d.Mac ?? $"设备#{d.Id}");

        // 按粒度查询明细
        var pager = new Pager { PageIndex = pageIndex, PageSize = pageSize };
        if (!sort.IsNullOrEmpty())
        {
            pager.Sort = sort;
            pager.Desc = desc;
        }

        List<Object> records;
        switch (useGran)
        {
            case "minute":
                records = QueryMinuteDetail(deviceIds, deviceNames, start, end, pager, search);
                break;
            case "hour":
                records = QueryHourDetail(deviceIds, deviceNames, start, end, pager, search);
                break;
            case "day":
                records = QueryDayDetail(deviceIds, deviceNames, start, end, pager, search);
                break;
            default:
                records = QueryHourDetail(deviceIds, deviceNames, start, end, pager, search);
                break;
        }

        return this.OkPage(records, pager);
    }

    /// <summary>查询分钟级明细（分页）</summary>
    private static List<Object> QueryMinuteDetail(
        List<Int32> deviceIds,
        Dictionary<Int32, String> deviceNames,
        DateTime start,
        DateTime end,
        Pager pager,
        String? search)
    {
        var exp = DeviceStat._.DeviceId.In(deviceIds) &
                  DeviceStat._.StatTime >= start &
                  DeviceStat._.StatTime < end;

        if (!search.IsNullOrEmpty())
            exp &= DeviceStat._.IP.Contains(search);

        var list = DeviceStat.FindAll(exp, pager);

        return list.Select(s => new
        {
            deviceId = s.DeviceId,
            deviceName = deviceNames.GetValueOrDefault(s.DeviceId, $"设备#{s.DeviceId}"),
            time = s.StatTime.ToString("yyyy-MM-dd HH:mm"),
            rxBytes = s.RxBytes,
            txBytes = s.TxBytes,
            rxPackets = s.RxPackets,
            txPackets = s.TxPackets,
            connCount = s.ConnCount,
            ip = s.IP,
        } as Object).ToList();
    }

    /// <summary>查询小时级明细（分页）</summary>
    private static List<Object> QueryHourDetail(
        List<Int32> deviceIds,
        Dictionary<Int32, String> deviceNames,
        DateTime start,
        DateTime end,
        Pager pager,
        String? search)
    {
        var exp = DeviceHourStat._.DeviceId.In(deviceIds) &
                  DeviceHourStat._.StatHour >= start &
                  DeviceHourStat._.StatHour < end;

        if (!search.IsNullOrEmpty())
            exp &= DeviceHourStat._.DeviceId.In(deviceNames.Where(x => x.Value.Contains(search)).Select(x => x.Key).ToList());

        var list = DeviceHourStat.FindAll(exp, pager);

        return list.Select(s => new
        {
            deviceId = s.DeviceId,
            deviceName = deviceNames.GetValueOrDefault(s.DeviceId, $"设备#{s.DeviceId}"),
            time = s.StatHour.ToString("yyyy-MM-dd HH:mm"),
            rxBytes = s.RxBytes,
            txBytes = s.TxBytes,
            rxBytesMax = s.RxBytesMax,
            txBytesMax = s.TxBytesMax,
            connCountMax = s.ConnCountMax,
        } as Object).ToList();
    }

    /// <summary>查询天级明细（分页）</summary>
    private static List<Object> QueryDayDetail(
        List<Int32> deviceIds,
        Dictionary<Int32, String> deviceNames,
        DateTime start,
        DateTime end,
        Pager pager,
        String? search)
    {
        var exp = DeviceDayStat._.DeviceId.In(deviceIds) &
                  DeviceDayStat._.StatDay >= start &
                  DeviceDayStat._.StatDay < end;

        if (!search.IsNullOrEmpty())
            exp &= DeviceDayStat._.DeviceId.In(deviceNames.Where(x => x.Value.Contains(search)).Select(x => x.Key).ToList());

        var list = DeviceDayStat.FindAll(exp, pager);

        return list.Select(s => new
        {
            deviceId = s.DeviceId,
            deviceName = deviceNames.GetValueOrDefault(s.DeviceId, $"设备#{s.DeviceId}"),
            time = s.StatDay.ToString("yyyy-MM-dd"),
            rxBytes = s.RxBytes,
            txBytes = s.TxBytes,
            rxBytesMax = s.RxBytesMax,
            txBytesMax = s.TxBytesMax,
            totalConns = s.TotalConns,
        } as Object).ToList();
    }

    /// <summary>获取仪表盘累计统计数据</summary>
    /// <remarks>
    /// 返回今天/昨天/本周/本月的总流量，从 InterfaceDayStat 和 DeviceDayStat 汇总。
    /// 适用于仪表盘展示累计流量卡片。
    /// </remarks>
    [HttpGet("summary")]
    public ActionResult GetStatsSummary()
    {
        var today = DateTime.Today;

        // 今天网口总流量（从 InterfaceHourStat 实时汇总）
        var todayInterfaces = InterfaceHourStat.FindAll(
            InterfaceHourStat._.StatHour >= today);
        var todayRx = todayInterfaces.Sum(s => s.RxBytes);
        var todayTx = todayInterfaces.Sum(s => s.TxBytes);
        var todayErrors = todayInterfaces.Sum(s => s.RxErrors + s.TxErrors);
        var todayDropped = todayInterfaces.Sum(s => s.RxDropped + s.TxDropped);

        // 昨天网口总流量
        var yesterday = today.AddDays(-1);
        var yesterdayInterfaces = InterfaceDayStat.FindAll(
            InterfaceDayStat._.StatDay == yesterday);
        var yesterdayRx = yesterdayInterfaces.Sum(s => s.RxBytes);
        var yesterdayTx = yesterdayInterfaces.Sum(s => s.TxBytes);

        // 本月总流量（从本月所有日统计汇总）
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var monthInterfaces = InterfaceDayStat.FindAll(
            InterfaceDayStat._.StatDay >= monthStart);
        var monthRx = monthInterfaces.Sum(s => s.RxBytes);
        var monthTx = monthInterfaces.Sum(s => s.TxBytes);

        // 在线设备数
        var onlineDevices = Device.FindCount(Device._.Online == true);

        return Ok(new
        {
            today = new { rxBytes = todayRx, txBytes = todayTx, total = todayRx + todayTx, errors = todayErrors, dropped = todayDropped },
            yesterday = new { rxBytes = yesterdayRx, txBytes = yesterdayTx, total = yesterdayRx + yesterdayTx },
            month = new { rxBytes = monthRx, txBytes = monthTx, total = monthRx + monthTx },
            onlineDevices,
        });
    }

    #region 用户流量统计

    /// <summary>获取用户流量趋势数据（图表用）</summary>
    [HttpGet("members")]
    public ActionResult GetMemberStats(
        [FromQuery] Int32? memberId = null,
        [FromQuery] String? range = "today",
        [FromQuery] String? granularity = "auto")
    {
        var (start, end, useGran) = ResolveTimeRange(range, granularity);

        var members = Member.FindAll();
        if (members.Count == 0)
            return this.OkData(Array.Empty<Object>());

        // 筛选指定用户
        var targetMembers = memberId.HasValue
            ? members.Where(m => m.Id == memberId.Value).ToList()
            : members;
        var memberNames = targetMembers.ToDictionary(m => m.Id, m => m.DisplayName ?? m.Name ?? $"用户#{m.Id}");

        List<Object> series = useGran switch
        {
            "minute" => QueryMemberMinuteSeries(targetMembers.Select(m => m.Id).ToList(), memberNames, start, end),
            "hour" => QueryMemberHourSeries(targetMembers.Select(m => m.Id).ToList(), memberNames, start, end),
            "day" => QueryMemberDaySeries(targetMembers.Select(m => m.Id).ToList(), memberNames, start, end),
            _ => QueryMemberHourSeries(targetMembers.Select(m => m.Id).ToList(), memberNames, start, end),
        };

        return this.OkData(series);
    }

    /// <summary>获取用户流量明细（分页列表）</summary>
    [HttpGet("members/detail")]
    public ActionResult GetMemberStatsDetail(
        [FromQuery] Int32? memberId = null,
        [FromQuery] String? range = "today",
        [FromQuery] String? granularity = "auto",
        [FromQuery] Int32 pageIndex = 1,
        [FromQuery] Int32 pageSize = 20,
        [FromQuery] String? sort = null,
        [FromQuery] Boolean desc = false,
        [FromQuery] String? search = null)
    {
        var (start, end, useGran) = ResolveTimeRange(range, granularity);

        var members = Member.FindAll();
        if (members.Count == 0)
            return this.OkPage(Array.Empty<Object>(), new Pager { PageIndex = pageIndex, PageSize = pageSize });

        var targetMemberIds = memberId.HasValue
            ? [memberId.Value]
            : members.Select(m => m.Id).ToList();
        var memberNames = members.ToDictionary(m => m.Id, m => m.DisplayName ?? m.Name ?? $"用户#{m.Id}");

        var pager = new Pager { PageIndex = pageIndex, PageSize = pageSize };
        if (!sort.IsNullOrEmpty()) { pager.Sort = sort; pager.Desc = desc; }

        List<Object> records;
        switch (useGran)
        {
            case "minute":
                records = QueryMemberMinuteDetail(targetMemberIds, memberNames, start, end, pager, search);
                break;
            case "hour":
                records = QueryMemberHourDetail(targetMemberIds, memberNames, start, end, pager, search);
                break;
            case "day":
                records = QueryMemberDayDetail(targetMemberIds, memberNames, start, end, pager, search);
                break;
            default:
                records = QueryMemberHourDetail(targetMemberIds, memberNames, start, end, pager, search);
                break;
        }

        return this.OkPage(records, pager);
    }

    // ── 图表查询 ──

    private static List<Object> QueryMemberMinuteSeries(
        List<Int32> memberIds, Dictionary<Int32, String> memberNames, DateTime start, DateTime end)
    {
        var stats = MemberStat.FindAll(MemberStat._.MemberId.In(memberIds) & MemberStat._.StatTime >= start & MemberStat._.StatTime < end);
        var groups = stats.GroupBy(s => s.MemberId);
        var result = new List<Object>();
        foreach (var g in groups)
        {
            var data = g.OrderBy(s => s.StatTime).Select(s => new
            {
                time = s.StatTime.ToString("yyyy-MM-dd HH:mm"),
                rxBytes = s.RxBytes,
                txBytes = s.TxBytes,
                rxBytesMax = s.RxBytes,
                txBytesMax = s.TxBytes,
                totalConns = s.TotalConns,
                dnsQueries = s.DnsQueries,
                blockedCount = s.BlockedCount,
                deviceCount = s.DeviceCount,
            }).ToList();
            result.Add(new { memberId = g.Key, memberName = memberNames.GetValueOrDefault(g.Key, $"用户#{g.Key}"), data });
        }
        return result;
    }

    private static List<Object> QueryMemberHourSeries(
        List<Int32> memberIds, Dictionary<Int32, String> memberNames, DateTime start, DateTime end)
    {
        var stats = MemberHourStat.FindAll(MemberHourStat._.MemberId.In(memberIds) & MemberHourStat._.StatHour >= start & MemberHourStat._.StatHour < end);
        var groups = stats.GroupBy(s => s.MemberId);
        var result = new List<Object>();
        foreach (var g in groups)
        {
            var data = g.OrderBy(s => s.StatHour).Select(s => new
            {
                time = s.StatHour.ToString("yyyy-MM-dd HH:mm"),
                rxBytes = s.RxBytes,
                txBytes = s.TxBytes,
                rxBytesMax = s.RxBytesMax,
                txBytesMax = s.TxBytesMax,
                totalConns = s.TotalConns,
            }).ToList();
            result.Add(new { memberId = g.Key, memberName = memberNames.GetValueOrDefault(g.Key, $"用户#{g.Key}"), data });
        }
        return result;
    }

    private static List<Object> QueryMemberDaySeries(
        List<Int32> memberIds, Dictionary<Int32, String> memberNames, DateTime start, DateTime end)
    {
        var stats = MemberDayStat.FindAll(MemberDayStat._.MemberId.In(memberIds) & MemberDayStat._.StatDay >= start & MemberDayStat._.StatDay < end);
        var groups = stats.GroupBy(s => s.MemberId);
        var result = new List<Object>();
        foreach (var g in groups)
        {
            var data = g.OrderBy(s => s.StatDay).Select(s => new
            {
                time = s.StatDay.ToString("yyyy-MM-dd"),
                rxBytes = s.RxBytes,
                txBytes = s.TxBytes,
                rxBytesMax = s.RxBytesMax,
                txBytesMax = s.TxBytesMax,
                deviceCount = s.DeviceCount,
            }).ToList();
            result.Add(new { memberId = g.Key, memberName = memberNames.GetValueOrDefault(g.Key, $"用户#{g.Key}"), data });
        }
        return result;
    }

    // ── 明细分页查询 ──

    private static List<Object> QueryMemberMinuteDetail(
        List<Int32> memberIds, Dictionary<Int32, String> memberNames, DateTime start, DateTime end, Pager pager, String? search)
    {
        var exp = MemberStat._.MemberId.In(memberIds) & MemberStat._.StatTime >= start & MemberStat._.StatTime < end;
        var list = MemberStat.FindAll(exp, pager);
        return list.Select(s => new
        {
            memberId = s.MemberId,
            memberName = memberNames.GetValueOrDefault(s.MemberId, $"用户#{s.MemberId}"),
            time = s.StatTime.ToString("yyyy-MM-dd HH:mm"),
            rxBytes = s.RxBytes,
            txBytes = s.TxBytes,
            totalConns = s.TotalConns,
            dnsQueries = s.DnsQueries,
            blockedCount = s.BlockedCount,
            deviceCount = s.DeviceCount,
        } as Object).ToList();
    }

    private static List<Object> QueryMemberHourDetail(
        List<Int32> memberIds, Dictionary<Int32, String> memberNames, DateTime start, DateTime end, Pager pager, String? search)
    {
        var exp = MemberHourStat._.MemberId.In(memberIds) & MemberHourStat._.StatHour >= start & MemberHourStat._.StatHour < end;
        var list = MemberHourStat.FindAll(exp, pager);
        return list.Select(s => new
        {
            memberId = s.MemberId,
            memberName = memberNames.GetValueOrDefault(s.MemberId, $"用户#{s.MemberId}"),
            time = s.StatHour.ToString("yyyy-MM-dd HH:mm"),
            rxBytes = s.RxBytes,
            txBytes = s.TxBytes,
            rxBytesMax = s.RxBytesMax,
            txBytesMax = s.TxBytesMax,
            totalConns = s.TotalConns,
        } as Object).ToList();
    }

    private static List<Object> QueryMemberDayDetail(
        List<Int32> memberIds, Dictionary<Int32, String> memberNames, DateTime start, DateTime end, Pager pager, String? search)
    {
        var exp = MemberDayStat._.MemberId.In(memberIds) & MemberDayStat._.StatDay >= start & MemberDayStat._.StatDay < end;
        var list = MemberDayStat.FindAll(exp, pager);
        return list.Select(s => new
        {
            memberId = s.MemberId,
            memberName = memberNames.GetValueOrDefault(s.MemberId, $"用户#{s.MemberId}"),
            time = s.StatDay.ToString("yyyy-MM-dd"),
            rxBytes = s.RxBytes,
            txBytes = s.TxBytes,
            rxBytesMax = s.RxBytesMax,
            txBytesMax = s.TxBytesMax,
            deviceCount = s.DeviceCount,
        } as Object).ToList();
    }

    #endregion
}
