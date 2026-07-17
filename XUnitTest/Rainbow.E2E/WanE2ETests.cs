using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>多 WAN 页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class WanE2ETests : RainbowE2ETests
{
    public WanE2ETests(E2ETestFixture fixture) : base(fixture) { }

    [Fact(DisplayName = "E2E_WAN_加载WAN页面")]
    public async Task WanPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/wan");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }

    [Fact(DisplayName = "E2E_WAN_页面无JS错误和API错误")]
    public async Task WanPage_NoErrors()
    {
        await AssertNoJavaScriptErrorsAsync(() => NavigateToAsync("/wan"));
        await AssertNoApiErrorsAsync();
    }
}
