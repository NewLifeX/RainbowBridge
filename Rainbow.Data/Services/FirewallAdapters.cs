using System.Collections.Generic;
using System.Threading.Tasks;
using Rainbow.Entity;

namespace Rainbow.Services;

/// <summary>防火墙适配器接口。支持 iptables/nftables 等多种后端</summary>
public interface IFirewallAdapter
{
    /// <summary>适配器名称</summary>
    String Name { get; }

    /// <summary>添加规则（返回是否成功）</summary>
    Task<Boolean> AddRuleAsync(String chain, String rule);

    /// <summary>删除规则</summary>
    Task<Boolean> DeleteRuleAsync(String chain, String rule);

    /// <summary>列出规则</summary>
    Task<String> ListRulesAsync(String? chain = null);

    /// <summary>保存规则（持久化）</summary>
    Task<Boolean> SaveAsync();

    /// <summary>按 MAC 地址阻断设备转发流量</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>是否成功</returns>
    Task<Boolean> BlockMacAsync(String mac);

    /// <summary>解除指定 MAC 地址的转发阻断</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>是否成功</returns>
    Task<Boolean> UnblockMacAsync(String mac);

    /// <summary>扫描系统防火墙规则并解析为结构化实体列表</summary>
    /// <returns>防火墙规则实体列表</returns>
    Task<IList<FirewallRule>> ScanRulesAsync();
}

/// <summary>iptables 适配器（Debian 默认）。通过 iptables 命令管理防火墙规则</summary>
public class IptablesAdapter : IFirewallAdapter
{
    private readonly ShellExecutor _shell;

    /// <summary>构造 iptables 适配器</summary>
    /// <param name="shell">Shell 执行器</param>
    public IptablesAdapter(ShellExecutor shell) => _shell = shell;

    public String Name => "iptables";

    /// <summary>添加 iptables 规则</summary>
    /// <param name="chain">链名（如 INPUT/OUTPUT/FORWARD）</param>
    /// <param name="rule">规则参数</param>
    /// <returns>是否成功</returns>
    public async Task<Boolean> AddRuleAsync(String chain, String rule)
    {
        var result = await _shell.ExecuteAsync("iptables", $"-A {chain} {rule}", true);
        return result.Success;
    }

    /// <summary>删除 iptables 规则</summary>
    /// <param name="chain">链名</param>
    /// <param name="rule">规则参数</param>
    /// <returns>是否成功</returns>
    public async Task<Boolean> DeleteRuleAsync(String chain, String rule)
    {
        var result = await _shell.ExecuteAsync("iptables", $"-D {chain} {rule}", true);
        return result.Success;
    }

    /// <summary>列出 iptables 规则</summary>
    /// <param name="chain">链名（可选，省略则列出全部链）</param>
    /// <returns>规则文本</returns>
    public async Task<String> ListRulesAsync(String? chain = null)
    {
        var args = chain != null ? $"-L {chain} -n" : "-L -n";
        var result = await _shell.ExecuteAsync("iptables", args);
        return result.Stdout ?? "";
    }

    /// <summary>持久化 iptables 规则到 /etc/iptables/rules.v4，确保软路由重启后自动恢复</summary>
    /// <returns>是否成功</returns>
    public async Task<Boolean> SaveAsync()
    {
        var result = await _shell.ExecuteAsync("iptables-save", "> /etc/iptables/rules.v4", true);
        return result.Success;
    }

    /// <summary>按 MAC 阻断转发流量（iptables FORWARD 链 DROP）</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>是否成功</returns>
    /// <remarks>
    /// 使用 -I FORWARD 1 插入到链首而非 -A 追加到链尾，确保 DROP 规则在
    /// ACCEPT all 等宽放规则之前匹配，否则拉黑会失效。
    /// </remarks>
    public async Task<Boolean> BlockMacAsync(String mac)
    {
        var result = await _shell.ExecuteAsync("iptables", ["-I", "FORWARD", "1", "-m", "mac", "--mac-source", mac, "-j", "DROP"], true);
        return result.Success;
    }

    /// <summary>解除 MAC 转发阻断（删除对应 DROP 规则）</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>是否成功</returns>
    public async Task<Boolean> UnblockMacAsync(String mac)
    {
        var result = await _shell.ExecuteAsync("iptables", ["-D", "FORWARD", "-m", "mac", "--mac-source", mac, "-j", "DROP"], true);
        return result.Success;
    }

