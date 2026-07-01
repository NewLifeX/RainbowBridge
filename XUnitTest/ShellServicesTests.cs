using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using Rainbow.Services;
using Xunit;

namespace XUnitTest;

/// <summary>Shell 命令执行层测试</summary>
public class ShellServicesTests
{
    [Fact]
    [DisplayName("ShellResult 成功时 Success 为 true")]
    public void ShellResult_SuccessWhenExitCodeZero()
    {
        var result = new ShellResult
        {
            Command = "/bin/echo",
            Arguments = "hello",
            ExitCode = 0,
            Stdout = "hello"
        };

        Assert.True(result.Success);
        Assert.Equal(0, result.ExitCode);
    }

    [Fact]
    [DisplayName("ShellResult 失败时 Success 为 false")]
    public void ShellResult_FailWhenExitCodeNonZero()
    {
        var result = new ShellResult
        {
            Command = "/bin/false",
            ExitCode = 1,
            Stderr = "error"
        };

        Assert.False(result.Success);
        Assert.Equal(1, result.ExitCode);
    }

    [Fact]
    [DisplayName("ShellResult.Fail 创建失败结果")]
    public void ShellResult_Fail_CreatesErrorResult()
    {
        var result = ShellResult.Fail("权限不足");

        Assert.False(result.Success);
        Assert.Equal(-1, result.ExitCode);
        Assert.Equal("权限不足", result.Stderr);
    }

    [Fact]
    [DisplayName("SudoWhitelist 空配置时不允许任何命令")]
    public void SudoWhitelist_EmptyConfig_DeniesAll()
    {
        var whitelist = new SudoWhitelist("");

        Assert.False(whitelist.IsAllowed("/usr/sbin/iptables"));
        Assert.False(whitelist.IsAllowed("/usr/bin/ip"));
        Assert.Equal(0, whitelist.Count);
    }

    [Fact]
    [DisplayName("SudoWhitelist 精确匹配")]
    public void SudoWhitelist_ExactMatch()
    {
        var whitelist = new SudoWhitelist("/usr/sbin/iptables,/usr/bin/ip,/usr/sbin/pppoe-start");

        Assert.True(whitelist.IsAllowed("/usr/sbin/iptables"));
        Assert.True(whitelist.IsAllowed("/usr/bin/ip"));
        Assert.True(whitelist.IsAllowed("/usr/sbin/pppoe-start"));
        Assert.False(whitelist.IsAllowed("/usr/sbin/rm"));
        Assert.False(whitelist.IsAllowed("/bin/bash"));
        Assert.Equal(3, whitelist.Count);
    }

    [Fact]
    [DisplayName("SudoWhitelist 通配符匹配")]
    public void SudoWhitelist_WildcardMatch()
    {
        var whitelist = new SudoWhitelist("/usr/sbin/iptables *,/usr/bin/systemctl *");

        Assert.True(whitelist.IsAllowed("/usr/sbin/iptables -A INPUT -j DROP"));
        Assert.True(whitelist.IsAllowed("/usr/sbin/iptables -L"));
        // 通配符 * 匹配任意后缀，不含参数的路径也能匹配
        Assert.True(whitelist.IsAllowed("/usr/sbin/iptables"));
        Assert.True(whitelist.IsAllowed("/usr/bin/systemctl restart dnsmasq"));
        Assert.False(whitelist.IsAllowed("/usr/sbin/iptables-restore")); // 不同命令
        Assert.Equal(2, whitelist.Count);
    }

    [Fact]
    [DisplayName("SudoWhitelist 混合精确和通配")]
    public void SudoWhitelist_MixedExactAndWildcard()
    {
        var whitelist = new SudoWhitelist("/usr/sbin/ip,/usr/sbin/iptables *");

        Assert.True(whitelist.IsAllowed("/usr/sbin/ip"));
        Assert.True(whitelist.IsAllowed("/usr/sbin/iptables -A INPUT"));
        Assert.False(whitelist.IsAllowed("/usr/sbin/ip6tables"));
        Assert.Equal(2, whitelist.Count);
    }

    [Fact]
    [DisplayName("SudoWhitelist 空命令路径返回 false")]
    public void SudoWhitelist_NullOrEmpty_ReturnsFalse()
    {
        var whitelist = new SudoWhitelist("/usr/bin/echo");

        Assert.False(whitelist.IsAllowed(null));
        Assert.False(whitelist.IsAllowed(""));
    }

    [Fact]
    [DisplayName("ShellExecutor 构造并配置属性")]
    public void ShellExecutor_Construction()
    {
        var whitelist = new SudoWhitelist("/usr/bin/echo");
        var auditLogger = new ShellAuditLogger();
        var executor = new ShellExecutor(whitelist, auditLogger);

        Assert.NotNull(executor.Whitelist);
        Assert.NotNull(executor.AuditLogger);
        Assert.Equal(30_000, executor.TimeoutMs);
        Assert.True(executor.EnableAudit);
    }

