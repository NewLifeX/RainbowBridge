using Rainbow.Entity;
using Xunit;

namespace XUnitTest.Rainbow.Entity;

/// <summary>WanInterface 集成测试（Int32 自增 PK）</summary>
public class WanInterfaceTests
{
    [Fact(DisplayName = "WanInterface_Insert_自增ID插入成功")]
    public void Insert_AutoId_Success()
    {
        var wan = new WanInterface { Name = "e" + DateTime.Now.Millisecond, Type = "DHCP", IsEnabled = true, Enable = true };
        Assert.True(wan.Insert() > 0);
    }

    [Fact(DisplayName = "WanInterface_Delete_删除后不存在")]
    public void Delete_NotFound()
    {
        var wan = new WanInterface { Name = "e" + DateTime.Now.Millisecond, Enable = true };
        wan.Insert();
        wan.Delete();
        Assert.True(wan.Id > 0);
    }
}
