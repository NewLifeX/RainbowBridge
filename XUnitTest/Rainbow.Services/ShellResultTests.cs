using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class ShellResultTests
{
    [Fact(DisplayName = "Fail_ExitCode负一")] public void Fail() { var r = ShellResult.Fail("err"); Assert.Equal(-1, r.ExitCode); Assert.False(r.Success); }
    [Fact(DisplayName = "Success_零退出码")] public void Success() { Assert.True(new ShellResult { ExitCode = 0 }.Success); Assert.False(new ShellResult { ExitCode = 1 }.Success); }
}
