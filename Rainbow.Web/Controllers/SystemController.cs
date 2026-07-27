using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Entity;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>系统信息 API</summary>
[ApiController]
[Route("api/system")]
public class SystemController : ControllerBase
{
    private readonly MonitorCollector _monitor;
    private readonly IOSAdapter _adapter;
    private readonly ShellExecutor _shell;
    private readonly INetworkInterfaceManager _interfaceManager;

    /// <summary>实例化</summary>
    public SystemController(MonitorCollector monitor, IOSAdapter adapter, ShellExecutor shell, INetworkInterfaceManager interfaceManager)
    {
        _monitor = monitor;
        _adapter = adapter;
        _shell = shell ?? throw new ArgumentNullException(nameof(shell));
        _interfaceManager = interfaceManager;
    }

    /// <summary>获取系统实时统计（CPU/内存/磁盘/连接数/流量速率）</summary>
    /// <returns>系统实时统计数据</returns>
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var sysInfo = _adapter.GetSystemInfo();
        var netStats = await _monitor.GetNetworkStatsAsync();

        // 汇总所有非 lo 接口的流量速率
        var totalRx = 0L;
        var totalTx = 0L;
        foreach (var ns in netStats)
        {
            if (ns.InterfaceName != "lo")
            {
                totalRx += ns.RxSpeed;
                totalTx += ns.TxSpeed;
            }
        }

