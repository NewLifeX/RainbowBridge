using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using NewLife;
using NewLife.Log;
using NewLife.Threading;
using Rainbow.Entity;
using Rainbow.Entity.Models;

namespace Rainbow.Services;

/// <summary>设备历史追踪器。监控 DeviceOnline 表变化，自动写入 DeviceHistory 记录</summary>
public class DeviceHistoryTracker
{
    private TimerX? _timer;
    private readonly ConcurrentDictionary<String, DeviceSnapshot> _lastSnapshots = new();
    private readonly OuiLookupService _ouiLookup;

    /// <summary>构造设备历史追踪器</summary>
    /// <param name="ouiLookup">OUI 厂商查找服务（可选，不传入则不识别厂商）</param>
    public DeviceHistoryTracker(OuiLookupService? ouiLookup = null)
    {
        _ouiLookup = ouiLookup ?? new OuiLookupService();
    }

    /// <summary>离线超时阈值。LastSeen 超过此时间未更新即判定为离线</summary>
    static readonly TimeSpan OfflineThreshold = TimeSpan.FromMinutes(5);

    /// <summary>启动追踪，默认每 30 秒检查一次</summary>
    public void Start()
    {
        if (_timer != null) return;

        // 启动后立即清理一次存量过期数据（防止重启后旧设备永久在线）
        try { CheckOfflineByTimeout(); }
        catch (Exception ex) { XTrace.WriteLine("DeviceHistoryTracker.Start 初始清理异常: {0}", ex); }

        _timer = new TimerX(CheckAndRecord, null, 10_000, 30_000) { Async = true };
        XTrace.WriteLine("DeviceHistoryTracker: 已启动，每 30 秒检查设备上下线变化");
    }

    /// <summary>停止追踪</summary>
    public void Stop()
    {
        _timer?.Dispose();
        _timer = null;
    }

