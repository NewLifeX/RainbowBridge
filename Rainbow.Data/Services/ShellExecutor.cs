using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NewLife;

namespace Rainbow.Services;

/// <summary>Shell 命令执行器。安全执行 Linux Shell 命令</summary>
public class ShellExecutor
{
    public Int32 TimeoutMs { get; set; } = 30_000;
    public SudoWhitelist Whitelist { get; set; }
    public ShellAuditLogger AuditLogger { get; set; }
    public Boolean EnableAudit { get; set; } = true;

    private static readonly SemaphoreSlim _semaphore = new(4, 4);

    public ShellExecutor(SudoWhitelist whitelist = null, ShellAuditLogger auditLogger = null) { Whitelist = whitelist; AuditLogger = auditLogger; }

    public ShellResult Execute(String command, String[] arguments, Boolean needSudo = false) => ExecuteAsync(command, arguments, needSudo).GetAwaiter().GetResult();

    public ShellResult Execute(String command, String arguments, Boolean needSudo = false) => ExecuteAsync(command, arguments, needSudo).GetAwaiter().GetResult();

    public async Task<ShellResult> ExecuteAsync(String command, String[] arguments, Boolean needSudo = false, CancellationToken cancellationToken = default)
    {
        if (command.IsNullOrEmpty()) throw new ArgumentNullException(nameof(command));
        if (needSudo && Whitelist != null && !Whitelist.IsAllowed(command)) return ShellResult.Fail($"不在白名单: {command}");
        return await ExecuteInternalAsync(command, BuildArguments(arguments), needSudo, cancellationToken);
    }

    public async Task<ShellResult> ExecuteAsync(String command, String arguments, Boolean needSudo = false, CancellationToken cancellationToken = default)
    {
        if (command.IsNullOrEmpty()) throw new ArgumentNullException(nameof(command));
        if (needSudo && Whitelist != null && !Whitelist.IsAllowed(command)) return ShellResult.Fail($"不在白名单: {command}");
        return await ExecuteInternalAsync(command, arguments, needSudo, cancellationToken);
    }

    private async Task<ShellResult> ExecuteInternalAsync(String command, String arguments, Boolean needSudo, CancellationToken cancellationToken)
    {
        var sw = Stopwatch.StartNew();
        var result = new ShellResult { Command = command, Arguments = arguments };
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                sw.Stop();
                result.ExitCode = 0; result.Stdout = $"[模拟] {command} {arguments}"; result.Elapsed = sw.ElapsedMilliseconds;
                return result;
            }
            var psi = new ProcessStartInfo { FileName = needSudo ? "/usr/bin/sudo" : command, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
            psi.Arguments = needSudo ? $"{command} {arguments}" : arguments;
            using var process = new Process { StartInfo = psi };
            var stdout = new StringBuilder(); var stderr = new StringBuilder();
            process.OutputDataReceived += (_, e) => { if (e.Data != null) stdout.AppendLine(e.Data); };
            process.ErrorDataReceived += (_, e) => { if (e.Data != null) stderr.AppendLine(e.Data); };
            process.Start(); process.BeginOutputReadLine(); process.BeginErrorReadLine();
            if (!process.WaitForExit(TimeoutMs)) { process.Kill(); result.ExitCode = -1; result.Stderr = "执行超时"; }
            else { process.WaitForExit(); result.ExitCode = process.ExitCode; result.Stdout = stdout.ToString().TrimEnd(); result.Stderr = stderr.ToString().TrimEnd(); }
            sw.Stop(); result.Elapsed = sw.ElapsedMilliseconds;
            AuditLogger?.Write(result);
            return result;
        }
        finally { _semaphore.Release(); }
    }

    private static String BuildArguments(String[] args) => String.Join(" ", args.Select(EscapeArg));

    private static String EscapeArg(String arg) => arg.Contains(' ') || arg.Contains('"') ? $"\"{arg.Replace("\"", "\\\"")}\"" : arg;
}

/// <summary>Shell 命令执行结果</summary>
public class ShellResult
{
    public String Command { get; set; }
    public String Arguments { get; set; }
    public Int32 ExitCode { get; set; }
    public String Stdout { get; set; }
    public String Stderr { get; set; }
    public Int64 Elapsed { get; set; }
    public Boolean Success => ExitCode == 0;
    public static ShellResult Fail(String error) => new() { ExitCode = -1, Stderr = error };
}
