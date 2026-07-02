using System;
using System.Threading.Tasks;
using NewLife;

namespace Rainbow.Services;

/// <summary>配置文件备份器。备份/回滚/清理</summary>
public class ConfigBackup
{
    public Task BackupAsync(String filePath) => Task.CompletedTask;
    public Task RollbackAsync(String backupPath) => Task.CompletedTask;
    public void CleanOldBackups(Int32 days = 7) { }
}
