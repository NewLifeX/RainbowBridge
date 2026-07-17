using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>PPPoE 页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class PppoeE2ETests : RainbowE2ETests
{
    public PppoeE2ETests(E2ETestFixture fixture) : base(fixture) { }

    [Fact(DisplayName = "E2E_PPPoE_加载PPPoE页面")]
    public async Task PppoePage_LoadsSuccessfully()
    {
        await NavigateToAsync("/pppoe");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }

    [Fact(DisplayName = "E2E_PPPoE_页面无JS错误和API错误")]
    public async Task PppoePage_NoErrors()
    {
        await AssertNoJavaScriptErrorsAsync(() => NavigateToAsync("/pppoe"));
        await AssertNoApiErrorsAsync();
    }
}
