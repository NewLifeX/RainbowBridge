using Rainbow.Entity;
using XCode;
using Xunit;

namespace XUnitTest.Rainbow.Entity;

/// <summary>终端设备实体测试。测试结束后自动清理插入的数据，避免污染开发数据库。</summary>
public class DeviceTests : IDisposable
{
    private readonly List<Device> _inserted = [];

    [Fact(DisplayName = "Device_Insert")]
    public void Insert()
    {
        var d = new Device { Mac = "AA:BB:" + DateTime.Now.Millisecond.ToString("X4"), IP = "192.168.1.1", HostName = "test", Name = "测试", Enable = true };
        Assert.True(d.Insert() > 0);

        // 记录以便清理
        _inserted.Add(d);
    }

    [Theory(DisplayName = "IP2Int_转换测试")]
    [InlineData("10.0.0.9", 167772169)]
    [InlineData("10.0.0.10", 167772170)]
    [InlineData("192.168.1.1", 3232235777)]
    [InlineData("0.0.0.0", 0)]
    [InlineData("255.255.255.255", 4294967295)]
    [InlineData(null, 0)]
    [InlineData("", 0)]
    [InlineData("::1", 0)]
    [InlineData("fe80::1", 0)]
    public void IP2Int_Conversion(String? ip, Int64 expected)
    {
        var d = new Device { Mac = "BB:CC:" + DateTime.Now.Millisecond.ToString("X4"), IP = ip };
        // 触发 Valid 自动计算 IP2Int
        d.Valid(DataMethod.Insert);

        Assert.Equal(expected, d.IP2Int);
    }

    [Fact(DisplayName = "IP2Int_IP变更自动更新")]
    public void IP2Int_AutoUpdate()
    {
        var d = new Device { Mac = "CC:DD:" + DateTime.Now.Millisecond.ToString("X4"), IP = "10.0.0.1" };
        d.Valid(DataMethod.Insert);
        Assert.Equal(167772161, d.IP2Int);

        // 修改IP，IP2Int 应自动更新
        d.IP = "192.168.1.100";
        d.Valid(DataMethod.Update);
        Assert.Equal(3232235876, d.IP2Int);

        // 改为IPv6，IP2Int 应变为 0
        d.IP = "::1";
        d.Valid(DataMethod.Update);
        Assert.Equal(0, d.IP2Int);
    }

    public void Dispose()
    {
        foreach (var entity in _inserted)
        {
            try { entity.Delete(); }
            catch { /* 忽略清理错误 */ }
        }
        _inserted.Clear();
    }
}
