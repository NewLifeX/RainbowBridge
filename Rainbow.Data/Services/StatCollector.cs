using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using NewLife;
using NewLife.Log;
using NewLife.Threading;
using Rainbow.Entity;
using XCode;

namespace Rainbow.Services;

/// <summary>统计数据采集器。每分钟从系统采集原始数据写入分钟级统计表（星尘监控模式）</summary>
public class StatCollector
{
    private TimerX? _timer;
    private readonly INetworkStatProvider? _statProvider;
    private readonly ConcurrentDictionary<String, (Int64 rx, Int64 tx, DateTime time)> _lastNetStats = new();
    /// <summary>设备 IP → 上一次 conntrack 累计字节数，用于计算分钟差值</summary>
    private static readonly ConcurrentDictionary<String, (Int64 rxBytes, Int64 txBytes, DateTime time)> _lastDeviceBytes = new();

    /// <summary>构造统计采集器</summary>
    /// <param name="statProvider">网口流量统计提供者（可选，Windows 上由 DI 注入）</param>
    public StatCollector(INetworkStatProvider? statProvider = null)
    {
        _statProvider = statProvider;
    }

    /// <summary>启动采集。每分钟执行一次</summary>
    public void Start()
    {
        if (_timer != null) return;

        _timer = new TimerX(CollectAll, null, 30_000, 60_000) { Async = true };

        // 首次立即采集一次
        _ = Task.Run(() => CollectAll(null));
    }

    /// <summary>停止采集</summary>
    public void Stop()
    {
        _timer?.Dispose();
        _timer = null;
    }

