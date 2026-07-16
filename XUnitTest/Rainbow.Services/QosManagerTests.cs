using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class QosManagerTests
{
    private static QosManager CreateManager()
    {
        var shell = new ShellExecutor();
        return new QosManager(shell);
    }

    [Fact(DisplayName = "QosManager_构造_创建成功")]
    public void Constructor_Success()
    {
        var manager = CreateManager();
        Assert.NotNull(manager);
    }

    [Fact(DisplayName = "QosManager_构造_空shell抛异常")]
    public void Constructor_NullShell_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new QosManager(null!));
    }

    [Fact(DisplayName = "QosManager_ApplyAllAsync_执行不抛异常")]
    public async Task ApplyAllAsync_Executes()
    {
        var manager = CreateManager();
        var result = await manager.ApplyAllAsync();
        Assert.IsType<Boolean>(result);
    }

    [Fact(DisplayName = "QosManager_ClearAsync_执行不抛异常")]
    public async Task ClearAsync_Executes()
    {
        var manager = CreateManager();
        var result = await manager.ClearAsync();
        Assert.IsType<Boolean>(result);
    }

    [Fact(DisplayName = "QosManager_GetStatusAsync_返回结果")]
    public async Task GetStatusAsync_ReturnsResult()
    {
        var manager = CreateManager();
        var result = await manager.GetStatusAsync(null);
        Assert.NotNull(result);
    }
}
