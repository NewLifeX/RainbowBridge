using System;
using System.Threading.Tasks;
using NewLife;

namespace Rainbow.Services;

/// <summary>PPPoE 拨号管理器。封装 pppoe-start/stop/status 命令</summary>
public class PppManager
{
    #region 属性
    /// <summary>Shell 执行器</summary>
    public ShellExecutor Shell { get; set; }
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
        return ShellResult.Fail("PPPoE 拨号功能待 Linux 环境实现");
    }

    /// <summary>PPPoE 断线</summary>
    public async Task<ShellResult> DisconnectAsync(String provider = null)
    {
        return ShellResult.Fail("PPPoE 断线功能待 Linux 环境实现");
    }

    /// <summary>获取 PPPoE 连接状态</summary>
    public async Task<PppoeStatus> GetStatusAsync()
    {
        return new PppoeStatus
        {
            IsConnected = false,
            PublicIp = "",
            ConnectedSeconds = 0
        };
    }

    /// <summary>配置 PPPoE 账号密码</summary>
    public async Task<ShellResult> ConfigureAsync(String userName, String password, String interfaceName = "eth0")
    {
        return ShellResult.Fail("PPPoE 配置功能待 Linux 环境实现");
    }
    #endregion
}
