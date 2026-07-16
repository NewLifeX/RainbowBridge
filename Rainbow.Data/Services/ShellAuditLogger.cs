using NewLife.Log;

namespace Rainbow.Services;

/// <summary>Shell 审计日志记录器</summary>
public class ShellAuditLogger
{
    /// <summary>日志</summary>
    public NewLife.Log.ILog Logger { get; set; }

    /// <summary>实例化</summary>
    public ShellAuditLogger()
    {
        Logger = NewLife.Log.Logger.Null;
    }
    /// <summary>写入审计日志</summary>
    /// <param name="result">Shell 执行结果，含命令/参数/退出码/耗时</param>
    public void Write(ShellResult result)
    {
        if (result == null) return;
        Logger.Info($"[ShellAudit] {result.Command} {result.Arguments} | ExitCode={result.ExitCode} | {result.Elapsed}ms");
    }
}
