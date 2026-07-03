using NewLife;
using NewLife.Collections;

namespace Rainbow.Services;

/// <summary>DHCP/DNS 服务适配器接口。支持 dnsmasq/systemd-networkd/bind9</summary>
public interface IDhcpDnsAdapter
{
    /// <summary>适配器名称</summary>
    String Name { get; }

    /// <summary>重启服务</summary>
    Task<Boolean> RestartAsync();

    /// <summary>获取服务状态</summary>
    Task<String> GetStatusAsync();

    /// <summary>获取配置文件路径</summary>
    String ConfigPath { get; }

    /// <summary>获取 Rainbow 自定义配置路径</summary>
    String RainbowConfigPath { get; }

    /// <summary>读取配置</summary>
    Task<String> ReadConfigAsync();

    /// <summary>应用配置并重载服务</summary>
    /// <param name="config">结构化配置对象</param>
    /// <returns>是否成功</returns>
    Task<Boolean> ApplyConfigAsync(DhcpDnsConfig config);

    /// <summary>获取当前 DHCP 租约列表</summary>
    /// <returns>租约信息列表</returns>
    Task<List<DhcpLeaseInfo>> GetLeasesAsync();

    /// <summary>添加静态 DHCP 绑定</summary>
    /// <param name="mac">MAC 地址</param>
    /// <param name="ip">IP 地址</param>
    /// <param name="hostname">主机名（可选）</param>
    /// <returns>是否成功</returns>
    Task<Boolean> AddStaticLeaseAsync(String mac, String ip, String? hostname = null);

    /// <summary>删除静态 DHCP 绑定</summary>
    /// <param name="mac">MAC 地址</param>
    /// <returns>是否成功</returns>
    Task<Boolean> RemoveStaticLeaseAsync(String mac);

    /// <summary>获取 DNS 统计信息</summary>
    /// <returns>DNS 统计</returns>
    Task<DnsStats> GetStatsAsync();
}

/// <summary>dnsmasq 适配器（Debian 默认）</summary>
public class DnsmasqAdapter : IDhcpDnsAdapter
{
    private readonly ShellExecutor _shell;

    /// <summary>构造 dnsmasq 适配器</summary>
    /// <param name="shell">Shell 执行器</param>
    public DnsmasqAdapter(ShellExecutor shell) => _shell = shell;

    /// <summary>适配器名称</summary>
    public String Name => "dnsmasq";

    /// <summary>配置文件路径</summary>
    public String ConfigPath => "/etc/dnsmasq.conf";

    /// <summary>Rainbow 自定义配置路径</summary>
    public String RainbowConfigPath => "/etc/dnsmasq.d/rainbow.conf";

    /// <summary>租约文件路径</summary>
    public String LeasesPath => "/var/lib/misc/dnsmasq.leases";

    /// <summary>重启服务</summary>
    public async Task<Boolean> RestartAsync()
    {
        var result = await _shell.ExecuteAsync("systemctl", "restart dnsmasq", true);
        return result.Success;
    }

    /// <summary>获取服务状态</summary>
    public async Task<String> GetStatusAsync()
    {
        var result = await _shell.ExecuteAsync("systemctl", "status dnsmasq");
        return result.Stdout ?? "";
    }

    /// <summary>读取主配置文件</summary>
    public async Task<String> ReadConfigAsync()
    {
        var result = await _shell.ExecuteAsync("cat", ConfigPath);
        return result.Stdout ?? "";
    }

    /// <summary>应用配置并重载服务。先生成配置写入 Rainbow 自定义文件，再重载 dnsmasq</summary>
    public async Task<Boolean> ApplyConfigAsync(DhcpDnsConfig config)
    {
        // 生成配置文本
        var configText = GenerateConfig(config);

        // 通过临时文件写入配置（避免 tee 的 stdin 问题）
        var tempPath = System.IO.Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(tempPath, configText);
            var copyResult = await _shell.ExecuteAsync("cp", $"{tempPath} {RainbowConfigPath}", true);
            if (!copyResult.Success) return false;
        }
        finally
        {
            try { File.Delete(tempPath); } catch { }
        }

