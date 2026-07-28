using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Rainbow.Services;

/// <summary>Linux ARP 表采集器。读取 /proc/net/arp 解析 ARP 缓存条目</summary>
public class LinuxArpCollector
{
    /// <summary>获取当前 ARP 表</summary>
    /// <returns>ARP 条目列表</returns>
    public List<ArpEntry> GetArpTable()
    {
        try
        {
            var path = "/proc/net/arp";
            if (!File.Exists(path)) return [];

            var lines = File.ReadAllLines(path);
            return ParseArpContent(lines);
        }
        catch
        {
            // 异常时返回空列表
            return [];
        }
    }

    /// <summary>解析 /proc/net/arp 文本内容。提取为内部方法以便单元测试</summary>
    /// <param name="lines">文件行数组</param>
    /// <returns>ARP 条目列表</returns>
    internal List<ArpEntry> ParseArpContent(String[] lines)
    {
        var result = new List<ArpEntry>();

        // /proc/net/arp 格式（首行为标题行）：
        // IP address       HW type     Flags       HW address            Mask     Device
        // 192.168.1.1      0x1         0x2         00:11:22:33:44:55     *        eth0
        // 192.168.1.2      0x1         0x0         00:11:22:33:44:66     *        eth1
        foreach (var raw in lines)
        {
            var line = raw.Trim();
            if (String.IsNullOrEmpty(line)) continue;
            // 跳过标题行
            if (line.StartsWith("IP", StringComparison.OrdinalIgnoreCase)) continue;

            var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 6) continue;

            var ip = parts[0];
            var hwType = parts[1];
            var flags = parts[2];
            var mac = parts[3];
            var device = parts[5];

            // 跳过无效 MAC（广播地址或未完成解析）
            if (mac == "00:00:00:00:00:00") continue;
            if (flags == "0x0") continue; // incomplete 条目跳过

            // 检测是否为永久条目（静态 ARP）
            var isStatic = flags == "0x6";

            // 跳过链路本地地址
            if (ip.StartsWith("169.254.")) continue;

            result.Add(new ArpEntry
            {
                Ip = ip,
                Mac = mac.ToUpper(),
                Interface = device,
                IsStatic = isStatic,
            });
        }

        return result;
    }
}
