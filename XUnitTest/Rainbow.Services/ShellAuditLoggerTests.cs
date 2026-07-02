using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class ShellAuditLoggerTests
{
    [Fact(DisplayName = "ShellAuditLogger_构造_Logger非空")]
    public void Constructor_LoggerNotNull()
    {
        var logger = new ShellAuditLogger();
        Assert.NotNull(logger.Logger);
    }

    [Fact(DisplayName = "ShellAuditLogger_Write_Null不抛异常")]
    public void Write_NullResult_NoThrow()
    {
        var logger = new ShellAuditLogger();
        var ex = Record.Exception(() => logger.Write(null!));
        Assert.Null(ex);
    }

    [Fact(DisplayName = "ShellAuditLogger_Write_正常结果不抛异常")]
    public void Write_ValidResult_NoThrow()
    {
        var logger = new ShellAuditLogger();
        var result = new ShellResult { Command = "test", ExitCode = 0, Elapsed = 10 };
        var ex = Record.Exception(() => logger.Write(result));
        Assert.Null(ex);
    }
}
