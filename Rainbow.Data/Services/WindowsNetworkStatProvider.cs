using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Threading.Tasks;

namespace Rainbow.Services;

/// <summary>Windows 网络流量统计提供者。通过 System.Net.NetworkInformation 采集，回退到 netstat -e</summary>
public class WindowsNetworkStatProvider : INetworkStatProvider
{
    /// <summary>获取所有网口的流量统计数据。优先使用 NetworkInterface API，回退到 netstat -e</summary>
    /// <returns>网口流量统计列表</returns>
    public async Task<List<InterfaceStatData>> GetInterfaceStatsAsync()
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        try
        {
            var list = GetStatsFromNetworkInterface(timestamp);
            if (list.Count > 0) return list;
        }
        catch
        {
            // .NET API 不可用时回退
        }

        return await GetStatsFromNetstatAsync();
    }

    /// <summary>通过 .NET NetworkInterface API 采集各网口流量（与 WindowsNetworkInterfaceManager 一致的模式）</summary>
    /// <param name="timestamp">采集时间戳</param>
    /// <returns>网口统计数据列表</returns>
    private static List<InterfaceStatData> GetStatsFromNetworkInterface(Int64 timestamp)
    {
        var result = new List<InterfaceStatData>();

        var interfaces = NetworkInterface.GetAllNetworkInterfaces();
        foreach (var ni in interfaces)
        {
            // 跳过回环和隧道接口
            if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
            if (ni.NetworkInterfaceType == NetworkInterfaceType.Tunnel) continue;

            // 仅采集 Up 状态的接口
            if (ni.OperationalStatus != OperationalStatus.Up) continue;

            // 跳过虚拟/过滤驱动（与 WindowsNetworkInterfaceManager.IsPhysicalInterface 保持一致的排除规则）
            if (IsFilterDriver(ni)) continue;

            try
            {
                var stats = ni.GetIPv4Statistics();
                result.Add(new InterfaceStatData
                {
                    Name = ni.Name,
                    RxBytes = stats.BytesReceived,
                    TxBytes = stats.BytesSent,
                    RxPackets = stats.UnicastPacketsReceived,
                    TxPackets = stats.UnicastPacketsSent,
                    RxErrors = stats.IncomingPacketsWithErrors,
                    TxErrors = stats.OutgoingPacketsWithErrors,
                    Timestamp = timestamp,
                });
            }
            catch
            {
                // 部分接口不支持统计（如虚拟网卡），跳过
            }
        }

        return result;
    }

    /// <summary>通过 netstat -e 获取聚合流量（最终回退方案）</summary>
    private static async Task<List<InterfaceStatData>> GetStatsFromNetstatAsync()
    {
        var result = new List<InterfaceStatData>();
        try
        {
            var psi = new ProcessStartInfo("netstat", "-e")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var proc = Process.Start(psi);
            if (proc == null) return result;

            var output = await proc.StandardOutput.ReadToEndAsync();
            await proc.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(10));

            // netstat -e 输出格式（简体中文/English）:
            //   已接收数据          已发送数据
            //   字节                        12345678         87654321
            //   单播数据包                  ...
            var lines = output.Split('\n');
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (!trimmed.StartsWith("字节", StringComparison.Ordinal) &&
                    !trimmed.StartsWith("Bytes", StringComparison.OrdinalIgnoreCase)) continue;
                var parts = trimmed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 3 &&
                    Int64.TryParse(parts[1], out var rx) &&
                    Int64.TryParse(parts[2], out var tx))
                {
                    result.Add(new InterfaceStatData
                    {
                        Name = "_Total",
                        RxBytes = rx,
                        TxBytes = tx,
                        Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                    });
                }
            }
        }
        catch
        {
            // netstat 不可用时静默返回空列表
        }

        return result;
    }

    /// <summary>判断是否为虚拟/过滤驱动，排除后不与网口概览的统计重复</summary>
    /// <param name="ni">网络接口</param>
    /// <returns>true 表示是过滤驱动，应跳过</returns>
    private static Boolean IsFilterDriver(NetworkInterface ni)
    {
        var desc = (ni.Description ?? "").ToLower();

        // 与 WindowsNetworkInterfaceManager.IsPhysicalInterface 保持一致的排除规则
        if (desc.Contains("virtual") || desc.Contains("pseudo")) return true;
        if (desc.Contains("hyper-v") || desc.Contains("vmware") || desc.Contains("virtualbox")) return true;
        if (desc.Contains("docker") || desc.Contains("vpn")) return true;
        if (desc.Contains("tap") || desc.Contains("tun")) return true;
        if (desc.Contains("wfp") || desc.Contains("native mac") || desc.Contains("lightweight")) return true;
        if (desc.Contains("npcap") || desc.Contains("npf") || desc.Contains("winpcap")) return true;
        if (desc.Contains("huorong") || desc.Contains("sysdiag") || desc.Contains("hrfwdrv")) return true;
        if (desc.Contains("qos packet")) return true;
        if (desc.Contains("wan miniport")) return true;
        if (desc.Contains("ndis") && (desc.Contains("filter") || desc.Contains("lightweight"))) return true;
        if (desc.Contains("filter driver") || desc.Contains("lightweight filter")) return true;
        if (desc.Contains("vethernet") || desc.Contains("pktmon")) return true;
        if (desc.Contains("bluetooth") || desc.Contains("kernel debug")) return true;

        return false;
    }

    /// <summary>获取当前系统总连接数。通过 netstat -an 解析 ESTABLISHED 状态</summary>
    public Int32 GetConnectionCount()
    {
        try
        {
            var psi = new ProcessStartInfo("netstat", "-an")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var proc = Process.Start(psi);
            if (proc == null) return 0;

            var output = proc.StandardOutput.ReadToEnd();
            proc.WaitForExit(5000);

            var count = 0;
            foreach (var line in output.Split('\n'))
            {
                if (line.Trim().Contains("ESTABLISHED"))
                    count++;
            }
            return count;
        }
        catch
        {
            return 0;
        }
    }
}
