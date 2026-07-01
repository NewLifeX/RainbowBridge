using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using NewLife;
using NewLife.Log;

namespace Rainbow.Services;

/// <summary>配置文件备份与回滚。修改系统配置文件前自动备份，失败回滚，7 天自动清理</summary>
/// <remarks>
/// 备份目录：{LogPath}/backup/{日期}/
/// 回滚：将备份文件复制回原路径
/// 清理：删除 7 天前的备份文件
/// </remarks>
public class ConfigBackup
{
    #region 属性
    /// <summary>备份根目录</summary>
    public String BackupRoot { get; set; }

    /// <summary>备份保留天数。默认7</summary>
    public Int32 RetentionDays { get; set; } = 7;

    /// <summary>日志</summary>
    public ILog Log { get; set; }
    #endregion

    #region 构造
    /// <summary>实例化配置备份器</summary>
    /// <param name="backupRoot">备份根目录</param>
    /// <param name="log">日志</param>
    public ConfigBackup(String backupRoot = null, ILog log = null)
    {
        BackupRoot = backupRoot ?? "/var/log/rainbow/backup";
        Log = log ?? XTrace.Log;

        // 确保备份目录存在
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            Directory.CreateDirectory(BackupRoot);
    }
    #endregion

    #region 方法
    /// <summary>备份指定文件</summary>
    /// <param name="filePath">要备份的文件路径</param>
    /// <returns>备份文件路径，失败返回 null</returns>
    public async Task<String> BackupAsync(String filePath)
    {
        if (filePath.IsNullOrEmpty()) throw new ArgumentNullException(nameof(filePath));
        if (!File.Exists(filePath))
        {
            Log?.Warn("[ConfigBackup] 文件不存在，跳过备份: {0}", filePath);
            return null;
        }

        // 备份目录：{BackupRoot}/{yyyyMMdd}/
        var dateDir = Path.Combine(BackupRoot, DateTime.Now.ToString("yyyyMMdd"));
        Directory.CreateDirectory(dateDir);

        // 备份文件名：原文件名.{HHmmss}.bak
        var fileName = Path.GetFileName(filePath);
        var backupName = $"{fileName}.{DateTime.Now:HHmmss}.bak";
        var backupPath = Path.Combine(dateDir, backupName);

        await Task.Run(() => File.Copy(filePath, backupPath, overwrite: true));
        Log?.Info("[ConfigBackup] 已备份: {0} → {1}", filePath, backupPath);

        return backupPath;
    }

    /// <summary>回滚配置（将备份文件复制回原路径）</summary>
    /// <param name="backupPath">备份文件路径</param>
    /// <param name="targetPath">目标文件路径</param>
    /// <returns>是否成功</returns>
    public async Task<Boolean> RollbackAsync(String backupPath, String targetPath)
    {
        if (backupPath.IsNullOrEmpty()) throw new ArgumentNullException(nameof(backupPath));
        if (targetPath.IsNullOrEmpty()) throw new ArgumentNullException(nameof(targetPath));
        if (!File.Exists(backupPath))
        {
            Log?.Error("[ConfigBackup] 备份文件不存在: {0}", backupPath);
            return false;
        }

        await Task.Run(() => File.Copy(backupPath, targetPath, overwrite: true));
        Log?.Info("[ConfigBackup] 已回滚: {0} → {1}", backupPath, targetPath);
        return true;
    }

    /// <summary>清理过期备份（超过 RetentionDays 天的备份目录）</summary>
    /// <returns>清理的目录数</returns>
    public Task<Int32> CleanupAsync()
    {
        return Task.Run(() =>
        {
            if (!Directory.Exists(BackupRoot)) return 0;

            var cutoff = DateTime.Now.AddDays(-RetentionDays);
            var count = 0;

            foreach (var dir in Directory.GetDirectories(BackupRoot))
            {
                var dirName = Path.GetFileName(dir);
                // 目录名为 yyyyMMdd 格式
                if (dirName.Length == 8 && DateTime.TryParseExact(dirName, "yyyyMMdd", null,
                    System.Globalization.DateTimeStyles.None, out var dirDate))
                {
                    if (dirDate < cutoff)
                    {
                        try
                        {
                            Directory.Delete(dir, recursive: true);
                            count++;
                            Log?.Info("[ConfigBackup] 已清理过期备份: {0}", dir);
                        }
                        catch (Exception ex)
                        {
                            Log?.Error("[ConfigBackup] 清理失败: {0} → {1}", dir, ex.Message);
                        }
                    }
                }
            }

            return count;
        });
    }
    #endregion
}
