using NewLife;
using NewLife.Collections;
using Rainbow.Entity;

namespace Rainbow.Services;

/// <summary>dnsmasq 配置文件解析器。将 dnsmasq 配置文本解析为结构化 DHCP 配置对象</summary>
public static class DnsmasqConfigParser
{
    /// <summary>从 dnsmasq 配置文本中解析 DHCP 地址池配置</summary>
    public static List<DhcpPoolConfig> ParsePools(String configText)
    {
        var pools = new List<DhcpPoolConfig>();
        if (String.IsNullOrEmpty(configText)) return pools;

        var lines = configText.Split('\n');
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith('#') || trimmed.Length == 0) continue;
            if (!trimmed.StartsWith('d')) continue;
            if (!trimmed.StartsWith("dhcp-range=", StringComparison.OrdinalIgnoreCase)) continue;

            var value = trimmed[(trimmed.IndexOf('=') + 1)..];
            if (String.IsNullOrEmpty(value)) continue;

            var parts = value.Split(',');
            if (parts.Length < 3) continue;

            String? iface = null;
            String startIp, endIp;
            String netmask = "255.255.255.0";
            Int32 leaseTime = 86400;
            Int32 offset = 0;

            if (parts[0].StartsWith("tag:", StringComparison.OrdinalIgnoreCase))
                offset = 1;
            else if (!IsIpAddress(parts[0]))
            {
                iface = parts[0];
                offset = 1;
            }

            startIp = parts[offset];
            endIp = parts[offset + 1];

            if (parts.Length > offset + 2 && !String.IsNullOrEmpty(parts[offset + 2]))
            {
                var third = parts[offset + 2];
                if (third.Contains('.'))
                    netmask = third;
                else
                    leaseTime = ParseLeaseTime(third);
            }
            if (parts.Length > offset + 3 && !String.IsNullOrEmpty(parts[offset + 3]))
            {
                var fourth = parts[offset + 3];
                leaseTime = ParseLeaseTime(fourth);
            }

