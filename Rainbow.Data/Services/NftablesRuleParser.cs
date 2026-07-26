using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NewLife;
using Rainbow.Entity;
using Rainbow.Entity.Models;

namespace Rainbow.Services;

/// <summary>nftables 规则解析器。将 nft list ruleset 输出解析为 FirewallRule 实体列表</summary>
public static class NftablesRuleParser
{
    // 匹配 table 行：table inet filter {
    private static readonly Regex _tableRegex = new(@"^table\s+(\S+)\s+(\S+)\s*\{", RegexOptions.Compiled);

    // 匹配 chain 行：chain input { 或 chain input { 或 chain forward {
    private static readonly Regex _chainRegex = new(@"^\s*chain\s+(\S+)\s*\{", RegexOptions.Compiled);

    // 匹配规则行
    // 格式示例：
    //   tcp dport 22 accept
    //   ct state invalid drop
    //   tcp dport 80 dnat to 192.168.1.100:8080
    //   ip saddr 192.168.1.0/24 drop
    private static readonly Regex _ruleRegex = new(
        @"^\s*(?:(\S+)\s+(?:dport\s+(\d+)|saddr\s+(\S+)))?\s*" +  // 协议 + 端口/源地址
        @"(dnat|snat|accept|drop|reject|log)\s*" +  // 动作
        @"(?:\s+to\s+(\S+))?.*$",  // 可选 to 目标
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    // 更通用的规则行匹配（逐 token 解析）
    private static readonly Regex _genericRuleRegex = new(
        @"^\s*" +
        @"(?:(tcp|udp|ip|ip6|arp)\s+)?" +  // 协议族（可选）
        @"(?:(s?addr)\s+(\S+)\s+)?" +       // 地址匹配（可选）
        @"(?:(tcp|udp)\s+(dport|sport)\s+(\d+)\s+)?" +  // 端口匹配（可选）
        @"(dnat|snat|accept|drop|reject|log|return|masquerade)" +  // 动作
        @"(?:\s+to\s+(\S+))?" +              // 可选 to 目标
        @".*$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>解析 nft list ruleset 输出</summary>
    /// <param name="rawText">nft 命令原始输出文本</param>
    /// <returns>解析出的防火墙规则列表</returns>
    public static IList<FirewallRule> Parse(String rawText)
    {
        var rules = new List<FirewallRule>();
        if (rawText.IsNullOrEmpty()) return rules;

        var lines = rawText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        String? currentTable = null;
        String? currentChain = null;
        Int32 braceDepth = 0;

        foreach (var line in lines)
        {
            var trimmed = line.Trim();

            if (trimmed.StartsWith("table "))
            {
                var m = _tableRegex.Match(trimmed);
                if (m.Success)
                {
                    currentTable = m.Groups[2].Value;
                    currentChain = null;
                    braceDepth = 1;
                }
                continue;
            }

            if (trimmed.StartsWith("chain ") && braceDepth == 1)
            {
                var m = _chainRegex.Match(trimmed);
                if (m.Success)
                {
                    currentChain = m.Groups[1].Value;
                }
                continue;
            }

            // 跳过空行、注释和大括号行
            if (trimmed == "{" || trimmed == "}" || trimmed == "};" || trimmed.StartsWith("#"))
                continue;

            // 跳过 type/hook/priority/policy 等元信息行
            if (trimmed.StartsWith("type ") || trimmed.StartsWith("hook ") || trimmed.StartsWith("priority ") || trimmed.StartsWith("policy "))
                continue;

            // 跳过计数器行等
            if (trimmed.StartsWith("counter ") || trimmed.StartsWith("packets ") || trimmed.StartsWith("bytes "))
                continue;

            // 跳过 chains: / elements: 等集合定义
            if (trimmed.Contains("elements:") || trimmed.Contains("chains:"))
                continue;

            if (String.IsNullOrWhiteSpace(trimmed))
                continue;

            var rule = ParseRuleLine(trimmed, currentChain, currentTable);
            if (rule != null)
                rules.Add(rule);
        }

        return rules;
    }

    private static FirewallRule? ParseRuleLine(String line, String? currentChain, String? currentTable)
    {
        var m = _genericRuleRegex.Match(line);
        if (!m.Success) return null;

        var proto = m.Groups[1].Value.ToLowerInvariant();
        var addrKeyword = m.Groups[2].Value.ToLowerInvariant();
        var addrValue = m.Groups[3].Value;
        var portProto = m.Groups[4].Value.ToLowerInvariant();
        var portDir = m.Groups[5].Value.ToLowerInvariant();
        var portValue = m.Groups[6].Value;
        var action = m.Groups[7].Value.ToUpperInvariant();
        var toTarget = m.Groups[8].Value;

        var rule = new FirewallRule
        {
            Chain = currentChain ?? "",
            Action = action,
            Enable = true,
            Source = "0.0.0.0/0",
        };

        // 映射协议
        if (proto == "tcp" || portProto == "tcp")
            rule.Protocol = "TCP";
        else if (proto == "udp" || portProto == "udp")
            rule.Protocol = "UDP";
        else
            rule.Protocol = "both";

        // 映射规则类型
        rule.Kind = action switch
        {
            "DNAT" => FirewallKinds.DNAT,
            "SNAT" or "MASQUERADE" => FirewallKinds.SNAT,
            _ => FirewallKinds.Filter,
        };

        // 解析源地址
        if (addrKeyword == "saddr" || addrKeyword == "addr")
        {
            rule.Source = addrValue;
        }
        else if (addrKeyword == "daddr")
        {
            rule.IntIp = addrValue;
        }

        // 解析端口
        if (!portValue.IsNullOrEmpty() && Int32.TryParse(portValue, out var port))
        {
            if (portDir == "dport")
                rule.ExtPort = port;
            else if (portDir == "sport")
                rule.ExtPort = port; // 源端口映射为外部端口
        }

        // 解析 DNAT/SNAT to 目标
        if (!toTarget.IsNullOrEmpty())
        {
            var toParts = toTarget.Split(':');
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

        // 生成 Description
        rule.Description = GenerateDescription(rule);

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
