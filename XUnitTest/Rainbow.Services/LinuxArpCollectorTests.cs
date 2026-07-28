using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

/// <summary>LinuxArpCollector 单元测试。验证 /proc/net/arp 解析逻辑的正确性</summary>
public class LinuxArpCollectorTests
{
    private readonly LinuxArpCollector _collector = new();

    // ── 基础解析 ──

    [Fact]
    [DisplayName("LinuxARP_解析正常条目_返回有效条目")]
    public void Parse_NormalEntry_ReturnsEntry()
    {
        var lines = new[]
        {
            "IP address       HW type     Flags       HW address            Mask     Device",
            "10.0.0.246       0x1         0x2         5a:ea:1f:03:e0:7d     *        enp2s0",
        };

        var result = _collector.ParseArpContent(lines);

        Assert.Single(result);
        var entry = result[0];
        Assert.Equal("10.0.0.246", entry.Ip);
        Assert.Equal("5A:EA:1F:03:E0:7D", entry.Mac);
        Assert.Equal("enp2s0", entry.Interface);
        Assert.False(entry.IsStatic);
    }

    [Fact]
    [DisplayName("LinuxARP_解析多条条目_返回全部有效条目")]
    public void Parse_MultipleEntries_ReturnsAll()
    {
        var lines = new[]
        {
            "IP address       HW type     Flags       HW address            Mask     Device",
            "10.0.0.104       0x1         0x2         14:d8:81:61:69:f9     *        enp2s0",
            "10.0.0.127       0x1         0x2         94:ec:13:62:08:5a     *        enp2s0",
            "10.0.0.240       0x1         0x2         80:8f:97:a3:82:e0     *        enp2s0",
            "10.0.0.246       0x1         0x2         5a:ea:1f:03:e0:7d     *        enp2s0",
        };

        var result = _collector.ParseArpContent(lines);

        Assert.Equal(4, result.Count);
        Assert.Contains(result, e => e.Ip == "10.0.0.246" && e.Mac == "5A:EA:1F:03:E0:7D");
    }

    // ── 跳过规则 ──

    [Fact]
    [DisplayName("LinuxARP_Incomplete条目_flags0x0_跳过")]
    public void Parse_IncompleteEntry_Skipped()
    {
        var lines = new[]
        {
            "IP address       HW type     Flags       HW address            Mask     Device",
            "10.0.0.128       0x1         0x0         00:00:00:00:00:00     *        enp2s0",
            "10.0.0.104       0x1         0x2         14:d8:81:61:69:f9     *        enp2s0",
        };

        var result = _collector.ParseArpContent(lines);

        Assert.Single(result);
        Assert.Equal("10.0.0.104", result[0].Ip);
    }

    [Fact]
    [DisplayName("LinuxARP_广播MAC_000000000000_跳过")]
    public void Parse_BroadcastMac_Skipped()
    {
        var lines = new[]
        {
            "IP address       HW type     Flags       HW address            Mask     Device",
            "10.0.0.1         0x1         0x2         00:00:00:00:00:00     *        enp2s0",
        };

        var result = _collector.ParseArpContent(lines);

        Assert.Empty(result);
    }

    [Fact]
    [DisplayName("LinuxARP_空行和标题行_跳过")]
    public void Parse_EmptyAndHeaderLines_Skipped()
    {
        var lines = new[]
        {
            "IP address       HW type     Flags       HW address            Mask     Device",
            "",
            "   ",
            "10.0.0.104       0x1         0x2         14:d8:81:61:69:f9     *        enp2s0",
        };

        var result = _collector.ParseArpContent(lines);

        Assert.Single(result);
    }

    [Fact]
    [DisplayName("LinuxARP_链路本地地址_169254_跳过")]
    public void Parse_LinkLocal_Skipped()
    {
        var lines = new[]
        {
            "IP address       HW type     Flags       HW address            Mask     Device",
            "169.254.1.1      0x1         0x2         14:d8:81:61:69:f9     *        enp2s0",
            "10.0.0.104       0x1         0x2         14:d8:81:61:69:f9     *        enp2s0",
        };

        var result = _collector.ParseArpContent(lines);

        Assert.Single(result);
        Assert.Equal("10.0.0.104", result[0].Ip);
    }

    // ── 特殊场景 ──

    [Fact]
    [DisplayName("LinuxARP_静态ARP_flags0x6_标记IsStatic")]
    public void Parse_StaticArp_MarksIsStatic()
    {
        var lines = new[]
        {
            "IP address       HW type     Flags       HW address            Mask     Device",
            "192.168.1.1      0x1         0x6         00:11:22:33:44:55     *        eth0",
        };

        var result = _collector.ParseArpContent(lines);

        Assert.Single(result);
        Assert.True(result[0].IsStatic);
    }

