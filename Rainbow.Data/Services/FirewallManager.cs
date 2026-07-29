using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NewLife;
using NewLife.Log;
using NewLife.Threading;
using Rainbow.Entity;

namespace Rainbow.Services;

/// <summary>防火墙/NAT 管理器。支持时段策略</summary>
public class FirewallManager
{
    /// <summary>Shell 执行器</summary>
    public ShellExecutor Shell { get; set; }
    /// <summary>配置备份</summary>
    public ConfigBackup Backup { get; set; }
    /// <summary>日志实例</summary>
    public ILog Log { get; set; } = Logger.Null;
    private readonly IFirewallAdapter? _adapter;
    private readonly ITracer? _tracer;
    private TimerX _scheduleTimer;
    private readonly ConcurrentDictionary<Int32, (String StartTime, String EndTime, Int32 WeekDays)> _schedules = new();
    private Int32 _scheduling;
    private Int32 _scanning;
    private FirewallScanResult? _lastScanResult;

    /// <summary>构造防火墙/NAT 管理器</summary>
    /// <param name="shell">Shell 执行器（可选）</param>
    /// <param name="backup">配置备份（可选）</param>
    /// <param name="adapter">防火墙适配器（可选）</param>
    /// <param name="tracer">追踪器（可选）</param>
    public FirewallManager(ShellExecutor shell = null, ConfigBackup backup = null, IFirewallAdapter? adapter = null, ITracer? tracer = null) { Shell = shell; Backup = backup; _adapter = adapter; _tracer = tracer; }

    /// <summary>设置规则的时间段策略</summary>
    /// <param name="ruleId">规则编号</param>
    /// <param name="startTime">开始时间（HH:mm）</param>
    /// <param name="endTime">结束时间（HH:mm）</param>
    /// <param name="weekDays">星期位标记（周日=1...周六=64），默认全周</param>
    public void SetSchedule(Int32 ruleId, String startTime, String endTime, Int32 weekDays = 127)
    {
        if (startTime.IsNullOrEmpty() || endTime.IsNullOrEmpty()) { _schedules.TryRemove(ruleId, out _); return; }
        _schedules[ruleId] = (startTime, endTime, weekDays);
        StartScheduleTimer();
        Log.Info("规则[{0}] 时段设置：{1}-{2}", ruleId, startTime, endTime);
    }

    /// <summary>移除规则的时间段策略</summary>
    /// <param name="ruleId">规则编号</param>
    public void RemoveSchedule(Int32 ruleId) { _schedules.TryRemove(ruleId, out _); }

    private void StartScheduleTimer()
    {
        if (_scheduleTimer != null) return;
        _scheduleTimer = new TimerX(OnScheduleCheck, null, 10000, 60_000, "Firewall") { Async = true };
    }

    private void OnScheduleCheck(Object state)
    {
        if (Interlocked.CompareExchange(ref _scheduling, 1, 0) != 0) return;
        try
        {
            var now = DateTime.Now;
            var currentTime = now.ToString("HH:mm");
            var dayOfWeek = (Int32)now.DayOfWeek;
            var dayBit = dayOfWeek == 0 ? 64 : 1 << (dayOfWeek - 1);
            foreach (var kv in _schedules)
            {
                var (startTime, endTime, weekDays) = kv.Value;
                var inRange = String.Compare(currentTime, startTime, StringComparison.Ordinal) >= 0 && String.Compare(currentTime, endTime, StringComparison.Ordinal) <= 0;
                var shouldEnable = (weekDays & dayBit) != 0 && inRange;
                var rule = FirewallRule.FindById(kv.Key);
                if (rule == null) { _schedules.TryRemove(kv.Key, out _); continue; }
                if (rule.Enable != shouldEnable) { rule.Enable = shouldEnable; rule.Update(); Log.Info("规则[{0}] 时段调度：{1}", kv.Key, shouldEnable ? "启用" : "停用"); }
            }
        }
        catch (Exception ex) { Log.Error("时段调度异常：{0}", ex.Message); }
        finally { Interlocked.Exchange(ref _scheduling, 0); }
    }

    /// <summary>获取所有时段调度配置</summary>
    /// <returns>规则编号→时段配置的只读字典</returns>
    public IReadOnlyDictionary<Int32, (String StartTime, String EndTime, Int32 WeekDays)> GetSchedules() => _schedules;

