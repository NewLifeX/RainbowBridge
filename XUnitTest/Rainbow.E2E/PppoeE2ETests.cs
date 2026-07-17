using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>PPPoE 页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class PppoeE2ETests : RainbowE2ETests
{
    [Fact(DisplayName = "E2E_PPPoE_加载PPPoE页面")]
    public async Task PppoePage_LoadsSuccessfully()
    {
        await NavigateToAsync("/wan/pppoe");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }
}