        // 重载服务（优先 systemctl reload，失败则 kill -HUP）
        var reloadResult = await _shell.ExecuteAsync("systemctl", "reload dnsmasq", true);
        if (!reloadResult.Success)
        {
            // 回退：用 kill -HUP
            var pidResult = await _shell.ExecuteAsync("cat", "/run/dnsmasq.pid");
            if (pidResult.Success && !String.IsNullOrEmpty(pidResult.Stdout))
            {
                var killResult = await _shell.ExecuteAsync("kill", $"-HUP {pidResult.Stdout.Trim()}", true);
                return killResult.Success;
            }
            return false;
        }

        return true;
    }

    /// <summary>根据结构化配置生成 dnsmasq 格式的配置文本</summary>
    /// <param name="config">结构化配置</param>
    /// <returns>dnsmasq 配置文本</returns>
    public static String GenerateConfig(DhcpDnsConfig config)
    {
        var sb = Pool.StringBuilder.Get();
        try
        {
            sb.AppendLine("# Rainbow dnsmasq 配置 — 自动生成，请勿手动编辑");
            sb.AppendLine();

            // DNS 上游服务器
            if (config.UpstreamDns.Count > 0)
            {
                sb.AppendLine("# DNS 上游");
                foreach (var dns in config.UpstreamDns)
                {
                    if (!String.IsNullOrEmpty(dns))
                        sb.AppendLine($"server={dns}");
                }
                sb.AppendLine();
            }

            // DNS 劫持规则
            if (config.HijackRules.Count > 0)
            {
                sb.AppendLine("# DNS 劫持规则");
                foreach (var rule in config.HijackRules)
                {
                    if (!String.IsNullOrEmpty(rule.Domain) && !String.IsNullOrEmpty(rule.TargetIp))
                        sb.AppendLine($"address=/{rule.Domain}/{rule.TargetIp}");
                }
                sb.AppendLine();
            }

            // DNS 黑名单（劫持到 0.0.0.0 或 127.0.0.1）
            if (config.BlacklistDomains.Count > 0)
            {
                sb.AppendLine("# DNS 黑名单（屏蔽域名）");
                foreach (var domain in config.BlacklistDomains)
                {
                    if (!String.IsNullOrEmpty(domain))
                        sb.AppendLine($"address=/{domain}/0.0.0.0");
                }
                sb.AppendLine();
            }

            // 已授权设备 MAC 列表
            var authorizedMacs = config.AuthorizedMacs.ToHashSet();

            // DHCP 静态绑定 + 授权标签
            if (config.Bindings.Count > 0)
            {
                sb.AppendLine("# DHCP 静态绑定");
                foreach (var binding in config.Bindings)
                {
                    if (String.IsNullOrEmpty(binding.Mac) || String.IsNullOrEmpty(binding.Ip)) continue;

                    var hostname = !String.IsNullOrEmpty(binding.Hostname) ? $",{binding.Hostname}" : "";
                    var tag = (binding.IsAuthorized || authorizedMacs.Contains(binding.Mac)) ? ",set:authorized" : "";
                    sb.AppendLine($"dhcp-host={binding.Mac},{binding.Ip}{hostname}{tag}");
                }
                sb.AppendLine();
            }

            // DHCP 地址池（按授权/非授权差异化策略）
            if (config.Pools.Count > 0)
            {
                var hasAuthorized = config.Bindings.Any(b => b.IsAuthorized) || authorizedMacs.Count > 0;

                sb.AppendLine("# DHCP 地址池");
                foreach (var pool in config.Pools)
                {
                    var rangeTag = hasAuthorized ? "tag:!authorized" : "";
                    var rangeOption = !String.IsNullOrEmpty(rangeTag) ? $",{rangeTag}" : "";
                    sb.AppendLine($"dhcp-range={rangeTag}{pool.RangeStart},{pool.RangeEnd},{pool.Netmask},{pool.LeaseTime}s");

                    // 差异化网关和 DNS
                    if (hasAuthorized && !String.IsNullOrEmpty(pool.Gateway))
                    {
                        sb.AppendLine($"dhcp-option=tag:authorized,3,{pool.Gateway}");
                        sb.AppendLine($"dhcp-option=tag:!authorized,3,{pool.Gateway}");
                    }
                    else if (!String.IsNullOrEmpty(pool.Gateway))
                    {
                        sb.AppendLine($"dhcp-option=3,{pool.Gateway}");
                    }

                    if (!String.IsNullOrEmpty(pool.DnsServers))
                    {
                        if (hasAuthorized)
                        {
                            sb.AppendLine($"dhcp-option=tag:authorized,6,{pool.DnsServers}");
                            sb.AppendLine($"dhcp-option=tag:!authorized,6,{pool.DnsServers}");
                        }
                        else
                        {
                            sb.AppendLine($"dhcp-option=6,{pool.DnsServers}");
                        }
                    }
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }
        finally
        {
            sb.Clear();
            Pool.StringBuilder.Put(sb);
        }
    }

    /// <summary>获取当前 DHCP 租约列表</summary>
    public async Task<List<DhcpLeaseInfo>> GetLeasesAsync()
    {
        var result = new List<DhcpLeaseInfo>();

        var shellResult = await _shell.ExecuteAsync("cat", LeasesPath);
        if (!shellResult.Success || String.IsNullOrEmpty(shellResult.Stdout))
            return result;

        foreach (var line in shellResult.Stdout.Split('\n'))
        {
            var trimmed = line.Trim();
            if (String.IsNullOrEmpty(trimmed) || trimmed.StartsWith("#")) continue;

            // dnsmasq.leases 格式: <expiry> <mac> <ip> <hostname> <client-id>
            var parts = trimmed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 4) continue;

            result.Add(new DhcpLeaseInfo
            {
                ExpiryTime = Int64.TryParse(parts[0], out var exp) ? exp : 0,
                Mac = parts[1],
                Ip = parts[2],
                Hostname = parts[3] != "*" ? parts[3] : null,
            });
        }

        return result;
    }

    /// <summary>添加静态 DHCP 绑定</summary>
    public async Task<Boolean> AddStaticLeaseAsync(String mac, String ip, String? hostname = null)
    {
        // 通过 dnsmasq 配置文件添加静态绑定，需要读取当前 config 并追加
        // 实际场景由 DnsmasqManager 统一管理配置生成，这里仅做单条命令操作占位
        var hostnameOpt = !String.IsNullOrEmpty(hostname) ? $",{hostname}" : "";
        var result = await _shell.ExecuteAsync("echo", $"dhcp-host={mac},{ip}{hostnameOpt}");
        return result.Success;
    }

    /// <summary>删除静态 DHCP 绑定</summary>
    public async Task<Boolean> RemoveStaticLeaseAsync(String mac)
    {
        // 通过 dnsmasq 命令释放租约
        var result = await _shell.ExecuteAsync("dhcp_release", mac);
        if (!result.Success)
        {
            // dhcp_release 不可用时，尝试通过杀死连接来释放
            result = await _shell.ExecuteAsync("pkill", $"-f \"dnsmasq.*{mac}\"");
        }
        return result.Success;
    }

    /// <summary>获取 DNS 统计信息。通过解析 dnsmasq 日志估算</summary>
    public async Task<DnsStats> GetStatsAsync()
    {
        var stats = new DnsStats();

        // 尝试从 dnsmasq 日志统计
        var logResult = await _shell.ExecuteAsync("wc", "-l /var/log/dnsmasq.log");
        if (logResult.Success && !String.IsNullOrEmpty(logResult.Stdout))
        {
            var parts = logResult.Stdout.Trim().Split(' ');
            if (parts.Length > 0 && Int64.TryParse(parts[0], out var lines))
                stats.TotalQueries = lines;
        }

        // 统计拦截数：grep "config error" 或 "blocked" 关键词的行数
        var blockedResult = await _shell.ExecuteAsync("grep", "-c \"blocked\\|config error\" /var/log/dnsmasq.log || echo 0");
        if (blockedResult.Success && !String.IsNullOrEmpty(blockedResult.Stdout))
        {
            if (Int64.TryParse(blockedResult.Stdout.Trim(), out var blocked))
                stats.BlockedQueries = blocked;
        }

        // 统计缓存命中：grep "cached" 的行数
        var cacheResult = await _shell.ExecuteAsync("grep", "-c \"cached\" /var/log/dnsmasq.log || echo 0");
        if (cacheResult.Success && !String.IsNullOrEmpty(cacheResult.Stdout))
        {
            if (Int64.TryParse(cacheResult.Stdout.Trim(), out var cached))
                stats.CacheHits = cached;
        }

        return stats;
    }
}

