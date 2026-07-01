using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NewLife;
using Rainbow.Entity;

namespace Rainbow.Services;

/// <summary>多 WAN 口管理器。管理多线路接入、负载均衡和故障切换</summary>
public class WanManager
{
    #region 属性
    /// <summary>Shell 执行器</summary>
    public ShellExecutor Shell { get; set; }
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

    /// <summary>故障检测与切换。ping 检测网关，超时自动切换默认路由</summary>
    public async Task<ShellResult> CheckFailoverAsync()
    {
        return ShellResult.Fail("故障检测切换功能待 Linux 环境实现");
    }

    /// <summary>设置负载均衡模式</summary>
    /// <param name="mode">模式：roundrobin/weighted/hash</param>
    public async Task<ShellResult> SetLoadBalanceModeAsync(String mode)
    {
        return ShellResult.Fail("负载均衡模式设置待 Linux 环境实现");
    }
    #endregion
}
