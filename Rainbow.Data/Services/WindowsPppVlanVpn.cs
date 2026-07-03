using System.Diagnostics;
using NewLife;

namespace Rainbow.Services;

/// <summary>Windows PPPoE 拨号管理器。通过 rasdial 命令实现</summary>
public class WindowsPppManager
{
    /// <summary>建立 PPPoE 连接</summary>
    /// <param name="entryName">连接名称</param>
    /// <param name="username">宽带账号</param>
    /// <param name="password">密码</param>
    /// <returns>是否成功</returns>
    public async Task<Boolean> ConnectAsync(String entryName, String username, String password)
    {
        try
        {
            var (_, success) = await RunProcessAsync("rasdial",
                $"\"{entryName}\" \"{username}\" \"{password}\"");
            return success;
        }
        catch { return false; }
    }

    /// <summary>断开 PPPoE 连接</summary>
    /// <param name="entryName">连接名称</param>
    /// <returns>是否成功</returns>
    public async Task<Boolean> DisconnectAsync(String entryName)
    {
        try
        {
            var (_, success) = await RunProcessAsync("rasdial",
                $"\"{entryName}\" /disconnect");
            return success;
        }
        catch { return false; }
    }

    /// <summary>获取拨号连接状态</summary>
    /// <param name="entryName">连接名称</param>
    /// <returns>状态信息，断开返回 null</returns>
    public async Task<PppStatus?> GetStatusAsync(String entryName)
    {
        try
        {
            // rasdial 不带参数列出所有活动连接
            var (stdout, _) = await RunProcessAsync("rasdial", "");
            if (String.IsNullOrEmpty(stdout)) return null;

            var lines = stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            for (var i = 0; i < lines.Length; i++)
            {
                var trimmed = lines[i].Trim();
                if (trimmed.Contains(entryName) && i + 3 < lines.Length)
                {
                    // 状态信息格式：
                    // 连接名
                    // 状态: 已连接
                    // 持续时间: 01:23:45
                    var status = lines.Length > i + 1 ? lines[i + 1].Trim() : "";
                    var duration = lines.Length > i + 2 ? lines[i + 2].Trim() : "";

                    return new PppStatus
                    {
                        Connected = status.Contains("已连接") || status.Contains("connected"),
                        StatusText = status,
                        DurationText = duration,
                    };
                }
            }
        }
        catch { }
        return null;
    }

    /// <summary>创建 VPN 连接（PPTP/L2TP）</summary>
    public async Task<Boolean> CreateVpnEntryAsync(String entryName, String serverAddress, String username, String password, String tunnelType = "PPTP")
    {
        try
        {
            var cmd = $"-Name \"{entryName}\" -ServerAddress \"{serverAddress}\" -TunnelType \"{tunnelType}\" " +
                $"-EncryptionLevel Required -AuthenticationMethod MSChapv2 -RememberCredential -SplitTunneling $false";
            var (_, success) = await RunPowerShellAsync($"Add-VpnConnection {cmd}; $true");
            if (!success) return false;

            // 设置凭据
            var credCmd = $"Set-VpnConnectionUsernamePassword -ConnectionName \"{entryName}\" " +
                $"-Username \"{username}\" -Password \"{password}\" -ErrorAction SilentlyContinue";
            await RunPowerShellAsync(credCmd);
            return true;
        }
        catch { return false; }
    }

    /// <summary>删除 VPN 连接</summary>
    public async Task<Boolean> DeleteVpnEntryAsync(String entryName)
    {
        try
        {
            var (_, success) = await RunPowerShellAsync(
                $"Remove-VpnConnection -Name \"{entryName}\" -Force -ErrorAction SilentlyContinue; $true");
            return success;
        }
        catch { return false; }
    }

    private static async Task<(String? stdout, Boolean success)> RunProcessAsync(String fileName, String arguments)
    {
        try
        {
            var psi = new ProcessStartInfo(fileName, arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = new Process { StartInfo = psi };
            process.Start();
            var stdout = await process.StandardOutput.ReadToEndAsync();
            var exited = process.WaitForExit(15_000);
            return (stdout?.Trim(), exited && process.ExitCode == 0);
        }
        catch { return (null, false); }
    }

    private static async Task<(String? stdout, Boolean success)> RunPowerShellAsync(String command)
    {
        try
        {
            var psi = new ProcessStartInfo("powershell", $"-NoProfile -NonInteractive -Command \"{command}\"")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = new Process { StartInfo = psi };
            process.Start();
            var stdout = await process.StandardOutput.ReadToEndAsync();
            var exited = process.WaitForExit(15_000);
            return (stdout?.Trim(), exited && process.ExitCode == 0);
        }
        catch { return (null, false); }
    }
}

/// <summary>PPPoE 状态 DTO</summary>
public class PppStatus
{
    /// <summary>是否已连接</summary>
    public Boolean Connected { get; set; }

