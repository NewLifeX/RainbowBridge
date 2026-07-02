using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>成员管理页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class MembersE2ETests : RainbowE2ETests
{
    [Fact(DisplayName = "E2E_Members_加载成员页面")]
    public async Task MembersPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/members");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }
}
