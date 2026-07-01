using System;
using System.Threading;
using System.Threading.Tasks;
using NewLife;
using NewLife.Log;
using NewLife.Threading;
using Rainbow.Entity;

namespace Rainbow.Services;

/// <summary>PPPoE 拨号管理器。封装 pppoe-start/stop/status 命令，支持自动重拨</summary>
public class PppManager
{
    #region 属性
    /// <summary>Shell 执行器</summary>
    public ShellExecutor Shell { get; set; }

    /// <summary>日志</summary>
    public ILog Log { get; set; } = Logger.Null;

    /// <summary>自动重拨定时器</summary>
    private TimerX _reconnectTimer;

    /// <summary>重拨锁，防止并发重拨</summary>
    private Int32 _reconnecting;
    #endregion

    #region 构造
    /// <summary>实例化 PPPoE 管理器</summary>
    public PppManager(ShellExecutor shell = null)
    {
        Shell = shell;
    }
    #endregion

    #region 方法
    /// <summary>PPPoE 拨号连接</summary>
    public async Task<ShellResult> ConnectAsync(String provider = null)
    {
        var account = PppoeAccount.FindAll().FirstOrDefault(a => a.Enable);
        if (account == null) return ShellResult.Fail("未找到启用的 PPPoE 账号");

        if (Shell == null) return ShellResult.Fail("Shell 执行器未配置");

        var ifName = account.InterfaceName ?? "eth0";
        var result = await Shell.ExecuteAsync("pon", provider ?? ifName);

        if (result.Success)
        {
            account.IsConnected = true;
            account.ConnectedTime = DateTime.Now;
            account.Update();
        }

        return result;
    }

    /// <summary>PPPoE 断线</summary>
    public async Task<ShellResult> DisconnectAsync(String provider = null)
    {
        if (Shell == null) return ShellResult.Fail("Shell 执行器未配置");

        var account = PppoeAccount.FindAll().FirstOrDefault(a => a.IsConnected);
        var ifName = account?.InterfaceName ?? provider ?? "eth0";
        var result = await Shell.ExecuteAsync("poff", ifName);

        if (result.Success && account != null)
        {
            account.IsConnected = false;
            account.Update();
        }

        return result;
    }

    /// <summary>获取 PPPoE 连接状态</summary>
    public async Task<PppoeStatus> GetStatusAsync()
    {
        var account = PppoeAccount.FindAll().FirstOrDefault(a => a.Enable);
        if (account == null)
            return new PppoeStatus { IsConnected = false, PublicIp = "", ConnectedSeconds = 0 };

        // 尝试从系统获取真实状态
        if (Shell != null)
        {
            try
            {
                var result = await Shell.ExecuteAsync("ip", "addr show ppp0");
                if (result.Success)
                {
                    account.IsConnected = true;
                    account.Update();
                }
            }
            catch { /* 忽略采集错误 */ }
        }

        return new PppoeStatus
        {
            IsConnected = account.IsConnected,
            PublicIp = account.PublicIp ?? "",
            ConnectedSeconds = account.IsConnected && account.ConnectedTime.Year > 2000
                ? (Int64)(DateTime.Now - account.ConnectedTime).TotalSeconds
                : 0
        };
    }

    /// <summary>配置 PPPoE 账号密码</summary>
    public async Task<ShellResult> ConfigureAsync(String userName, String password, String interfaceName = "eth0")
    {
        if (Shell == null) return ShellResult.Fail("Shell 执行器未配置");

        // 写入 /etc/ppp/peers/{interfaceName}
        var config = $"user \"{userName}\"\npassword \"{password}\"\n";
        var result = await Shell.ExecuteAsync("tee", $"/etc/ppp/peers/{interfaceName}");
        if (!result.Success) return result;

        // 写入 chap-secrets
        var secret = $"\"{userName}\" * \"{password}\" *\n";
        await Shell.ExecuteAsync("sh", $"-c \"echo '{secret}' >> /etc/ppp/chap-secrets\"");

        return new ShellResult { Stdout = "PPPoE 账号配置完成" };
    }

    /// <summary>启动自动重拨监控。定期检测连接状态，断线后自动重连</summary>
    public void StartAutoReconnect(Int32 intervalSeconds = 30)
    {
        StopAutoReconnect();

        _reconnectTimer = new TimerX(OnReconnectCheck, null, 5000, intervalSeconds * 1000, "PPPoE")
        {
            Async = true
        };

        Log.Info("PPPoE 自动重拨监控已启动，间隔 {0} 秒", intervalSeconds);
    }

    /// <summary>停止自动重拨监控</summary>
    public void StopAutoReconnect()
    {
        _reconnectTimer.TryDispose();
        _reconnectTimer = null;
    }

    private async void OnReconnectCheck(Object state)
    {
        // 防止并发重拨
        if (Interlocked.CompareExchange(ref _reconnecting, 1, 0) != 0) return;

        try
        {
            var status = await GetStatusAsync();
            if (!status.IsConnected)
            {
                var account = PppoeAccount.FindAll().FirstOrDefault(a => a.Enable && a.AutoReconnect);
                if (account == null) return;

                Log.Warn("PPPoE 已断线，自动重拨...");
                var result = await ConnectAsync(account.InterfaceName);
                if (result.Success)
                    Log.Info("PPPoE 自动重拨成功");
                else
                    Log.Error("PPPoE 自动重拨失败：{0}", result.Stderr);
            }
        }
        catch (Exception ex)
        {
            Log.Error("PPPoE 重拨检测异常：{0}", ex.Message);
        }
        finally
        {
            Interlocked.Exchange(ref _reconnecting, 0);
        }
    }
    #endregion
}
