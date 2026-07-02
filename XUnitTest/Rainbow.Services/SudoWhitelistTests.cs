using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class SudoWhitelistTests
{
    [Fact(DisplayName = "空配置全拒绝")] public void Empty() { var w = new SudoWhitelist(""); Assert.False(w.IsAllowed("/sbin/ip")); }
    [Fact(DisplayName = "精确匹配")] public void Exact() { var w = new SudoWhitelist("/sbin/ip"); Assert.True(w.IsAllowed("/sbin/ip")); Assert.False(w.IsAllowed("/bin/rm")); }
}
