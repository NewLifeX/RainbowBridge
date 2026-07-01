using System;
using NewLife;
using NewLife.Log;

namespace Rainbow.Services;

/// <summary>Shell 命令审计日志记录器。记录命令、参数、耗时、退出码</summary>
/// <remarks>
/// 每条命令执行后自动记录审计日志，供操作日志审计模块查询。
/// 日志输出到 XCode 日志系统（SQLite Log 表）。
/// </remarks>
public class ShellAuditLogger
{
    #region 属性
    /// <summary>日志记录器</summary>
    public ILog Log { get; set; }

    /// <summary>是否启用详细日志（记录 stdout/stderr）</summary>
    public Boolean Verbose { get; set; } = false;
    #endregion

    #region 构造
    /// <summary>实例化审计日志记录器</summary>
    /// <param name="log">日志接口</param>
    public ShellAuditLogger(ILog log = null)
    {
        Log = log ?? XTrace.Log;
    }
    #endregion

    #region 方法
    /// <summary>记录命令执行审计日志</summary>
    /// <param name="result">命令执行结果</param>
    public void LogResult(ShellResult result)
    {
        if (result == null) return;

        var level = result.Success ? "INFO" : "ERROR";
        var msg = $"[ShellAudit] {result.Command} {result.Arguments} | ExitCode={result.ExitCode} | {result.ElapsedMs}ms";

        if (Verbose && !result.Stdout.IsNullOrEmpty())
        {
            var stdout = result.Stdout;
            if (stdout.Length > 500) stdout = stdout.Substring(0, 500);
            msg += $" | stdout={stdout}";
        }

        if (!result.Success && !result.Stderr.IsNullOrEmpty())
        {
            var stderr = result.Stderr;
            if (stderr.Length > 500) stderr = stderr.Substring(0, 500);
            msg += $" | stderr={stderr}";
        }

        // 写入 XCode 日志系统（Log 表 → SQLite Membership 数据库）
        Log?.Info(msg);
    }
    #endregion
}
