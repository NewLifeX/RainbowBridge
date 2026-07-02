using Rainbow.Entity;
using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class WanManagerTests
{
    [Fact(DisplayName = "WanManager_构造_无参数创建成功")]
    public void Constructor_NoParams_Success()
    {
        var manager = new WanManager();
        Assert.NotNull(manager);
        Assert.NotNull(manager.Log);
    }

    [Fact(DisplayName = "WanManager_构造_传入Shell")]
    public void Constructor_WithShell()
    {
        var shell = new ShellExecutor();
        var manager = new WanManager(shell);
        Assert.Same(shell, manager.Shell);
    }

    [Fact(DisplayName = "WanManager_GetWanStatus_返回列表")]
    public async Task GetWanStatus_ReturnsList()
    {
        var manager = new WanManager();
        var list = await manager.GetWanStatusAsync();

        Assert.NotNull(list);
        Assert.IsAssignableFrom<IList<WanInterface>>(list);
    }

    [Fact(DisplayName = "WanManager_SetupRoutingTables_NullShell返回Fail")]
    public async Task SetupRoutingTables_NullShell_ReturnsFail()
    {
        var manager = new WanManager();
        var result = await manager.SetupRoutingTablesAsync();

        Assert.NotNull(result);
        Assert.False(result.Success);
        Assert.Equal(-1, result.ExitCode);
    }

    [Fact(DisplayName = "WanManager_SetLoadBalance_NullShell返回Fail")]
    public async Task SetLoadBalance_NullShell_ReturnsFail()
    {
        var manager = new WanManager();
        var result = await manager.SetLoadBalanceModeAsync("roundrobin");

        Assert.NotNull(result);
        Assert.False(result.Success);
        Assert.Equal(-1, result.ExitCode);
    }

    [Fact(DisplayName = "WanManager_StartStopFailover_无异常")]
    public void StartStopFailover_NoThrow()
    {
        var manager = new WanManager();
        var ex = Record.Exception(() =>
        {
            manager.StartFailoverDetection(10);
            manager.StopFailoverDetection();
        });
        Assert.Null(ex);
    }
}
