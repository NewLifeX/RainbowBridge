using System;
using System.Threading;
using System.Threading.Tasks;
using NewLife;
using NewLife.Log;
using NewLife.Threading;
using Rainbow.Entity;

namespace Rainbow.Services;

/// <summary>PPPoE 拨号管理器。支持自动重拨</summary>
public class PppManager
{
    /// <summary>Shell 执行器</summary>
    public ShellExecutor Shell { get; set; }
    /// <summary>日志实例</summary>
    public ILog Log { get; set; } = Logger.Null;
    private TimerX _reconnectTimer;
    private Int32 _reconnecting;

    /// <summary>构造 PPPoE 拨号管理器</summary>
    /// <param name="shell">Shell 执行器（可选）</param>
    public PppManager(ShellExecutor shell = null) { Shell = shell; }

    /// <summary>发起拨号连接</summary>
    /// <param name="provider">拨号提供者名（可选，默认取第一个启用账号的接口）</param>
    /// <returns>执行结果</returns>
    public async Task<ShellResult> ConnectAsync(String provider = null)
    {
        var account = PppoeAccount.FindAll().FirstOrDefault(a => a.Enable);
        if (account == null)
        {
            LogNetworkLog("PPPoE.Connect", "无可用账号", 0, false);
            return ShellResult.Fail("未找到启用的 PPPoE 账号");
        }
        if (Shell == null)
        {
            LogNetworkLog("PPPoE.Connect", "Shell未配置", 0, false);
            return ShellResult.Fail("Shell 未配置");
        }
        var result = await Shell.ExecuteAsync("pon", provider ?? account.Interface ?? "eth0");
        LogNetworkLog("PPPoE.Connect", $"接口:{account.Interface}", result.Elapsed, result.Success);
        return result;
    }

    /// <summary>断开拨号连接</summary>
    /// <param name="provider">拨号提供者名（可选）</param>
    /// <returns>执行结果</returns>
    public async Task<ShellResult> DisconnectAsync(String provider = null)
    {
        if (Shell == null)
        {
            LogNetworkLog("PPPoE.Disconnect", "Shell未配置", 0, false);
            return ShellResult.Fail("Shell 未配置");
        }
        var account = PppoeAccount.FindAll().FirstOrDefault(a => a.Enable);
        var iface = account?.Interface ?? provider ?? "eth0";
        var result = await Shell.ExecuteAsync("poff", iface);
        LogNetworkLog("PPPoE.Disconnect", $"接口:{iface}", result.Elapsed, result.Success);
        return result;
    }

    /// <summary>获取 PPP 拨号状态。从系统检测 PPP 接口是否在线，解析公网 IP</summary>
    /// <returns>PPPoE 状态信息</returns>
    public async Task<PppoeStatus> GetStatusAsync()
    {
        var account = PppoeAccount.FindAll().FirstOrDefault(a => a.Enable);
        if (account == null || Shell == null)
            return new PppoeStatus { IsConnected = false };

        // 查询系统 PPP 接口状态（Linux: ip -4 addr show type ppp）
        var result = await Shell.ExecuteAsync("ip", "-4 addr show type ppp");
        if (!result.Success || result.Stdout.IsNullOrEmpty())
            return new PppoeStatus { IsConnected = false };

        // 解析第一个 ppp 接口的 IP 地址
        var ip = "";
        var lines = result.Stdout.Split('\n');
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (!trimmed.StartsWith("inet ")) continue;
            var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                ip = parts[1].Split('/')[0];
                break;
            }
        }

        return new PppoeStatus { IsConnected = !ip.IsNullOrEmpty(), PublicIp = ip, LocalIp = ip };
    }

    public void StartAutoReconnect(Int32 intervalSeconds = 30)
    {
        StopAutoReconnect();
        _reconnectTimer = new TimerX(OnReconnectCheck, null, 5000, intervalSeconds * 1000, "PPPoE") { Async = true };
        Log.Info("PPPoE 自动重拨已启动");
    }

    public void StopAutoReconnect() { _reconnectTimer.TryDispose(); _reconnectTimer = null; }

    private void LogNetworkLog(String action, String detail, Int64 elapsed, Boolean success)
    {
        try
        {
            var log = new Rainbow.Entity.NetworkLog
            {
                Action = action,
                Command = "pppd",
                Arguments = detail,
                Elapsed = (Int32)elapsed,
                Success = success
            };
            log.Insert();
        }
        catch (Exception ex)
        {
            Log.Error("拨号日志记录失败：{0}", ex.Message);
        }
    }

    private async void OnReconnectCheck(Object state)
    {
        if (Interlocked.CompareExchange(ref _reconnecting, 1, 0) != 0) return;
        try
        {
            var status = await GetStatusAsync();
            if (!status.IsConnected)
            {
                var account = PppoeAccount.FindAll().FirstOrDefault(a => a.Enable && a.AutoReconnect);
                if (account == null) return;
                Log.Warn("PPPoE 断线，自动重拨...");
                LogNetworkLog("PPPoE.AutoReconnect", $"接口:{account.Interface}", 0, false);
                await ConnectAsync(account.Interface);
            }
        }
        catch (Exception ex) { Log.Error("重拨异常：{0}", ex.Message); }
        finally { Interlocked.Exchange(ref _reconnecting, 0); }
    }
}