    /// <summary>检查 DeviceOnline 变化并记录历史</summary>
    public void CheckAndRecord(Object? state)
    {
        try
        {
            var currentOnlineList = DeviceOnline.FindAll();
            if (currentOnlineList == null || currentOnlineList.Count == 0) return;

            var now = DateTime.Now;
            var currentMap = new Dictionary<String, DeviceOnline>(StringComparer.OrdinalIgnoreCase);

            // 构建当前在线设备索引（以 IP 为键）
            foreach (var device in currentOnlineList)
            {
                if (device.IP.IsNullOrEmpty()) continue;
                currentMap[device.IP] = device;
            }

            // 检测新上线和 IP 变化
            foreach (var kv in currentMap)
            {
                var ip = kv.Key;
                var online = kv.Value;

                if (_lastSnapshots.TryGetValue(ip, out var lastState))
                {
                    // IP 相同但 MAC 变了 → IP 漂移（IpChanged 或 NewDevice）
                    if (!lastState.Mac.EqualIgnoreCase(online.Mac))
                    {
                        // 新 MAC 在此 IP 上线
                        RecordEvent(online, "IpChanged", lastState.Mac, now);

                        // 旧 MAC 设备可能离线
                        if (!lastState.Mac.IsNullOrEmpty())
                            RecordOfflineIfNeeded(lastState.Mac, online.IP, online.Interface, now);

                        // 更新 Device 状态
                        UpdateDeviceOnline(online, now);
                    }
                    // 之前离线，现在在线 → 重新上线
                    else if (!lastState.IsOnline && online.IsOnline)
                    {
                        RecordEvent(online, "Online", null, now);
                        UpdateDeviceOnline(online, now);
                    }
                    // 一直在线的设备，只更新时间
                    else if (online.IsOnline)
                    {
                        // 更新 LastSeen 时间（DeviceOnline 表已自动更新）
                    }
                }
                else
                {
                    // 新发现的 IP → 设备首次上线
                    if (online.IsOnline)
                    {
                        var action = online.DeviceId > 0 ? "Online" : "NewDevice";
                        RecordEvent(online, action, null, now);
                        UpdateDeviceOnline(online, now);
                    }
                }

                // 更新快照
                _lastSnapshots[ip] = new DeviceSnapshot
                {
                    Mac = online.Mac,
                    IsOnline = online.IsOnline,
                    DeviceId = online.DeviceId,
                    LastSeen = now
                };
            }

            // 检测离线设备：上次在线现在不在列表中的 → 判定为离线
            var currentIps = new HashSet<String>(currentMap.Keys, StringComparer.OrdinalIgnoreCase);
            var offlineMacs = new HashSet<String>(StringComparer.OrdinalIgnoreCase);

            foreach (var kv in _lastSnapshots)
            {
                if (!currentIps.Contains(kv.Key) && kv.Value.IsOnline)
                {
                    // 此 IP 的设备已离线
                    if (!kv.Value.Mac.IsNullOrEmpty() && offlineMacs.Add(kv.Value.Mac))
                    {
                        RecordOfflineByIp(kv.Key, kv.Value, now);
                    }

                    // 更新快照状态
                    kv.Value.IsOnline = false;
                }
            }

            // 清理超过 10 分钟未出现的离线快照条目
            var staleThreshold = now.AddMinutes(-10);
            var staleKeys = new List<String>();
            foreach (var kv in _lastSnapshots)
            {
                if (!kv.Value.IsOnline && kv.Value.LastSeen < staleThreshold)
                    staleKeys.Add(kv.Key);
            }
            foreach (var key in staleKeys)
            {
                _lastSnapshots.TryRemove(key, out _);
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        // 每轮检测离线超时（LastSeen 超过阈值仍未更新 → 离线）
        CheckOfflineByTimeout();
    }

    /// <summary>基于 LastSeen 超时判定离线。优先以 conntrack 数据包增量作为在线信号</summary>
    /// <remarks>
    /// 纯靠 ARP LastSeen 判定在线会导致生产环境大量误离线（ARP 条目 30-60s 过期，
    /// 但设备仍通过路由器转发流量）。本方法优先以 conntrack 流量作为在线信号——
    /// 若 conntrack 中仍有该 IP 的数据包增量，则视为在线，仅刷新 LastSeen；无流量时才判离线。
    /// </remarks>
    public void CheckOfflineByTimeout()
    {
        try
        {
            var now = DateTime.Now;
            var cutoff = now.Add(-OfflineThreshold);

            // 查找 LastSeen 过期且仍标记为 IsOnline 的记录
            var staleList = DeviceOnline.FindAll(DeviceOnline._.IsOnline == true & DeviceOnline._.LastSeen < cutoff);
            if (staleList == null || staleList.Count == 0) return;

            XTrace.WriteLine("DeviceHistoryTracker.CheckOfflineByTimeout: 发现 {0} 个超時设备待处理", staleList.Count);

            // 采集当前 conntrack 累计流量（优先用作在线信号，仅 Linux 有效）
            Dictionary<String, (Int64 rxBytes, Int64 txBytes)>? conntrackTraffic = null;
            try { conntrackTraffic = StatCollector.CollectDeviceTrafficFromConntrack(); }
            catch (Exception ex) { XTrace.WriteLine("DeviceHistoryTracker 采集 conntrack 失败: {0}", ex); }

            var keptOnline = 0;

            foreach (var online in staleList)
            {
                try
                {
                    // ── 优先以 conntrack 数据包增量作为在线信号 ──
                    if (conntrackTraffic != null && !online.IP.IsNullOrEmpty())
                    {
                        if (conntrackTraffic.TryGetValue(online.IP, out var cur))
                        {
                            // 与 DeviceOnline 中已存储的累计值对比：有增量说明设备仍在收发数据
                            if (cur.rxBytes > online.RxBytes || cur.txBytes > online.TxBytes)
                            {
                                // 设备仍在活跃通信 → 刷新 LastSeen，保持在线
                                var rxDelta = cur.rxBytes - online.RxBytes;
                                var txDelta = cur.txBytes - online.TxBytes;
                                online.LastSeen = now;
                                online.RxBytes = cur.rxBytes;
                                online.TxBytes = cur.txBytes;
                                online.Save();
                                keptOnline++;
                                XTrace.WriteLine("  ◇ {0} ({1}) → 有数据包流量（rx+{2:N0}, tx+{3:N0}），保持在线",
                                    online.Mac, online.IP, rxDelta, txDelta);
                                continue; // 跳过离线处理
                            }
                        }
                        // IP 不在 conntrack 中 → 确实无流量，继续离线处理
                    }

                    // ── 二次校验：无 conntrack 流量时检查 DHCP 租约 ──
                    if (!online.Mac.IsNullOrEmpty())
                    {
                        try
                        {
                            var lease = DhcpLease.Find(DhcpLease._.Mac == online.Mac & DhcpLease._.ExpiryTime > now);
                            if (lease != null)
                            {
                                // 租约未过期 → 设备可能仍在线（仅刷新 LastSeen 保持在线）
                                online.LastSeen = now;
                                online.Save();
                                keptOnline++;
                                XTrace.WriteLine("  ◇ {0} ({1}) → DHCP 租约有效（到期 {2}），保持在线",
                                    online.Mac, online.IP, lease.ExpiryTime);
                                continue; // 跳过离线处理
                            }
                        }
                        catch (Exception ex)
                        {
                            XTrace.WriteLine("DeviceHistoryTracker 检查 DHCP 租约异常: {0}", ex.Message);
                        }
                    }

                    // ── 无流量增量且无有效租约 → 确认离线 ──
                    // 计算本次在线时长（FirstSeen → LastSeen）
                    var duration = online.FirstSeen.Year > 2000
                        ? (Int32)(online.LastSeen - online.FirstSeen).TotalSeconds
                        : 0;
                    if (duration < 0) duration = 0;

                    // 写入 Offline 事件到 DeviceHistory
                    var history = new DeviceHistory
                    {
                        DeviceId = online.DeviceId > 0 ? online.DeviceId : 0,
                        Mac = online.Mac,
                        IP = online.IP,
                        Action = "Offline",
                        Duration = duration,
                        HostName = online.HostName,
                        Interface = online.Interface,
                        Time = now
                    };
                    history.Insert();

                    // 更新 Device 离线状态
                    if (online.DeviceId > 0)
                    {
                        var device = Device.FindById(online.DeviceId);
                        if (device != null)
                        {
                            device.Online = false;
                            device.LastOnline = now;
                            device.Save();
                        }
                    }
                    else if (!online.Mac.IsNullOrEmpty())
                    {
                        var device = Device.FindByMac(online.Mac);
                        if (device != null)
                        {
                            device.Online = false;
                            device.LastOnline = now;
                            device.Save();

                            // 回写 DeviceId 供后续关联
                            online.DeviceId = device.Id;
                        }
                    }

                    // 删除过期 DeviceOnline 记录
                    online.Delete();

                    XTrace.WriteLine("  ✓ {0} ({1}) → 离线，在线时长 {2} 秒", online.Mac, online.IP, duration);
                }
                catch (Exception ex)
                {
                    XTrace.WriteLine("DeviceHistoryTracker.CheckOfflineByTimeout 处理 {0} 异常: {1}", online.Mac, ex);
                }
            }

            if (keptOnline > 0)
                XTrace.WriteLine("DeviceHistoryTracker.CheckOfflineByTimeout: {0} 个因有数据包流量保持在线", keptOnline);
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }
    }

    private void RecordEvent(DeviceOnline online, String action, String? oldValue, DateTime now)
    {
        try
        {
            var history = new DeviceHistory
            {
                DeviceId = online.DeviceId > 0 ? online.DeviceId : 0,
                Mac = online.Mac,
                IP = online.IP,
                Action = action,
                HostName = online.HostName,
                Interface = online.Interface,
                Time = now
            };

            if (action == "IpChanged")
                history.OldIP = oldValue;

            history.Insert();
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }
    }

    private void RecordOfflineIfNeeded(String mac, String ip, String? iface, DateTime now)
    {
        try
        {
            var duration = 0;

            // 查找此 MAC 的最后一次 Online 记录计算在线时长
            var list = DeviceHistory.FindAll(
                DeviceHistory._.Mac == mac & DeviceHistory._.Action == "Online",
                null, null, 0, 1);
            var lastOnline = list.FirstOrDefault();
            if (lastOnline != null)
                duration = (Int32)(now - lastOnline.Time).TotalSeconds;

            var history = new DeviceHistory
            {
                Mac = mac,
                IP = ip,
                Action = "Offline",
                Interface = iface,
                Duration = duration,
                Time = now
            };

            // 尝试关联 DeviceId
            var device = Device.FindByMac(mac);
            if (device != null)
                history.DeviceId = device.Id;

            history.Insert();

            // 更新 Device 离线状态
            if (device != null)
            {
                device.Online = false;
                device.LastOnline = now;
                device.Save();
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }
    }

    private void RecordOfflineByIp(String ip, DeviceSnapshot snapshot, DateTime now)
    {
        try
        {
            var duration = (Int32)(now - snapshot.LastSeen).TotalSeconds;

            var history = new DeviceHistory
            {
                DeviceId = snapshot.DeviceId,
                Mac = snapshot.Mac,
                IP = ip,
                Action = "Offline",
                Duration = duration > 0 ? duration : 0,
                Time = now
            };

            history.Insert();

            // 更新 Device 离线状态
            if (snapshot.DeviceId > 0)
            {
                var device = Device.FindById(snapshot.DeviceId);
                if (device != null)
                {
                    device.Online = false;
                    device.LastOnline = now;
                    device.Save();
                }
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }
    }

    private void UpdateDeviceOnline(DeviceOnline online, DateTime now)
    {
        try
        {
            Device? device = null;

            if (online.DeviceId > 0)
                device = Device.FindById(online.DeviceId);

            if (device == null && !online.Mac.IsNullOrEmpty())
                device = Device.FindByMac(online.Mac);

            var isNewDevice = false;

            if (device == null)
            {
                // 创建新设备记录
                device = new Device
                {
                    Name = online.HostName ?? online.Mac ?? online.IP,
                    HostName = online.HostName,
                    Mac = online.Mac,
                    IP = online.IP,
                    Kind = DeviceKinds.其它,
                    Enable = true
                };

                // 根据 MAC 前缀自动识别厂商
                if (!online.Mac.IsNullOrEmpty())
                    _ouiLookup.TrySetVendor(online.Mac, device);

                device.Insert();
                isNewDevice = true;
            }

            // 更新在线状态
            device.Online = true;
            device.LastOnline = now;

            // 更新 IP 规则：仅在首次创建 Device 时设置 IP。
            // DeviceOnline 实时 IP 映射在 MergeDeviceOnline 中合并展示。
            //
            // Device 记录用于持久标识（+ 分组/别名/管控策略），其 IP 是"已知身份"而非实时状态。
            // 同 MAC 多 IP 场景（中继器/AP桥接）：ARP 表中同一 MAC 对应多个 IP，
            // 轮循覆盖 Device.IP 会导致 IP 不断跳变，用户找不到目标设备。
            // 保留首次创建的 IP，用户可在页面手动修正。
            if (isNewDevice)
                device.IP = online.IP;
            if (device.Logins == 0)
                device.Logins = 1;
            else
                device.Logins++;

            if (device.Name.IsNullOrEmpty() || device.Name == device.Mac)
                device.Name = online.HostName ?? online.IP ?? device.Name;

            // 同步主机名：DeviceOnline 有值且 Device 为空时回写
            if (!online.HostName.IsNullOrEmpty() && device.HostName.IsNullOrEmpty())
                device.HostName = online.HostName;

            // 先尝试用 Save 持久化（Insert/Update）
            device.Save();

            // 再用 SQL 直接 UPDATE 确保数据库层面生效
            // XCode 实体缓存的脏跟踪在某些场景下不可靠（Online 字段不持久化），
            // 双重写入确保在线状态准确
            try
            {
                var dal = Device.Meta.Session.Dal;
                dal.Execute($"UPDATE Device SET Online=1 WHERE Id={device.Id}");
            }
            catch (Exception ex)
            {
                XTrace.WriteLine("[DeviceHistoryTracker] SQL 回退失败: {0}", ex);
            }

            device.Save();

            // 回写 DeviceId 到 DeviceOnline
            if (online.DeviceId != device.Id)
            {
                online.DeviceId = device.Id;
                online.Save();
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }
    }

    private class DeviceSnapshot
    {
        public String? Mac { get; set; }
        public Boolean IsOnline { get; set; }
        public Int32 DeviceId { get; set; }
        public DateTime LastSeen { get; set; }
    }
}
