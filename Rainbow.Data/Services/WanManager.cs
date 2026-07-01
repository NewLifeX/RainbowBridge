using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NewLife;

namespace Rainbow.Services;

/// <summary>多 WAN 口管理器。管理多线路接入、负载均衡和故障切换</summary>
public class WanManager
{
    #region 属性
    /// <summary>Shell 执行器</summary>
    public ShellExecutor Shell { get; set; }

    /// <summary>WAN 口列表</summary>
    public List<WanInterface> Interfaces { get; set; } = [];
    #endregion

    #region 构造
    /// <summary>实例化 WAN 管理器</summary>
    public WanManager(ShellExecutor shell = null)
    {
        Shell = shell;
    }
    #endregion

    #region 方法
    /// <summary>添加 WAN 口</summary>
    /// <param name="wan">WAN 口配置</param>
    public async Task<ShellResult> AddWanAsync(WanInterface wan)
    {
        Interfaces.Add(wan);
        return ShellResult.Fail("WAN 口添加功能待 Linux 环境实现");
    }

    /// <summary>获取所有 WAN 口状态</summary>
    public Task<List<WanInterface>> GetWanStatusAsync()
    {
        return Task.FromResult(Interfaces);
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

/// <summary>WAN 口接口信息</summary>
public class WanInterface
{
    /// <summary>接口名称</summary>
    public String Name { get; set; } = "";

    /// <summary>接入类型：PPPoE/DHCP/Static</summary>
    public String Type { get; set; } = "DHCP";

    /// <summary>接口状态：Up/Down/Unknown</summary>
    public String Status { get; set; } = "Unknown";

    /// <summary>IPv4 地址</summary>
    public String IPv4 { get; set; } = "";

    /// <summary>IPv6 地址</summary>
    public String IPv6 { get; set; } = "";

    /// <summary>网关地址</summary>
    public String Gateway { get; set; } = "";

    /// <summary>当前下载速率（字节/秒）</summary>
    public Int64 RxSpeed { get; set; }

    /// <summary>当前上传速率（字节/秒）</summary>
    public Int64 TxSpeed { get; set; }

    /// <summary>累计下载流量（字节）</summary>
    public Int64 TotalRx { get; set; }

    /// <summary>累计上传流量（字节）</summary>
    public Int64 TotalTx { get; set; }

    /// <summary>路由表编号</summary>
    public Int32 RouteTable { get; set; }

    /// <summary>是否默认路由</summary>
    public Boolean IsDefault { get; set; }
}
