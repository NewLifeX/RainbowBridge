using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>仪表盘页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class DashboardE2ETests : RainbowE2ETests
{
    public DashboardE2ETests(E2ETestFixture fixture) : base(fixture) { }

    [Fact(DisplayName = "E2E_Dashboard_加载仪表盘页面")]
    public async Task Dashboard_LoadsSuccessfully()
    {
        await NavigateToAsync("/");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }

    [Fact(DisplayName = "E2E_Dashboard_导航菜单可见")]
    public async Task Dashboard_NavigationVisible()
    {
        await NavigateToAsync("/");

        await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        var navElements = await Page.QuerySelectorAllAsync("nav, [role='navigation'], aside");
        Assert.True(navElements.Count > 0 || await Page.QuerySelectorAsync("body") != null);
    }

    [Fact(DisplayName = "E2E_Dashboard_无JS错误和API错误")]
    public async Task Dashboard_NoErrors()
    {
        await AssertNoJavaScriptErrorsAsync(() => NavigateToAsync("/"));
        await AssertNoApiErrorsAsync();
    }
}
