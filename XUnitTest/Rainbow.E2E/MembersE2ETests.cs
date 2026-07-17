using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>成员管理页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class MembersE2ETests : RainbowE2ETests
{
    public MembersE2ETests(E2ETestFixture fixture) : base(fixture) { }

    [Fact(DisplayName = "E2E_Members_加载成员页面")]
    public async Task MembersPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/members");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }

    [Fact(DisplayName = "E2E_Members_页面无JS错误和API错误")]
    public async Task MembersPage_NoErrors()
    {
        await AssertNoJavaScriptErrorsAsync(() => NavigateToAsync("/members"));
        await AssertNoApiErrorsAsync();
    }
}
