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
        await NavigateToAsync("/network/wan");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }

    [Fact(DisplayName = "E2E_WAN_页面无JS错误和API错误")]
    public async Task WanPage_NoErrors()
    {
        await AssertNoJavaScriptErrorsAsync(() => NavigateToAsync("/network/wan"));
        await AssertNoApiErrorsAsync();
    }

    [Fact(DisplayName = "E2E_WAN_新增WAN按钮可见")]
    public async Task WanPage_AddButtonVisible()
    {
        await NavigateToAsync("/network/wan");

        // 等待页面渲染，查找新增按钮
        await Page.WaitForTimeoutAsync(2000);
        var addBtn = await Page.QuerySelectorAsync("button:has-text('新增 WAN')");
        Assert.NotNull(addBtn);
    }

    [Fact(DisplayName = "E2E_WAN_打开新增弹框")]
    public async Task WanPage_OpenAddModal()
    {
        await NavigateToAsync("/network/wan");
        await Page.WaitForTimeoutAsync(2000);

        var addBtn = await Page.QuerySelectorAsync("button:has-text('新增 WAN')");
        if (addBtn != null)
        {
            await addBtn.ClickAsync();
            await Page.WaitForTimeoutAsync(1000);

            // 验证弹框标题出现
            var modalTitle = await Page.TextContentAsync("h2, .modal-title, [role='dialog'] h2");
            Assert.Contains("新增", modalTitle ?? "");
        }
    }
}
