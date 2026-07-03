using System.Diagnostics;
using NewLife;

namespace Rainbow.Services;

/// <summary>Windows DHCP/DNS 适配器。通过 netsh/dnscmd/PowerShell 实现 IDhcpDnsAdapter</summary>
public class WindowsDhcpDnsAdapter : IDhcpDnsAdapter
{
    /// <summary>适配器名称</summary>
    public String Name => "windows-dhcp";

    /// <summary>配置文件路径（Windows 下无标准配置文件）</summary>
    public String ConfigPath => "";

    /// <summary>Rainbow 自定义配置路径</summary>
    public String RainbowConfigPath => "";

    /// <summary>重启 DHCP 服务和 DNS 服务</summary>
    public async Task<Boolean> RestartAsync()
    {
        try
        {
            // 重启 DHCP 客户端服务和 DNS 客户端服务
            var (_, dhcpOk) = await RunPowerShellAsync("Restart-Service -Name Dhcp -ErrorAction SilentlyContinue; $true");
            var (_, dnsOk) = await RunPowerShellAsync("Restart-Service -Name Dnscache -ErrorAction SilentlyContinue; $true");
            return dhcpOk || dnsOk;
        }
        catch { return false; }
    }

    /// <summary>获取服务状态</summary>
    public async Task<String> GetStatusAsync()
    {
        try
        {
            var result = await RunPowerShellAsync(
                "Get-Service -Name Dhcp,Dnscache -ErrorAction SilentlyContinue | Format-Table Name,Status -AutoSize | Out-String");
            return result.stdout ?? "";
        }
        catch { return ""; }
    }

    /// <summary>读取配置（Windows 下返回空）</summary>
    public Task<String> ReadConfigAsync() => Task.FromResult("");

    /// <summary>应用配置。Windows 下通过 PowerShell 配置 DHCP 作用域和 DNS</summary>
    public async Task<Boolean> ApplyConfigAsync(DhcpDnsConfig config)
    {
        try
        {
            // 检查 DHCP Server 角色是否安装
            var dhcpCheck = await RunPowerShellAsync(
                "Get-Service -Name DHCPServer -ErrorAction SilentlyContinue; $?");
            if (!dhcpCheck.success) return false;

            foreach (var pool in config.Pools)
            {
                if (String.IsNullOrEmpty(pool.RangeStart) || String.IsNullOrEmpty(pool.RangeEnd)) continue;

                // 添加 DHCP 作用域
                var scopeId = pool.RangeStart[..pool.RangeStart.LastIndexOf('.')] + ".0";
                var addScopeCmd = $"Add-DhcpServerv4Scope -StartRange {pool.RangeStart} -EndRange {pool.RangeEnd} " +
                    $"-SubnetMask {pool.Netmask} -Name '{scopeId}' -State Active -ErrorAction SilentlyContinue";
                await RunPowerShellAsync(addScopeCmd);

                // 设置网关和 DNS
                if (!String.IsNullOrEmpty(pool.Gateway))
                {
                    await RunPowerShellAsync(
                        $"Set-DhcpServerv4OptionValue -ScopeId {scopeId} -OptionId 3 -Value {pool.Gateway} -ErrorAction SilentlyContinue");
                }
                if (!String.IsNullOrEmpty(pool.DnsServers))
                {
                    var dnsList = pool.DnsServers.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    if (dnsList.Length > 0)
                    {
                        var dnsValues = String.Join(",", dnsList);
                        await RunPowerShellAsync(
                            $"Set-DhcpServerv4OptionValue -ScopeId {scopeId} -OptionId 6 -Value {dnsValues} -ErrorAction SilentlyContinue");
                    }
                }

                // 设置租约时间
                if (pool.LeaseTime > 0)
                {
                    var leaseDays = pool.LeaseTime / 86400;
                    await RunPowerShellAsync(
                        $"Set-DhcpServerv4Scope -ScopeId {scopeId} -LeaseDuration {(leaseDays > 0 ? leaseDays : 1)}.00:00:00 -ErrorAction SilentlyContinue");
                }
            }

            // 添加静态绑定
            foreach (var binding in config.Bindings)
            {
                if (String.IsNullOrEmpty(binding.Mac) || String.IsNullOrEmpty(binding.Ip)) continue;

                await RunPowerShellAsync(
                    $"Add-DhcpServerv4Reservation -ScopeId {binding.Ip[..binding.Ip.LastIndexOf('.')]}.0 " +
                    $"-IPAddress {binding.Ip} -ClientId {binding.Mac.Replace(":", "").Replace("-", "")} " +
                    $"-Name '{binding.Hostname ?? "Rainbow"}' -Description 'Rainbow 管理' -ErrorAction SilentlyContinue");
            }

            return true;
        }
        catch { return false; }
    }

