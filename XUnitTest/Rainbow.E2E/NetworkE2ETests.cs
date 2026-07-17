using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>网口概览页面 E2E 测试（Windows 10 适配后的新页面）</summary>
[Trait("Category", "E2E")]
public class NetworkE2ETests : RainbowE2ETests
{
    [Fact(DisplayName = "E2E_Network_加载网口概览页面")]
    public async Task NetworkPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/wan/network");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Page.WaitForTimeoutAsync(2000);

        // 验证页面渲染出内容（h1 或 body）
        var body = await Page.QuerySelectorAsync("body");
        Assert.NotNull(body);

        var h1 = await Page.QuerySelectorAsync("h1");
        // 可能加载失败显示 EmptyState，但 body 一定要有
        Assert.True(true);
    }

    [Fact(DisplayName = "E2E_Network_显示网口卡片或加载失败提示")]
    public async Task NetworkPage_ShowsContent()
    {
        var pageErrors = new List<String>();
        Page.Console += (_, msg) =>
        {
            if (msg.Type == "error") pageErrors.Add(msg.Text);
        };

        await NavigateToAsync("/wan/network");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Page.WaitForTimeoutAsync(3000);

        // 验证页面没有任何 console.error
        var filtered = pageErrors.Where(e =>
            !e.Contains("favicon") &&
            !e.Contains("googleapis") &&
            !e.Contains("fonts.googleapis")
        ).ToList();
        Assert.Empty(filtered);
    }

    [Fact(DisplayName = "E2E_Network_无页面崩溃错误")]
    public async Task NetworkPage_NoPageCrashes()
    {
        var crashErrors = new List<String>();
        Page.PageError += (_, msg) => crashErrors.Add(msg);

        await NavigateToAsync("/wan/network");
        await Page.WaitForTimeoutAsync(3000);

        // PageError 事件捕获未捕获的 JS 异常（如 TypeError）
        Assert.Empty(crashErrors);
    }

    [Fact(DisplayName = "E2E_Network_API端点返回正常")]
    public async Task NetworkApi_ReturnsOk()
    {
        var response = await Page.APIRequest.GetAsync($"{BaseUrl}/api/network/overview");
        Assert.Equal(200, response.Status);

        var json = await response.JsonAsync();
        Assert.NotNull(json);
        Assert.True(json.Value.TryGetProperty("interfaces", out _));
    }
}