    [Fact]
    [DisplayName("ShellExecutor 白名单拒绝时返回失败")]
    public async Task ShellExecutor_DeniesBlockedCommand()
    {
        var whitelist = new SudoWhitelist("/usr/bin/echo");
        var executor = new ShellExecutor(whitelist)
        {
            EnableAudit = false
        };

        var result = await executor.ExecuteAsync("/usr/bin/rm", "-rf /", needSudo: true);

        Assert.False(result.Success);
        Assert.Contains("白名单", result.Stderr);
    }

    [Fact]
    [DisplayName("ConfigBackup 备份已存在文件")]
    public async Task ConfigBackup_BackupExistingFile()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "RainbowTest_" + Guid.NewGuid().ToString("N"));
        var backupRoot = Path.Combine(tempDir, "backup");
        Directory.CreateDirectory(tempDir);

        try
        {
            // 创建测试文件
            var testFile = Path.Combine(tempDir, "test.conf");
            File.WriteAllText(testFile, "key=value");

            var backup = new ConfigBackup(backupRoot);

            // 备份
            var backupPath = await backup.BackupAsync(testFile);
            Assert.NotNull(backupPath);
            Assert.True(File.Exists(backupPath));

            // 备份内容应一致
            var backupContent = File.ReadAllText(backupPath);
            Assert.Equal("key=value", backupContent);
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    [DisplayName("ConfigBackup 备份不存在的文件返回 null")]
    public async Task ConfigBackup_BackupNonExistentFile()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "RainbowTest_" + Guid.NewGuid().ToString("N"));
        var backupRoot = Path.Combine(tempDir, "backup");
        Directory.CreateDirectory(tempDir);

        try
        {
            var backup = new ConfigBackup(backupRoot);
            var result = await backup.BackupAsync(Path.Combine(tempDir, "nonexistent.conf"));

            Assert.Null(result);
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    [DisplayName("ConfigBackup 回滚复原配置")]
    public async Task ConfigBackup_Rollback()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "RainbowTest_" + Guid.NewGuid().ToString("N"));
        var backupRoot = Path.Combine(tempDir, "backup");
        Directory.CreateDirectory(tempDir);

        try
        {
            var originalFile = Path.Combine(tempDir, "original.conf");
            File.WriteAllText(originalFile, "original");

            var backup = new ConfigBackup(backupRoot);
            var backupPath = await backup.BackupAsync(originalFile);
            Assert.NotNull(backupPath);

            // 修改原文件
            File.WriteAllText(originalFile, "modified");

            // 回滚
            var success = await backup.RollbackAsync(backupPath, originalFile);
            Assert.True(success);

            // 验证回滚后内容
            var content = File.ReadAllText(originalFile);
            Assert.Equal("original", content);
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    [DisplayName("ConfigBackup 清理过期备份")]
    public async Task ConfigBackup_Cleanup()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "RainbowTest_" + Guid.NewGuid().ToString("N"));
        var backupRoot = Path.Combine(tempDir, "backup");

        try
        {
            // 创建 10 天前的备份目录
            var oldDate = DateTime.Now.AddDays(-10).ToString("yyyyMMdd");
            var oldDir = Path.Combine(backupRoot, oldDate);
            Directory.CreateDirectory(oldDir);
            File.WriteAllText(Path.Combine(oldDir, "test.conf.bak"), "old");

            // 创建今天的备份目录
            var todayDir = Path.Combine(backupRoot, DateTime.Now.ToString("yyyyMMdd"));
            Directory.CreateDirectory(todayDir);
            File.WriteAllText(Path.Combine(todayDir, "test.conf.bak"), "today");

            var backup = new ConfigBackup(backupRoot) { RetentionDays = 7 };
            var cleaned = await backup.CleanupAsync();

            Assert.Equal(1, cleaned);
            Assert.False(Directory.Exists(oldDir));
            Assert.True(Directory.Exists(todayDir));
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    [DisplayName("ShellAuditLogger 记录成功结果")]
    public void ShellAuditLogger_LogsSuccessResult()
    {
        var logger = new ShellAuditLogger();
        var result = new ShellResult
        {
            Command = "/bin/echo",
            Arguments = "test",
            ExitCode = 0,
            Stdout = "test",
            ElapsedMs = 15
        };

        // 不抛异常即为通过
        logger.LogResult(result);
        Assert.NotNull(logger.Log);
    }

    [Fact]
    [DisplayName("ShellAuditLogger 记录失败结果")]
    public void ShellAuditLogger_LogsErrorResult()
    {
        var logger = new ShellAuditLogger { Verbose = true };
        var result = new ShellResult
        {
            Command = "/bin/false",
            ExitCode = 1,
            Stderr = "command not found",
            ElapsedMs = 5
        };

        // 不抛异常即为通过
        logger.LogResult(result);
    }
}
