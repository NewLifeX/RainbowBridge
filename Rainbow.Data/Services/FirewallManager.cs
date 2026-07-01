using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NewLife;

namespace Rainbow.Services;

/// <summary>防火墙/NAT 管理器。管理 iptables/ip6tables 规则</summary>
public class FirewallManager
{
    #region 属性
    /// <summary>Shell 执行器</summary>
    public ShellExecutor Shell { get; set; }

    /// <summary>配置文件备份器</summary>
    public ConfigBackup Backup { get; set; }
    #endregion

    #region 构造
    /// <summary>实例化防火墙管理器</summary>
    public FirewallManager(ShellExecutor shell = null, ConfigBackup backup = null)
    {
        Shell = shell;
        Backup = backup;
    }
    #endregion

    #region 端口映射
    /// <summary>添加端口映射（DNAT）</summary>
    public async Task<ShellResult> AddPortForwardAsync(Int32 extPort, String intIp, Int32 intPort, String protocol = "tcp")
    {
        return ShellResult.Fail("端口映射功能待 Linux 环境实现");
    }

    /// <summary>删除端口映射</summary>
    public async Task<ShellResult> RemovePortForwardAsync(Int32 extPort, String protocol = "tcp")
    {
        return ShellResult.Fail("端口映射删除功能待 Linux 环境实现");
    }
    #endregion

    #region 黑名单与断网
    /// <summary>添加 MAC 到黑名单（DROP 所有流量）</summary>
    public async Task<ShellResult> BlockMacAsync(String mac)
    {
        return ShellResult.Fail("MAC 拉黑功能待 Linux 环境实现");
    }

    /// <summary>从黑名单移除 MAC（恢复网络）</summary>
    public async Task<ShellResult> UnblockMacAsync(String mac)
    {
        return ShellResult.Fail("MAC 解封功能待 Linux 环境实现");
    }

    /// <summary>一键断网（临时 DROP 指定 MAC）</summary>
    public async Task<ShellResult> DisconnectDeviceAsync(String mac)
    {
        return ShellResult.Fail("一键断网功能待 Linux 环境实现");
    }

    /// <summary>一键恢复（删除临时 DROP 规则）</summary>
    public async Task<ShellResult> ReconnectDeviceAsync(String mac)
    {
        return ShellResult.Fail("一键恢复功能待 Linux 环境实现");
    }
    #endregion

    #region 规则持久化
    /// <summary>持久化防火墙规则（iptables-save）</summary>
    public async Task<ShellResult> SaveRulesAsync()
    {
        return ShellResult.Fail("规则持久化功能待 Linux 环境实现");
    }

    /// <summary>获取防火墙规则摘要</summary>
    public Task<FirewallSummary> GetSummaryAsync()
    {
        return Task.FromResult(new FirewallSummary
        {
            FilterRuleCount = 0,
            NatRuleCount = 0,
            DefaultPolicy = "ACCEPT"
        });
    }
    #endregion
}

/// <summary>防火墙状态摘要</summary>
public class FirewallSummary
{
    /// <summary>Filter 表规则数</summary>
    public Int32 FilterRuleCount { get; set; }

    /// <summary>NAT 表规则数</summary>
    public Int32 NatRuleCount { get; set; }

    /// <summary>默认策略</summary>
    public String DefaultPolicy { get; set; } = "ACCEPT";
}
