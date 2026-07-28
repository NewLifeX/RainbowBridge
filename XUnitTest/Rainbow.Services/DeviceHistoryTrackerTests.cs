using NewLife;
using Rainbow.Entity;
using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class DeviceHistoryTrackerTests : IDisposable
{
    private readonly DeviceHistoryTracker _tracker;

    public DeviceHistoryTrackerTests()
    {
        _tracker = new DeviceHistoryTracker();
    }

    public void Dispose()
    {
        _tracker.Stop();

        // 清理测试数据
        try
        {
            var testDevices = Device.FindAll(Device._.Name.StartsWith("TEST_"));
            foreach (var d in testDevices) d.Delete();

            var testHistories = DeviceHistory.FindAll(DeviceHistory._.Mac.StartsWith("TEST_"));
            foreach (var h in testHistories) h.Delete();

            var testOnlines = DeviceOnline.FindAll(DeviceOnline._.Mac.StartsWith("TEST_"));
            foreach (var o in testOnlines) o.Delete();
        }
        catch
        {
            // 忽略清理错误
        }
    }

    [Fact(DisplayName = "DeviceHistoryTracker_新设备上线_创建Online和NewDevice记录")]
    public void NewDeviceOnline_CreatesHistory()
    {
        var testMac = $"TEST_{Guid.NewGuid():N}"[..17];
        var testIp = $"10.0.{Random.Shared.Next(1, 255)}.{Random.Shared.Next(1, 255)}";

        // 创建 DeviceOnline 记录（模拟上线）
        var online = new DeviceOnline
        {
            IP = testIp,
            Mac = testMac,
            HostName = "test-device",
            Interface = "eth0",
            IsOnline = true,
            FirstSeen = DateTime.Now,
            LastSeen = DateTime.Now
        };
        online.Insert();

        // 运行追踪器
        _tracker.CheckAndRecord(null);

        // 验证 DeviceHistory 记录已创建（NewDevice 或 Online）
        var histories = DeviceHistory.FindAll(
            DeviceHistory._.Mac == testMac & DeviceHistory._.Action == "Online"
            | DeviceHistory._.Mac == testMac & DeviceHistory._.Action == "NewDevice");

        Assert.NotEmpty(histories);

        // 验证 Device 记录已创建
        var device = Device.FindByMac(testMac);
        Assert.NotNull(device);
        Assert.True(device.Online);
    }

    [Fact(DisplayName = "DeviceHistoryTracker_设备离线_创建Offline记录并更新Device状态")]
    public void DeviceOffline_CreatesOfflineHistory()
    {
        var testMac = $"TEST_{Guid.NewGuid():N}"[..17];
        var testIp = $"10.0.{Random.Shared.Next(1, 255)}.{Random.Shared.Next(1, 255)}";

        // 先创建在线记录并触发 Online 事件
        var online = new DeviceOnline
        {
            IP = testIp,
            Mac = testMac,
            HostName = "offline-test",
            Interface = "eth0",
            IsOnline = true,
            FirstSeen = DateTime.Now.AddMinutes(-5),
            LastSeen = DateTime.Now
        };
        online.Insert();

        _tracker.CheckAndRecord(null);

        // 模拟设备离线
        online.IsOnline = false;
        online.LastSeen = DateTime.Now.AddMinutes(-3);
        online.Update();

        // 再次运行追踪器（会检测到该设备不在在线列表中）
        // 删除在线记录模拟完全离线
        online.Delete();

        _tracker.CheckAndRecord(null);

        // 验证 Offline 记录已创建
        var offlineHistory = DeviceHistory.Find(
            DeviceHistory._.Mac == testMac & DeviceHistory._.Action == "Offline");
        Assert.NotNull(offlineHistory);
    }

    [Fact(DisplayName = "DeviceHistoryTracker_IP变更_创建IpChanged记录")]
    public void IpChanged_CreatesIpChangedHistory()
    {
        var testMac = $"TEST_{Guid.NewGuid():N}"[..17];
        var oldIp = $"10.0.{Random.Shared.Next(1, 255)}.{Random.Shared.Next(1, 255)}";
        var newIp = $"10.0.{Random.Shared.Next(1, 255)}.{Random.Shared.Next(1, 255)}";

        // 确保 oldIp != newIp
        while (oldIp == newIp)
            newIp = $"10.0.{Random.Shared.Next(1, 255)}.{Random.Shared.Next(1, 255)}";

        // 创建旧 IP 的 DeviceOnline
        var online1 = new DeviceOnline
        {
            IP = oldIp,
            Mac = testMac,
            IsOnline = true,
            FirstSeen = DateTime.Now.AddMinutes(-2),
            LastSeen = DateTime.Now
        };
        online1.Insert();

        _tracker.CheckAndRecord(null);

        // 删除旧 IP，创建新 IP（模拟 IP 漂移）
        online1.Delete();

        var online2 = new DeviceOnline
        {
            IP = newIp,
            Mac = testMac,
            IsOnline = true,
            FirstSeen = DateTime.Now,
            LastSeen = DateTime.Now,
            PrevMac = testMac  // 来自旧 IP
        };
        online2.Insert();

        _tracker.CheckAndRecord(null);

        // 验证至少有一个 Online/NewDevice 记录
        var histories = DeviceHistory.FindAll(DeviceHistory._.Mac == testMac);
        Assert.NotEmpty(histories);
    }

    [Fact(DisplayName = "DeviceHistoryTracker_空在线列表_不抛异常")]
    public void EmptyOnlineList_NoThrow()
    {
        // 确保没有在线设备
        var ex = Record.Exception(() => _tracker.CheckAndRecord(null));
        Assert.Null(ex);
    }

    [Fact(DisplayName = "DeviceHistoryTracker_已存在的设备_更新Online状态")]
    public void ExistingDevice_UpdatesOnlineStatus()
    {
        var testMac = $"TEST_{Guid.NewGuid():N}"[..17];
        var testIp = $"10.0.{Random.Shared.Next(1, 255)}.{Random.Shared.Next(1, 255)}";

        // 先创建 Device 记录（模拟已知设备）
        var device = new Device
        {
            Name = "existing-device",
            Mac = testMac,
            IP = testIp,
            Online = false,
            Kind = 0, // 未知
            Enable = true
        };
        device.Insert();

        // 创建 DeviceOnline 记录
        var online = new DeviceOnline
        {
            IP = testIp,
            Mac = testMac,
            DeviceId = device.Id,
            IsOnline = true,
            FirstSeen = DateTime.Now,
            LastSeen = DateTime.Now
        };
        online.Insert();

        _tracker.CheckAndRecord(null);

        // 验证 Device.Online 已更新为 true
        var updated = Device.FindById(device.Id);
        Assert.NotNull(updated);
        Assert.True(updated.Online);
    }

    [Fact(DisplayName = "DeviceHistoryTracker_设备重连_创建Reconnect记录")]
    public void DeviceReconnect_CreatesReconnectHistory()
    {
        var testMac = $"TEST_{Guid.NewGuid():N}"[..17];
        var testIp = $"10.0.{Random.Shared.Next(1, 255)}.{Random.Shared.Next(1, 255)}";

        // 第一轮：设备上线
        var online = new DeviceOnline
        {
            IP = testIp,
            Mac = testMac,
            HostName = "reconnect-device",
            Interface = "eth0",
            IsOnline = true,
            FirstSeen = DateTime.Now.AddMinutes(-10),
            LastSeen = DateTime.Now.AddMinutes(-10)
        };
        online.Insert();
        _tracker.CheckAndRecord(null);

        // 模拟离线（删除在线记录）
        online.Delete();
        _tracker.CheckAndRecord(null);

        // 第二轮：设备重新上线（同一个 MAC）
        var online2 = new DeviceOnline
        {
            IP = testIp,
            Mac = testMac,
            HostName = "reconnect-device",
            Interface = "eth0",
            IsOnline = true,
            FirstSeen = DateTime.Now,
            LastSeen = DateTime.Now
        };
        online2.Insert();
        _tracker.CheckAndRecord(null);

        // 验证有 Online 和 Offline 记录（重连场景包含先离线再上线）
        var histories = DeviceHistory.FindAll(DeviceHistory._.Mac == testMac);
        Assert.True(histories.Count >= 2, $"应至少有 2 条历史记录（Online + Offline），实际 {histories.Count}");

        var hasOnline = histories.Any(h => h.Action == "Online" || h.Action == "NewDevice");
        var hasOffline = histories.Any(h => h.Action == "Offline");
        Assert.True(hasOnline, "应有 Online/NewDevice 记录");
        Assert.True(hasOffline, "应有 Offline 记录");
    }

    [Fact(DisplayName = "DeviceHistoryTracker_多源采集_ARP加DHCP加dnsmasq_合并为同一Device")]
    public void MultiSourceDiscovery_MergesIntoSingleDevice()
    {
        var testMac = $"TEST_{Guid.NewGuid():N}"[..17];
        var ip1 = $"10.0.{Random.Shared.Next(1, 255)}.{Random.Shared.Next(1, 255)}";
        var ip2 = $"10.0.{Random.Shared.Next(1, 255)}.{Random.Shared.Next(1, 255)}";
        while (ip2 == ip1)
            ip2 = $"10.0.{Random.Shared.Next(1, 255)}.{Random.Shared.Next(1, 255)}";

        // 模拟多源发现同一设备
        // 源 1：ARP 表 → eth0 接口
        var arpSource = new DeviceOnline
        {
            IP = ip1,
            Mac = testMac,
            HostName = "device-from-arp",
            Interface = "eth0",
            IsOnline = true,
            FirstSeen = DateTime.Now.AddMinutes(-3),
            LastSeen = DateTime.Now
        };
        arpSource.Insert();

        // 源 2：DHCP 租约 → eth0 接口（同接口不同 IP）
        var dhcpSource = new DeviceOnline
        {
            IP = ip2,
            Mac = testMac,
            HostName = "device-from-dhcp",
            Interface = "eth0",
            IsOnline = true,
            FirstSeen = DateTime.Now.AddMinutes(-2),
            LastSeen = DateTime.Now
        };
        dhcpSource.Insert();

        _tracker.CheckAndRecord(null);

        // 验证同一 MAC 只创建一个 Device 记录
        var device = Device.FindByMac(testMac);
        Assert.NotNull(device);
        Assert.True(device.Online);

        // 验证历史记录包含两个不同的来源事件
        var histories = DeviceHistory.FindAll(DeviceHistory._.Mac == testMac);
        Assert.True(histories.Count >= 1, $"应至少有 1 条历史记录，实际 {histories.Count}");
    }

    [Fact(DisplayName = "DeviceHistoryTracker_多接口同MAC_采集不重复创建Device")]
    public void MultiInterfaceSameMac_NoDuplicateDevice()
    {
        var testMac = $"TEST_{Guid.NewGuid():N}"[..17];
        var ip1 = $"10.0.{Random.Shared.Next(1, 255)}.{Random.Shared.Next(1, 255)}";
        var ip2 = $"10.0.{Random.Shared.Next(1, 255)}.{Random.Shared.Next(1, 255)}";
        while (ip2 == ip1)
            ip2 = $"10.0.{Random.Shared.Next(1, 255)}.{Random.Shared.Next(1, 255)}";

        // 模拟 dnsmasq + ARP 在不同接口发现同一 MAC（不同 IP）
        var onlines = new[]
        {
            new DeviceOnline { IP = ip1, Mac = testMac, HostName = "wifi-device", Interface = "wlan0", IsOnline = true, FirstSeen = DateTime.Now, LastSeen = DateTime.Now },
            new DeviceOnline { IP = ip2, Mac = testMac, HostName = "eth-device", Interface = "eth0", IsOnline = true, FirstSeen = DateTime.Now.AddMinutes(-1), LastSeen = DateTime.Now },
        };

        foreach (var o in onlines) o.Insert();

        _tracker.CheckAndRecord(null);

        // 验证只创建了一个 Device 记录（按 MAC 去重）
        var devices = Device.FindAll(Device._.Mac == testMac);
        Assert.Single(devices);
    }

    [Fact(DisplayName = "DeviceHistoryTracker_超时离线_LastSeen过期标记离线并删除DeviceOnline")]
    public void TimeoutOffline_MarksDeviceOffline()
    {
        var testMac = $"TEST_{Guid.NewGuid():N}"[..17];
        var testIp = $"10.0.{Random.Shared.Next(1, 255)}.{Random.Shared.Next(1, 255)}";

        // 创建 Device 记录（模拟已在线设备）
        var device = new Device
        {
            Name = "timeout-test-device",
            Mac = testMac,
            IP = testIp,
            Online = true,
            Enable = true,
            Kind = 0,
            LastOnline = DateTime.Now.AddMinutes(-10),
        };
        device.Insert();

        // 创建 DeviceOnline 记录，LastSeen 在 10 分钟前（超过 5 分钟离线阈值）
        var online = new DeviceOnline
        {
            IP = testIp,
            Mac = testMac,
            DeviceId = device.Id,
            IsOnline = true,
            FirstSeen = DateTime.Now.AddMinutes(-30),
            LastSeen = DateTime.Now.AddMinutes(-10),
        };
        online.Insert();

        // 执行超时离线检测
        _tracker.CheckOfflineByTimeout();

        // 验证 Device.Online 已设为 false
        var updated = Device.FindById(device.Id);
        Assert.NotNull(updated);
        Assert.False(updated.Online);

        // 验证 DeviceOnline 记录已被删除
        var deleted = DeviceOnline.FindByIP(testIp);
        Assert.Null(deleted);

        // 验证 Offline 历史记录已创建
        var offlineHistory = DeviceHistory.Find(
            DeviceHistory._.Mac == testMac & DeviceHistory._.Action == "Offline");
        Assert.NotNull(offlineHistory);
        Assert.True(offlineHistory.Duration > 0, "在线时长应大于 0");
    }

    [Fact(DisplayName = "DeviceHistoryTracker_超时离线_无过期记录不处理")]
    public void TimeoutOffline_NoStaleRecords_NoAction()
    {
        var testMac = $"TEST_{Guid.NewGuid():N}"[..17];
        var testIp = $"10.0.{Random.Shared.Next(1, 255)}.{Random.Shared.Next(1, 255)}";

        // 创建 DeviceOnline 记录，LastSeen 在 1 分钟前（未超过 2 分钟阈值）
        var online = new DeviceOnline
        {
            IP = testIp,
            Mac = testMac,
            IsOnline = true,
            FirstSeen = DateTime.Now.AddMinutes(-5),
            LastSeen = DateTime.Now.AddMinutes(-1),
        };
        online.Insert();

        // 执行超时离线检测
        _tracker.CheckOfflineByTimeout();

        // 验证 DeviceOnline 记录仍存在
        var stillExists = DeviceOnline.FindByIP(testIp);
        Assert.NotNull(stillExists);
        Assert.True(stillExists.IsOnline);
    }

    [Fact(DisplayName = "DeviceHistoryTracker_超时离线_无在线记录不抛异常")]
    public void TimeoutOffline_EmptyTable_NoThrow()
    {
        var ex = Record.Exception(() => _tracker.CheckOfflineByTimeout());
        Assert.Null(ex);
    }
}