            pools.Add(new DhcpPoolConfig
            {
                Interface = iface ?? "",
                RangeStart = startIp,
                RangeEnd = endIp,
                Netmask = netmask,
                LeaseTime = leaseTime,
            });
        }
        return pools;
    }

    /// <summary>从 dnsmasq 配置文本中解析 DHCP 静态绑定</summary>
    public static List<DhcpBindingConfig> ParseBindings(String configText)
    {
        var bindings = new List<DhcpBindingConfig>();
        if (String.IsNullOrEmpty(configText)) return bindings;

        var lines = configText.Split('\n');
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith('#') || trimmed.Length == 0) continue;
            if (!trimmed.StartsWith('d')) continue;
            if (!trimmed.StartsWith("dhcp-host=", StringComparison.OrdinalIgnoreCase)) continue;

            var value = trimmed[(trimmed.IndexOf('=') + 1)..];
            if (String.IsNullOrEmpty(value)) continue;

            var parts = value.Split(',');
            if (parts.Length < 2) continue;

            var mac = parts[0].Trim();
            if (!IsMacAddress(mac)) continue;
            var ip = parts[1].Trim();

            String? hostname = null;
            var isAuthorized = false;

            for (var i = 2; i < parts.Length; i++)
            {
                var p = parts[i].Trim();
                if (p.StartsWith("set:", StringComparison.OrdinalIgnoreCase))
                {
                    if (p.Equals("set:authorized", StringComparison.OrdinalIgnoreCase))
                        isAuthorized = true;
                }
                else if (!p.StartsWith("set:") && !p.StartsWith("tag:"))
                {
                    if (hostname == null) hostname = p;
                }
            }

            bindings.Add(new DhcpBindingConfig
            {
                Mac = mac,
                Ip = ip,
                Hostname = hostname,
                IsAuthorized = isAuthorized,
            });
        }
        return bindings;
    }

    private static Boolean IsIpAddress(String value)
    {
        if (String.IsNullOrEmpty(value)) return false;
        var parts = value.Split('.');
        return parts.Length == 4 && parts.All(p => Byte.TryParse(p, out _));
    }

    /// <summary>解析 dnsmasq 租约时间字符串（支持 s/m/h/d 后缀），返回秒数</summary>
    private static Int32 ParseLeaseTime(String value)
    {
        if (String.IsNullOrEmpty(value)) return 86400;

        // 纯数字字符串 → 直接作为秒数
        if (Int32.TryParse(value, out var num)) return num;

        var last = value[^1];
        var numPart = value[..^1];
        if (!Int32.TryParse(numPart, out var n)) return 86400;

        return last switch
        {
            's' => n,
            'm' => n * 60,
            'h' => n * 3600,
            'd' => n * 86400,
            _ => 86400,
        };
    }

    private static Boolean IsMacAddress(String value)
    {
        if (String.IsNullOrEmpty(value)) return false;
        var parts = value.Split(':');
        return parts.Length == 6 && parts.All(p => p.Length == 2 && Byte.TryParse(p, System.Globalization.NumberStyles.HexNumber, null, out _));
    }

    /// <summary>从 dnsmasq 配置文本中解析 conf-dir、conf-file、dhcp-hostsfile 等 include 指令，返回所有需读取的子文件路径</summary>
    /// <param name="configText">dnsmasq 配置文本</param>
    /// <returns>子文件绝对路径列表（已排序、已去重）</returns>
    public static List<String> ResolveIncludePaths(String configText)
    {
        var paths = new List<String>();
        if (String.IsNullOrEmpty(configText)) return paths;

        var lines = configText.Split('\n');
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith('#') || trimmed.Length == 0) continue;

            // conf-dir=<directory>[,<suffix>]
            if (trimmed.StartsWith("conf-dir=", StringComparison.OrdinalIgnoreCase))
            {
                var value = trimmed[(trimmed.IndexOf('=') + 1)..];
                var parts = value.Split(',');
                var dir = parts[0];
                var suffix = parts.Length > 1 ? parts[1] : "*.conf";

                if (Directory.Exists(dir))
                {
                    var pattern = suffix.Contains('*') ? suffix : $"*{suffix}";
                    try
                    {
                        var files = Directory.GetFiles(dir, pattern);
                        paths.AddRange(files.OrderBy(f => f));
                    }
                    catch { }
                }
            }
            // conf-file=<file>[,<suffix>]
            else if (trimmed.StartsWith("conf-file=", StringComparison.OrdinalIgnoreCase))
            {
                var value = trimmed[(trimmed.IndexOf('=') + 1)..];
                var file = value.Split(',')[0];
                if (File.Exists(file))
                    paths.Add(file);
            }
            // dhcp-hostsfile=<file>（ethers 格式，读取后需转换为 dhcp-host= 行）
            else if (trimmed.StartsWith("dhcp-hostsfile=", StringComparison.OrdinalIgnoreCase))
            {
                var value = trimmed[(trimmed.IndexOf('=') + 1)..];
                if (File.Exists(value))
                    paths.Add(value);
            }
        }

        return paths.Distinct().ToList();
    }

    /// <summary>将 /etc/ethers 格式（MAC IP [hostname]）转换为 dhcp-host= 行，供 ParseBindings 统一解析</summary>
    /// <param name="ethersContent">ethers 文件原始内容</param>
    /// <returns>转换后的 dhcp-host= 格式文本</returns>
    public static String ConvertEthersToDhcpHost(String ethersContent)
    {
        if (String.IsNullOrEmpty(ethersContent)) return "";

        var sb = Pool.StringBuilder.Get();
        try
        {
            var lines = ethersContent.Split('\n');
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith('#') || trimmed.Length == 0) continue;

                // 格式：MAC IP [hostname] [#comment]
                var commentIdx = trimmed.IndexOf('#');
                if (commentIdx >= 0) trimmed = trimmed[..commentIdx].Trim();

                var parts = trimmed.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2) continue;

                var mac = parts[0];
                var ip = parts[1];
                var hostname = parts.Length > 2 ? parts[2] : "";

                if (hostname.Length > 0)
                    sb.AppendLine($"dhcp-host={mac},{ip},{hostname}");
                else
                    sb.AppendLine($"dhcp-host={mac},{ip}");
            }
            return sb.Put(true);
        }
        catch
        {
            sb.Put(false);
            return "";
        }
    }
}