    /// <summary>获取 DHCP 租约列表</summary>
    public async Task<List<DhcpLeaseInfo>> GetLeasesAsync()
    {
        var result = new List<DhcpLeaseInfo>();
        try
        {
            // 尝试从 DHCP Server 获取租约
            var (stdout, success) = await RunPowerShellAsync(
                "Get-DhcpServerv4Lease -ErrorAction SilentlyContinue | " +
                "Select-Object IPAddress,ClientId,HostName,LeaseExpiryTime | ConvertTo-Json -Compress");

            if (success && !String.IsNullOrEmpty(stdout))
            {
                // 简单 JSON 解析：提取每个租约
                var entries = ParseSimpleJsonArray(stdout);
                foreach (var entry in entries)
                {
                    if (entry.TryGetValue("IPAddress", out var ip) &&
                        entry.TryGetValue("ClientId", out var clientId) &&
                        !String.IsNullOrEmpty(ip) && !String.IsNullOrEmpty(clientId))
                    {
                        entry.TryGetValue("HostName", out var hostName);
                        entry.TryGetValue("LeaseExpiryTime", out var expiryStr);

                        result.Add(new DhcpLeaseInfo
                        {
                            Ip = ip!,
                            Mac = FormatMac(clientId!),
                            Hostname = !String.IsNullOrEmpty(hostName) && hostName != "*" ? hostName : null,
                            ExpiryTime = DateTime.TryParse(expiryStr, out var exp) ?
                                new DateTimeOffset(exp).ToUnixTimeSeconds() : 0,
                        });
                    }
                }
            }
        }
        catch { }
        return result;
    }

    /// <summary>添加静态 DHCP 绑定</summary>
    public async Task<Boolean> AddStaticLeaseAsync(String mac, String ip, String? hostname = null)
    {
        try
        {
            var scopeIp = ip[..ip.LastIndexOf('.')] + ".0";
            var macClean = mac.Replace(":", "").Replace("-", "");
            var cmd = $"Add-DhcpServerv4Reservation -ScopeId {scopeIp} -IPAddress {ip} " +
                $"-ClientId {macClean} -Name '{hostname ?? "Rainbow"}' -Description 'Rainbow 静态绑定' -ErrorAction SilentlyContinue";
            var (_, success) = await RunPowerShellAsync(cmd);
            return success;
        }
        catch { return false; }
    }

    /// <summary>删除静态 DHCP 绑定</summary>
    public async Task<Boolean> RemoveStaticLeaseAsync(String mac)
    {
        try
        {
            var macClean = mac.Replace(":", "").Replace("-", "");
            var cmd = $"Remove-DhcpServerv4Reservation -ClientId {macClean} -ErrorAction SilentlyContinue";
            var (_, success) = await RunPowerShellAsync(cmd);
            return success;
        }
        catch { return false; }
    }