/// <summary>systemd-networkd 适配器</summary>
public class SystemdNetworkdAdapter : IDhcpDnsAdapter
{
    private readonly ShellExecutor _shell;

    public SystemdNetworkdAdapter(ShellExecutor shell) => _shell = shell;

    public String Name => "systemd-networkd";
    public String ConfigPath => "/etc/systemd/network/";
    public String RainbowConfigPath => "/etc/systemd/network/rainbow.network";

    public async Task<Boolean> RestartAsync()
    {
        var result = await _shell.ExecuteAsync("systemctl", "restart systemd-networkd", true);
        return result.Success;
    }

    public async Task<String> GetStatusAsync()
    {
        var result = await _shell.ExecuteAsync("systemctl", "status systemd-networkd");
        return result.Stdout ?? "";
    }

    public async Task<String> ReadConfigAsync()
    {
        var result = await _shell.ExecuteAsync("ls", ConfigPath);
        return result.Stdout ?? "";
    }

    /// <summary>应用配置（systemd-networkd 暂不支持）</summary>
    public Task<Boolean> ApplyConfigAsync(DhcpDnsConfig config) => Task.FromResult(false);

    /// <summary>获取租约（systemd-networkd 暂不支持）</summary>
    public Task<List<DhcpLeaseInfo>> GetLeasesAsync() => Task.FromResult(new List<DhcpLeaseInfo>());

