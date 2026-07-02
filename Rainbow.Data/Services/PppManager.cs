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
    public ShellExecutor Shell { get; set; }
    public ILog Log { get; set; } = Logger.Null;
    private TimerX _reconnectTimer;
    private Int32 _reconnecting;

    public PppManager(ShellExecutor shell = null) { Shell = shell; }

    public async Task<ShellResult> ConnectAsync(String provider = null)
    {
        var account = PppoeAccount.FindAll().FirstOrDefault(a => a.Enable);
        if (account == null) return ShellResult.Fail("未找到启用的 PPPoE 账号");
        if (Shell == null) return ShellResult.Fail("Shell 未配置");
        var result = await Shell.ExecuteAsync("pon", provider ?? account.Interface ?? "eth0");
        if (result.Success) { account.Connected = true; account.ConnectTime = DateTime.Now; account.Update(); }
        return result;
    }

    public async Task<ShellResult> DisconnectAsync(String provider = null)
    {
        if (Shell == null) return ShellResult.Fail("Shell 未配置");
        var account = PppoeAccount.FindAll().FirstOrDefault(a => a.Connected);
        var result = await Shell.ExecuteAsync("poff", account?.Interface ?? provider ?? "eth0");
        if (result.Success && account != null) { account.Connected = false; account.Update(); }
        return result;
    }

    public async Task<PppoeStatus> GetStatusAsync()
    {
        var account = PppoeAccount.FindAll().FirstOrDefault(a => a.Enable);
        if (account == null) return new PppoeStatus { IsConnected = false, PublicIp = "" };
        return new PppoeStatus { IsConnected = account.Connected, PublicIp = account.PublicIP ?? "", ConnectedSeconds = account.Connected && account.ConnectTime.Year > 2000 ? (Int64)(DateTime.Now - account.ConnectTime).TotalSeconds : 0 };
    }

    public void StartAutoReconnect(Int32 intervalSeconds = 30)
    {
        StopAutoReconnect();
        _reconnectTimer = new TimerX(OnReconnectCheck, null, 5000, intervalSeconds * 1000, "PPPoE") { Async = true };
        Log.Info("PPPoE 自动重拨已启动");
    }

    public void StopAutoReconnect() { _reconnectTimer.TryDispose(); _reconnectTimer = null; }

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
                await ConnectAsync(account.Interface);
            }
        }
        catch (Exception ex) { Log.Error("重拨异常：{0}", ex.Message); }
        finally { Interlocked.Exchange(ref _reconnecting, 0); }
    }
}
