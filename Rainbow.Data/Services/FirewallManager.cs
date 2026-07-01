using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NewLife;
using NewLife.Log;
using NewLife.Threading;
using Rainbow.Entity;

namespace Rainbow.Services;

/// <summary>防火墙/NAT 管理器。管理 iptables/ip6tables 规则，支持时段策略</summary>
public class FirewallManager
{
    #region 属性
    /// <summary>Shell 执行器</summary>
    public ShellExecutor Shell { get; set; }

    /// <summary>配置文件备份器</summary>
    public ConfigBackup Backup { get; set; }

    /// <summary>日志</summary>
    public ILog Log { get; set; } = Logger.Null;

    /// <summary>时段规则调度器</summary>
    private TimerX _scheduleTimer;

    /// <summary>时段规则缓存：RuleId → (StartTime, EndTime, WeekDaysBitmask)</summary>
    private readonly ConcurrentDictionary<Int32, (String StartTime, String EndTime, Int32 WeekDays)> _schedules = new();

    private Int32 _scheduling;
    #endregion

    #region 构造
    /// <summary>实例化防火墙管理器</summary>
    public FirewallManager(ShellExecutor shell = null, ConfigBackup backup = null)
    {
        Shell = shell;
        Backup = backup;
    }
    #endregion

    #region 时段规则调度（M9-05）
    /// <summary>为指定规则设置生效时段</summary>
    /// <param name="ruleId">规则 ID</param>
    /// <param name="startTime">开始时间（HH:mm）</param>
    /// <param name="endTime">结束时间（HH:mm）</param>
    /// <param name="weekDays">生效星期（位掩码：1=周一,2=周二,4=周三,8=周四,16=周五,32=周六,64=周日，127=每天）</param>
    public void SetSchedule(Int32 ruleId, String startTime, String endTime, Int32 weekDays = 127)
    {
        if (startTime.IsNullOrEmpty() || endTime.IsNullOrEmpty())
        {
            _schedules.TryRemove(ruleId, out _);
            return;
        }

        _schedules[ruleId] = (startTime, endTime, weekDays);
        StartScheduleTimer();
        Log.Info("防火墙规则[{0}] 时段已设置：{1}-{2}，星期掩码={3}", ruleId, startTime, endTime, weekDays);
    }

    /// <summary>移除规则的时段设置</summary>
    public void RemoveSchedule(Int32 ruleId)
    {
        _schedules.TryRemove(ruleId, out _);
    }

    /// <summary>启动时段调度器（每分钟检查一次）</summary>
    private void StartScheduleTimer()
    {
        if (_scheduleTimer != null) return;

        _scheduleTimer = new TimerX(OnScheduleCheck, null, 10000, 60_000, "Firewall")
        {
            Async = true
        };
    }

    private void OnScheduleCheck(Object state)
    {
        if (Interlocked.CompareExchange(ref _scheduling, 1, 0) != 0) return;

        try
        {
            var now = DateTime.Now;
            var currentTime = now.ToString("HH:mm");
            var currentDayOfWeek = (Int32)now.DayOfWeek; // 0=Sunday
            var dayBit = currentDayOfWeek == 0 ? 64 : 1 << (currentDayOfWeek - 1);

            foreach (var kv in _schedules)
            {
                var ruleId = kv.Key;
                var (startTime, endTime, weekDays) = kv.Value;

                // 检查星期是否匹配
                var isScheduledDay = (weekDays & dayBit) != 0;

                // 检查时间是否在范围内
                var inRange = String.Compare(currentTime, startTime, StringComparison.Ordinal) >= 0
                           && String.Compare(currentTime, endTime, StringComparison.Ordinal) <= 0;

                var shouldEnable = isScheduledDay && inRange;

                // 更新规则状态
                var rule = FirewallRule.FindById(ruleId);
                if (rule == null)
                {
                    _schedules.TryRemove(ruleId, out _);
                    continue;
                }

                if (rule.IsEnabled != shouldEnable)
                {
                    rule.IsEnabled = shouldEnable;
                    rule.Update();
                    Log.Info("防火墙规则[{0}] 时段调度：{1} → {2}", ruleId,
                        shouldEnable ? "启用" : "停用",
                        shouldEnable ? $"{startTime}-{endTime}" : "非生效时段");
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error("防火墙时段调度异常：{0}", ex.Message);
        }
        finally
        {
            Interlocked.Exchange(ref _scheduling, 0);
        }
    }

    /// <summary>获取所有时段规则</summary>
    public IReadOnlyDictionary<Int32, (String StartTime, String EndTime, Int32 WeekDays)> GetSchedules()
        => _schedules;
    #endregion

    #region 端口映射
    /// <summary>添加端口映射（DNAT）</summary>
    public async Task<ShellResult> AddPortForwardAsync(Int32 extPort, String intIp, Int32 intPort, String protocol = "tcp")
    {
        return ShellResult.Fail("端口映射功能待 Linux 环境实现");
    }

    /// <summary>删除端口映射</summary>
    public async Task<ShellResult> RemovePortForwardAsync(Int32 extPort, String protocol = "tcp")
    {
        return ShellResult.Fail("端口映射删除功能待 Linux 环境实现");
    }
    #endregion

    #region 黑名单与断网
    /// <summary>添加 MAC 到黑名单（DROP 所有流量）</summary>
    public async Task<ShellResult> BlockMacAsync(String mac)
    {
        return ShellResult.Fail("MAC 拉黑功能待 Linux 环境实现");
    }

    /// <summary>从黑名单移除 MAC（恢复网络）</summary>
    public async Task<ShellResult> UnblockMacAsync(String mac)
    {
        return ShellResult.Fail("MAC 解封功能待 Linux 环境实现");
    }

    /// <summary>一键断网（临时 DROP 指定 MAC）</summary>
    public async Task<ShellResult> DisconnectDeviceAsync(String mac)
    {
        return ShellResult.Fail("一键断网功能待 Linux 环境实现");
    }

    /// <summary>一键恢复（删除临时 DROP 规则）</summary>
    public async Task<ShellResult> ReconnectDeviceAsync(String mac)
    {
        return ShellResult.Fail("一键恢复功能待 Linux 环境实现");
    }
    #endregion

    #region 规则持久化
    /// <summary>持久化防火墙规则（iptables-save）</summary>
    public async Task<ShellResult> SaveRulesAsync()
    {
        return ShellResult.Fail("规则持久化功能待 Linux 环境实现");
    }

    /// <summary>获取防火墙规则摘要</summary>
    public Task<FirewallSummary> GetSummaryAsync()
    {
        return Task.FromResult(new FirewallSummary
        {
            FilterRuleCount = 0,
            NatRuleCount = 0,
            DefaultPolicy = "ACCEPT"
        });
    }
    #endregion
}

/// <summary>防火墙状态摘要</summary>
public class FirewallSummary
{
    /// <summary>Filter 表规则数</summary>
    public Int32 FilterRuleCount { get; set; }

    /// <summary>NAT 表规则数</summary>
    public Int32 NatRuleCount { get; set; }

    /// <summary>默认策略</summary>
    public String DefaultPolicy { get; set; } = "ACCEPT";
}
