using System;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using NewLife;
using NewLife.Log;
using NewLife.Threading;
using Rainbow.Entity;

namespace Rainbow.Services;

/// <summary>设备网络阻断服务。统一"防火墙 MAC 级 DROP + 同步 Device.Enable 状态"，供终端管理与家庭管控共用</summary>
/// <remarks>
/// 消除此前 DeviceController（仅改数据库字段）与 FamilyController（仅调 iptables）的双轨断链：
/// 两处拉黑统一走本服务，既更新实体状态又真正联动防火墙。
/// </remarks>
public class DeviceBlockService
{
    private readonly IFirewallAdapter _firewall;

    /// <summary>MAC 地址格式校验（冒号或连字符分隔的 6 组十六进制）</summary>
    private static readonly Regex _macRegex = new(@"^([0-9A-Fa-f]{2}[:-]){5}[0-9A-Fa-f]{2}$", RegexOptions.Compiled);

    /// <summary>日志实例</summary>
    public ILog Log { get; set; } = Logger.Null;

    /// <summary>构造设备阻断服务</summary>
    /// <param name="firewall">防火墙适配器</param>
    public DeviceBlockService(IFirewallAdapter firewall) => _firewall = firewall ?? throw new ArgumentNullException(nameof(firewall));

    /// <summary>校验 MAC 地址格式是否合法</summary>
    /// <param name="mac">MAC 地址</param>
    /// <returns>合法返回 true</returns>
    public static Boolean IsValidMac(String mac) => !mac.IsNullOrEmpty() && _macRegex.IsMatch(mac);

    /// <summary>阻断指定 MAC 设备：调用防火墙 DROP，并同步 Device.Enable=false</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>防火墙操作是否成功</returns>
    public async Task<Boolean> BlockAsync(String mac)
    {
        if (!IsValidMac(mac)) throw new ArgumentException($"非法 MAC 地址：{mac}", nameof(mac));

        var ok = await _firewall.BlockMacAsync(mac);

        // 持久化防火墙规则，确保软路由重启后仍然生效
        if (ok)
        {
            try
            {
                await _firewall.SaveAsync();
                Log.Info("[DeviceBlock] 阻断 {0}：防火墙规则已持久化", mac);
            }
            catch (Exception ex)
            {
                Log.Warn("[DeviceBlock] 持久化防火墙规则失败：{0}", ex.Message);
            }
        }

        // 同步实体状态（即使防火墙失败也标记，保持状态一致，便于后续重试）
        var device = Device.FindByMac(mac);
        if (device != null && device.Enable)
        {
            device.Enable = false;
            device.Update();
        }

        Log.Info("[DeviceBlock] 阻断 {0}：防火墙 {1}", mac, ok ? "成功" : "失败");
        return ok;
    }

    /// <summary>解除指定 MAC 设备阻断：移除防火墙 DROP，并同步 Device.Enable=true</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>防火墙操作是否成功</returns>
    public async Task<Boolean> UnblockAsync(String mac)
    {
        if (!IsValidMac(mac)) throw new ArgumentException($"非法 MAC 地址：{mac}", nameof(mac));

        var ok = await _firewall.UnblockMacAsync(mac);

        // 持久化防火墙规则，确保软路由重启后仍然生效
        if (ok)
        {
            try
            {
                await _firewall.SaveAsync();
                Log.Info("[DeviceBlock] 解除阻断 {0}：防火墙规则已持久化", mac);
            }
            catch (Exception ex)
            {
                Log.Warn("[DeviceBlock] 持久化防火墙规则失败：{0}", ex.Message);
            }
        }

        var device = Device.FindByMac(mac);
        if (device != null && !device.Enable)
        {
            device.Enable = true;
            device.Update();
        }

        Log.Info("[DeviceBlock] 解除阻断 {0}：防火墙 {1}", mac, ok ? "成功" : "失败");
        return ok;
    }
}

/// <summary>家庭定时断网调度服务。按每日时间段自动断网/恢复指定设备，TimerX 每分钟检查</summary>
/// <remarks>
/// 调度状态持久化到 FamilySchedule 数据表（SQLite），服务重启后自动恢复。
/// 时间段格式 HH:mm-HH:mm，支持跨零点（如 22:00-07:00 表示夜间断网）。
/// 星期位标记：周日=1，周一=2，周二=4，周三=8，周四=16，周五=32，周六=64；默认127=每天
/// </remarks>
public class FamilyScheduleService
{
    private readonly DeviceBlockService _blockService;
    private readonly ConcurrentDictionary<String, Boolean> _blockedState = new(StringComparer.OrdinalIgnoreCase);
    private TimerX? _timer;

    /// <summary>日志实例</summary>
    public ILog Log { get; set; } = Logger.Null;

