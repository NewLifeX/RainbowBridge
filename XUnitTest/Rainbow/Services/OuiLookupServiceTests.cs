using Rainbow.Entity;
using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

/// <summary>OUI 厂商识别服务单元测试</summary>
public class OuiLookupServiceTests
{
    private readonly OuiLookupService _service;

    public OuiLookupServiceTests()
    {
        _service = new OuiLookupService();
    }

    [Fact(DisplayName = "OUI_Lookup_内嵌表查询_返回正确厂商")]
    public void Lookup_Embedded_ReturnsVendor()
    {
        // Apple 已知前缀
        var vendor = _service.Lookup("FCF627");
        Assert.NotNull(vendor);
        Assert.Contains("Apple", vendor, StringComparison.OrdinalIgnoreCase);

        vendor = _service.Lookup("FCF6:27:88:99:AA:BB");
        Assert.NotNull(vendor);
        Assert.Contains("Apple", vendor, StringComparison.OrdinalIgnoreCase);

        vendor = _service.Lookup("FC-F6-27-88-99-AA");
        Assert.NotNull(vendor);
        Assert.Contains("Apple", vendor, StringComparison.OrdinalIgnoreCase);
    }

    [Fact(DisplayName = "OUI_Lookup_空MAC_返回Null")]
    public void Lookup_EmptyMac_ReturnsNull()
    {
        Assert.Null(_service.Lookup(null));
        Assert.Null(_service.Lookup(""));
        Assert.Null(_service.Lookup("   "));
    }

    [Fact(DisplayName = "OUI_Lookup_短MAC_返回Null")]
    public void Lookup_ShortMac_ReturnsNull()
    {
        Assert.Null(_service.Lookup("AABB"));
        Assert.Null(_service.Lookup("AA:BB"));
    }

    [Fact(DisplayName = "OUI_Lookup_未知前缀_返回Null")]
    public void Lookup_UnknownPrefix_ReturnsNull()
    {
        // 一个理论上不存在的 OUI
        Assert.Null(_service.Lookup("FFFFFF"));
        Assert.Null(_service.Lookup("FF:FF:FF:00:00:00"));
    }

    [Fact(DisplayName = "OUI_Lookup_华为前缀_返回华为")]
    public void Lookup_Huawei_ReturnsHuawei()
    {
        var vendor = _service.Lookup("F48E38");
        Assert.NotNull(vendor);
        Assert.Contains("Huawei", vendor, StringComparison.OrdinalIgnoreCase);
    }

    [Fact(DisplayName = "OUI_Lookup_TPLink前缀_返回TPLink")]
    public void Lookup_TpLink_ReturnsTpLink()
    {
        var vendor = _service.Lookup("F82F5E");
        Assert.NotNull(vendor);
        Assert.Contains("TP-Link", vendor, StringComparison.OrdinalIgnoreCase);
    }

    [Fact(DisplayName = "OUI_TrySetVendor_设备已有厂商_不覆盖")]
    public void TrySetVendor_ExistingVendor_NotOverwritten()
    {
        var device = new Device { Vendor = "ExistingBrand" };
        var result = _service.TrySetVendor("FCF627", device);
        Assert.False(result);
        Assert.Equal("ExistingBrand", device.Vendor);
    }

    [Fact(DisplayName = "OUI_TrySetVendor_空设备_返回False")]
    public void TrySetVendor_NullDevice_ReturnsFalse()
    {
        Assert.False(_service.TrySetVendor("FCF627", null));
    }

    [Fact(DisplayName = "OUI_TrySetVendor_空MAC_返回False")]
    public void TrySetVendor_EmptyMac_ReturnsFalse()
    {
        var device = new Device();
        Assert.False(_service.TrySetVendor(null, device));
        Assert.False(_service.TrySetVendor("", device));
    }

    [Fact(DisplayName = "OUI_TrySetVendor_未知前缀_不设置")]
    public void TrySetVendor_UnknownPrefix_NotSet()
    {
        var device = new Device();
        var result = _service.TrySetVendor("FFFFFF", device);
        Assert.False(result);
        Assert.Null(device.Vendor);
    }

    [Fact(DisplayName = "OUI_TrySetVendor_有效前缀_设置厂商")]
    public void TrySetVendor_ValidPrefix_SetsVendor()
    {
        var device = new Device { Mac = "FCF627888899" };
        var result = _service.TrySetVendor("FCF627888899", device);
        Assert.True(result);
        Assert.NotNull(device.Vendor);
        Assert.Contains("Apple", device.Vendor, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>验证硬编码表加载正确（测试环境应有内嵌数据）</summary>
    [Fact(DisplayName = "OUI_内嵌表_知名厂商前缀_全部可查到")]
    public void EmbeddedTable_MajorVendors_AllResolvable()
    {
        // 验证几个知名厂商的前缀在硬编码表中存在
        Assert.NotNull(_service.Lookup("FCF627")); // Apple
        Assert.NotNull(_service.Lookup("F48E38")); // Huawei
        Assert.NotNull(_service.Lookup("F82F5E")); // TP-Link
        Assert.NotNull(_service.Lookup("8CAAB5")); // TP-Link
        Assert.NotNull(_service.Lookup("00000C")); // Cisco
        Assert.NotNull(_service.Lookup("0011D8")); // Broadcom
        Assert.NotNull(_service.Lookup("001BDB")); // Samsung
        Assert.NotNull(_service.Lookup("001177")); // Xiaomi
        Assert.NotNull(_service.Lookup("0014D1")); // Intel
        Assert.NotNull(_service.Lookup("0001F7")); // Realtek
    }

    [Fact(DisplayName = "OUI_GetStats_返回基础统计")]
    public void GetStats_ReturnsBasicStats()
    {
        var stats = _service.GetStats();
        Assert.NotNull(stats);
        Assert.True(stats.TotalCount > 0);
        Assert.True(stats.EmbeddedCount > 0);
        Assert.True(stats.TotalCount >= stats.EmbeddedCount);
        // 数据库无数据时 DbCount 应为 0
        Assert.True(stats.DbCount >= 0);
    }
}
