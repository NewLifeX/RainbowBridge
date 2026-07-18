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
/// 调度状态保存在内存中（进程级），重启后需重新设置（暂无持久化）。
/// 时间段格式 HH:mm-HH:mm，支持跨零点（如 22:00-07:00 表示夜间断网）。
/// </remarks>
public class FamilyScheduleService
{
    private readonly DeviceBlockService _blockService;
    private readonly ConcurrentDictionary<String, (String Start, String End)> _schedules = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<String, Boolean> _blockedState = new(StringComparer.OrdinalIgnoreCase);
    private TimerX? _timer;

    /// <summary>日志实例</summary>
    public ILog Log { get; set; } = Logger.Null;

    /// <summary>构造家庭定时断网调度服务</summary>
    /// <param name="blockService">设备阻断服务</param>
    public FamilyScheduleService(DeviceBlockService blockService) => _blockService = blockService ?? throw new ArgumentNullException(nameof(blockService));

    /// <summary>启动调度检查（每分钟）</summary>
    public void Start()
    {
        if (_timer != null) return;
        _timer = new TimerX(OnCheck, null, 5_000, 60_000, "Family") { Async = true };
        Log.Info("[FamilySchedule] 定时断网调度已启动");
    }

    /// <summary>停止调度</summary>
    public void Stop()
    {
        _timer?.Dispose();
        _timer = null;
    }

    /// <summary>设置设备的每日断网时间段</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <param name="start">断网开始时间 HH:mm</param>
    /// <param name="end">断网结束时间 HH:mm</param>
    public void SetSchedule(String mac, String start, String end)
    {
        _schedules[mac] = (start, end);
        Start();
    }

    /// <summary>移除设备的断网时间段</summary>
    /// <param name="mac">设备 MAC 地址</param>
    public void RemoveSchedule(String mac) => _schedules.TryRemove(mac, out _);

    /// <summary>查询设备是否已配置断网时间段</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>时间段，未配置返回 null</returns>
    public (String Start, String End)? GetSchedule(String mac) =>
        _schedules.TryGetValue(mac, out var v) ? v : null;

    private void OnCheck(Object? state)
    {
        var now = DateTime.Now.ToString("HH:mm");
        foreach (var kv in _schedules)
        {
            var mac = kv.Key;
            var (start, end) = kv.Value;
            var shouldBlock = InRange(now, start, end);
            var currentlyBlocked = _blockedState.TryGetValue(mac, out var b) && b;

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
