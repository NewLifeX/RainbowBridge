using System;
using System.Collections.Generic;
using System.Linq;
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

    private readonly ITracer? _tracer;

    /// <summary>构造 PPPoE 拨号管理器</summary>
    /// <param name="shell">Shell 执行器（可选）</param>
    /// <param name="tracer">追踪器（可选）</param>
    public PppManager(ShellExecutor shell = null, ITracer? tracer = null) { Shell = shell; _tracer = tracer; }

    /// <summary>发起拨号连接</summary>
    /// <param name="provider">拨号提供者名（可选，默认取第一个启用账号的接口）</param>
    /// <returns>执行结果</returns>
    public async Task<ShellResult> ConnectAsync(String provider = null)
    {
        using var span = _tracer?.NewSpan("PppConnect");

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

        span?.AppendTag($"interface={provider ?? account.Interface}");
        span?.AppendTag($"success={result.Success}");

        // 连接成功时更新实体字段
        if (result.Success)
        {
            account.Connected = true;
            account.ConnectTime = DateTime.Now;
            account.Update();

            // 异步获取公网 IP
            _ = Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(2000); // 等待拨号稳定
                    var status = await GetStatusAsync();
                    if (status.IsConnected && !status.PublicIp.IsNullOrEmpty())
                    {
                        account.PublicIP = status.PublicIp;
                        account.Uptime = status.ConnectedSeconds;
                        account.Update();
                    }
                }
                catch { }
            });
        }

        return result;
    }

    /// <summary>断开拨号连接</summary>
    /// <param name="provider">拨号提供者名（可选）</param>
    /// <returns>执行结果</returns>
    public async Task<ShellResult> DisconnectAsync(String provider = null)
    {
        using var span = _tracer?.NewSpan("PppDisconnect");

        if (Shell == null)
        {
            LogNetworkLog("PPPoE.Disconnect", "Shell未配置", 0, false);
            return ShellResult.Fail("Shell 未配置");
        }
        var account = PppoeAccount.FindAll().FirstOrDefault(a => a.Enable);
        var iface = account?.Interface ?? provider ?? "eth0";
        var result = await Shell.ExecuteAsync("poff", iface);
        LogNetworkLog("PPPoE.Disconnect", $"接口:{iface}", result.Elapsed, result.Success);

        span?.AppendTag($"interface={iface}");
        span?.AppendTag($"success={result.Success}");

        // 断开时更新实体字段
        if (result.Success && account != null)
        {
            account.Connected = false;
            account.Uptime = 0;
            account.Update();
        }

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

        // 解析第一个 ppp 接口的信息
        var ip = "";
        var ifaceName = "";
        var lines = result.Stdout.Split('\n');
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            // 解析接口名所在行：3: ppp0: <POINTOPOINT...
            if (Char.IsDigit(trimmed[0]))
            {
                var firstSpace = trimmed.IndexOf(' ');
                if (firstSpace > 0)
                {
                    var afterNum = trimmed.Substring(firstSpace + 1); // "ppp0: <POINTOPOINT..."
                    var colon = afterNum.IndexOf(':');
                    if (colon > 0)
                        ifaceName = afterNum.Substring(0, colon).Trim();
                }
            }
            // 解析 inet 地址
            if (trimmed.StartsWith("inet "))
            {
                var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2)
                {
                    ip = parts[1].Split('/')[0];
                    break;
                }
            }
        }

        // 获取连接持续时间（通过 ip -o link show 提取状态行中的 UP 时长，简化处理）
        // 实际 uptime 可从 pppd 状态文件获取，当前留作后续完善
        var uptime = 0L;

        return new PppoeStatus
        {
            IsConnected = !ip.IsNullOrEmpty(),
            PublicIp = ip,
            LocalIp = ip,
            InterfaceName = ifaceName,
            ConnectedSeconds = uptime,
        };
    }

    /// <summary>扫描系统 PPPoE 配置并同步到数据库。读取 /etc/ppp/ 下的配置文件和密码文件，自动发现拨号账号</summary>
    /// <returns>同步后的 PPPoE 账号列表</returns>
    public async Task<IList<PppoeAccount>> ScanAndSyncAsync()
    {
        using var span = _tracer?.NewSpan("PppScanSync");
        var added = 0;
        var updated = 0;
        var list = new List<PppoeAccount>();

        try
        {
            // 第一步：解析 /etc/ppp/chap-secrets 获取用户名/密码映射
            var secrets = new Dictionary<String, (String username, String password)>(StringComparer.OrdinalIgnoreCase);
            if (Shell != null)
            {
                var secretsResult = await Shell.ExecuteAsync("cat", "/etc/ppp/chap-secrets");
                if (secretsResult.Success && !secretsResult.Stdout.IsNullOrEmpty())
                {
                    foreach (var line in secretsResult.Stdout.Split('\n'))
                    {
                        var trimmed = line.Trim();
                        // 跳过空行和注释
                        if (trimmed.IsNullOrEmpty() || trimmed.StartsWith("#")) continue;

                        // chap-secrets 格式: username provider password ip-address
                        var parts = trimmed.Split('\t', ' ');
                        if (parts.Length >= 3)
                        {
                            var username = parts[0].Trim('"');
                            var provider = parts[1].Trim('"');
                            var password = parts[2].Trim('"');
                            secrets[provider] = (username, password);
                        }
                    }
                }
            }

            // 第二步：读取 /etc/ppp/peers/ 目录下的对端配置文件
            if (Shell != null)
            {
                var lsResult = await Shell.ExecuteAsync("ls", "-1 /etc/ppp/peers/ 2>/dev/null || echo ''");
                if (lsResult.Success && !lsResult.Stdout.IsNullOrEmpty())
                {
                    foreach (var peerName in lsResult.Stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                    {
                        var name = peerName.Trim();
                        if (name.IsNullOrEmpty()) continue;

                        // 从 chap-secrets 匹配用户名/密码
                        secrets.TryGetValue(name, out var secret);

                        // 读取对端配置文件获取更多信息
                        var iface = name; // 默认用 peer 名作为接口名

                        // 检查是否已存在
                        var exists = PppoeAccount.FindByInterface(iface);
                        if (exists == null)
                        {
                            exists = new PppoeAccount
                            {
                                Name = secret.username ?? name,
                                Password = secret.password ?? "",
                                Interface = iface,
                                ServiceName = name,
                                Enable = true,
                                AutoReconnect = true,
                                ReconnectDelay = 30,
                            };
                            exists.LastSyncTime = DateTime.Now;
                            exists.Insert();
                            added++;
                            Log.Info("PPPoE扫描：新增账号 {0} 接口={1}", exists.Name, iface);
                        }
                        else
                        {
                            // 更新用户名/密码（如有变化）
                            if (!secret.username.IsNullOrEmpty() && exists.Name != secret.username)
                            {
                                exists.Name = secret.username;
                                exists.Password = secret.password;
                            }
                            exists.LastSyncTime = DateTime.Now;
                            exists.Update();
                            updated++;
                            Log.Info("PPPoE扫描：更新账号 {0} 接口={1}", exists.Name, iface);
                        }

                        list.Add(exists);
                    }
                }
            }

            // 第三步：同步当前连接状态到数据库
            var status = Shell != null ? await GetStatusAsync() : new PppoeStatus();
            foreach (var acc in list)
            {
                var isConnected = status.IsConnected && status.InterfaceName == acc.Interface;
                if (acc.Connected != isConnected || acc.PublicIP != status.PublicIp)
                {
                    acc.Connected = isConnected;
                    acc.PublicIP = isConnected ? status.PublicIp : null;
                    if (isConnected && acc.ConnectTime.Year < 2000)
                        acc.ConnectTime = DateTime.Now;
                    acc.Update();
                }
            }
        }
        catch (Exception ex)
        {
            span?.SetError(ex, null);
            Log.Error("PPPoE扫描异常：{0}", ex.Message);
        }

        // 多余的 PPPoE 账号：DB 中有但系统配置中无 → 自动禁用
        var seenIds = new HashSet<Int32>(list.Select(a => a.Id));
        var extraAccounts = PppoeAccount.FindAll().Where(a => !seenIds.Contains(a.Id) && a.Enable);
        foreach (var extra in extraAccounts)
        {
            extra.Enable = false;
            extra.Update();
            Log.Info("PPPoE扫描：禁用多余账号 {0}", extra.Name);
        }

        Log.Info("PPPoE扫描完成：新增{0}，更新{1}，总计{2}", added, updated, list.Count);

        span?.AppendTag("added", added);
        span?.AppendTag("updated", updated);
        span?.AppendTag("total", list.Count);
        return list;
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
