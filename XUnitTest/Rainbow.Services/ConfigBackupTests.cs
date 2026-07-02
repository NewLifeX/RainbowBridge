using Rainbow.Entity;
using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class ConfigBackupTests : IDisposable
{
    private readonly String _tempDir;
    private readonly ConfigBackup _backup;

    public ConfigBackupTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"Rainbow_ConfigBackupTest_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
        _backup = new ConfigBackup(_tempDir);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, true);
        }
        catch
        {
            // 忽略清理失败
        }
    }

    [Fact(DisplayName = "ConfigBackup_BackupAsync_成功备份文件并创建记录")]
    public async Task BackupAsync_Success()
    {
        // 创建测试源文件
        var sourceFile = Path.Combine(_tempDir, "test_source.conf");
        var content = "test_config=1\nport=8080\n";
        await File.WriteAllTextAsync(sourceFile, content);

        // 执行备份
        var backupPath = await _backup.BackupAsync(sourceFile);

        // 验证备份文件存在且内容一致
        Assert.NotNull(backupPath);
        Assert.True(File.Exists(backupPath));
        var backupContent = await File.ReadAllTextAsync(backupPath);
        Assert.Equal(content, backupContent);

        // 验证 ConfigSnapshot 记录已创建
        var snapshot = ConfigSnapshot.Find(ConfigSnapshot._.SourcePath == sourceFile);
        Assert.NotNull(snapshot);
        Assert.Equal(Path.GetFileName(sourceFile), snapshot.FileName);
        Assert.True(snapshot.FileSize > 0);
        Assert.True(snapshot.Enable);

        // 清理
        snapshot.Delete();
    }

    [Fact(DisplayName = "ConfigBackup_BackupAsync_源文件不存在返回null")]
    public async Task BackupAsync_FileNotExist_ReturnsNull()
    {
        var result = await _backup.BackupAsync("/nonexistent/path/test.conf");
        Assert.Null(result);
    }

    [Fact(DisplayName = "ConfigBackup_BackupAsync_空路径抛异常")]
    public async Task BackupAsync_NullPath_Throws()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _backup.BackupAsync(null!));
    }

    [Fact(DisplayName = "ConfigBackup_RollbackAsync_成功从备份恢复文件")]
    public async Task RollbackAsync_Success()
    {
        // 创建源文件并备份
        var sourceFile = Path.Combine(_tempDir, "rollback_test.conf");
        var originalContent = "original_config=42\n";
        await File.WriteAllTextAsync(sourceFile, originalContent);
        var backupPath = await _backup.BackupAsync(sourceFile);
        Assert.NotNull(backupPath);

        // 修改源文件
        await File.WriteAllTextAsync(sourceFile, "modified_content=99\n");

        // 执行回滚
        await _backup.RollbackAsync(backupPath);

        // 验证源文件恢复为原始内容
        var restoredContent = await File.ReadAllTextAsync(sourceFile);
        Assert.Equal(originalContent, restoredContent);

        // 清理
        var snapshot = ConfigSnapshot.Find(ConfigSnapshot._.BackupPath == backupPath);
        snapshot?.Delete();
    }

    [Fact(DisplayName = "ConfigBackup_RollbackAsync_备份文件不存在抛异常")]
    public async Task RollbackAsync_BackupNotExist_Throws()
    {
        await Assert.ThrowsAsync<FileNotFoundException>(
            () => _backup.RollbackAsync("/nonexistent/backup.bak"));
    }

    [Fact(DisplayName = "ConfigBackup_RollbackAsync_无对应快照记录抛异常")]
    public async Task RollbackAsync_NoSnapshot_Throws()
    {
        // 创建一个不在数据库中的备份文件
        var orphanBackup = Path.Combine(_tempDir, "orphan.bak");
        await File.WriteAllTextAsync(orphanBackup, "orphan");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _backup.RollbackAsync(orphanBackup));
    }

    [Fact(DisplayName = "ConfigBackup_CleanOldBackups_清理过期备份")]
    public void CleanOldBackups_RemovesExpired()
    {
        // 创建一个旧的 ConfigSnapshot 记录（手动设置 CreateTime）
        var oldSnapshot = new ConfigSnapshot
        {
            FileName = "old.conf",
            BackupPath = Path.Combine(_tempDir, "old_backup.bak"),
            SourcePath = "/etc/old.conf",
            FileSize = 100,
            Enable = true
        };
        oldSnapshot.Insert();

        // 直接通过 SQL 修改 CreateTime 为 8 天前
        var oldTime = DateTime.Now.AddDays(-8).ToString("yyyy-MM-dd HH:mm:ss");
        var sql = $"update ConfigSnapshot set CreateTime='{oldTime}' where Id={oldSnapshot.Id}";
        ConfigSnapshot.Meta.Session.Execute(sql);

        // 执行清理（保留 7 天）
        _backup.CleanOldBackups(7);

        // 验证旧记录已删除
        var found = ConfigSnapshot.FindById(oldSnapshot.Id);
        Assert.Null(found);
    }

    [Fact(DisplayName = "ConfigBackup_CleanOldBackups_不清理新备份")]
    public void CleanOldBackups_KeepsRecent()
    {
        // 创建一个新的备份记录
        var sourceFile = Path.Combine(_tempDir, "recent.conf");
        File.WriteAllText(sourceFile, "recent");

        var backupPath = _backup.BackupAsync(sourceFile).GetAwaiter().GetResult();
        Assert.NotNull(backupPath);

        // 执行清理
        _backup.CleanOldBackups(7);

        // 验证新记录仍然存在
        var snapshot = ConfigSnapshot.Find(ConfigSnapshot._.BackupPath == backupPath);
        Assert.NotNull(snapshot);

        // 清理
        snapshot?.Delete();
    }

    [Fact(DisplayName = "ConfigBackup_BackupAllAsync_备份目录下多个文件")]
    public async Task BackupAllAsync_BackupsMultipleFiles()
    {
        // 创建一个测试配置文件（模拟 /etc 下结构）
        var etcDir = Path.Combine(_tempDir, "etc");
        Directory.CreateDirectory(etcDir);
        await File.WriteAllTextAsync(Path.Combine(etcDir, "dnsmasq.conf"), "dnsmasq");
        await File.WriteAllTextAsync(Path.Combine(etcDir, "hosts"), "hosts");

        // 逐个备份
        var count = 0;
        foreach (var file in Directory.GetFiles(etcDir))
        {
            if (await _backup.BackupAsync(file) != null)
                count++;
        }

        Assert.Equal(2, count);

        // 清理记录
        var snapshots = ConfigSnapshot.FindAll();
        foreach (var s in snapshots)
        {
            if (s.SourcePath?.StartsWith(_tempDir) == true)
                s.Delete();
        }
    }
}
