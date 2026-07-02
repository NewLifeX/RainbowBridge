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

/// <summary>iptables 适配器（Debian 默认）</summary>
public class IptablesAdapter : IFirewallAdapter
{
    private readonly ShellExecutor _shell;

    public IptablesAdapter(ShellExecutor shell) => _shell = shell;

    public String Name => "iptables";

    public async Task<Boolean> AddRuleAsync(String chain, String rule)
    {
        var result = await _shell.ExecuteAsync("iptables", $"-A {chain} {rule}", true);
        return result.Success;
    }

    public async Task<Boolean> DeleteRuleAsync(String chain, String rule)
    {
        var result = await _shell.ExecuteAsync("iptables", $"-D {chain} {rule}", true);
        return result.Success;
    }

    public async Task<String> ListRulesAsync(String? chain = null)
    {
        var args = chain != null ? $"-L {chain} -n" : "-L -n";
        var result = await _shell.ExecuteAsync("iptables", args);
        return result.Stdout ?? "";
    }

    public async Task<Boolean> SaveAsync()
    {
        var result = await _shell.ExecuteAsync("iptables-save", "", true);
        return result.Success;
    }
}

/// <summary>nftables 适配器（Debian 10+/Ubuntu 20.04+ 默认）</summary>
public class NftablesAdapter : IFirewallAdapter
{
    private readonly ShellExecutor _shell;

    public NftablesAdapter(ShellExecutor shell) => _shell = shell;

    public String Name => "nftables";

    public async Task<Boolean> AddRuleAsync(String chain, String rule)
    {
        var result = await _shell.ExecuteAsync("nft", $"add rule {chain} {rule}", true);
        return result.Success;
    }

    public async Task<Boolean> DeleteRuleAsync(String chain, String rule)
    {
        var result = await _shell.ExecuteAsync("nft", $"delete rule {chain} {rule}", true);
        return result.Success;
    }

    public async Task<String> ListRulesAsync(String? chain = null)
    {
        var args = chain != null ? $"list chain {chain}" : "list ruleset";
        var result = await _shell.ExecuteAsync("nft", args);
        return result.Stdout ?? "";
    }

    public async Task<Boolean> SaveAsync()
    {
        var result = await _shell.ExecuteAsync("nft", "list ruleset");
        return result.Success;
    }
}
