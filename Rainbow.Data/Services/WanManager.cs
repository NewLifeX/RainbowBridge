using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NewLife;
using NewLife.Log;
using NewLife.Threading;
using Rainbow.Entity;
using XCode;

namespace Rainbow.Services;

/// <summary>多 WAN 口管理器。管理多线路接入、路由表、负载均衡和故障切换</summary>
public class WanManager
{
    #region 属性
    /// <summary>Shell 执行器</summary>
    public ShellExecutor Shell { get; set; }

    /// <summary>日志</summary>
    public ILog Log { get; set; } = Logger.Null;

    /// <summary>故障检测定时器</summary>
    private TimerX _failoverTimer;

    /// <summary>检测锁，防止并发检测</summary>
    private Int32 _checking;
    #endregion

    #region 构造
    /// <summary>实例化 WAN 管理器</summary>
    public WanManager(ShellExecutor shell = null)
    {
        Shell = shell;
    }
    #endregion

    #region 方法
    /// <summary>获取所有 WAN 口状态</summary>
    public Task<IList<WanInterface>> GetWanStatusAsync()
    {
        var list = WanInterface.FindAllWithCache();
        return Task.FromResult(list);
    }

    /// <summary>为每个启用的 WAN 口创建独立路由表</summary>
    /// <remarks>
    /// 为每个 WAN 口分配独立路由表编号（如 table 100, 200），
    /// 通过 `ip route add default via {gateway} dev {ifName} table {table}` 设置默认路由，
    /// 再通过 `ip rule add from {ipv4} table {table}` 绑定源地址策略。
    /// </remarks>
    public async Task<ShellResult> SetupRoutingTablesAsync()
    {
        if (Shell == null) return ShellResult.Fail("Shell 执行器未配置");

        var wans = WanInterface.FindAll(WanInterface._.IsEnabled == true);
        var table = 100;

        foreach (var wan in wans)
        {
            if (wan.Gateway.IsNullOrEmpty() || wan.Name.IsNullOrEmpty()) continue;

            wan.RouteTable = table;

            // 添加默认路由到独立路由表
            var result = await Shell.ExecuteAsync("ip", $"route add default via {wan.Gateway} dev {wan.Name} table {table}");
            if (!result.Success)
            {
                Log.Warn("WAN[{0}] 添加路由表 {1} 失败：{2}", wan.Name, table, result.Stderr);
                continue;
            }

            // 绑定源地址策略路由
            if (!wan.IPv4.IsNullOrEmpty())
            {
                await Shell.ExecuteAsync("ip", $"rule add from {wan.IPv4} table {table}");
            }

            wan.Update();
            Log.Info("WAN[{0}] 路由表 {1} 已配置", wan.Name, table);
            table++;
        }

        return new ShellResult { Stdout = $"已为 {wans.Count} 个 WAN 口配置路由表" };
    }

