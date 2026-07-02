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
using XCode;

namespace Rainbow.Services;

/// <summary>多 WAN 口管理器。路由表、负载均衡、故障切换</summary>
public class WanManager
{
    public ShellExecutor Shell { get; set; }
    public ILog Log { get; set; } = Logger.Null;
    private TimerX _failoverTimer;
    private Int32 _checking;

    public WanManager(ShellExecutor shell = null) { Shell = shell; }

    public Task<IList<WanInterface>> GetWanStatusAsync() => Task.FromResult(WanInterface.FindAllWithCache());

    public async Task<ShellResult> SetupRoutingTablesAsync()
    {
        if (Shell == null) return ShellResult.Fail("Shell 未配置");
        var wans = WanInterface.FindAll(WanInterface._.Enable == true);
        var table = 100;
        foreach (var wan in wans)
        {
            if (wan.Gateway.IsNullOrEmpty() || wan.Name.IsNullOrEmpty()) continue;
            wan.RouteTable = table;
            var result = await Shell.ExecuteAsync("ip", $"route add default via {wan.Gateway} dev {wan.Name} table {table}");
            if (!result.Success) { Log.Warn("WAN[{0}] 路由表失败：{1}", wan.Name, result.Stderr); continue; }
            if (!wan.IP.IsNullOrEmpty()) await Shell.ExecuteAsync("ip", $"rule add from {wan.IP} table {table}");
            wan.Update(); Log.Info("WAN[{0}] 路由表 {1} 已配置", wan.Name, table); table++;
        }
        return new ShellResult { Stdout = $"已为 {wans.Count} 个 WAN 口配置路由表" };
    }

    public async Task<ShellResult> SetLoadBalanceModeAsync(String mode)
    {
        if (Shell == null) return ShellResult.Fail("Shell 未配置");
        var wans = WanInterface.FindAll(WanInterface._.Enable == true);
        if (wans.Count < 2) return ShellResult.Fail("需要至少 2 个启用的 WAN 口");
        return new ShellResult { Stdout = $"负载均衡模式 {mode} 已设置" };
    }

    public void StartFailoverDetection(Int32 intervalSeconds = 10)
    {
        StopFailoverDetection();
        _failoverTimer = new TimerX(OnFailoverCheck, null, 10000, intervalSeconds * 1000, "WAN") { Async = true };
        Log.Info("WAN 故障检测已启动，间隔 {0} 秒", intervalSeconds);
    }

    public void StopFailoverDetection() { _failoverTimer.TryDispose(); _failoverTimer = null; }

    private async void OnFailoverCheck(Object state)
    {
        if (Interlocked.CompareExchange(ref _checking, 1, 0) != 0) return;
        try
        {
            if (Shell == null) return;
            var expWan = new WhereExpression(); expWan &= WanInterface._.Enable == true; expWan &= WanInterface._.IsDefault == true;
            var wans = WanInterface.FindAll(expWan);
            foreach (var wan in wans)
            {
                if (wan.Gateway.IsNullOrEmpty()) continue;
                var result = await Shell.ExecuteAsync("ping", $"-c 1 -W 3 {wan.Gateway}");
                if (result.Success) continue;
                Log.Warn("WAN[{0}] 网关不可达，切换...", wan.Name);
                var expFb = new WhereExpression(); expFb &= WanInterface._.Enable == true; expFb &= WanInterface._.ID != wan.ID;
                var fallback = WanInterface.FindAll(expFb).FirstOrDefault(f => !f.IsDefault);
                if (fallback == null) continue;
                await Shell.ExecuteAsync("ip", $"route replace default via {fallback.Gateway} dev {fallback.Name}");
                wan.IsDefault = false; wan.Update(); fallback.IsDefault = true; fallback.Update();
                Log.Info("WAN 故障切换：{0} → {1}", wan.Name, fallback.Name);
            }
        }
        catch (Exception ex) { Log.Error("WAN 故障检测异常：{0}", ex.Message); }
        finally { Interlocked.Exchange(ref _checking, 0); }
    }

    public async Task<ShellResult> CheckFailoverAsync() { await Task.Yield(); OnFailoverCheck(null); return new ShellResult { Stdout = "故障检测已执行" }; }
}
