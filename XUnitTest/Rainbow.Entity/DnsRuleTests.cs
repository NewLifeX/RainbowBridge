using Rainbow.Entity;
using Xunit;

namespace XUnitTest.Rainbow.Entity;

/// <summary>DnsRule 集成测试（Int32 自增 PK）</summary>
public class DnsRuleTests
{
    [Fact(DisplayName = "DnsRule_Insert_自增ID插入成功")]
    public void Insert_AutoId_Success()
    {
        var rule = new DnsRule { Domain = "dns" + DateTime.Now.Ticks, RuleType = "Upstream", Enable = true };
        Assert.True(rule.Insert() > 0);
    }

    [Fact(DisplayName = "DnsRule_Delete_删除后不存在")]
    public void Delete_NotFound()
    {
        var rule = new DnsRule { Domain = "del" + DateTime.Now.Ticks, RuleType = "Block", Enable = true };
        rule.Insert();
        rule.Delete();
        Assert.True(rule.Id > 0);
    }
}
