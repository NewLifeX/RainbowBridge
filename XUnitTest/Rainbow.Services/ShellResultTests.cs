using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

/// <summary>ShellResult 单元测试</summary>
public class ShellResultTests
{
    [Fact]
    [DisplayName("ShellResult_Fail_创建失败结果ExitCode为非零")]
    public void Fail_CreatesResult_ExitCodeNonZero()
    {
        var result = ShellResult.Fail("测试错误");

        Assert.Equal(-1, result.ExitCode);
        Assert.Equal("测试错误", result.Stderr);
        Assert.False(result.Success);
    }

    [Fact]
    [DisplayName("ShellResult_Success_ExitCode为零时Success为true")]
    public void Success_ExitCodeZero_ReturnsTrue()
    {
        var result = new ShellResult { ExitCode = 0 };

        Assert.True(result.Success);
    }

    [Fact]
    [DisplayName("ShellResult_Success_ExitCode非零时Success为false")]
    public void Success_ExitCodeNonZero_ReturnsFalse()
    {
        var result = new ShellResult { ExitCode = 1 };

        Assert.False(result.Success);
    }

    [Fact]
    [DisplayName("ShellResult_构造_默认ExitCode为零")]
    public void Constructor_Default_ExitCodeIsZero()
    {
        var result = new ShellResult();

        Assert.Equal(0, result.ExitCode);
        Assert.Null(result.Command);
        Assert.Null(result.Stdout);
    }

    [Fact]
    [DisplayName("ShellResult_设置所有字段_值正确保留")]
    public void SetAllFields_ValuesPreserved()
    {
        var result = new ShellResult
        {
            Command = "iptables",
            Arguments = "-L -n",
            ExitCode = 0,
            Stdout = "Chain INPUT (policy ACCEPT)",
            Stderr = "",
            ElapsedMs = 150
        };

        Assert.Equal("iptables", result.Command);
        Assert.Equal("-L -n", result.Arguments);
        Assert.Equal(0, result.ExitCode);
        Assert.Contains("Chain INPUT", result.Stdout);
        Assert.Equal("", result.Stderr);
        Assert.Equal(150L, result.ElapsedMs);
        Assert.True(result.Success);
    }

    [Fact]
    [DisplayName("ShellResult_ToString_包含ExitCode和命令")]
    public void ToString_ContainsExitCodeAndCommand()
    {
        var result = new ShellResult
        {
            Command = "ping",
            Arguments = "-c 1 8.8.8.8",
            ExitCode = 0
        };

        var str = result.ToString();

        Assert.Contains("0", str);
        Assert.Contains("ping", str);
    }
}
