using Rainbow.Entity;
using Xunit;

namespace XUnitTest.Rainbow.Entity;

/// <summary>Device 终端设备实体 CRUD 集成测试</summary>
/// <remarks>需要 Rainbow 数据库连接可用（默认 SQLite 文件数据库）</remarks>
public class DeviceTests
{
    private static String GetUniqueMac() => $"AA:BB:{DateTime.Now.Ticks % 1000000:X6}";

    [Fact(DisplayName = "Device_Insert_有效数据插入成功")]
    public void Insert_ValidData_InsertsSuccessfully()
    {
        var device = new Device
        {
            MacAddress = GetUniqueMac(),
            IpAddress = "192.168.1.100",
            HostName = "test-pc",
            Alias = "测试电脑",
            IsOnline = true,
            Enable = true
        };

        var rs = device.Insert();
        Assert.True(rs > 0);
        Assert.True(device.Id > 0);
    }

    [Fact(DisplayName = "Device_Update_更新别名成功")]
    public void Update_Alias_UpdatesSuccessfully()
    {
        var device = new Device { MacAddress = GetUniqueMac(), Alias = "原名", Enable = true };
        device.Insert();
        device.Alias = "新名称";
        device.Update();
        Assert.Equal("新名称", Device.FindById(device.Id).Alias);
    }

    [Fact(DisplayName = "Device_Update_拉黑设备后IsBlocked为true")]
    public void Update_Block_IsBlockedBecomesTrue()
    {
        var device = new Device { MacAddress = GetUniqueMac(), Enable = true };
        device.Insert();
        device.IsBlocked = true;
        device.Update();
        Assert.True(Device.FindById(device.Id).IsBlocked);
    }

    [Fact(DisplayName = "Device_Update_设置OwnerName和DeviceType成功")]
    public void Update_OwnerNameAndType_UpdatesCorrectly()
    {
        var device = new Device { MacAddress = GetUniqueMac(), Enable = true };
        device.Insert();
        device.OwnerName = "张三";
        device.DeviceType = "Phone";
        device.Update();
        var found = Device.FindById(device.Id);
        Assert.Equal("张三", found.OwnerName);
        Assert.Equal("Phone", found.DeviceType);
    }

    [Fact(DisplayName = "Device_Delete_删除后不存在")]
    public void Delete_AfterDelete_NotFound()
    {
        var device = new Device { MacAddress = GetUniqueMac(), Enable = true };
        device.Insert();
        device.Delete();
        Assert.Null(Device.FindById(device.Id));
    }

    [Fact(DisplayName = "Device_FindByMacAddress_存在则返回设备")]
    public void FindByMacAddress_Exists_ReturnsDevice()
    {
        var mac = GetUniqueMac();
        new Device { MacAddress = mac, Enable = true }.Insert();
        Assert.NotNull(Device.FindByMacAddress(mac));
    }

    [Fact(DisplayName = "Device_FindAll_按在线状态过滤")]
    public void FindAll_ByOnline_OnlyReturnsOnline()
    {
        new Device { MacAddress = GetUniqueMac(), IsOnline = true, Enable = true }.Insert();
        new Device { MacAddress = GetUniqueMac(), IsOnline = false, Enable = true }.Insert();
        var online = Device.FindAll(Device._.IsOnline == true);
        Assert.NotEmpty(online);
    }
}
