using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NewLife;
using NewLife.Log;

namespace Rainbow.Services;

/// <summary>Shell 命令执行器。安全执行 Linux Shell 命令，提供超时控制、并发限制和命令注入防护</summary>
/// <remarks>
/// 所有网络管理功能的底层基础设施。Controller → Service → ShellExecutor.Execute()
/// 通过 SudoWhitelist 校验、ProcessStartInfo.Arguments 防注入、SemaphoreSlim 并发控制。
/// </remarks>
public class ShellExecutor
{
    #region 属性
    /// <summary>命令执行超时（毫秒）。默认30000（30秒）</summary>
    public Int32 TimeoutMs { get; set; } = 30_000;

    /// <summary>Sudo 白名单校验器</summary>
    public SudoWhitelist Whitelist { get; set; }

    /// <summary>审计日志记录器</summary>
    public ShellAuditLogger AuditLogger { get; set; }

    /// <summary>是否启用审计日志。默认true</summary>
    public Boolean EnableAudit { get; set; } = true;
    #endregion

    #region 静态
    /// <summary>全局并发限制（最多同时执行 4 个 Shell 进程）</summary>
    private static readonly SemaphoreSlim _semaphore = new(4, 4);
    #endregion

    #region 构造
    /// <summary>实例化 Shell 执行器</summary>
    /// <param name="whitelist">Sudo 白名单</param>
    /// <param name="auditLogger">审计日志记录器</param>
    public ShellExecutor(SudoWhitelist whitelist = null, ShellAuditLogger auditLogger = null)
    {
        Whitelist = whitelist;
        AuditLogger = auditLogger;
    }
    #endregion

    #region 方法
    /// <summary>执行命令（同步），返回执行结果</summary>
    /// <param name="command">命令路径（如 /usr/sbin/iptables）</param>
    /// <param name="arguments">命令参数列表</param>
    /// <param name="needSudo">是否需要 sudo 提权</param>
    /// <returns>执行结果</returns>
    public ShellResult Execute(String command, String[] arguments, Boolean needSudo = false)
    {
        return ExecuteAsync(command, arguments, needSudo, CancellationToken.None).GetAwaiter().GetResult();
    }

    /// <summary>执行命令（同步），返回执行结果</summary>
    /// <param name="command">命令路径</param>
    /// <param name="arguments">命令参数字符串（空格分隔）</param>
    /// <param name="needSudo">是否需要 sudo 提权</param>
    /// <returns>执行结果</returns>
    public ShellResult Execute(String command, String arguments, Boolean needSudo = false)
    {
        return ExecuteAsync(command, arguments, needSudo, CancellationToken.None).GetAwaiter().GetResult();
    }

    /// <summary>执行命令（异步），返回执行结果</summary>
    /// <param name="command">命令路径（如 /usr/sbin/iptables）</param>
    /// <param name="arguments">命令参数列表</param>
    /// <param name="needSudo">是否需要 sudo 提权</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>执行结果</returns>
    public async Task<ShellResult> ExecuteAsync(String command, String[] arguments, Boolean needSudo = false, CancellationToken cancellationToken = default)
    {
        if (command.IsNullOrEmpty()) throw new ArgumentNullException(nameof(command));

        // 命令注入防护：校验命令路径是否在白名单中
        if (needSudo && Whitelist != null && !Whitelist.IsAllowed(command))
            return ShellResult.Fail($"命令不在 Sudo 白名单中: {command}");

        // 构建参数字符串（空格连接，每个参数做 shell 转义）
        var argsStr = BuildArguments(arguments);

        return await ExecuteInternalAsync(command, argsStr, needSudo, cancellationToken);
    }

    /// <summary>执行命令（异步），返回执行结果</summary>
    /// <param name="command">命令路径</param>
    /// <param name="arguments">命令参数字符串</param>
    /// <param name="needSudo">是否需要 sudo 提权</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>执行结果</returns>
    public async Task<ShellResult> ExecuteAsync(String command, String arguments, Boolean needSudo = false, CancellationToken cancellationToken = default)
    {
        if (command.IsNullOrEmpty()) throw new ArgumentNullException(nameof(command));

        // 命令注入防护：校验命令路径是否在白名单中
        if (needSudo && Whitelist != null && !Whitelist.IsAllowed(command))
            return ShellResult.Fail($"命令不在 Sudo 白名单中: {command}");

        return await ExecuteInternalAsync(command, arguments, needSudo, cancellationToken);
    }