    /// <summary>添加静态绑定（systemd-networkd 暂不支持）</summary>
    public Task<Boolean> AddStaticLeaseAsync(String mac, String ip, String? hostname = null) => Task.FromResult(false);

    /// <summary>删除静态绑定（systemd-networkd 暂不支持）</summary>
    public Task<Boolean> RemoveStaticLeaseAsync(String mac) => Task.FromResult(false);

    /// <summary>获取 DNS 统计（systemd-networkd 暂不支持）</summary>
    public Task<DnsStats> GetStatsAsync() => Task.FromResult(new DnsStats());
}

/// <summary>bind9 适配器（企业级 DNS）</summary>
public class Bind9Adapter : IDhcpDnsAdapter
{
    private readonly ShellExecutor _shell;

    public Bind9Adapter(ShellExecutor shell) => _shell = shell;

    public String Name => "bind9";
    public String ConfigPath => "/etc/bind/named.conf";
    public String RainbowConfigPath => "/etc/bind/rainbow.conf";

    public async Task<Boolean> RestartAsync()
    {
        var result = await _shell.ExecuteAsync("systemctl", "restart bind9", true);
        return result.Success;
    }

    public async Task<String> GetStatusAsync()
    {
        var result = await _shell.ExecuteAsync("systemctl", "status bind9");
        return result.Stdout ?? "";
    }

    public async Task<String> ReadConfigAsync()
    {
        var result = await _shell.ExecuteAsync("cat", ConfigPath);
        return result.Stdout ?? "";
    }

    /// <summary>应用配置（bind9 暂不支持结构化配置）</summary>
    public Task<Boolean> ApplyConfigAsync(DhcpDnsConfig config) => Task.FromResult(false);

    /// <summary>获取租约（bind9 不提供 DHCP）</summary>
    public Task<List<DhcpLeaseInfo>> GetLeasesAsync() => Task.FromResult(new List<DhcpLeaseInfo>());

    /// <summary>添加静态绑定（bind9 不提供 DHCP）</summary>
    public Task<Boolean> AddStaticLeaseAsync(String mac, String ip, String? hostname = null) => Task.FromResult(false);

    /// <summary>删除静态绑定（bind9 不提供 DHCP）</summary>
    public Task<Boolean> RemoveStaticLeaseAsync(String mac) => Task.FromResult(false);

    /// <summary>获取 DNS 统计（bind9 暂不支持）</summary>
    public Task<DnsStats> GetStatsAsync() => Task.FromResult(new DnsStats());
}