    /// <summary>扫描系统 iptables 规则并解析为结构化实体列表。遍历 filter/nat/mangle 三张表，确保 DNAT/SNAT 等 NAT 规则不被遗漏</summary>
    /// <returns>防火墙规则实体列表</returns>
    public async Task<IList<FirewallRule>> ScanRulesAsync()
    {
        // iptables -L 默认只列 filter 表，需显式指定 -t 遍历所有表
        var allRules = new List<FirewallRule>();
        var tables = new[] { "filter", "nat", "mangle" };
        foreach (var table in tables)
        {
            var args = $"-t {table} -L -n";
            var result = await _shell.ExecuteAsync("iptables", args);
            if (result.Success && !String.IsNullOrEmpty(result.Stdout))
            {
                var rules = IptablesRuleParser.Parse(result.Stdout ?? "");
                allRules.AddRange(rules);
            }
        }
        return allRules;
    }
}

/// <summary>nftables 适配器（Debian 10+/Ubuntu 20.04+ 默认）。通过 nft 命令管理防火墙规则</summary>
public class NftablesAdapter : IFirewallAdapter
{
    private readonly ShellExecutor _shell;

    /// <summary>构造 nftables 适配器</summary>
    /// <param name="shell">Shell 执行器</param>
    public NftablesAdapter(ShellExecutor shell) => _shell = shell;

    public String Name => "nftables";

    /// <summary>添加 nftables 规则</summary>
    /// <param name="chain">链名（如 inet filter input）</param>
    /// <param name="rule">规则参数</param>
    /// <returns>是否成功</returns>
    public async Task<Boolean> AddRuleAsync(String chain, String rule)
    {
        var result = await _shell.ExecuteAsync("nft", $"add rule {chain} {rule}", true);
        return result.Success;
    }

    /// <summary>删除 nftables 规则</summary>
    /// <param name="chain">链名</param>
    /// <param name="rule">规则参数</param>
    /// <returns>是否成功</returns>
    public async Task<Boolean> DeleteRuleAsync(String chain, String rule)
    {
        var result = await _shell.ExecuteAsync("nft", $"delete rule {chain} {rule}", true);
        return result.Success;
    }

    /// <summary>列出 nftables 规则</summary>
    /// <param name="chain">链名（可选，省略则列出全部规则集）</param>
    /// <returns>规则文本</returns>
    public async Task<String> ListRulesAsync(String? chain = null)
    {
        var args = chain != null ? $"list chain {chain}" : "list ruleset";
        var result = await _shell.ExecuteAsync("nft", args);
        return result.Stdout ?? "";
    }

    /// <summary>持久化 nftables 规则到 /etc/nftables.conf，确保软路由重启后自动恢复</summary>
    /// <returns>是否成功</returns>
    public async Task<Boolean> SaveAsync()
    {
        var result = await _shell.ExecuteAsync("nft", "list ruleset > /etc/nftables.conf", true);
        return result.Success;
    }

    /// <summary>按 MAC 阻断转发流量。使用命名集合 @blocked_macs，首次调用自动创建表/集合/规则</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>是否成功</returns>
    public async Task<Boolean> BlockMacAsync(String mac)
    {
        await EnsureBlockSetAsync();
        var result = await _shell.ExecuteAsync("nft",
            ["add", "element", "inet", "rainbow", "blocked_macs", "{", mac, "}"], true);
        return result.Success;
    }

    /// <summary>解除 MAC 转发阻断（从命名集合移除元素）</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>是否成功</returns>
    public async Task<Boolean> UnblockMacAsync(String mac)
    {
        var result = await _shell.ExecuteAsync("nft",
            ["delete", "element", "inet", "rainbow", "blocked_macs", "{", mac, "}"], true);
        return result.Success;
    }

    /// <summary>确保 rainbow 表、blocked_macs 集合与转发丢弃规则存在（幂等，失败忽略）</summary>
    private async Task EnsureBlockSetAsync()
    {
        await _shell.ExecuteAsync("nft", ["add", "table", "inet", "rainbow"], true);
        await _shell.ExecuteAsync("nft", ["add", "set", "inet", "rainbow", "blocked_macs", "{", "type", "ether_addr", ";", "}"], true);
        await _shell.ExecuteAsync("nft", ["add", "chain", "inet", "rainbow", "fwd", "{", "type", "filter", "hook", "forward", "priority", "0", ";", "}"], true);
        await _shell.ExecuteAsync("nft", ["add", "rule", "inet", "rainbow", "fwd", "ether", "saddr", "@blocked_macs", "drop"], true);
    }

    /// <summary>扫描系统 nftables 规则并解析为结构化实体列表</summary>
    /// <returns>防火墙规则实体列表</returns>
    public async Task<IList<FirewallRule>> ScanRulesAsync()
    {
        var raw = await ListRulesAsync();
        return NftablesRuleParser.Parse(raw);
    }
}
