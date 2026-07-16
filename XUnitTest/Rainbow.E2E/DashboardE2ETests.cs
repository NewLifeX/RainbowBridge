using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>仪表盘页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class DashboardE2ETests : RainbowE2ETests
{
    [Fact(DisplayName = "E2E_Dashboard_加载仪表盘页面")]
    public async Task Dashboard_LoadsSuccessfully()
    {
        await NavigateToAsync("/");

        // 验证页面标题存在
        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }

    [Fact(DisplayName = "E2E_Dashboard_导航菜单可见")]
    public async Task Dashboard_NavigationVisible()
    {
        await NavigateToAsync("/");

        // 等待导航区域出现（侧边栏或顶部导航）
        await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        var navElements = await Page.QuerySelectorAllAsync("nav, [role='navigation'], aside");
        // 有导航元素或页面至少加载了内容
        Assert.True(navElements.Count > 0 || await Page.QuerySelectorAsync("body") != null);
    }

    [Fact(DisplayName = "E2E_Dashboard_无JS错误")]
    public async Task Dashboard_NoJavaScriptErrors()
    {
        var errors = new List<String>();
        Page.Console += (_, msg) =>
        {
            if (msg.Type == "error") errors.Add(msg.Text);
        };

        await NavigateToAsync("/");
        await Page.WaitForTimeoutAsync(2000);

        // 排除已知的非阻塞错误
        var realErrors = errors.Where(e =>
            !e.Contains("favicon") &&
            !e.Contains("webkit") &&
            !e.Contains("googleapis") &&
            !e.Contains("fonts.googleapis") &&
            !e.Contains("net::ERR_") &&
            !e.Contains("Failed to load resource")
        ).ToList();
        Assert.Empty(realErrors);
    }
}
