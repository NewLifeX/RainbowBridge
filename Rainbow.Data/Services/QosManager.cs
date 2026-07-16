using NewLife;
using NewLife.Log;
using NewLife.Threading;
using Rainbow.Entity;

namespace Rainbow.Services;

/// <summary>流量整形管理器。通过 tc 管理 fq_codel/CAKE 队列，实现带宽控制和流量整形</summary>
public class QosManager
{
    private readonly ShellExecutor _shell;
    private TimerX? _monitorTimer;

    /// <summary>日志</summary>
    public ILog Log { get; set; } = Logger.Null;

    /// <summary>构造流量整形管理器</summary>
    /// <param name="shell">Shell 执行器</param>
    public QosManager(ShellExecutor shell) => _shell = shell ?? throw new ArgumentNullException(nameof(shell));

    /// <summary>应用所有已启用的 QoS 规则到系统</summary>
    /// <returns>应用结果</returns>
    public async Task<Boolean> ApplyAllAsync()
    {
        try
        {
            var rules = QosRule.FindAll(QosRule._.Enable == true);
            if (rules == null || rules.Count == 0) return true;

            // 按网口分组应用
            var byInterface = rules.GroupBy(r => r.Interface ?? "");
            foreach (var group in byInterface)
            {
                var iface = group.Key;
                if (!await ApplyToInterfaceAsync(iface, group.ToList())) return false;
            }

            Log.Info("[QosManager] 已应用 {0} 条 QoS 规则", rules.Count);
            return true;
        }
        catch (Exception ex)
        {
            Log.Error("[QosManager] 应用失败: {0}", ex.Message);
            return false;
        }
    }

    /// <summary>清除指定网口的所有 QoS 规则</summary>
    /// <param name="iface">网口名，空=所有网口</param>
    public async Task<Boolean> ClearAsync(String? iface = null)
    {
        try
        {
            var args = iface.IsNullOrEmpty() ? "qdisc del dev root" : $"qdisc del dev {iface} root";
            var result = await _shell.ExecuteAsync("tc", args, true);
            return result.Success;
        }
        catch (Exception ex)
        {
            Log.Error("[QosManager] 清除失败: {0}", ex.Message);
            return false;
        }
    }

    /// <summary>对指定网口应用规则列表</summary>
    private async Task<Boolean> ApplyToInterfaceAsync(String iface, List<QosRule> rules)
    {
        // 1. 清除现有规则
        await ClearAsync(iface);

        // 2. 创建根 qdisc（HTB 层次令牌桶）
        var r = await _shell.ExecuteAsync("tc", $"qdisc add dev {iface} root handle 1: htb", true);
        if (!r.Success)
        {
            Log.Warn("[QosManager] 创建根 qdisc 失败: {0}", iface);
            return false;
        }

        // 3. 为每条规则创建 class 和 filter
        foreach (var rule in rules)
        {
            var classId = rule.Id + 10; // class 1:10, 1:11, ...
            var upKbps = rule.BandwidthUp > 0 ? rule.BandwidthUp : 1000000;
            var downKbps = rule.BandwidthDown > 0 ? rule.BandwidthDown : 1000000;
            var ceilUpKbps = rule.CeilUp > 0 ? rule.CeilUp : upKbps;
            var ceilDownKbps = rule.CeilDown > 0 ? rule.CeilDown : downKbps;

            // 上行 class
            await _shell.ExecuteAsync("tc", $"class add dev {iface} parent 1: classid 1:{classId} htb rate {upKbps}kbps ceil {ceilUpKbps}kbps", true);

            // 下行 class
            await _shell.ExecuteAsync("tc", $"class add dev {iface} parent 1: classid 1:{classId + 100} htb rate {downKbps}kbps ceil {ceilDownKbps}kbps", true);

            // 应用 fq_codel 或 CAKE 队列到 class
            if (rule.QueueType == 0) // fq_codel
            {
                await _shell.ExecuteAsync("tc", $"qdisc add dev {iface} parent 1:{classId} fq_codel", true);
                await _shell.ExecuteAsync("tc", $"qdisc add dev {iface} parent 1:{classId + 100} fq_codel", true);
            }
            else // CAKE
            {
                await _shell.ExecuteAsync("tc", $"qdisc add dev {iface} parent 1:{classId} cake bandwidth {upKbps}kbps", true);
                await _shell.ExecuteAsync("tc", $"qdisc add dev {iface} parent 1:{classId + 100} cake bandwidth {downKbps}kbps", true);
            }

            // 创建 filter 匹配规则并导向对应 class
            var filterCmd = BuildFilterCommand(iface, classId, rule);
            if (!filterCmd.IsNullOrEmpty())
                await _shell.ExecuteAsync("tc", filterCmd, true);
        }

        return true;
    }

    /// <summary>构建 tc filter 命令</summary>
    private static String BuildFilterCommand(String iface, Int32 classId, QosRule rule)
    {
        var parts = new List<String>
        {
            $"filter add dev {iface} parent 1: protocol ip prio {rule.Priority} u32"
        };

        if (!rule.SrcIP.IsNullOrEmpty())
            parts.Add($"match ip src {rule.SrcIP}");
        if (!rule.DstIP.IsNullOrEmpty())
            parts.Add($"match ip dst {rule.DstIP}");

        if (rule.Protocol > 0)
        {
            var proto = rule.Protocol switch
            {
                1 => "tcp",
                2 => "udp",
                3 => "icmp",
                _ => null
            };
            if (proto != null)
                parts.Add($"match ip protocol {proto} 0xff");
        }

        if (rule.SrcPort > 0)
            parts.Add($"match ip sport {rule.SrcPort} 0xffff");
        if (rule.DstPort > 0)
            parts.Add($"match ip dport {rule.DstPort} 0xffff");

        parts.Add($"flowid 1:{classId}");
        return String.Join(" ", parts);
    }

    /// <summary>获取网口 QoS 状态</summary>
    /// <param name="iface">网口名</param>
    /// <returns>状态信息</returns>
    public async Task<String> GetStatusAsync(String? iface)
    {
        var args = iface.IsNullOrEmpty() ? "-s qdisc show" : $"-s qdisc show dev {iface}";
        var result = await _shell.ExecuteAsync("tc", args, true);
        return result.Success ? result.Stdout : result.Stderr;
    }

    /// <summary>启动带宽监控（每 30 秒更新规则统计信息）</summary>
    public void StartMonitor()
    {
        if (_monitorTimer != null) return;
        _monitorTimer = new TimerX(UpdateStatistics, null, 10_000, 30_000) { Async = true };
        Log.Info("[QosManager] 带宽监控已启动");
    }

    /// <summary>停止带宽监控</summary>
    public void StopMonitor()
    {
        _monitorTimer?.Dispose();
        _monitorTimer = null;
    }

    private void UpdateStatistics(Object? state)
    {
        try
        {
            var rules = QosRule.FindAll(QosRule._.Enable == true);
            foreach (var rule in rules)
            {
                var iface = rule.Interface ?? "";
                var result = _shell.Execute("tc", $"-s class show dev {iface} classid 1:{rule.Id + 10}", true);
                if (result.Success && result.Stdout != null)
                {
                    var maxLen = 200;
                    rule.Statistics = result.Stdout.Length > maxLen ? result.Stdout[..maxLen] : result.Stdout;
                }
            }
        }
        catch { }
    }
}
