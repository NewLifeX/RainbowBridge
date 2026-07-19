using NewLife.Log;
// NetworkLog via fully qualified name to avoid ambiguity with NewLife.Log.NetworkLog

namespace Rainbow.Services;

/// <summary>Shell 审计日志记录器。写入文本日志并持久化到 NetworkLog 数据库表</summary>
public class ShellAuditLogger
{
    /// <summary>日志</summary>
    public NewLife.Log.ILog Logger { get; set; }

    /// <summary>是否启用数据库审计写入。默认 true</summary>
    public Boolean EnableDbAudit { get; set; } = true;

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

        // 文本日志
        Logger.Info($"[ShellAudit] {result.Command} {result.Arguments} | ExitCode={result.ExitCode} | {result.Elapsed}ms");

        // 持久化到 NetworkLog 表
        if (EnableDbAudit)
            WriteToDatabase(result);
    }

    private void WriteToDatabase(ShellResult result)
    {
        try
        {
            // 从命令名推导 Action 前缀
            var cmd = result.Command ?? "";
            var action = cmd.IndexOf('/') >= 0 ? cmd[(cmd.LastIndexOf('/') + 1)..] : cmd;
            if (action.Length > 50) action = action[..50];

            var log = new Rainbow.Entity.NetworkLog
            {
                Action = $"Shell.{action}",
                Command = result.Command,
                Arguments = result.Arguments?.Length > 1000 ? result.Arguments[..1000] : result.Arguments,
                ExitCode = result.ExitCode,
                Stdout = result.Stdout?.Length > 5000 ? result.Stdout[..5000] : result.Stdout,
                Stderr = result.Stderr?.Length > 2000 ? result.Stderr[..2000] : result.Stderr,
                Elapsed = (Int32)result.Elapsed,
                Success = result.Success,
                Enable = true,
                CreateTime = DateTime.Now
            };
            log.Insert();
        }
        catch (Exception ex)
        {
            Logger.Error("NetworkLog 写入失败：{0}", ex.Message);
        }
    }
}