    /// <summary>构造家庭定时断网调度服务</summary>
    /// <param name="blockService">设备阻断服务</param>
    public FamilyScheduleService(DeviceBlockService blockService) => _blockService = blockService ?? throw new ArgumentNullException(nameof(blockService));

    /// <summary>启动调度检查（每分钟）。构造函数自动调用</summary>
    public void Start()
    {
        if (_timer != null) return;

        // 从 DB 加载所有启用的调度，重建初始阻断状态快照
        RestoreBlockedState();

        _timer = new TimerX(OnCheck, null, 5_000, 60_000, "Family") { Async = true };
        Log.Info("[FamilySchedule] 定时断网调度已启动，从 DB 加载 {0} 条调度", FamilySchedule.FindCount(FamilySchedule._.Enable == true));
    }

    /// <summary>停止调度</summary>
    public void Stop()
    {
        _timer?.Dispose();
        _timer = null;
    }

    /// <summary>启动时从 DB 重建 blockedState 快照，确保调度不会丢失状态</summary>
    private void RestoreBlockedState()
    {
        _blockedState.Clear();
        var now = DateTime.Now;
        var currentTime = now.ToString("HH:mm");
        var dayBit = GetDayBit(now);

        var schedules = FamilySchedule.FindAll(FamilySchedule._.Enable == true);
        foreach (var sch in schedules)
        {
            // 检查今天是否符合星期条件
            if ((sch.WeekDays & dayBit) == 0) continue;
            var shouldBlock = InRange(currentTime, sch.StartTime, sch.EndTime);
            if (shouldBlock)
                _blockedState[sch.DeviceMac] = true;
        }
    }

    /// <summary>获取当前日期的星期位</summary>
    private static Int32 GetDayBit(DateTime dt)
    {
        var dayOfWeek = (Int32)dt.DayOfWeek;
        return dayOfWeek == 0 ? 64 : 1 << (dayOfWeek - 1);
    }

    /// <summary>设置设备的每日断网时间段（持久化到 DB）</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <param name="start">断网开始时间 HH:mm</param>
    /// <param name="end">断网结束时间 HH:mm</param>
    /// <param name="weekDays">星期位标记，默认127=每天</param>
    public void SetSchedule(String mac, String start, String end, Int32 weekDays = 127)
    {
        // 查找已有记录或新建
        var entity = FamilySchedule.Find(FamilySchedule._.DeviceMac == mac);
        if (entity == null)
        {
            entity = new FamilySchedule
            {
                DeviceMac = mac,
                StartTime = start,
                EndTime = end,
                WeekDays = weekDays,
                Enable = true,
            };
            entity.Insert();
        }
        else
        {
            entity.StartTime = start;
            entity.EndTime = end;
            entity.WeekDays = weekDays;
            entity.Enable = true;
            entity.Update();
        }

        Start();
    }

    /// <summary>移除设备的断网时间段（同时从 DB 和内存移除）</summary>
    /// <param name="mac">设备 MAC 地址</param>
    public void RemoveSchedule(String mac)
    {
        // 从 DB 删除
        var entity = FamilySchedule.Find(FamilySchedule._.DeviceMac == mac);
        if (entity != null) entity.Delete();

        _blockedState.TryRemove(mac, out _);
    }

    /// <summary>查询设备是否已配置断网时间段</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>时间段配置，未配置返回 null</returns>
    public (String Start, String End, Int32 WeekDays)? GetSchedule(String mac)
    {
        var entity = FamilySchedule.Find(FamilySchedule._.DeviceMac == mac);
        if (entity == null || !entity.Enable) return null;
        return (entity.StartTime, entity.EndTime, entity.WeekDays);
    }

    private void OnCheck(Object? state)
    {
        var now = DateTime.Now;
        var currentTime = now.ToString("HH:mm");
        var dayBit = GetDayBit(now);

        // ── 第一步：每日配额检查 ──
        CheckDailyQuota(now);

        // ── 第二步：定时断网调度检查 ──
        var schedules = FamilySchedule.FindAll(FamilySchedule._.Enable == true);
        foreach (var sch in schedules)
        {
            var mac = sch.DeviceMac;

            // 如果该设备已被配额超限阻断，跳过定时调度（保持阻断状态）
            var bQuota = _blockedState.TryGetValue(mac, out var bv) && bv && IsQuotaExceeded(mac);
            if (bQuota) continue;

            // 检查今天是否符合星期条件
            if ((sch.WeekDays & dayBit) == 0)
            {
                // 今天不在允许的星期范围内，如果当前是阻断状态则恢复
                var blockedByWeekday = _blockedState.TryGetValue(mac, out var bw) && bw;
                if (blockedByWeekday)
                {
                    try
                    {
                        _blockService.UnblockAsync(mac).GetAwaiter().GetResult();
                        _blockedState.TryRemove(mac, out _);
                        Log.Info("[FamilySchedule] {0} 星期限制，定时恢复", mac);
                    }
                    catch (Exception ex)
                    {
                        Log.Error("[FamilySchedule] {0} 恢复失败：{1}", mac, ex.Message);
                    }
                }
                continue;
            }

            var shouldBlock = InRange(currentTime, sch.StartTime, sch.EndTime);
            var currentlyBlocked = _blockedState.TryGetValue(mac, out var bc) && bc;

            // 状态未变化则跳过，避免重复下发防火墙命令
            if (shouldBlock == currentlyBlocked) continue;

            try
            {
                if (shouldBlock)
                    _blockService.BlockAsync(mac).GetAwaiter().GetResult();
                else
                    _blockService.UnblockAsync(mac).GetAwaiter().GetResult();
                _blockedState[mac] = shouldBlock;
                Log.Info("[FamilySchedule] {0} {1}", mac, shouldBlock ? "定时断网" : "定时恢复");
            }
            catch (Exception ex)
            {
                Log.Error("[FamilySchedule] {0} 调度失败：{1}", mac, ex.Message);
            }
        }
    }

