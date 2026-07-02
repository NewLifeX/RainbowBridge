using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class ConfigBackupTests
{
    [Fact(DisplayName = "ConfigBackup_BackupAsync_不抛异常")]
    public async Task BackupAsync_NoThrow()
    {
        var backup = new ConfigBackup();
        var ex = await Record.ExceptionAsync(() => backup.BackupAsync("/tmp/test"));
        Assert.Null(ex);
    }

    [Fact(DisplayName = "ConfigBackup_RollbackAsync_不抛异常")]
    public async Task RollbackAsync_NoThrow()
    {
        var backup = new ConfigBackup();
        var ex = await Record.ExceptionAsync(() => backup.RollbackAsync("/tmp/backup"));
        Assert.Null(ex);
    }

    [Fact(DisplayName = "ConfigBackup_CleanOldBackups_不抛异常")]
    public void CleanOldBackups_NoThrow()
    {
        var backup = new ConfigBackup();
        var ex = Record.Exception(() => backup.CleanOldBackups(7));
        Assert.Null(ex);
    }
}
