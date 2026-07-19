using NewLife;
using NewLife.Log;
using Rainbow.Entity;
using Rainbow.Entity.Models;

namespace Rainbow.Services;

/// <summary>Dnsmasq 配置管理器。从 SQLite 读取全量配置，生成 dnsmasq 配置，应用并重载服务</summary>
public class DnsmasqManager
{
    private readonly ShellExecutor _shell;
    private readonly IDhcpDnsAdapter _adapter;

    /// <summary>构造 Dnsmasq 管理器</summary>
    /// <param name="shell">Shell 执行器</param>
    /// <param name="adapter">DHCP/DNS 适配器</param>
    public DnsmasqManager(ShellExecutor shell, IDhcpDnsAdapter adapter)
    {
        _shell = shell ?? throw new ArgumentNullException(nameof(shell));
        _adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));
    }

    /// <summary>从 SQLite 读取全量配置，生成 dnsmasq 配置并应用</summary>
    /// <returns>是否成功</returns>
    public async Task<Boolean> ApplyAsync()
    {
        try
        {
            // 1. 从 SQLite 读取全量配置
            var config = LoadConfigFromDatabase();

            // 2. 备份旧配置
            var configPath = _adapter.RainbowConfigPath;
            var backupPath = configPath + ".bak";
            await BackupConfigAsync(configPath, backupPath);

            // 3. 确保配置目录存在
            var dir = Path.GetDirectoryName(configPath);
            if (!String.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            // 4. 委托适配器生成配置、写入文件并重载服务
            var applyResult = await _adapter.ApplyConfigAsync(config);
            if (!applyResult)
            {
                // 失败则回滚旧配置
                XTrace.WriteLine("[DnsmasqManager] 应用配置失败，尝试回滚");
                try { if (File.Exists(backupPath)) File.Copy(backupPath, configPath, true); } catch (Exception ex) { XTrace.WriteLine($"[DnsmasqManager] 回滚失败: {ex.Message}"); }
                return false;
            }

            XTrace.WriteLine("[DnsmasqManager] 配置已应用并重载");
            return true;
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
            return false;
        }
    }

    /// <summary>备份配置文件</summary>
    private Task BackupConfigAsync(String configPath, String backupPath)
    {
        try
        {
            if (File.Exists(configPath))
            {
                File.Copy(configPath, backupPath, true);
            }
            else
            {
                XTrace.WriteLine("[DnsmasqManager] 备份配置跳过（源文件不存在）");
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteLine($"[DnsmasqManager] 备份配置失败: {ex.Message}");
        }
        return Task.CompletedTask;
    }

    /// <summary>从 SQLite 数据库加载全量 DHCP/DNS 配置</summary>
    /// <returns>结构化配置对象</returns>
    public static DhcpDnsConfig LoadConfigFromDatabase()
    {
        var config = new DhcpDnsConfig();

        // DNS 规则
        try
        {
            var rules = DnsRule.FindAllWithCache();
            foreach (var rule in rules)
            {
                if (!rule.Enable) continue;
                if (rule.Domain.IsNullOrEmpty()) continue;

                switch (rule.RuleKind)
                {
                    case RuleKinds.屏蔽:
                        config.BlacklistDomains.Add(rule.Domain);
                        break;
                    case RuleKinds.劫持:
                        if (!rule.TargetIp.IsNullOrEmpty())
                        {
                            config.HijackRules.Add(new DnsHijackRule
                            {
                                Domain = rule.Domain,
                                TargetIp = rule.TargetIp,
                            });
                        }
                        break;
                    case RuleKinds.上游:
                        // 上游 DNS：Domain 字段存放 DNS 服务器地址/IP，TargetIp 存放协议标识（可选）
                        var addr = rule.Domain;
                        if (!addr.IsNullOrEmpty())
                        {
                            var protocol = Rainbow.Entity.Models.DnsUpstreamProtocol.Plain;

                            // 根据地址前缀识别协议
                            if (addr.StartsWith("https://") || addr.StartsWith("doh://"))
                            {
                                protocol = Rainbow.Entity.Models.DnsUpstreamProtocol.DOH;
                                addr = addr.Replace("doh://", "https://");
                            }
                            else if (addr.StartsWith("tls://") || addr.StartsWith("dot://"))
                            {
                                protocol = Rainbow.Entity.Models.DnsUpstreamProtocol.DOT;
                                addr = addr.Replace("dot://", "tls://");
                            }
                            // 如果 TargetIp 明确指定了协议，覆盖自动检测
                            else if (rule.TargetIp == "doh" || rule.TargetIp == "DOH")
                                protocol = Rainbow.Entity.Models.DnsUpstreamProtocol.DOH;
                            else if (rule.TargetIp == "dot" || rule.TargetIp == "DOT")
                                protocol = Rainbow.Entity.Models.DnsUpstreamProtocol.DOT;

                            config.UpstreamDns.Add(addr);
                            config.UpstreamDnsConfigs.Add(new DnsUpstreamConfig
                            {
                                Address = addr,
                                Protocol = protocol,
                            });
                        }
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        // DNS 黑名单
        try
        {
            var blacklist = DnsBlacklist.FindAll(DnsBlacklist._.Enable == true);
            foreach (var item in blacklist)
            {
                if (!item.Domain.IsNullOrEmpty())
                    config.BlacklistDomains.Add(item.Domain);
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        // DHCP 地址池
        try
        {
            var pools = DhcpPool.FindAll(DhcpPool._.Enable == true);
            foreach (var pool in pools)
            {
                config.Pools.Add(new DhcpPoolConfig
                {
                    Interface = pool.Interface ?? "",
                    RangeStart = pool.RangeStart ?? "",
                    RangeEnd = pool.RangeEnd ?? "",
                    Netmask = pool.Netmask ?? "255.255.255.0",
                    Gateway = pool.Gateway ?? "",
                    LeaseTime = pool.LeaseTime > 0 ? pool.LeaseTime : 86400,
                    DnsServers = pool.DnsServers ?? "",
                });
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        // DHCP 静态绑定
        try
        {
            var bindings = DhcpBinding.FindAll(DhcpBinding._.Enable == true);
            foreach (var binding in bindings)
            {
                var isAuthorized = binding.AuthStatus == 0; // 0=已授权
                config.Bindings.Add(new DhcpBindingConfig
                {
                    Mac = binding.Mac ?? "",
                    Ip = binding.IP ?? "",
                    Hostname = binding.HostName,
                    IsAuthorized = isAuthorized,
                });

                // 已授权设备加入 AuthorizedMacs，用于生成 set:authorized 标签
                if (isAuthorized && !String.IsNullOrEmpty(binding.Mac))
                    config.AuthorizedMacs.Add(binding.Mac);
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        // 设备分组 DHCP 模板：从 DeviceGroup.ProfileId 加载 DhcpOptionProfile
        try
        {
            var groups = DeviceGroup.FindAll(DeviceGroup._.Enable == true);
            foreach (var group in groups)
            {
                if (group.ProfileId <= 0) continue;

                var profile = DhcpOptionProfile.FindById(group.ProfileId);
                if (profile == null || !profile.Enable) continue;

                // 将分组的 DHCP 选项设置到配置中
                // 如果池级别没有设置网关/DNS，使用模板中的值
                if (!String.IsNullOrEmpty(profile.Gateway) && config.Pools.All(p => String.IsNullOrEmpty(p.Gateway)))
                {
                    foreach (var pool in config.Pools)
                        pool.Gateway = profile.Gateway;
                }
                if (!String.IsNullOrEmpty(profile.DnsServers) && config.Pools.All(p => String.IsNullOrEmpty(p.DnsServers)))
                {
                    foreach (var pool in config.Pools)
                        pool.DnsServers = profile.DnsServers;
                }
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        return config;
    }

    /// <summary>获取当前 DHCP 租约列表</summary>
    /// <returns>租约列表</returns>
    public async Task<List<DhcpLeaseInfo>> GetLeasesAsync() => await _adapter.GetLeasesAsync();

    /// <summary>获取 DNS 统计信息</summary>
    /// <returns>DNS 统计</returns>
    public async Task<DnsStats> GetStatsAsync() => await _adapter.GetStatsAsync();
}
