using System;
using System.Collections.Generic;
using System.Linq;
using NewLife;
using NewLife.Log;
using NewLife.Threading;
using Rainbow.Entity;
using XCode;

namespace Rainbow.Services;

/// <summary>统计数据汇总服务。分钟→小时→天三级汇总（星尘监控模式）</summary>
/// <remarks>
/// 星尘监控聚合模式：
/// 1. 每小时执行：分钟表 → 小时表（SUM流量、MAX峰值、COUNT掉线）
/// 2. 每天执行：小时表 → 日表（SUM流量、MAX峰值）
/// 3. 每天执行：清理过期数据（分钟保留7天、小时保留90天、日保留365天）
/// </remarks>
public class StatAggregator
{
    private TimerX? _hourTimer;
    private TimerX? _dayTimer;
    private TimerX? _cleanupTimer;

    /// <summary>启动汇总定时器</summary>
    public void Start()
    {
        // 每小时第5分钟执行小时汇总（给采集器留缓冲）
        _hourTimer = new TimerX(AggregateHour, null, 5 * 60_000, 60 * 60_000) { Async = true };

        // 每天凌晨2:05执行日汇总
        _dayTimer = new TimerX(AggregateDay, null, ComputeDelayToNext(2, 5), 24 * 60 * 60_000) { Async = true };

        // 每天凌晨3:00执行数据清理
        _cleanupTimer = new TimerX(CleanupOldData, null, ComputeDelayToNext(3, 0), 24 * 60 * 60_000) { Async = true };

        XTrace.WriteLine("StatAggregator 已启动：小时汇总/日汇总/清理");
    }

    /// <summary>停止汇总</summary>
    public void Stop()
    {
        _hourTimer?.Dispose();
        _dayTimer?.Dispose();
        _cleanupTimer?.Dispose();
    }

    #region 小时汇总

    private void AggregateHour(Object? state)
    {
        var now = DateTime.Now;
        // 汇总上一个完整小时的数据
        var hourEnd = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);
        var hourStart = hourEnd.AddHours(-1);
        var statHour = hourStart; // 统计时间用小时起始