    /// <summary>检查每日上网配额，超出配额的设备自动阻断</summary>
    private void CheckDailyQuota(DateTime now)
    {
        var today = now.Date;

        // 查询所有设置了配额且已启用的设备
        var devices = Device.FindAll(Device._.DailyQuotaMinutes > 0 & Device._.Enable == true);
        foreach (var device in devices)
        {
            // 配额重置：如果最后重置时间不是今天，重置已用时间
            if (device.QuotaResetTime.Year <= 2000 || device.QuotaResetTime.Date != today)
            {
                device.OnlineTime = 0;
                device.QuotaResetTime = today;
                device.Update();
            }

            // 检查是否超出配额（OnlineTime 是秒数）
            var quotaMinutes = device.DailyQuotaMinutes;
            var usedMinutes = device.OnlineTime / 60;
            var mac = device.Mac;

            if (usedMinutes >= quotaMinutes)
            {
                // 超出配额，需要阻断
                var currentlyBlocked = _blockedState.TryGetValue(mac, out var b) && b;

                if (!currentlyBlocked)
                {
                    try
                    {
                        _blockService.BlockAsync(mac).GetAwaiter().GetResult();
                        _blockedState[mac] = true;
                        Log.Info("[FamilySchedule] {0} 超出每日配额({1}分钟)，自动断网", mac, quotaMinutes);
                    }
                    catch (Exception ex)
                    {
                        Log.Error("[FamilySchedule] {0} 配额断网失败：{1}", mac, ex.Message);
                    }
                }
            }
            else
            {
                // 未超配额，如果之前因配额被阻断，自动恢复
                var wasQuotaBlocked = _blockedState.TryGetValue(mac, out var b) && b;
                if (wasQuotaBlocked)
                {
                    // 检查是否已被定时调度阻断
                    var schedule = FamilySchedule.Find(FamilySchedule._.DeviceMac == mac & FamilySchedule._.Enable == true);
                    if (schedule == null || !InRange(DateTime.Now.ToString("HH:mm"), schedule.StartTime, schedule.EndTime))
                    {
                        try
                        {
                            _blockService.UnblockAsync(mac).GetAwaiter().GetResult();
                            _blockedState.TryRemove(mac, out _);
                            Log.Info("[FamilySchedule] {0} 配额恢复（已使用 {1}/{2} 分钟）", mac, usedMinutes, quotaMinutes);
                        }
                        catch (Exception ex)
                        {
                            Log.Error("[FamilySchedule] {0} 配额恢复失败：{1}", mac, ex.Message);
                        }
                    }
                }
            }
        }
    }

    /// <summary>检查设备是否因配额超限被阻断</summary>
    private static Boolean IsQuotaExceeded(String mac)
    {
        var device = Device.FindByMac(mac);
        if (device == null || device.DailyQuotaMinutes <= 0) return false;
        return device.OnlineTime / 60 >= device.DailyQuotaMinutes;
    }

    /// <summary>判断当前时间是否落在断网时间段内，支持跨零点</summary>
    private static Boolean InRange(String now, String start, String end)
    {
        if (start.IsNullOrEmpty() || end.IsNullOrEmpty()) return false;

        // 正常区间（如 08:00-22:00）：start <= now < end
        if (String.Compare(start, end, StringComparison.Ordinal) <= 0)
            return String.Compare(now, start, StringComparison.Ordinal) >= 0 &&
                   String.Compare(now, end, StringComparison.Ordinal) < 0;

        // 跨零点区间（如 22:00-07:00）：now >= start 或 now < end
        return String.Compare(now, start, StringComparison.Ordinal) >= 0 ||
               String.Compare(now, end, StringComparison.Ordinal) < 0;
    }
}
