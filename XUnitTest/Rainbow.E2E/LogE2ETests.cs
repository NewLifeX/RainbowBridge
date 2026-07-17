using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>操作日志页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class LogE2ETests : RainbowE2ETests
{
    public LogE2ETests(E2ETestFixture fixture) : base(fixture) { }

    [Fact(DisplayName = "E2E_Log_加载操作日志页面")]
    public async Task LogPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/logs");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }

    [Fact(DisplayName = "E2E_Log_页面无JS错误和API错误")]
    public async Task LogPage_NoErrors()
    {
        await AssertNoJavaScriptErrorsAsync(() => NavigateToAsync("/logs"));
        await AssertNoApiErrorsAsync();
    }

    [Fact(DisplayName = "E2E_Log_页面标题可见")]
    public async Task LogPage_TitleVisible()
    {
        await NavigateToAsync("/logs");

        // 等待页面渲染，验证标题存在
        await Page.WaitForSelectorAsync("h1:has-text('操作日志')", new PageWaitForSelectorOptions
        {
            Timeout = 10_000
        });
        var heading = await Page.TextContentAsync("h1");
        Assert.Contains("操作日志", heading);
    }

    [Fact(DisplayName = "E2E_Log_筛选下拉可见")]
    public async Task LogPage_FilterVisible()
    {
        await NavigateToAsync("/logs");

        // 验证筛选下拉框可见（查找 select 或 button 元素）
        await Page.WaitForTimeoutAsync(2000);
        var selectElements = await Page.QuerySelectorAllAsync("button,select,[role=\"combobox\"]");
        Assert.True(selectElements.Count > 0);
    }
}
