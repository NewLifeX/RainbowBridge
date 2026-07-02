using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>多 WAN 页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class WanE2ETests : RainbowE2ETests
{
    [Fact(DisplayName = "E2E_WAN_加载WAN页面")]
    public async Task WanPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/wan");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }
}
