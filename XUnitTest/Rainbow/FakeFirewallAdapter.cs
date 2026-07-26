using System.Collections.Generic;
using System.Threading.Tasks;
using Rainbow.Services;
using FirewallRule = global::Rainbow.Entity.FirewallRule;

namespace XUnitTest.Rainbow;

/// <summary>测试用防火墙适配器。记录 MAC 阻断/解除调用，返回可配置结果，用于断言联动而不执行真实系统命令</summary>
public class FakeFirewallAdapter : IFirewallAdapter
{
    /// <summary>已记录的被阻断 MAC 列表</summary>
    public List<String> BlockedMacs { get; } = [];

    /// <summary>已记录的被解除阻断 MAC 列表</summary>
    public List<String> UnblockedMacs { get; } = [];

    /// <summary>各操作返回的结果，默认 true</summary>
    public Boolean Result { get; set; } = true;

    /// <summary>适配器名称</summary>
    public String Name => "fake";

    /// <summary>添加规则（记录并返回 Result）</summary>
    public Task<Boolean> AddRuleAsync(String chain, String rule) => Task.FromResult(Result);

    /// <summary>删除规则（返回 Result）</summary>
    public Task<Boolean> DeleteRuleAsync(String chain, String rule) => Task.FromResult(Result);

    /// <summary>列出规则（返回空串）</summary>
    public Task<String> ListRulesAsync(String? chain = null) => Task.FromResult("");

    /// <summary>保存规则（返回 Result）</summary>
    public Task<Boolean> SaveAsync() => Task.FromResult(Result);

    /// <summary>扫描系统防火墙规则（返回空列表）</summary>
    public Task<IList<FirewallRule>> ScanRulesAsync() => Task.FromResult<IList<FirewallRule>>([]);

    /// <summary>按 MAC 阻断（记录 MAC 并返回 Result）</summary>
    public Task<Boolean> BlockMacAsync(String mac)
    {
        BlockedMacs.Add(mac);
        return Task.FromResult(Result);
    }

    /// <summary>解除 MAC 阻断（记录 MAC 并返回 Result）</summary>
    public Task<Boolean> UnblockMacAsync(String mac)
    {
        UnblockedMacs.Add(mac);
        return Task.FromResult(Result);
    }
}
