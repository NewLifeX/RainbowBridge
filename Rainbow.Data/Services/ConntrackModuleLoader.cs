using System;
using System.IO;
using System.Runtime.InteropServices;
using NewLife;
using NewLife.Log;

namespace Rainbow.Services;

/// <summary>Conntrack 内核模块加载器。确保 nf_conntrack_acct 已启用，使连接收发字节/包数可读取</summary>
public static class ConntrackModuleLoader
{
    private const String AcctPath = "/proc/sys/net/netfilter/nf_conntrack_acct";

    /// <summary>nf_conntrack_acct 是否已启用</summary>
    public static Boolean IsAcctEnabled
    {
        get
        {
            try
            {
                if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) return false;
                if (!File.Exists(AcctPath)) return false;
                var content = File.ReadAllText(AcctPath).Trim();
                return content == "1";
            }
            catch
            {
                return false;
            }
        }
    }

    /// <summary>确保 nf_conntrack_acct 内核模块已启用</summary>
    /// <remarks>
    /// 尝试写入 sysfs 启用 conntrack 字节/包计数。若 sysfs 不存在则尝试 modprobe 加载模块。
    /// 仅在 Linux 上执行，其他平台直接返回。
    /// </remarks>
    /// <returns>是否成功启用</returns>
    public static Boolean EnsureConntrackAcctEnabled()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            XTrace.WriteLine("[ConntrackModuleLoader] 非 Linux 平台，跳过 conntrack acct 检查");
            return false;
        }

        try
        {
            // 方法 1：直接写入 sysfs 启用（推荐，无需 root）
            if (File.Exists(AcctPath))
            {
                var current = File.ReadAllText(AcctPath).Trim();
                if (current == "1")
                {
                    XTrace.WriteLine("[ConntrackModuleLoader] nf_conntrack_acct 已启用，无需操作");
                    return true;
                }

                File.WriteAllText(AcctPath, "1");
                XTrace.WriteLine("[ConntrackModuleLoader] ✓ 已启用 nf_conntrack_acct（写入 sysfs）");
                return true;
            }

            // 方法 2：sysfs 不存在时尝试 modprobe（需要 root 权限）
            XTrace.WriteLine("[ConntrackModuleLoader] sysfs 路径不存在，尝试 modprobe nf_conntrack_acct");
            var result = ShellExecute("modprobe", "nf_conntrack_acct");
            if (result)
            {
                XTrace.WriteLine("[ConntrackModuleLoader] ✓ modprobe nf_conntrack_acct 执行成功");
                return true;
            }

            XTrace.WriteLine("[ConntrackModuleLoader] ✗ 无法启用 nf_conntrack_acct：sysfs 不存在且 modprobe 失败。" +
                "连接收发字节/包数将始终为 0。请手动执行：modprobe nf_conntrack_acct 或 echo 1 > " + AcctPath);
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            XTrace.WriteLine("[ConntrackModuleLoader] ✗ 权限不足，无法写入 {0}。请以 root 运行或手动执行：echo 1 > {0}", AcctPath);
            return false;
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("[ConntrackModuleLoader] ✗ 启用 nf_conntrack_acct 异常: {0}", ex.Message);
            return false;
        }
    }

    #region 辅助

    /// <summary>执行 Shell 命令（简单封装，不依赖 ShellExecutor 避免循环依赖）</summary>
    private static Boolean ShellExecute(String command, String arguments)
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = command,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };

            using var process = System.Diagnostics.Process.Start(psi);
            if (process == null) return false;

            process.WaitForExit(10_000);
            return process.ExitCode == 0;
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("[ConntrackModuleLoader] 执行 {0} {1} 失败: {2}", command, arguments, ex.Message);
            return false;
        }
    }

    #endregion

    #region 日志
    #endregion
}
