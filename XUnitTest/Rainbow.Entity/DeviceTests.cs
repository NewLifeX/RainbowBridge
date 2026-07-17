using Rainbow.Entity;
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
