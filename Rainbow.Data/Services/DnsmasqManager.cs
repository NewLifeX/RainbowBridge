using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NewLife;

namespace Rainbow.Services;

/// <summary>Dnsmasq 管理器。管理 DHCP 和 DNS 服务配置</summary>
public class DnsmasqManager
{
    #region 属性
    /// <summary>Shell 执行器</summary>
    public ShellExecutor Shell { get; set; }

    /// <summary>配置文件备份器</summary>
    public ConfigBackup Backup { get; set; }

    /// <summary>租约历史追踪器（SQLite 持久化）</summary>
    public LeaseTracker LeaseTracker { get; set; }
    #endregion

    #region 构造
    /// <summary>实例化 Dnsmasq 管理器</summary>
    public DnsmasqManager(ShellExecutor shell = null, ConfigBackup backup = null, LeaseTracker leaseTracker = null)
    {
        Shell = shell;
        Backup = backup;
        LeaseTracker = leaseTracker;
    }
    #endregion

    #region DHCP 方法
    /// <summary>获取在线设备租约列表（优先从 SQLite 历史读取）</summary>
    public async Task<List<DeviceLease>> GetLeasesAsync()
    {
        if (LeaseTracker != null)
            return await Task.FromResult(LeaseTracker.GetAllDevices());

        return [];
    }

    /// <summary>添加静态 IP 绑定</summary>
    public async Task<ShellResult> AddStaticLeaseAsync(String mac, String ip, String hostName = null)
    {
        return ShellResult.Fail("静态绑定功能待 Linux 环境实现");
    }

    /// <summary>删除静态 IP 绑定</summary>
    public async Task<ShellResult> RemoveStaticLeaseAsync(String mac)
    {
        return ShellResult.Fail("静态绑定删除功能待 Linux 环境实现");
    }

    /// <summary>配置 IPv4 地址池</summary>
    public async Task<ShellResult> SetDhcpPoolAsync(String subnet, String netmask, String rangeStart, String rangeEnd, String gateway, Int32 leaseTime)
    {
        return ShellResult.Fail("地址池配置功能待 Linux 环境实现");
    }
    #endregion

    #region DNS 方法
    /// <summary>设置上游 DNS 服务器</summary>
    public async Task<ShellResult> SetUpstreamDnsAsync(String[] servers)
    {
        return ShellResult.Fail("上游 DNS 配置功能待 Linux 环境实现");
    }

    /// <summary>添加域名劫持规则</summary>
    public async Task<ShellResult> AddDomainOverrideAsync(String domain, String targetIp)
    {
        return ShellResult.Fail("域名劫持功能待 Linux 环境实现");
    }

    /// <summary>重启 dnsmasq 服务</summary>
    public async Task<ShellResult> RestartServiceAsync()
    {
        return ShellResult.Fail("服务重启功能待 Linux 环境实现");
    }
    #endregion
}
