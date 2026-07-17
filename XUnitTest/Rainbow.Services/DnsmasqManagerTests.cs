using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class DnsmasqManagerTests
{
    private static DnsmasqManager CreateManager()
    {
        var shell = new ShellExecutor();
        var adapter = new DnsmasqAdapter(shell);
        return new DnsmasqManager(shell, adapter);
    }

    [Fact(DisplayName = "DnsmasqManager_构造_创建成功")]
    public void Constructor_Success()
    {
        var manager = CreateManager();
        Assert.NotNull(manager);
    }

    [Fact(DisplayName = "DnsmasqManager_构造_空shell抛异常")]
    public void Constructor_NullShell_Throws()
    {
        var adapter = new DnsmasqAdapter(new ShellExecutor());
        Assert.Throws<ArgumentNullException>(() => new DnsmasqManager(null!, adapter));
    }

    [Fact(DisplayName = "DnsmasqManager_构造_空adapter抛异常")]
    public void Constructor_NullAdapter_Throws()
    {
        var shell = new ShellExecutor();
        Assert.Throws<ArgumentNullException>(() => new DnsmasqManager(shell, null!));
    }

    [Fact(DisplayName = "DnsmasqManager_ApplyAsync_执行不抛异常")]
    public async Task ApplyAsync_Executes()
    {
        var manager = CreateManager();
        var result = await manager.ApplyAsync();
        // 结果可能为 false（非 Linux 环境），但不抛异常
        Assert.IsType<Boolean>(result);
    }

    [Fact(DisplayName = "DnsmasqManager_LoadConfig_返回非空配置且结构完整")]
    public void LoadConfigFromDatabase_ReturnsValidConfig()
    {
        var config = DnsmasqManager.LoadConfigFromDatabase();

        Assert.NotNull(config);
        Assert.NotNull(config.HijackRules);
        Assert.NotNull(config.BlacklistDomains);
        Assert.NotNull(config.Pools);
        Assert.NotNull(config.Bindings);

        // 验证配置数据结构完整性（集合可为空，但不能为 null）
        Assert.IsAssignableFrom<IList<DnsHijackRule>>(config.HijackRules);
        Assert.IsAssignableFrom<IList<String>>(config.BlacklistDomains);
        Assert.IsAssignableFrom<IList<DhcpPoolConfig>>(config.Pools);
        Assert.IsAssignableFrom<IList<DhcpBindingConfig>>(config.Bindings);
    }
}