    private async Task<ShellResult> ExecuteInternalAsync(String command, String arguments, Boolean needSudo, CancellationToken cancellationToken)
    {
        var sw = Stopwatch.StartNew();
        var result = new ShellResult { Command = command, Arguments = arguments };

        // 并发限制
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            // 构建 ProcessStartInfo
            var psi = new ProcessStartInfo
            {
                FileName = needSudo ? "/usr/bin/sudo" : command,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            // 命令注入防护：通过 ProcessStartInfo.Arguments 传参（不通过 Shell 解释）
            if (needSudo)
                psi.Arguments = $"{command} {arguments}";
            else
                psi.Arguments = arguments;

            // 如果不在 Linux 上（开发环境），模拟执行
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                sw.Stop();
                result.ExitCode = 0;
                result.Stdout = $"[模拟执行] {psi.FileName} {psi.Arguments}";
                result.Stderr = "";
                result.ElapsedMs = sw.ElapsedMilliseconds;
                return result;
            }

            using var process = new Process { StartInfo = psi };

            var stdout = new StringBuilder();
            var stderr = new StringBuilder();

            process.OutputDataReceived += (_, e) =>
            {
                if (e.Data != null) stdout.AppendLine(e.Data);
            };
            process.ErrorDataReceived += (_, e) =>
            {
                if (e.Data != null) stderr.AppendLine(e.Data);
            };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            // 超时控制
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeoutMs);

            try
            {
#if NET5_0_OR_GREATER
                await process.WaitForExitAsync(cts.Token);
#else
                await Task.Run(() => process.WaitForExit(), cts.Token);
#endif
            }
            catch (OperationCanceledException)
            {
                // 超时：强制终止进程
                try { process.Kill(); } catch { }
                sw.Stop();
                result.ExitCode = -1;
                result.Stdout = stdout.ToString().Trim();
                result.Stderr = "命令执行超时";
                result.ElapsedMs = sw.ElapsedMilliseconds;
                return result;
            }

            process.WaitForExit(); // 确保异步输出已刷新

            sw.Stop();
            result.ExitCode = process.ExitCode;
            result.Stdout = stdout.ToString().Trim();
            result.Stderr = stderr.ToString().Trim();
            result.ElapsedMs = sw.ElapsedMilliseconds;
        }
        finally
        {
            _semaphore.Release();
        }

        // 审计日志
        if (EnableAudit)
            AuditLogger?.LogResult(result);

        return result;
    }

    /// <summary>构建命令参数字符串（空格分隔，含 shell 转义防注入）</summary>
    /// <param name="arguments">参数列表</param>
    /// <returns>参数字符串</returns>
    private static String BuildArguments(String[] arguments)
    {
        if (arguments == null || arguments.Length == 0) return "";

        var sb = new StringBuilder();
        for (var i = 0; i < arguments.Length; i++)
        {
            if (i > 0) sb.Append(' ');

            var arg = arguments[i];
            if (arg.IsNullOrEmpty()) continue;

            // Shell 转义：含空格或特殊字符的参数用单引号包裹，内部单引号转义为 '\''
            if (arg.Contains(' ') || arg.Contains('|') || arg.Contains(';') || arg.Contains('&') || arg.Contains('$') || arg.Contains('`'))
            {
                sb.Append('\'');
                sb.Append(arg.Replace("'", "'\\''"));
                sb.Append('\'');
            }
            else
            {
                sb.Append(arg);
            }
        }

        return sb.ToString();
    }
    #endregion
}

/// <summary>Shell 命令执行结果</summary>
public class ShellResult
{
    /// <summary>执行的命令</summary>
    public String Command { get; set; }

    /// <summary>命令参数</summary>
    public String Arguments { get; set; }

    /// <summary>退出码。0 表示成功</summary>
    public Int32 ExitCode { get; set; }

    /// <summary>标准输出</summary>
    public String Stdout { get; set; }

    /// <summary>标准错误</summary>
    public String Stderr { get; set; }

    /// <summary>执行耗时（毫秒）</summary>
    public Int64 ElapsedMs { get; set; }

    /// <summary>是否执行成功</summary>
    public Boolean Success => ExitCode == 0;

    /// <summary>创建失败结果</summary>
    /// <param name="error">错误信息</param>
    /// <returns></returns>
    public static ShellResult Fail(String error) => new() { ExitCode = -1, Stderr = error };

    /// <summary>返回描述信息</summary>
    /// <returns></returns>
    public override String ToString()
    {
        var outStr = Stdout;
        var errStr = Stderr;
        if (outStr != null && outStr.Length > 200) outStr = outStr.Substring(0, 200);
        if (errStr != null && errStr.Length > 200) errStr = errStr.Substring(0, 200);
        return Success
            ? $"[OK] {Command} → {outStr} ({ElapsedMs}ms)"
            : $"[FAIL:{ExitCode}] {Command} → {errStr} ({ElapsedMs}ms)";
    }
}