        return Ok(new
        {
            cpuUsage = sysInfo.CpuUsage,
            memoryUsage = _adapter.GetMemoryUsage(),
            diskUsage = _adapter.GetDiskUsage(),
            uptimeSeconds = sysInfo.UptimeSeconds,
            connectionCount = sysInfo.ConnectionCount,
            memoryTotal = sysInfo.MemoryTotal,
            memoryUsed = sysInfo.MemoryUsed,
            rxSpeed = totalRx,
            txSpeed = totalTx
        });
    }

    /// <summary>获取各网口实时流量速率</summary>
    /// <param name="scope">显示范围。auto=智能过滤，all=全部，physical=仅物理</param>
    /// <returns>各网口 Rx/Tx 速率和累计流量</returns>
    [HttpGet("traffic")]
    public async Task<IActionResult> GetTraffic([FromQuery] String scope = "auto")
    {
        var netStats = await _monitor.GetNetworkStatsAsync();

        // auto 模式过滤掉非物理、无 IP、无流量的虚拟接口
        if (scope != "all")
        {
            var interfaces = await _interfaceManager.GetInterfacesAsync();
            var nameSet = new System.Collections.Generic.HashSet<String>(System.StringComparer.OrdinalIgnoreCase);
            foreach (var iface in interfaces)
            {
                var include = iface.IsPhysical ||
                    iface.IPv4Addresses.Count > 0 ||
                    (iface.RxBytes > 0 || iface.TxBytes > 0);
                if (include) nameSet.Add(iface.Name);
            }
            netStats = netStats.Where(n => nameSet.Contains(n.InterfaceName)).ToList();
        }

        // 加载 WAN 接口的显示名称映射（如 enp1s0 → 外网）
        var displayNames = Rainbow.Entity.WanInterface.FindAll()
            .Where(w => !w.DisplayName.IsNullOrEmpty())
            .ToDictionary(w => w.Name, w => w.DisplayName!, StringComparer.OrdinalIgnoreCase);

        var result = netStats
            .Where(n => n.InterfaceName != "lo")
            .Select(n => new
            {
                name = displayNames.TryGetValue(n.InterfaceName, out var dn) ? dn : n.InterfaceName,
                rawName = n.InterfaceName,
                rxSpeed = n.RxSpeed,
                txSpeed = n.TxSpeed,
                rxBytes = n.RxBytes,
                txBytes = n.TxBytes
            });
        return Ok(result);
    }

    /// <summary>获取系统基本信息（主机名/OS/.NET版本/运行时间/平台能力）</summary>
    /// <returns>系统基本信息</returns>
    [HttpGet("info")]
    public IActionResult GetInfo()
    {
        var isLinux = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(
            System.Runtime.InteropServices.OSPlatform.Linux);

        return Ok(new
        {
            hostName = Environment.MachineName,
            osVersion = Environment.OSVersion.VersionString,
            dotNetVersion = Environment.Version.ToString(),
            startTime = DateTime.Now.AddMilliseconds(-Environment.TickCount64),
            isLinux,
            platform = _adapter.Platform,
            capabilities = _adapter.GetCapabilities()
        });
    }

    /// <summary>Ping 连通性测试</summary>
    [HttpGet("ping")]
    public async Task<IActionResult> Ping([FromQuery] String host)
    {
        if (String.IsNullOrWhiteSpace(host))
            return BadRequest(new { error = "host 不能为空" });

        // 简单防注入：仅允许域名和 IP 字符
        if (host.Any(c => !Char.IsLetterOrDigit(c) && c != '.' && c != '-' && c != ':'))
            return BadRequest(new { error = "无效的主机地址" });

        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "ping",
                Arguments = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(
                    System.Runtime.InteropServices.OSPlatform.Windows) ? $"-n 4 {host}" : $"-c 4 {host}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            using var process = System.Diagnostics.Process.Start(psi);
            if (process == null) return Ok(new { output = "无法启动 ping 进程" });

            var output = await process.StandardOutput.ReadToEndAsync();
            await process.WaitForExitAsync();

            return Ok(new { output = output.Trim(), exitCode = process.ExitCode });
        }
        catch (Exception ex)
        {
            return Ok(new { output = $"诊断失败: {ex.Message}" });
        }
    }

    /// <summary>Traceroute 路由追踪</summary>
    [HttpGet("traceroute")]
    public async Task<IActionResult> Traceroute([FromQuery] String host)
    {
        if (String.IsNullOrWhiteSpace(host))
            return BadRequest(new { error = "host 不能为空" });

        // 简单防注入：仅允许域名和 IP 字符
        if (host.Any(c => !Char.IsLetterOrDigit(c) && c != '.' && c != '-' && c != ':'))
            return BadRequest(new { error = "无效的主机地址" });

        try
        {
            var isWindows = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(
                System.Runtime.InteropServices.OSPlatform.Windows);
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = isWindows ? "tracert" : "traceroute",
                Arguments = isWindows ? $"-d -h 30 {host}" : $"-n -m 30 {host}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            using var process = System.Diagnostics.Process.Start(psi);
            if (process == null) return Ok(new { output = "无法启动 traceroute 进程" });

            var output = await process.StandardOutput.ReadToEndAsync();
            await process.WaitForExitAsync();

            return Ok(new { output = output.Trim(), exitCode = process.ExitCode });
        }
        catch (Exception ex)
        {
            return Ok(new { output = $"诊断失败: {ex.Message}" });
        }
    }

    /// <summary>安装可选系统组件。异步执行，不阻塞返回</summary>
    /// <param name="name">组件名称</param>
    /// <returns>操作结果</returns>
    [HttpPost("install-component")]
    public async Task<ActionResult> InstallComponent([FromQuery] String name)
    {
        if (name.IsNullOrEmpty())
            return BadRequest(new { error = "组件名称不能为空" });

        var key = name.ToLower();
        if (!_componentInstallCommands.ContainsKey(key))
            return BadRequest(new { error = $"未知组件: {name}。支持的组件: {String.Join(", ", _componentInstallCommands.Keys)}" });

        var (command, args) = _componentInstallCommands[key];

        // 异步执行安装，不等待完成
        _ = Task.Run(async () =>
        {
            try
            {
                await _shell.ExecuteAsync(command, args, true);
            }
            catch (Exception ex)
            {
                NewLife.Log.XTrace.WriteLine("安装组件 {0} 失败: {1}", name, ex);
            }
        });

        return Ok(new { success = true, message = $"安装 {name} 已触发，请稍候刷新页面查看状态" });
    }

    private static readonly Dictionary<String, (String command, String args)> _componentInstallCommands = new(StringComparer.OrdinalIgnoreCase)
    {
        ["pppoe"] = ("apt-get", "install -y ppp"),
        ["dnsmasq"] = ("apt-get", "install -y dnsmasq"),
        ["iptables"] = ("apt-get", "install -y iptables"),
        ["iproute2"] = ("apt-get", "install -y iproute2"),
        ["wireguard"] = ("apt-get", "install -y wireguard-tools"),
        ["vlan"] = ("apt-get", "install -y vlan"),
        ["avahi"] = ("apt-get", "install -y avahi-daemon avahi-utils"),
        ["nmblookup"] = ("apt-get", "install -y samba-common-bin"),
    };
}
