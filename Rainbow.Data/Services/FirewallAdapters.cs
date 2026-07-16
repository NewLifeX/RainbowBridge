using System.Collections.Generic;
using System.Threading.Tasks;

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

    /// <summary>持久化 iptables 规则</summary>
    /// <returns>是否成功</returns>
    public async Task<Boolean> SaveAsync()
    {
        var result = await _shell.ExecuteAsync("iptables-save", "", true);
        return result.Success;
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

    /// <summary>持久化 nftables 规则</summary>
    /// <returns>是否成功</returns>
    public async Task<Boolean> SaveAsync()
    {
        var result = await _shell.ExecuteAsync("nft", "list ruleset");
        return result.Success;
    }
}