        try
        {
            AggregateInterfaceHour(hourStart, hourEnd, statHour);
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        try
        {
            AggregateDeviceHour(hourStart, hourEnd, statHour);
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        try
        {
            AggregateMemberHour(hourStart, hourEnd, statHour);
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }
    }

    /// <summary>网口分钟→小时汇总</summary>
    private void AggregateInterfaceHour(DateTime start, DateTime end, DateTime statHour)
    {
        // 查询该小时内的所有分钟记录
        var minutes = InterfaceStat.FindAll(InterfaceStat._.StatTime >= start & InterfaceStat._.StatTime < end);
        if (minutes.Count == 0) return;

        // 按网口分组汇总
        var groups = minutes.GroupBy(m => m.InterfaceName ?? "");
        foreach (var g in groups)
        {
            var ifName = g.Key;
            if (ifName.IsNullOrEmpty()) continue;

            var rxBytesSum = g.Sum(m => m.RxBytes);
            var txBytesSum = g.Sum(m => m.TxBytes);

            // 查找或创建小时统计记录
            var hour = InterfaceHourStat.Find(InterfaceHourStat._.InterfaceName == ifName & InterfaceHourStat._.StatHour == statHour);
            hour ??= new InterfaceHourStat { InterfaceName = ifName, StatHour = statHour };

            hour.RxBytes = rxBytesSum;
            hour.RxPackets = g.Sum(m => m.RxPackets);
            hour.RxBytesMax = g.Max(m => m.RxBytes);
            hour.RxPacketsMax = g.Max(m => m.RxPackets);
            hour.RxErrors = g.Sum(m => m.RxErrors);
            hour.RxDropped = g.Sum(m => m.RxDropped);
            hour.TxBytes = txBytesSum;
            hour.TxPackets = g.Sum(m => m.TxPackets);
            hour.TxBytesMax = g.Max(m => m.TxBytes);
            hour.TxPacketsMax = g.Max(m => m.TxPackets);
            hour.TxErrors = g.Sum(m => m.TxErrors);
            hour.TxDropped = g.Sum(m => m.TxDropped);
            hour.TxCarrier = g.Sum(m => m.TxCarrier);
            hour.RxMulticast = g.Sum(m => m.RxMulticast);

            // 统计掉线：TxCarrier 有变化即表示链路断开
            var carrierChanges = g.Where(m => m.TxCarrier > 0).Sum(m => m.TxCarrier);
            hour.OfflineCount = (Int32)carrierChanges;

            // 统计样本数（用于判断该小时数据完整性）
            if (hour.Id > 0)
                hour.Update();
            else
                hour.Insert();
        }

        XTrace.WriteLine("网口小时汇总完成：{0} 个网口，{1} 条分钟记录 → {2} 条小时记录，时间[{3:HH:mm}~{4:HH:mm}]",
            groups.Count(), minutes.Count, groups.Count(), start, end);
    }

    /// <summary>设备分钟→小时汇总</summary>
    private void AggregateDeviceHour(DateTime start, DateTime end, DateTime statHour)
    {
        var minutes = DeviceStat.FindAll(DeviceStat._.StatTime >= start & DeviceStat._.StatTime < end);
        if (minutes.Count == 0) return;

        // 预加载设备信息（MemberId/GroupId）
        var deviceIds = minutes.Select(m => m.DeviceId).Where(id => id > 0).Distinct().ToList();
        var devices = Device.FindAll(Device._.Id.In(deviceIds));
        var deviceMap = devices.ToDictionary(d => d.Id);

        var groups = minutes.GroupBy(m => m.DeviceId);
        foreach (var g in groups)
        {
            var deviceId = g.Key;
            if (deviceId <= 0) continue;

            var hour = DeviceHourStat.Find(DeviceHourStat._.DeviceId == deviceId & DeviceHourStat._.StatHour == statHour);
            hour ??= new DeviceHourStat { DeviceId = deviceId, StatHour = statHour };

            // 冗余填充 MemberId/GroupId
            if (deviceMap.TryGetValue(deviceId, out var dev))
            {
                hour.MemberId = dev.MemberId;
                hour.GroupId = dev.GroupId;
            }

            hour.RxBytes = g.Sum(m => m.RxBytes);
            hour.TxBytes = g.Sum(m => m.TxBytes);
            hour.RxBytesMax = g.Max(m => m.RxBytes);
            hour.TxBytesMax = g.Max(m => m.TxBytes);
            hour.ConnCountMax = g.Max(m => m.ConnCount);
            hour.TcpRetrans = g.Sum(m => m.TcpRetrans);
            hour.AvgRttMin = g.Where(m => m.AvgRtt > 0).Select(m => m.AvgRtt).DefaultIfEmpty(0).Min();
            hour.AvgRttMax = g.Where(m => m.AvgRtt > 0).Select(m => m.AvgRtt).DefaultIfEmpty(0).Max();
            hour.BlockedCount = g.Sum(m => m.BlockedCount);

            if (hour.Id > 0)
                hour.Update();
            else
                hour.Insert();
        }
    }

    #endregion

    #region 日汇总

    private void AggregateDay(Object? state)
    {
        var today = DateTime.Today;
        var dayStart = today.AddDays(-1); // 汇总昨天
        var dayEnd = today;

        try
        {
            AggregateInterfaceDay(dayStart, dayEnd);
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        try
        {
            AggregateDeviceDay(dayStart, dayEnd);
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        try
        {
            AggregateMemberDay(dayStart, dayEnd);
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }
    }

    /// <summary>网口小时→日汇总</summary>
    private void AggregateInterfaceDay(DateTime dayStart, DateTime dayEnd)
    {
        var statDay = dayStart.Date;

        var hours = InterfaceHourStat.FindAll(InterfaceHourStat._.StatHour >= dayStart & InterfaceHourStat._.StatHour < dayEnd);
        if (hours.Count == 0) return;

        var groups = hours.GroupBy(h => h.InterfaceName ?? "");
        foreach (var g in groups)
        {
            var ifName = g.Key;
            if (ifName.IsNullOrEmpty()) continue;

            var day = InterfaceDayStat.Find(InterfaceDayStat._.InterfaceName == ifName & InterfaceDayStat._.StatDay == statDay);
            day ??= new InterfaceDayStat { InterfaceName = ifName, StatDay = statDay };

            day.RxBytes = g.Sum(h => h.RxBytes);
            day.TxBytes = g.Sum(h => h.TxBytes);
            day.RxBytesMax = g.Max(h => h.RxBytes);
            day.TxBytesMax = g.Max(h => h.TxBytes);
            day.RxErrors = g.Sum(h => h.RxErrors);
            day.RxDropped = g.Sum(h => h.RxDropped);
            day.TxErrors = g.Sum(h => h.TxErrors);
            day.TxDropped = g.Sum(h => h.TxDropped);
            day.TxCarrier = g.Sum(h => h.TxCarrier);
            day.OfflineCount = g.Sum(h => h.OfflineCount);

            if (day.Id > 0)
                day.Update();
            else
                day.Insert();
        }

        XTrace.WriteLine("网口日汇总完成：{0} 个网口，{1} 条小时记录 → {2} 条日记录，日期 {3:yyyy-MM-dd}",
            groups.Count(), hours.Count, groups.Count(), statDay);
    }

    /// <summary>设备小时→日汇总</summary>
    private void AggregateDeviceDay(DateTime dayStart, DateTime dayEnd)
    {
        var statDay = dayStart.Date;

        var hours = DeviceHourStat.FindAll(DeviceHourStat._.StatHour >= dayStart & DeviceHourStat._.StatHour < dayEnd);
        if (hours.Count == 0) return;

        // 日级已冗余 MemberId/GroupId，直接从小时记录继承
        var groups = hours.GroupBy(h => h.DeviceId);
        foreach (var g in groups)
        {
            var deviceId = g.Key;
            if (deviceId <= 0) continue;

            var day = DeviceDayStat.Find(DeviceDayStat._.DeviceId == deviceId & DeviceDayStat._.StatDay == statDay);
            day ??= new DeviceDayStat { DeviceId = deviceId, StatDay = statDay };

            // 冗余字段从第一条小时记录继承
            var first = g.First();
            day.MemberId = first.MemberId;
            day.GroupId = first.GroupId;

            day.RxBytes = g.Sum(h => h.RxBytes);
            day.TxBytes = g.Sum(h => h.TxBytes);
            day.RxBytesMax = g.Max(h => h.RxBytes);
            day.TxBytesMax = g.Max(h => h.TxBytes);
            day.TotalConns = g.Sum(h => (Int64)h.ConnCountMax);
            day.BlockedCount = g.Sum(h => h.BlockedCount);
            day.TcpRetrans = g.Sum(h => h.TcpRetrans);

            if (day.Id > 0)
                day.Update();
            else
                day.Insert();
        }
    }

    /// <summary>成员分钟→小时汇总</summary>
    private void AggregateMemberHour(DateTime start, DateTime end, DateTime statHour)
    {
        var minutes = MemberStat.FindAll(MemberStat._.StatTime >= start & MemberStat._.StatTime < end);
        if (minutes.Count == 0) return;

        var groups = minutes.GroupBy(m => m.MemberId);
        foreach (var g in groups)
        {
            var memberId = g.Key;
            if (memberId <= 0) continue;

            var hour = MemberHourStat.Find(MemberHourStat._.MemberId == memberId & MemberHourStat._.StatHour == statHour);
            hour ??= new MemberHourStat { MemberId = memberId, StatHour = statHour };

            hour.RxBytes = g.Sum(m => m.RxBytes);
            hour.TxBytes = g.Sum(m => m.TxBytes);
            hour.RxBytesMax = g.Max(m => m.RxBytes);
            hour.TxBytesMax = g.Max(m => m.TxBytes);
            hour.DeviceCount = g.Max(m => m.DeviceCount);
            hour.TotalConns = g.Max(m => m.TotalConns);
            hour.TcpRetrans = g.Sum(m => m.TcpRetrans);
            hour.BlockedCount = g.Sum(m => m.BlockedCount);
            hour.DnsQueries = g.Sum(m => m.DnsQueries);
            hour.OnlineSeconds = g.Max(m => m.OnlineSeconds);
            hour.AvgRttMin = g.Where(m => m.AvgRtt > 0).Select(m => m.AvgRtt).DefaultIfEmpty(0).Min();
            hour.AvgRttMax = g.Where(m => m.AvgRtt > 0).Select(m => m.AvgRtt).DefaultIfEmpty(0).Max();

            if (hour.Id > 0)
                hour.Update();
            else
                hour.Insert();
        }
    }

    /// <summary>成员小时→日汇总</summary>
    private void AggregateMemberDay(DateTime dayStart, DateTime dayEnd)
    {
        var statDay = dayStart.Date;

        var hours = MemberHourStat.FindAll(MemberHourStat._.StatHour >= dayStart & MemberHourStat._.StatHour < dayEnd);
        if (hours.Count == 0) return;

        var groups = hours.GroupBy(h => h.MemberId);
        foreach (var g in groups)
        {
            var memberId = g.Key;
            if (memberId <= 0) continue;

            var day = MemberDayStat.Find(MemberDayStat._.MemberId == memberId & MemberDayStat._.StatDay == statDay);
            day ??= new MemberDayStat { MemberId = memberId, StatDay = statDay };

            day.RxBytes = g.Sum(h => h.RxBytes);
            day.TxBytes = g.Sum(h => h.TxBytes);
            day.RxBytesMax = g.Max(h => h.RxBytes);
            day.TxBytesMax = g.Max(h => h.TxBytes);
            day.DeviceCount = g.Max(h => h.DeviceCount);
            day.BlockedCount = g.Sum(h => h.BlockedCount);
            day.TcpRetrans = g.Sum(h => h.TcpRetrans);
            day.OnlineSeconds = g.Sum(h => h.OnlineSeconds);

            if (day.Id > 0)
                day.Update();
            else
                day.Insert();
        }
    }

    #endregion

    #region 数据清理

    /// <summary>清理过期统计数据</summary>
    private void CleanupOldData(Object? state)
    {
        var now = DateTime.Now;

        try
        {
            // 分钟级保留 7 天
            var minuteKeep = now.AddDays(-7);
            var deletedMin = InterfaceStat.Delete(InterfaceStat._.StatTime < minuteKeep);
            deletedMin += DeviceStat.Delete(DeviceStat._.StatTime < minuteKeep);
            deletedMin += MemberStat.Delete(MemberStat._.StatTime < minuteKeep);
            XTrace.WriteLine("清理分钟统计：删除 {0} 条（7天前）", deletedMin);
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        try
        {
            // 小时级保留 90 天
            var hourKeep = now.AddDays(-90);
            var deletedHour = InterfaceHourStat.Delete(InterfaceHourStat._.StatHour < hourKeep);
            deletedHour += DeviceHourStat.Delete(DeviceHourStat._.StatHour < hourKeep);
            deletedHour += MemberHourStat.Delete(MemberHourStat._.StatHour < hourKeep);
            XTrace.WriteLine("清理小时统计：删除 {0} 条（90天前）", deletedHour);
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        try
        {
            // 日级保留 365 天
            var dayKeep = now.AddDays(-365);
            var deletedDay = InterfaceDayStat.Delete(InterfaceDayStat._.StatDay < dayKeep);
            deletedDay += DeviceDayStat.Delete(DeviceDayStat._.StatDay < dayKeep);
            deletedDay += MemberDayStat.Delete(MemberDayStat._.StatDay < dayKeep);
            XTrace.WriteLine("清理日统计：删除 {0} 条（365天前）", deletedDay);
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }
    }

    #endregion

    #region 辅助方法

    /// <summary>计算到下一个指定时间的延迟毫秒数</summary>
    /// <param name="hour">目标小时（0-23）</param>
    /// <param name="minute">目标分钟（0-59）</param>
    private static Int32 ComputeDelayToNext(Int32 hour, Int32 minute)
    {
        var now = DateTime.Now;
        var target = new DateTime(now.Year, now.Month, now.Day, hour, minute, 0);
        if (target <= now) target = target.AddDays(1);
        return (Int32)(target - now).TotalMilliseconds;
    }

    #endregion
}