    /// <summary>扫描系统防火墙规则并批量入库（带并发锁）。按 (Chain, Protocol, Source, ExtPort, IntIp, IntPort) 联合去重</summary>
    /// <returns>扫描结果</returns>
    public async Task<FirewallScanResult> ScanAndSaveAsync()
    {
        using var span = _tracer?.NewSpan("FirewallScanSave");

        if (Interlocked.CompareExchange(ref _scanning, 1, 0) != 0)
            return FirewallScanResult.Fail("正在扫描中，请稍后再试");

        try
        {
            if (_adapter == null)
                return FirewallScanResult.Fail("无可用防火墙适配器");

            var rules = await _adapter.ScanRulesAsync();
            var totalFound = rules.Count;

            var inserted = 0;
            var updated = 0;

            var matchedIds = new HashSet<Int32>();
            foreach (var rule in rules)
            {
                // 按特征字段查找已存在的规则：(Chain, Protocol, Source, ExtPort, IntIp, IntPort)
                var existing = FirewallRule.FindAll()
                    .FirstOrDefault(e =>
                        e.Chain == rule.Chain &&
                        e.Protocol == rule.Protocol &&
                        e.Source == rule.Source &&
                        e.ExtPort == rule.ExtPort &&
                        e.IntIp == rule.IntIp &&
                        e.IntPort == rule.IntPort);

                if (existing != null)
                {
                    // 更新已有规则（保留用户设置的 Enable、Sort、Remark 等）
                    existing.Action = rule.Action;
                    existing.Description = rule.Description;
                    existing.Kind = rule.Kind;
                    existing.LastSyncTime = DateTime.Now;
                    existing.Update();
                    updated++;
                    matchedIds.Add(existing.Id);
                }
                else
                {
                    rule.LastSyncTime = DateTime.Now;
                    rule.Insert();
                    inserted++;
                    matchedIds.Add(rule.Id);
                }
            }

            // 多余的 DB 记录：系统中不存在的规则 → 自动禁用
            var extraRules = FirewallRule.FindAll().Where(r => !matchedIds.Contains(r.Id) && r.Enable);
            foreach (var extra in extraRules)
            {
                extra.Enable = false;
                extra.Update();
                updated++;
            }

            var dbTotal = FirewallRule.FindAll().Count;
            _lastScanResult = FirewallScanResult.Ok(totalFound, inserted, updated, dbTotal);
            Log.Info("防火墙扫描完成：发现 {0} 条，新增 {1} 条，更新 {2} 条，共 {3} 条",
                totalFound, inserted, updated, dbTotal);

            span?.AppendTag("totalFound", totalFound);
            span?.AppendTag("inserted", inserted);
            span?.AppendTag("updated", updated);
            return _lastScanResult;
        }
        catch (Exception ex)
        {
            span?.SetError(ex, null);
            Log.Error("防火墙扫描异常：{0}", ex.Message);
            _lastScanResult = FirewallScanResult.Fail(ex.Message);
            return _lastScanResult;
        }
        finally
        {
            Interlocked.Exchange(ref _scanning, 0);
        }
    }

    /// <summary>获取最近一次扫描结果</summary>
    /// <returns>扫描结果，从未扫描过返回 null</returns>
    public FirewallScanResult? GetLastScanResult() => _lastScanResult;

    /// <summary>持久化防火墙规则到系统</summary>
    /// <returns>执行结果</returns>
    public async Task<ShellResult> SaveRulesAsync()
    {
        using var span = _tracer?.NewSpan("FirewallSaveRules");
        span?.AppendTag($"adapter={_adapter?.GetType().Name}");

        if (_adapter != null)
        {
            var ok = await _adapter.SaveAsync();
            return new ShellResult { ExitCode = ok ? 0 : -1, Stdout = ok ? "防火墙规则已保存" : null, Stderr = ok ? null : "保存防火墙规则失败" };
        }

        // 无适配器时回退到 shell 命令（Linux iptables-save 写入持久化文件）
        if (Shell != null)
        {
            var result = await Shell.ExecuteAsync("iptables-save", "> /etc/iptables/rules.v4", true);
            return result;
        }

        return ShellResult.Fail("无可用防火墙适配器");
    }
}
