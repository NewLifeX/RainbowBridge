using NewLife;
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
                else if (third.EndsWith('s') && Int32.TryParse(third.TrimEnd('s'), out var lt))
                    leaseTime = lt;
            }
            if (parts.Length > offset + 3 && !String.IsNullOrEmpty(parts[offset + 3]))
            {
                var fourth = parts[offset + 3];
                if (fourth.EndsWith('s') && Int32.TryParse(fourth.TrimEnd('s'), out var lt))
                    leaseTime = lt;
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

    private static Boolean IsMacAddress(String value)
    {
        if (String.IsNullOrEmpty(value)) return false;
        var parts = value.Split(':');
        return parts.Length == 6 && parts.All(p => p.Length == 2 && Byte.TryParse(p, System.Globalization.NumberStyles.HexNumber, null, out _));
    }
}
