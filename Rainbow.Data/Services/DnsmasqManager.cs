using System;
using System.Collections.Generic;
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
    private readonly ITracer? _tracer;

    /// <summary>构造 Dnsmasq 管理器</summary>
    /// <param name="shell">Shell 执行器</param>
    /// <param name="adapter">DHCP/DNS 适配器</param>
    /// <param name="tracer">追踪器</param>
    public DnsmasqManager(ShellExecutor shell, IDhcpDnsAdapter adapter, ITracer? tracer = null)
    {
        _shell = shell ?? throw new ArgumentNullException(nameof(shell));
        _adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));
        _tracer = tracer;
    }

    /// <summary>从 SQLite 读取全量配置，生成 dnsmasq 配置并应用</summary>
    /// <returns>是否成功</returns>
    public async Task<Boolean> ApplyAsync()
    {
        using var span = _tracer?.NewSpan("DnsmasqApply");
        try
        {
            // 1. 从 SQLite 读取全量配置
            var config = LoadConfigFromDatabase();
            span?.AppendTag("pools", config.Pools.Count);
            span?.AppendTag("bindings", config.Bindings.Count);
            span?.AppendTag("dnsRules", config.BlacklistDomains.Count + config.HijackRules.Count);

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
            span?.SetError(ex, null);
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

    /// <summary>扫描系统 dnsmasq 配置并同步到数据库。读取当前 dnsmasq 配置文件，解析 dhcp-range 和 dhcp-host，智能合并到 DhcpPool/DhcpBinding 表</summary>
    /// <returns>扫描结果（新增/更新/跳过计数）</returns>
    public async Task<DhcpScanResult> ScanAndSyncAsync()
    {
        using var span = _tracer?.NewSpan("DnsmasqScanSync");
        var result = new DhcpScanResult();

        try
        {
            // 1. 读取当前系统 dnsmasq 配置
            var configText = await _adapter.ReadConfigAsync();
            if (String.IsNullOrEmpty(configText))
            {
                XTrace.WriteLine("[DnsmasqManager] 扫描跳过：无法读取 dnsmasq 配置");
                return result;
            }

            // 2. 解析地址池
            var pools = DnsmasqConfigParser.ParsePools(configText);
            var matchedPoolIds = new HashSet<Int32>();
            foreach (var pool in pools)
            {
                var existing = DhcpPool.Find(DhcpPool._.Interface == pool.Interface & DhcpPool._.RangeStart == pool.RangeStart);
                if (existing == null)
                {
                    existing = new DhcpPool
                    {
                        Name = $"dhcp_{pool.Interface}",
                        Interface = pool.Interface,
                        RangeStart = pool.RangeStart,
                        RangeEnd = pool.RangeEnd,
                        Netmask = pool.Netmask,
                        LeaseTime = pool.LeaseTime,
                        Enable = true,
                    };
                    existing.Gateway = InferGateway(pool.RangeStart, pool.Netmask);
                    existing.LastSyncTime = DateTime.Now;
                    existing.Insert();
                    result.PoolsAdded++;
                }
                else
                {
                    existing.RangeEnd = pool.RangeEnd;
                    existing.Netmask = pool.Netmask;
                    existing.LeaseTime = pool.LeaseTime;
                    // 保持原有 Enable 状态，不被扫描重新激活
                    existing.LastSyncTime = DateTime.Now;
                    existing.Update();
                    result.PoolsUpdated++;
                }
                matchedPoolIds.Add(existing.Id);
            }

            // 2b. 多余的地址池记录：DB 中有但系统配置中无 → 自动禁用
            var extraPools = DhcpPool.FindAll().Where(p => !matchedPoolIds.Contains(p.Id) && p.Enable);
            foreach (var extra in extraPools)
            {
                extra.Enable = false;
                extra.Update();
                result.PoolsUpdated++;
            }

            // 3. 解析静态绑定
            var bindings = DnsmasqConfigParser.ParseBindings(configText);
            var matchedBindingIds = new HashSet<Int32>();
            foreach (var binding in bindings)
            {
                var existing = DhcpBinding.FindByMac(binding.Mac);
                if (existing == null)
                {
                    existing = new DhcpBinding
                    {
                        Mac = binding.Mac,
                        IP = binding.Ip,
                        HostName = binding.Hostname,
                        AuthStatus = binding.IsAuthorized ? 0 : 1,
                        Enable = true,
                    };
                    existing.LastSyncTime = DateTime.Now;
                    existing.Insert();
                    result.BindingsAdded++;
                }
                else
                {
                    existing.IP = binding.Ip;
                    if (binding.Hostname != null) existing.HostName = binding.Hostname;
                    // 保持原有 Enable 状态，不被扫描重新激活
                    existing.LastSyncTime = DateTime.Now;
                    existing.Update();
                    result.BindingsUpdated++;
                }
                matchedBindingIds.Add(existing.Id);
            }

            // 3b. 多余的静态绑定记录：DB 中有但系统配置中无 → 自动禁用
            var extraBindings = DhcpBinding.FindAll().Where(b => !matchedBindingIds.Contains(b.Id) && b.Enable);
            foreach (var extra in extraBindings)
            {
                extra.Enable = false;
                extra.Update();
                result.BindingsUpdated++;
            }

            XTrace.WriteLine("[DnsmasqManager] 扫描完成: 池新增={0},更新={1}; 绑定新增={2},更新={3}",
                result.PoolsAdded, result.PoolsUpdated, result.BindingsAdded, result.BindingsUpdated);

            span?.AppendTag("poolsAdded", result.PoolsAdded);
            span?.AppendTag("poolsUpdated", result.PoolsUpdated);
            span?.AppendTag("bindingsAdded", result.BindingsAdded);
            span?.AppendTag("bindingsUpdated", result.BindingsUpdated);
        }
        catch (Exception ex)
        {
            span?.SetError(ex, null);
            XTrace.WriteException(ex);
        }

        return result;
    }

    /// <summary>从起始 IP 和掩码推断网关地址（将起始 IP 的最后一段改为 1）</summary>
    private static String InferGateway(String rangeStart, String netmask)
    {
        if (String.IsNullOrEmpty(rangeStart)) return "192.168.1.1";
        var parts = rangeStart.Split('.');
        if (parts.Length == 4)
        {
            parts[3] = "1";
            return String.Join(".", parts);
        }
        return "192.168.1.1";
    }
}

/// <summary>DHCP 系统扫描结果</summary>
public class DhcpScanResult
{
    /// <summary>新增地址池数</summary>
    public Int32 PoolsAdded { get; set; }
    /// <summary>更新地址池数</summary>
    public Int32 PoolsUpdated { get; set; }
    /// <summary>新增绑定数</summary>
    public Int32 BindingsAdded { get; set; }
    /// <summary>更新绑定数</summary>
    public Int32 BindingsUpdated { get; set; }
}
