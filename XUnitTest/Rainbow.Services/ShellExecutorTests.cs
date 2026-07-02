using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class ShellExecutorTests
{
    [Fact(DisplayName = "ShellExecutor_构造_默认超时30秒")]
    public void Constructor_DefaultTimeout()
    {
        var executor = new ShellExecutor();
        Assert.Equal(30_000, executor.TimeoutMs);
        Assert.True(executor.EnableAudit);
    }

    [Fact(DisplayName = "ShellExecutor_Execute_Null命令抛异常")]
    public void Execute_NullCommand_Throws()
    {
        var executor = new ShellExecutor();
        Assert.Throws<ArgumentNullException>(() => executor.Execute(null!, ""));
    }

    [Fact(DisplayName = "ShellExecutor_Execute_空命令抛异常")]
    public void Execute_EmptyCommand_Throws()
    {
        var executor = new ShellExecutor();
        Assert.Throws<ArgumentNullException>(() => executor.Execute("", ""));
    }

    [Fact(DisplayName = "ShellExecutor_Execute_模拟执行返回结果")]
    public void Execute_Simulated_ReturnsResult()
    {
        var executor = new ShellExecutor();
        var result = executor.Execute("echo", "hello");

        Assert.NotNull(result);
        Assert.Equal(0, result.ExitCode);
        Assert.Contains("[模拟]", result.Stdout);
        Assert.True(result.Success);
    }

    [Fact(DisplayName = "ShellExecutor_Execute_Sudo不在白名单返回Fail")]
    public void Execute_SudoNotInWhitelist_ReturnsFail()
    {
        var whitelist = new SudoWhitelist("/sbin/ip");
        var executor = new ShellExecutor(whitelist);

        var result = executor.Execute("/bin/rm", "-rf /", needSudo: true);

        Assert.NotNull(result);
        Assert.Equal(-1, result.ExitCode);
        Assert.False(result.Success);
        Assert.Contains("不在白名单", result.Stderr);
    }

    [Fact(DisplayName = "ShellExecutor_Execute_Sudo在白名单可执行")]
    public void Execute_SudoInWhitelist_Allowed()
    {
        var whitelist = new SudoWhitelist("/sbin/ip");
        var executor = new ShellExecutor(whitelist);

        var result = executor.Execute("/sbin/ip", "addr", needSudo: true);

        Assert.NotNull(result);
        // 在 Windows 上模拟执行，ExitCode 为 0
        Assert.Equal(0, result.ExitCode);
    }

    [Fact(DisplayName = "ShellExecutor_ExecuteAsync_模拟执行返回结果")]
    public async Task ExecuteAsync_Simulated_ReturnsResult()
    {
        var executor = new ShellExecutor();
        var result = await executor.ExecuteAsync("echo", "test");

        Assert.NotNull(result);
        Assert.Equal(0, result.ExitCode);
        Assert.True(result.Success);
    }

    [Fact(DisplayName = "ShellExecutor_ExecuteAsync_字符串参数拼接正确")]
    public async Task ExecuteAsync_StringArguments_Correct()
    {
        var executor = new ShellExecutor();
        var result = await executor.ExecuteAsync("ip", "addr show eth0");

        Assert.NotNull(result);
        Assert.Contains("ip addr show eth0", result.Stdout);
    }
}