    private void CollectAll(Object? state)
    {
        try
        {
            CollectInterfaceStat();
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        try
        {
            CollectDeviceStat();
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        try
        {
            CollectMemberStat();
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }
    }

    #region 网口流量采集

    /// <summary>从系统采集网口流量，计算差值写入 InterfaceStat</summary>
    private void CollectInterfaceStat()
    {
        // Windows 上使用 INetworkStatProvider 采集
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            if (_statProvider != null)
                CollectInterfaceStatFromProvider();
            return;
        }

        var lines = File.ReadAllLines("/proc/net/dev");
        var now = DateTime.Now;
        var statTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);

        for (var i = 2; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            var idx = line.IndexOf(':');
            if (idx < 0) continue;

            var ifName = line.Substring(0, idx).Trim();
            var parts = line.Substring(idx + 1).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 11) continue;

            var rxBytes = Int64.Parse(parts[0]);
            var rxPackets = Int64.Parse(parts[1]);
            var rxErrors = Int64.Parse(parts[2]);
            var rxDropped = Int64.Parse(parts[3]);
            var rxFifo = Int64.Parse(parts[4]);
            var rxFrame = Int64.Parse(parts[5]);
            var rxMulticast = Int64.Parse(parts[7]);

            var txBytes = Int64.Parse(parts[8]);
            var txPackets = Int64.Parse(parts[9]);
            var txErrors = Int64.Parse(parts[10]);
            var txDropped = parts.Length > 11 ? Int64.Parse(parts[11]) : 0;
            var txFifo = parts.Length > 12 ? Int64.Parse(parts[12]) : 0;
            var txCarrier = parts.Length > 14 ? Int64.Parse(parts[14]) : 0;

            // 计算差值（首次采集仅记录基线，不写入数据）
            if (_lastNetStats.TryGetValue(ifName, out var last) && last.time > DateTime.MinValue)
            {
                var rxDelta = rxBytes - last.rx;
                var txDelta = txBytes - last.tx;
                // 跳过异常值（重启/清零导致负数）
                if (rxDelta < 0) rxDelta = 0;
                if (txDelta < 0) txDelta = 0;

                // 更新累计值基线
                _lastNetStats[ifName] = (rxBytes, txBytes, now);

                // 跳过无流量的接口
                if (rxDelta == 0 && txDelta == 0 && rxErrors == 0 && rxDropped == 0 && txErrors == 0 && txDropped == 0 && txCarrier == 0)
                    continue;

                // 查找同分钟已有记录（避免因定时器提前触发导致同一分钟重复写入）
                var stat = InterfaceStat.Find(InterfaceStat._.InterfaceName == ifName & InterfaceStat._.StatTime == statTime);
                if (stat == null)
                {
                    stat = new InterfaceStat
                    {
                        InterfaceName = ifName,
                        StatTime = statTime,
                    };
                }

                stat.RxBytes = rxDelta;
                stat.RxPackets = rxPackets;
                stat.RxErrors = rxErrors;
                stat.RxDropped = rxDropped;
                stat.RxFifo = rxFifo;
                stat.RxFrame = rxFrame;
                stat.RxMulticast = rxMulticast;
                stat.TxBytes = txDelta;
                stat.TxPackets = txPackets;
                stat.TxErrors = txErrors;
                stat.TxDropped = txDropped;
                stat.TxFifo = txFifo;
                stat.TxCarrier = txCarrier;

                stat.Save();
            }
            else
            {
                // 首次采集，仅记录基线，不写入数据
                _lastNetStats[ifName] = (rxBytes, txBytes, now);
            }
        }
    }

    /// <summary>通过 INetworkStatProvider 采集网口流量（Windows/macOS 等非 Linux 平台）</summary>
    private void CollectInterfaceStatFromProvider()
    {
        if (_statProvider == null) return;

        try
        {
            var stats = _statProvider.GetInterfaceStatsAsync().GetAwaiter().GetResult();
            var now = DateTime.Now;
            var statTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);

            foreach (var s in stats)
            {
                // 计算差值（首次采集仅记录基线，不写入数据）
                if (_lastNetStats.TryGetValue(s.Name, out var last) && last.time > DateTime.MinValue)
                {
                    var rxDelta = s.RxBytes - last.rx;
                    var txDelta = s.TxBytes - last.tx;
                    if (rxDelta < 0) rxDelta = 0;
                    if (txDelta < 0) txDelta = 0;

                    // 更新累计值基线
                    _lastNetStats[s.Name] = (s.RxBytes, s.TxBytes, now);

                    // 跳过无流量的接口
                    if (rxDelta == 0 && txDelta == 0) continue;

                    // Windows 网口名可能过长，截断到 20 字符
                    var ifName = s.Name;
                    if (ifName != null && ifName.Length > 20)
                        ifName = ifName.Substring(0, 20);

                    // 查找同分钟已有记录（避免重复写入）
                    var stat = InterfaceStat.Find(InterfaceStat._.InterfaceName == ifName & InterfaceStat._.StatTime == statTime);
                    if (stat == null)
                    {
                        stat = new InterfaceStat
                        {
                            InterfaceName = ifName,
                            StatTime = statTime,
                        };
                    }

                    stat.RxBytes = rxDelta;
                    stat.RxPackets = s.RxPackets > 0 ? s.RxPackets : 0;
                    stat.TxPackets = s.TxPackets > 0 ? s.TxPackets : 0;
                    stat.RxErrors = s.RxErrors;
                    stat.TxErrors = s.TxErrors;
                    stat.RxDropped = s.RxDropped;
                    stat.TxDropped = s.TxDropped;

                    stat.Save();
                }
                else
                {
                    // 首次采集，仅记录基线
                    _lastNetStats[s.Name] = (s.RxBytes, s.TxBytes, now);
                }
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteLine($"[StatCollector] 通过 Provider 采集网口统计失败: {ex.Message}");
        }
    }

    #endregion

    #region 设备流量采集

    /// <summary>从系统采集每设备流量、连接数、拦截数等指标</summary>
    private void CollectDeviceStat()
    {
        // 仅在 Linux 上采集设备级统计
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) return;

        var now = DateTime.Now;
        var statTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);
        var onlineDevices = Device.FindAll(Device._.Online == true);
        if (onlineDevices == null || onlineDevices.Count == 0) return;

        // 采集连接数 + 字节数（从 /proc/net/nf_conntrack）
        var connCounts = CollectConnectionCounts();
        var trafficByIp = CollectDeviceTrafficFromConntrack();

        // 为每个在线设备写入分钟统计
        foreach (var device in onlineDevices)
        {
            try
            {
                if (device.IP.IsNullOrEmpty()) continue;

                var stat = new DeviceStat
                {
                    DeviceId = device.Id,
                    IP = device.IP,
                    MemberId = device.MemberId,
                    GroupId = device.GroupId,
                    StatTime = statTime
                };

                // 从连接计数字典获取连接数
                if (connCounts.TryGetValue(device.IP, out var count))
                    stat.ConnCount = count;

                // 从 conntrack 累计字节计算分钟差值（相当于该分钟平均速率）
                if (trafficByIp.TryGetValue(device.IP, out var curTraffic))
                {
                    if (_lastDeviceBytes.TryGetValue(device.IP, out var last) && last.time > DateTime.MinValue)
                    {
                        stat.RxBytes = Math.Max(0, curTraffic.rxBytes - last.rxBytes);
                        stat.TxBytes = Math.Max(0, curTraffic.txBytes - last.txBytes);
                    }
                    _lastDeviceBytes[device.IP] = (curTraffic.rxBytes, curTraffic.txBytes, now);
                }

                stat.Insert();
            }
            catch (Exception ex)
            {
                XTrace.WriteException(ex);
            }
        }

        // 将连接数/流量/包数同步到 DeviceOnline 表（供设备列表直接展示）
        // 今日累计流量从 DeviceStat 分钟差值汇总（已持久化），而非 conntrack 裸值
        // conntrack 只跟踪活跃连接，连接关闭后字节累计值会减少，不适合做"今日累计"
        var todayStart = DateTime.Today;
        var allTodayStats = DeviceStat.FindAll(DeviceStat._.StatTime >= todayStart);
        var todayDeviceTotals = allTodayStats
            .GroupBy(s => s.DeviceId)
            .ToDictionary(g => g.Key, g => (Rx: g.Sum(s => s.RxBytes), Tx: g.Sum(s => s.TxBytes)));

        foreach (var device in onlineDevices)
        {
            try
            {
                if (device.IP.IsNullOrEmpty()) continue;

                var online = DeviceOnline.FindByIP(device.IP);
                if (online == null) continue;

                if (connCounts.TryGetValue(device.IP, out var cc))
                    online.ConnCount = cc;

                // 从 DeviceStat 当日汇总获取累计流量
                if (todayDeviceTotals.TryGetValue(device.Id, out var totals))
                {
                    online.RxBytes = totals.Rx;
                    online.TxBytes = totals.Tx;
                }
                else
                {
                    online.RxBytes = 0;
                    online.TxBytes = 0;
                }

                online.UpdateTime = now;
                online.Save();
            }
            catch (Exception ex)
            {
                XTrace.WriteException(ex);
            }
        }
    }

    /// <summary>从 /proc/net/nf_conntrack 采集每 IP 活跃连接数</summary>
    private static Dictionary<String, Int32> CollectConnectionCounts()
    {
        var result = new Dictionary<String, Int32>(StringComparer.OrdinalIgnoreCase);

        try
        {
            var conntrackPath = "/proc/net/nf_conntrack";
            if (!File.Exists(conntrackPath)) return result;

            var lines = File.ReadAllLines(conntrackPath);
            foreach (var line in lines)
            {
                // 格式：ipv4 2 tcp 6 300 ESTABLISHED src=192.168.1.100 dst=...
                // 提取 src= 后的 IP
                var srcIndex = line.IndexOf("src=", StringComparison.Ordinal);
                if (srcIndex < 0) continue;

                var srcPart = line.Substring(srcIndex + 4);
                var spaceIndex = srcPart.IndexOf(' ');
                var ip = spaceIndex > 0 ? srcPart.Substring(0, spaceIndex) : srcPart;

                if (!ip.IsNullOrEmpty())
                {
                    result.TryGetValue(ip, out var cnt);
                    result[ip] = cnt + 1;
                }
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        return result;
    }

    /// <summary>从 /proc/net/nf_conntrack 采集每 IP 累计收发字节数</summary>
    /// <remarks>
    /// 解析 conntrack 表，对每条流按 src→dst 方向累加字节：
    /// - 设备 IP 作为 src → 发送字节 (Tx)
    /// - 设备 IP 作为 dst → 接收字节 (Rx)
    /// 返回值为该瞬间的累计值，由调用方计算分钟差值得到速率。
    /// </remarks>
    /// <returns>IP → (rxBytes, txBytes) 字典</returns>
    public static Dictionary<String, (Int64 rxBytes, Int64 txBytes)> CollectDeviceTrafficFromConntrack()
    {
        var result = new Dictionary<String, (Int64 rxBytes, Int64 txBytes)>(StringComparer.OrdinalIgnoreCase);
        var path = "/proc/net/nf_conntrack";
        if (!File.Exists(path)) return result;

        try
        {
            foreach (var line in File.ReadLines(path))
            {
                String? curSrc = null, curDst = null;
                var tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                foreach (var token in tokens)
                {
                    if (token.StartsWith("src="))
                        curSrc = token[4..];
                    else if (token.StartsWith("dst="))
                        curDst = token[4..];
                    else if (token.StartsWith("bytes=") && curSrc != null && curDst != null)
                    {
                        if (Int64.TryParse(token[6..], out var bytes))
                        {
                            // src IP → 发送字节 (Tx)，dst IP → 接收字节 (Rx)
                            if (!result.TryGetValue(curSrc, out var sv))
                                sv = (0, 0);
                            result[curSrc] = (sv.rxBytes, sv.txBytes + bytes);

                            if (!result.TryGetValue(curDst, out var dv))
                                dv = (0, 0);
                            result[curDst] = (dv.rxBytes + bytes, dv.txBytes);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        return result;
    }

    /// <summary>获取指定 IP 的实时流量数据（供 API 调用）。比 CollectDeviceTrafficFromConntrack 更轻量</summary>
    /// <param name="ip">目标 IP 地址</param>
    /// <returns>(rxBytes 累计接收, txBytes 累计发送)，IP 不存在或无 conntrack 时返回 (0,0)</returns>
    internal static (Int64 rxBytes, Int64 txBytes) GetDeviceTrafficByIp(String ip)
    {
        var traffic = CollectDeviceTrafficFromConntrack();
        return traffic.TryGetValue(ip, out var v) ? v : (0, 0);
    }

    #endregion

    #region 成员流量采集

    /// <summary>按成员聚合设备统计数据，写入 MemberStat</summary>
    private void CollectMemberStat()
    {
        // 仅在 Linux 上采集
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) return;

        var statTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day,
            DateTime.Now.Hour, DateTime.Now.Minute, 0);

        // 获取所有启用的成员
        var members = Member.FindAll(Member._.Enable == true);
        if (members == null || members.Count == 0) return;

        foreach (var member in members)
        {
            try
            {
                var devices = Device.FindAll(Device._.MemberId == member.Id & Device._.Online == true);
                var deviceCount = devices?.Count ?? 0;
                if (deviceCount == 0) continue;

                // 聚合该成员所有在线设备的最新 DeviceStat
                var recentStats = new List<DeviceStat>();
                foreach (var dev in devices)
                {
                    var stat = DeviceStat.Find(
                        DeviceStat._.DeviceId == dev.Id &
                        DeviceStat._.StatTime >= statTime.AddMinutes(-5));
                    if (stat != null) recentStats.Add(stat);
                }

                var memberStat = new MemberStat
                {
                    MemberId = member.Id,
                    StatTime = statTime,
                    DeviceCount = deviceCount,
                    DnsQueries = recentStats.Sum(s => (Int32?)s.DnsQueries) ?? 0,
                    BlockedCount = recentStats.Sum(s => (Int32?)s.BlockedCount) ?? 0,
                    TotalConns = recentStats.Sum(s => (Int32?)s.ConnCount) ?? 0,
                    RxBytes = recentStats.Sum(s => (Int64?)s.RxBytes) ?? 0,
                    TxBytes = recentStats.Sum(s => (Int64?)s.TxBytes) ?? 0
                };

                memberStat.Insert();
            }
            catch (Exception ex)
            {
                XTrace.WriteException(ex);
            }
        }
    }

    #endregion
}