    /// <summary>状态文本</summary>
    public String StatusText { get; set; } = "";

    /// <summary>持续时间文本</summary>
    public String DurationText { get; set; } = "";
}

/// <summary>Windows WireGuard 管理器。通过 wg.exe 命令行封装</summary>
public class WindowsWireGuardManager
{
    /// <summary>获取 WireGuard 状态</summary>
    public async Task<String?> GetStatusAsync()
    {
        try
        {
            var (stdout, _) = await RunProcessAsync("wg", "show");
            return stdout;
        }
        catch { return null; }
    }

    /// <summary>获取所有 WireGuard 接口</summary>
    public async Task<List<String>> GetInterfacesAsync()
    {
        try
        {
            var (stdout, _) = await RunProcessAsync("wg", "show interfaces");
            if (String.IsNullOrEmpty(stdout)) return [];
            return stdout.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
        }
        catch { return []; }
    }

    /// <summary>启用 WireGuard 接口</summary>
    public async Task<Boolean> UpAsync(String interfaceName)
    {
        try
        {
            var (_, success) = await RunProcessAsync("wg-quick", $"up {interfaceName}");
            return success;
        }
        catch { return false; }
    }

    /// <summary>停用 WireGuard 接口</summary>
    public async Task<Boolean> DownAsync(String interfaceName)
    {
        try
        {
            var (_, success) = await RunProcessAsync("wg-quick", $"down {interfaceName}");
            return success;
        }
        catch { return false; }
    }

    private static async Task<(String? stdout, Boolean success)> RunProcessAsync(String fileName, String arguments)
    {
        try
        {
            var psi = new ProcessStartInfo(fileName, arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = new Process { StartInfo = psi };
            process.Start();
            var stdout = await process.StandardOutput.ReadToEndAsync();
            var exited = process.WaitForExit(15_000);
            return (stdout?.Trim(), exited && process.ExitCode == 0);
        }
        catch { return (null, false); }
    }
}

/// <summary>Windows OpenVPN 管理器</summary>
public class WindowsOpenVpnManager
{
    /// <summary>启动 OpenVPN 连接</summary>
    public async Task<Boolean> ConnectAsync(String configPath)
    {
        try
        {
            var (_, success) = await RunProcessAsync("openvpn", $"--config \"{configPath}\" --daemon");
            return success;
        }
        catch { return false; }
    }

    /// <summary>断开 OpenVPN 连接</summary>
    public async Task<Boolean> DisconnectAsync()
    {
        try
        {
            var (_, success) = await RunProcessAsync("taskkill", "/F /IM openvpn.exe");
            return success;
        }
        catch { return false; }
    }

    /// <summary>获取 OpenVPN 状态</summary>
    public async Task<String?> GetStatusAsync()
    {
        try
        {
            // 检查 OpenVPN 服务状态
            var (stdout, _) = await RunPowerShellAsync(
                "Get-Service -Name OpenVPN* -ErrorAction SilentlyContinue | Format-Table Name,Status -AutoSize | Out-String");
            return stdout;
        }
        catch { return null; }
    }

    private static async Task<(String? stdout, Boolean success)> RunProcessAsync(String fileName, String arguments)
    {
        try
        {
            var psi = new ProcessStartInfo(fileName, arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = new Process { StartInfo = psi };
            process.Start();
            var stdout = await process.StandardOutput.ReadToEndAsync();
            var exited = process.WaitForExit(15_000);
            return (stdout?.Trim(), exited && process.ExitCode == 0);
        }
        catch { return (null, false); }
    }

    private static async Task<(String? stdout, Boolean success)> RunPowerShellAsync(String command)
    {
        try
        {
            var psi = new ProcessStartInfo("powershell", $"-NoProfile -NonInteractive -Command \"{command}\"")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = new Process { StartInfo = psi };
            process.Start();
            var stdout = await process.StandardOutput.ReadToEndAsync();
            var exited = process.WaitForExit(15_000);
            return (stdout?.Trim(), exited && process.ExitCode == 0);
        }
        catch { return (null, false); }
    }
}
