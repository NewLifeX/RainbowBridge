using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>设置页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class SettingsE2ETests : RainbowE2ETests
{
    [Fact(DisplayName = "E2E_Settings_加载设置页面")]
    public async Task SettingsPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/settings");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }
}