    /// <summary>设置负载均衡模式</summary>
    /// <param name="mode">模式：roundrobin 轮询 / weighted 权重 / hash 源地址哈希</param>
    public async Task<ShellResult> SetLoadBalanceModeAsync(String mode)
    {
        if (Shell == null) return ShellResult.Fail("Shell 执行器未配置");

        var wans = WanInterface.FindAll(WanInterface._.IsEnabled == true);
        if (wans.Count < 2) return ShellResult.Fail("需要至少 2 个启用的 WAN 口才能启用负载均衡");

        switch (mode)
        {
            case "roundrobin":
                // iptables -t mangle -A PREROUTING -j CONNMARK --restore-mark
                // iptables -t mangle -A PREROUTING -m statistic --mode nth --every {n} --packet 0 -j MARK --set-mark 1
                // iptables -t mangle -A PREROUTING -m statistic --mode nth --every {n} --packet 1 -j MARK --set-mark 2
                for (var i = 0; i < wans.Count; i++)
                {
                    var mark = i + 1;
                    await Shell.ExecuteAsync("iptables", $"-t mangle -A PREROUTING -m statistic --mode nth --every {wans.Count} --packet {i} -j MARK --set-mark {mark}");
                }
                break;

            case "weighted":
                // 按权重分配：计算总权重，为每个 WAN 按权重比例分配标记
                var totalWeight = wans.Sum(w => w.Weight > 0 ? w.Weight : 1);
                var offset = 0;
                var markId = 1;
                foreach (var wan in wans.OrderByDescending(w => w.Weight))
                {
                    var weight = wan.Weight > 0 ? wan.Weight : 1;
                    await Shell.ExecuteAsync("iptables", $"-t mangle -A PREROUTING -m statistic --mode nth --every {totalWeight} --packet {offset} -j MARK --set-mark {markId}");
                    offset += weight;
                    markId++;
                }
                break;

            case "hash":
                // 源地址哈希：基于源 IP 固定分配 WAN 口
                // ip rule add fwmark {mark} table {routeTable}
                for (var i = 0; i < wans.Count; i++)
                {
                    var mark = i + 1;
                    var table = wans[i].RouteTable;
                    if (table > 0)
                        await Shell.ExecuteAsync("ip", $"rule add fwmark {mark} table {table}");
                }
                break;

            default:
                return ShellResult.Fail($"不支持的负载均衡模式：{mode}");
        }

        Log.Info("负载均衡模式已设置为 {0}，涉及 {1} 个 WAN 口", mode, wans.Count);
        return new ShellResult { Stdout = $"负载均衡模式 {mode} 已启用" };
    }

    /// <summary>启动故障检测与自动切换</summary>
    /// <remarks>
    /// 定期 ping 各 WAN 口网关，超时则自动将该线路的默认路由切换到其他可用线路。
    /// </remarks>
    public void StartFailoverDetection(Int32 intervalSeconds = 10)
    {
        StopFailoverDetection();

        _failoverTimer = new TimerX(OnFailoverCheck, null, 10000, intervalSeconds * 1000, "WAN")
        {
            Async = true
        };

        Log.Info("WAN 故障检测已启动，间隔 {0} 秒", intervalSeconds);
    }

    /// <summary>停止故障检测</summary>
    public void StopFailoverDetection()
    {
        _failoverTimer.TryDispose();
        _failoverTimer = null;
    }

    private async void OnFailoverCheck(Object state)
    {
        if (Interlocked.CompareExchange(ref _checking, 1, 0) != 0) return;

        try
        {
            if (Shell == null) return;

            var expWan = new WhereExpression();
            expWan &= WanInterface._.IsEnabled == true;
            expWan &= WanInterface._.IsDefault == true;
            var wans = WanInterface.FindAll(expWan);
            foreach (var wan in wans)
            {
                if (wan.Gateway.IsNullOrEmpty()) continue;

                // ping 网关检测连通性（1 次，超时 3 秒）
                var result = await Shell.ExecuteAsync("ping", $"-c 1 -W 3 {wan.Gateway}");
                if (result.Success) continue;

                Log.Warn("WAN[{0}] 网关 {1} 不可达，触发故障切换", wan.Name, wan.Gateway);

                // 查找备用线路
                var expFallback = new WhereExpression();
                expFallback &= WanInterface._.IsEnabled == true;
                expFallback &= WanInterface._.Id != wan.Id;
                var fallback = WanInterface.FindAll(expFallback)
                    .FirstOrDefault(f => f.IsDefault == false);
                if (fallback == null) continue;

                // 切换默认路由
                await Shell.ExecuteAsync("ip", $"route replace default via {fallback.Gateway} dev {fallback.Name}");
                wan.IsDefault = false;
                wan.Update();
                fallback.IsDefault = true;
                fallback.Update();

                Log.Info("WAN 故障切换：{0} → {1}", wan.Name, fallback.Name);
            }
        }
        catch (Exception ex)
        {
            Log.Error("WAN 故障检测异常：{0}", ex.Message);
        }
        finally
        {
            Interlocked.Exchange(ref _checking, 0);
        }
    }

    /// <summary>手动故障检测与切换。ping 检测网关，超时自动切默认路由</summary>
    public async Task<ShellResult> CheckFailoverAsync()
    {
        await Task.Yield();
        OnFailoverCheck(null);
        return new ShellResult { Stdout = "故障检测已执行" };
    }
    #endregion
}
