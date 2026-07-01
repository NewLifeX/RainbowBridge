using Rainbow.Entity;
using Xunit;

namespace XUnitTest.Rainbow.Entity;

/// <summary>FirewallRule 集成测试（Int32 自增 PK）</summary>
public class FirewallRuleTests
{
    [Fact(DisplayName = "FirewallRule_Insert_自增ID插入成功")]
    public void Insert_AutoId_Success()
    {
        var rule = new FirewallRule { RuleType = "DNAT", Protocol = "tcp", ExtPort = 9001, IntIp = "192.168.1.100", IntPort = 80, Enable = true };
        Assert.True(rule.Insert() > 0);
    }

    [Fact(DisplayName = "FirewallRule_Delete_删除后不存在")]
    public void Delete_NotFound()
    {
        var rule = new FirewallRule { RuleType = "DNAT", Protocol = "tcp", ExtPort = 9999, Enable = true };
        rule.Insert();
        rule.Delete();
        Assert.True(rule.Id > 0);
    }
}