    [Fact]
    [DisplayName("LinuxARP_同MAC多IP_各自独立条目")]
    public void Parse_SameMacMultipleIps_AllReturned()
    {
        // 模拟小米中继器场景：多个设备通过同一个中继器上网，均显示中继器的 MAC
        var lines = new[]
        {
            "IP address       HW type     Flags       HW address            Mask     Device",
            "10.0.0.137       0x1         0x2         5a:ea:1f:03:e0:7d     *        enp2s0",
            "10.0.0.149       0x1         0x2         5a:ea:1f:03:e0:7d     *        enp2s0",
            "10.0.0.184       0x1         0x2         5a:ea:1f:03:e0:7d     *        enp2s0",
            "10.0.0.246       0x1         0x2         5a:ea:1f:03:e0:7d     *        enp2s0",
        };

        var result = _collector.ParseArpContent(lines);

        Assert.Equal(4, result.Count);
        Assert.All(result, e => Assert.Equal("5A:EA:1F:03:E0:7D", e.Mac));
        Assert.Contains(result, e => e.Ip == "10.0.0.246");
    }

    [Fact]
    [DisplayName("LinuxARP_行数不足6列_跳过无效行")]
    public void Parse_TooFewColumns_Skipped()
    {
        var lines = new[]
        {
            "IP address       HW type     Flags       HW address            Mask     Device",
            "10.0.0.1       0x1         0x2         00:11:22:33:44:55",  // 缺少 Mask 和 Device
            "10.0.0.104       0x1         0x2         14:d8:81:61:69:f9     *        enp2s0",
        };

        var result = _collector.ParseArpContent(lines);

        Assert.Single(result);
        Assert.Equal("10.0.0.104", result[0].Ip);
    }

    [Fact]
    [DisplayName("LinuxARP_MAC转大写_确保一致性")]
    public void Parse_MacToUpper_Consistent()
    {
        var lines = new[]
        {
            "IP address       HW type     Flags       HW address            Mask     Device",
            "10.0.0.104       0x1         0x2         14:d8:81:61:69:f9     *        enp2s0",
        };

        var result = _collector.ParseArpContent(lines);

        Assert.Single(result);
        // 预期全大写，冒号分隔
        Assert.Equal("14:D8:81:61:69:F9", result[0].Mac);
        Assert.DoesNotContain(result[0].Mac, c => c >= 'a' && c <= 'f');
    }

    [Fact]
    [DisplayName("LinuxARP_空数组_返回空列表")]
    public void Parse_EmptyArray_ReturnsEmpty()
    {
        var result = _collector.ParseArpContent([]);
        Assert.Empty(result);
    }

    [Fact]
    [DisplayName("LinuxARP_仅标题行_返回空列表")]
    public void Parse_OnlyHeader_ReturnsEmpty()
    {
        var lines = new[]
        {
            "IP address       HW type     Flags       HW address            Mask     Device",
        };
        var result = _collector.ParseArpContent(lines);
        Assert.Empty(result);
    }

    // ── 模拟真实 arp -a 场景 ──