    /// <summary>获取 DNS 统计信息</summary>
    public async Task<DnsStats> GetStatsAsync()
    {
        var stats = new DnsStats();
        try
        {
            // 尝试从 DNS 服务器获取统计（需安装 DNS Server 角色）
            var (stdout, _) = await RunPowerShellAsync(
                "Get-DnsServerStatistics -ErrorAction SilentlyContinue | " +
                "Select-Object TotalQueryReceived,TotalResponseSent,CacheHit | ConvertTo-Json -Compress");

            if (!String.IsNullOrEmpty(stdout) && stdout != "null")
            {
                var dict = ParseSimpleJsonObject(stdout);
                if (dict.TryGetValue("TotalQueryReceived", out var v) && Int64.TryParse(v, out var q)) stats.TotalQueries = q;
                if (dict.TryGetValue("CacheHit", out var c) && Int64.TryParse(c, out var h)) stats.CacheHits = h;
            }
        }
        catch { }
        return stats;
    }

    #region 辅助方法

    /// <summary>运行 PowerShell 命令并返回输出</summary>
    private static async Task<(String? stdout, Boolean success)> RunPowerShellAsync(String command)
    {
        try
        {
            var psi = new ProcessStartInfo("powershell", $"-NoProfile -NonInteractive -Command \"{command}\"")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = new Process { StartInfo = psi };
            process.Start();
            var stdout = await process.StandardOutput.ReadToEndAsync();
            var exited = process.WaitForExit(15_000);
            return (stdout?.Trim(), exited && process.ExitCode == 0);
        }
        catch { return (null, false); }
    }

    /// <summary>格式化 MAC 地址：去掉分隔符，转大写加冒号</summary>
    private static String FormatMac(String mac)
    {
        var clean = mac.Replace("-", "").Replace(":", "").ToUpperInvariant();
        if (clean.Length != 12) return mac;
        return String.Join(":", Enumerable.Range(0, 6).Select(i => clean.Substring(i * 2, 2)));
    }

    /// <summary>简单解析 JSON 数组（不含嵌套对象）</summary>
    private static List<Dictionary<String, String?>> ParseSimpleJsonArray(String json)
    {
        var result = new List<Dictionary<String, String?>>();
        if (String.IsNullOrEmpty(json) || json.TrimStart().StartsWith("[")) return result;

        // PowerShell ConvertTo-Json 可能输出单对象或多对象
        // 如果是单个对象，包装成数组
        if (json.TrimStart().StartsWith("{"))
        {
            var obj = ParseSimpleJsonObject(json);
            if (obj.Count > 0) result.Add(obj);
            return result;
        }

        // 多对象数组格式：[{...},{...}]
        // 不适合用正则解析，用简单逐字符方式
        try
        {
            var depth = 0;
            var inString = false;
            var objStart = -1;
            for (var i = 0; i < json.Length; i++)
            {
                var c = json[i];
                if (c == '"' && (i == 0 || json[i - 1] != '\\')) inString = !inString;
                if (inString) continue;

                if (c == '{') { if (depth++ == 0) objStart = i; }
                else if (c == '}') { if (--depth == 0 && objStart >= 0) { result.Add(ParseSimpleJsonObject(json[objStart..(i + 1)])); objStart = -1; } }
            }
        }
        catch { }

        return result;
    }

    /// <summary>简单解析 JSON 对象（不含嵌套对象/数组值）</summary>
    private static Dictionary<String, String?> ParseSimpleJsonObject(String json)
    {
        var dict = new Dictionary<String, String?>();
        if (String.IsNullOrEmpty(json)) return dict;

        try
        {
            // 匹配 "key": value 或 "key": "value"
            var matches = System.Text.RegularExpressions.Regex.Matches(json,
                "\"([^\"]+)\"\\s*:\\s*(?:\"([^\"]*)\"|(\\d+(?:\\.\\d+)?)|(true|false|null))",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            foreach (System.Text.RegularExpressions.Match match in matches)
            {
                var key = match.Groups[1].Value;
                var strVal = match.Groups[2].Success ? match.Groups[2].Value : null;
                var numVal = match.Groups[3].Success ? match.Groups[3].Value : null;
                var litVal = match.Groups[4].Success ? match.Groups[4].Value : null;
                dict[key] = strVal ?? numVal ?? litVal;
            }
        }
        catch { }

        return dict;
    }

    #endregion
}
