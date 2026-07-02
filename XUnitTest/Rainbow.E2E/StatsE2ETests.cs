using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>统计页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class StatsE2ETests : RainbowE2ETests
{
    [Fact(DisplayName = "E2E_Stats_加载统计页面")]
    public async Task StatsPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/stats");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }
}