    [Fact]
    [DisplayName("LinuxARP_模拟用户ARP数据_混合完整与不完整条目")]
    public void Parse_MixedCompleteAndIncomplete_FromUserData()
    {
        // 根据用户提供的 arp -a 输出，模拟 /proc/net/arp 内容
        // 包含 enp1s0（全部 incomplete）和 enp2s0（混合）的条目
        var lines = new[]
        {
            "IP address       HW type     Flags       HW address            Mask     Device",
            // ── enp1s0：全部 incomplete（flags=0x0）─
            "192.168.1.54     0x1         0x0         00:00:00:00:00:00     *        enp1s0",
            "192.168.1.9      0x1         0x0         00:00:00:00:00:00     *        enp1s0",
            "192.168.1.250    0x1         0x0         00:00:00:00:00:00     *        enp1s0",
            "192.168.1.1      0x1         0x0         00:00:00:00:00:00     *        enp1s0",
            // ── enp2s0：完整条目（flags=0x2）─
            "10.0.0.104       0x1         0x2         14:d8:81:61:69:f9     *        enp2s0",
            "10.0.0.127       0x1         0x2         94:ec:13:62:08:5a     *        enp2s0",
            "10.0.0.240       0x1         0x2         80:8f:97:a3:82:e0     *        enp2s0",
            "10.0.0.101       0x1         0x2         8c:d0:b2:13:7a:57     *        enp2s0",
            "10.0.0.154       0x1         0x2         1c:ea:ac:c1:49:f9     *        enp2s0",
            "10.0.0.117       0x1         0x2         58:ea:1f:58:ca:b7     *        enp2s0",
            "10.0.0.253       0x1         0x2         94:ec:13:b7:a9:3f     *        enp2s0",
            "10.0.0.110       0x1         0x2         94:8c:d7:16:81:4c     *        enp2s0",
            "10.0.0.5         0x1         0x2         90:fb:5d:75:f6:3b     *        enp2s0",
            // ★ 目标设备：10.0.0.246，与新风机共享中继器 MAC
            "10.0.0.246       0x1         0x2         5a:ea:1f:03:e0:7d     *        enp2s0",
            "10.0.0.107       0x1         0x2         9c:9d:07:04:cb:2a     *        enp2s0",
            "10.0.0.160       0x1         0x2         ac:8c:46:ef:2b:cb     *        enp2s0",
            "10.0.0.194       0x1         0x2         50:a1:32:19:e4:1f     *        enp2s0",
            "10.0.0.236       0x1         0x2         50:4f:3b:12:08:00     *        enp2s0",
            "10.0.0.14        0x1         0x2         6c:06:d6:89:96:19     *        enp2s0",
            // ── enp2s0：incomplete 条目（flags=0x0）─
            "10.0.0.128       0x1         0x0         00:00:00:00:00:00     *        enp2s0",
            "10.0.0.220       0x1         0x0         00:00:00:00:00:00     *        enp2s0",
            "10.0.0.248       0x1         0x0         00:00:00:00:00:00     *        enp2s0",
            "10.0.0.213       0x1         0x0         00:00:00:00:00:00     *        enp2s0",
            "10.0.0.9         0x1         0x0         00:00:00:00:00:00     *        enp2s0",
            // ── enp2s0：更多完整条目，含同 MAC 的多 IP ─
            "10.0.0.137       0x1         0x2         5a:ea:1f:03:e0:7d     *        enp2s0",
            "10.0.0.149       0x1         0x2         5a:ea:1f:03:e0:7d     *        enp2s0",
            "10.0.0.184       0x1         0x2         5a:ea:1f:03:e0:7d     *        enp2s0",
            "10.0.0.122       0x1         0x2         cc:da:20:63:25:79     *        enp2s0",
            "10.0.0.130       0x1         0x2         e0:ca:3c:d0:4f:fb     *        enp2s0",
            "10.0.0.7         0x1         0x2         70:af:6a:78:45:0b     *        enp2s0",
            "10.0.0.26        0x1         0x2         00:22:7a:9a:0a:0d     *        enp2s0",
            "10.0.0.3         0x1         0x2         d4:5d:64:b3:d9:5f     *        enp2s0",
            "10.0.0.25        0x1         0x2         b8:27:eb:a0:1d:23     *        enp2s0",
            "10.0.0.42        0x1         0x2         e0:bb:9e:b6:58:83     *        enp2s0",
        };

        var result = _collector.ParseArpContent(lines);

        // 预期：enp1s0 的 4 个 incomplete 都跳过，enp2s0 的 5 个 incomplete 都跳过
        // 只保留 enp2s0 的完整条目
        var expectedIps = new[]
        {
            "10.0.0.104", "10.0.0.127", "10.0.0.240", "10.0.0.101", "10.0.0.154",
            "10.0.0.117", "10.0.0.253", "10.0.0.110", "10.0.0.5",
            "10.0.0.246",  // ★ 关键验证点
            "10.0.0.107", "10.0.0.160", "10.0.0.194", "10.0.0.236", "10.0.0.14",
            "10.0.0.137", "10.0.0.149", "10.0.0.184",
            "10.0.0.122", "10.0.0.130", "10.0.0.7", "10.0.0.26",
            "10.0.0.3", "10.0.0.25", "10.0.0.42",
        };

        Assert.Equal(expectedIps.Length, result.Count);
        Assert.Contains(result, e => e.Ip == "10.0.0.246" && e.Mac == "5A:EA:1F:03:E0:7D" && e.Interface == "enp2s0");

        // 验证所有 incomplete 条目都被跳过
        Assert.DoesNotContain(result, e => e.Ip == "10.0.0.128");
        Assert.DoesNotContain(result, e => e.Ip == "10.0.0.220");
        Assert.DoesNotContain(result, e => e.Ip == "10.0.0.248");
        Assert.DoesNotContain(result, e => e.Ip == "10.0.0.213");
        Assert.DoesNotContain(result, e => e.Ip == "10.0.0.9");
        Assert.DoesNotContain(result, e => e.Ip.StartsWith("192.168."));

        // 验证同 MAC 的多 IP 全部出现（4 个 IP 共享 5A:EA:1F:03:E0:7D）
        var sameMacEntries = result.Where(e => e.Mac == "5A:EA:1F:03:E0:7D").ToList();
        Assert.Equal(4, sameMacEntries.Count);
        Assert.Contains(sameMacEntries, e => e.Ip == "10.0.0.246");
        Assert.Contains(sameMacEntries, e => e.Ip == "10.0.0.137");
        Assert.Contains(sameMacEntries, e => e.Ip == "10.0.0.149");
        Assert.Contains(sameMacEntries, e => e.Ip == "10.0.0.184");
    }
}
