using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NewLife;
using Rainbow.Entity;
using Rainbow.Entity.Models;

namespace Rainbow.Services;

/// <summary>iptables 规则解析器。将 iptables -L -n -v 输出解析为 FirewallRule 实体列表</summary>
public static class IptablesRuleParser
{
    // 匹配 Chain 头行：Chain INPUT (policy ACCEPT)
    private static readonly Regex _chainHeaderRegex = new(@"^Chain\s+(\S+)\s", RegexOptions.Compiled);

    // 匹配规则行：target  prot opt source     destination  [options]
    // 示例: ACCEPT     tcp  --  0.0.0.0/0     0.0.0.0/0
    //       DNAT       tcp  --  0.0.0.0/0     0.0.0.0/0  tcp dpt:8080 to:192.168.1.100:80
    //       DROP       all  --  0.0.0.0/0     0.0.0.0/0
    private static readonly Regex _ruleLineRegex = new(
        @"^\s*(ACCEPT|DROP|REJECT|DNAT|SNAT|MASQUERADE|LOG|RETURN)\s+" +  // target
        @"(\S+)\s+" +  // prot (all/tcp/udp)
        @"\S+\s+" +    // opt (--)
        @"(\S+)\s+" +  // source
        @"(\S+)" +     // destination
        @"(?:\s+(.*))?$",  // optional extra options
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    // 匹配端口选项：dpt:80 或 dpts:80:90
    private static readonly Regex _portRegex = new(@"(?:tcp|udp)\s+dpt[:=](\d+)", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    // 匹配 DNAT to 目标：to:192.168.1.100 或 to:192.168.1.100:80
    private static readonly Regex _dnatToRegex = new(@"to:(\S+)", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>解析 iptables -L -n -v 输出</summary>
    /// <param name="rawText">iptables 命令原始输出文本</param>
    /// <returns>解析出的防火墙规则列表</returns>
    public static IList<FirewallRule> Parse(String rawText)
    {
        var rules = new List<FirewallRule>();
        if (rawText.IsNullOrEmpty()) return rules;

        var lines = rawText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        String? currentChain = null;

        foreach (var line in lines)
        {
            if (line.StartsWith("Chain "))
            {
                var m = _chainHeaderRegex.Match(line);
                if (m.Success)
                {
                    currentChain = m.Groups[1].Value;
                }
                continue;
            }

            // 跳过表头行（target prot opt source destination 等）
            if (line.StartsWith("target", StringComparison.OrdinalIgnoreCase) ||
                line.StartsWith("Chain", StringComparison.OrdinalIgnoreCase) ||
                line.TrimStart().StartsWith("num", StringComparison.OrdinalIgnoreCase))
                continue;

            // 跳过空行和注释
            if (String.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith('#'))
                continue;

            var rule = ParseRuleLine(line, currentChain);
            if (rule != null)
                rules.Add(rule);
        }

        return rules;
    }

    private static FirewallRule? ParseRuleLine(String line, String? currentChain)
    {
        var m = _ruleLineRegex.Match(line);
        if (!m.Success) return null;

        var target = m.Groups[1].Value.ToUpperInvariant();
        var prot = m.Groups[2].Value.ToLowerInvariant();
        var source = m.Groups[3].Value;
        var destination = m.Groups[4].Value;
        var extra = m.Groups[5].Value;

        var rule = new FirewallRule
        {
            Chain = currentChain ?? "",
            Action = target,
            Source = source,
            Enable = true,
        };

        // 映射协议
        rule.Protocol = prot switch
        {
            "all" => "both",
            "tcp" => "TCP",
            "udp" => "UDP",
            _ => prot.ToUpperInvariant(),
        };

        // 映射规则类型 Kind
        rule.Kind = target switch
        {
            "DNAT" => FirewallKinds.DNAT,
            "SNAT" or "MASQUERADE" => FirewallKinds.SNAT,
            _ => FirewallKinds.Filter,
        };

        // 解析 extra 选项
        if (!extra.IsNullOrEmpty())
        {
            // 端口解析
            var portMatch = _portRegex.Match(extra);
            if (portMatch.Success)
            {
                if (Int32.TryParse(portMatch.Groups[1].Value, out var port))
                {
                    rule.ExtPort = port;
                }
            }

            // DNAT to 目标解析 (to:192.168.1.100:80)
            if (target == "DNAT")
            {
                var toMatch = _dnatToRegex.Match(extra);
                if (toMatch.Success)
                {
                    var toValue = toMatch.Groups[1].Value;
                    // 支持 to:IP:Port 和 to:IP 两种格式
                    var toParts = toValue.Split(':');
                    if (toParts.Length >= 2 && Int32.TryParse(toParts[1], out var intPort))
                    {
                        rule.IntIp = toParts[0];
                        rule.IntPort = intPort;
                    }
                    else if (toParts.Length >= 1)
                    {
                        rule.IntIp = toParts[0];
                    }
                }
            }

            // 生成 Description（友好的规则描述）
            rule.Description = GenerateDescription(rule);
        }

        // 如果 ExtPort 有值但 IntIp 为空，用 destination 作为 IntIp（用于 Filter 规则）
        if (rule.Kind == FirewallKinds.Filter && rule.IntIp.IsNullOrEmpty() && destination != "0.0.0.0/0")
        {
            rule.IntIp = destination;
        }

        return rule;
    }

    /// <summary>根据规则字段生成人类可读的描述文字</summary>
    /// <param name="rule">防火墙规则</param>
    /// <returns>描述文字</returns>
    private static String GenerateDescription(FirewallRule rule)
    {
        var parts = new List<String>();

        if (!rule.Chain.IsNullOrEmpty())
            parts.Add(rule.Chain);

        parts.Add(rule.Action);

        if (rule.Kind == FirewallKinds.DNAT)
        {
            parts.Add("端口映射");
            if (rule.ExtPort > 0)
                parts.Add($"外:{rule.ExtPort}");
            if (!rule.IntIp.IsNullOrEmpty())
                parts.Add($"内:{rule.IntIp}:{rule.IntPort}");
        }
        else if (rule.Kind == FirewallKinds.SNAT)
        {
            parts.Add("源地址转换");
            if (!rule.Source.IsNullOrEmpty() && rule.Source != "0.0.0.0/0")
                parts.Add($"源:{rule.Source}");
        }
        else
        {
            parts.Add("过滤");
            if (!rule.Source.IsNullOrEmpty() && rule.Source != "0.0.0.0/0")
                parts.Add($"源:{rule.Source}");
            if (!rule.IntIp.IsNullOrEmpty() && rule.IntIp != "0.0.0.0/0")
                parts.Add($"目标:{rule.IntIp}");
        }

        if (rule.ExtPort > 0)
            parts.Add($"端口:{rule.ExtPort}");

        return String.Join(" ", parts);
    }
}
