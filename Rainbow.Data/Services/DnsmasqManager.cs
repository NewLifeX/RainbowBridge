using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NewLife;
using Rainbow.Entity;

namespace Rainbow.Services;

/// <summary>Dnsmasq 管理器。管理 DHCP 和 DNS 服务配置</summary>
public class DnsmasqManager
{
    #region 属性
    public ShellExecutor Shell { get; set; }
    public ConfigBackup Backup { get; set; }
    #endregion

    #region 构造
    public DnsmasqManager(ShellExecutor shell = null, ConfigBackup backup = null)
    {
        Shell = shell;
        Backup = backup;
    }
    #endregion

    #region DHCP
    public Task<IList<Device>> GetLeasesAsync()
    {
        return Task.FromResult(Device.FindAllWithCache());
    }

    public async Task<ShellResult> AddStaticLeaseAsync(String mac, String ip, String hostName = null)
        => ShellResult.Fail("待 Linux 环境实现");

    public async Task<ShellResult> SetDhcpPoolAsync(String subnet, String netmask, String start, String end, String gw, Int32 lease)
        => ShellResult.Fail("待 Linux 环境实现");
    #endregion

    #region DNS
    public async Task<ShellResult> SetUpstreamDnsAsync(String[] servers)
        => ShellResult.Fail("待 Linux 环境实现");

    public async Task<ShellResult> AddDomainOverrideAsync(String domain, String targetIp)
        => ShellResult.Fail("待 Linux 环境实现");

    public async Task<ShellResult> RestartServiceAsync()
        => ShellResult.Fail("待 Linux 环境实现");
    #endregion
}