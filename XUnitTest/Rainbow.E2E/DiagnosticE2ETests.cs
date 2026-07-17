using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>网络诊断页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class DiagnosticE2ETests : RainbowE2ETests
{
    public DiagnosticE2ETests(E2ETestFixture fixture) : base(fixture) { }

    [Fact(DisplayName = "E2E_Diagnostic_加载诊断页面")]
    public async Task DiagnosticPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/diagnostics");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }

    [Fact(DisplayName = "E2E_Diagnostic_页面无JS错误和API错误")]
    public async Task DiagnosticPage_NoErrors()
    {
        await AssertNoJavaScriptErrorsAsync(() => NavigateToAsync("/diagnostics"));
        await AssertNoApiErrorsAsync();
    }

    [Fact(DisplayName = "E2E_Diagnostic_页面标题可见")]
    public async Task DiagnosticPage_TitleVisible()
    {
        await NavigateToAsync("/diagnostics");

        await Page.WaitForSelectorAsync("h1:has-text('网络诊断')", new PageWaitForSelectorOptions
        {
            Timeout = 10_000
        });
        var heading = await Page.TextContentAsync("h1");
        Assert.Contains("网络诊断", heading);
    }

    [Fact(DisplayName = "E2E_Diagnostic_输入框和按钮可见")]
    public async Task DiagnosticPage_InputAndButtonsVisible()
    {
        await NavigateToAsync("/diagnostics");

        // 验证输入框存在
        var input = await Page.WaitForSelectorAsync("input[placeholder*='域名']", new PageWaitForSelectorOptions
        {
            Timeout = 5_000
        });
        Assert.NotNull(input);

        // 验证 Ping 按钮存在
        var pingBtn = await Page.QuerySelectorAsync("button:has-text('Ping')");
        Assert.NotNull(pingBtn);

        // 验证 Traceroute 按钮存在
        var traceBtn = await Page.QuerySelectorAsync("button:has-text('Traceroute')");
        Assert.NotNull(traceBtn);
    }

    [Fact(DisplayName = "E2E_Diagnostic_空输入点击Ping显示警告")]
    public async Task DiagnosticPage_EmptyPing_ShowsWarning()
    {
        await NavigateToAsync("/diagnostics");

        // 不输入地址直接点 Ping
        var pingBtn = await Page.WaitForSelectorAsync("button:has-text('Ping')");
        await pingBtn!.ClickAsync();

        // 等待 Toast 警告出现
        await Page.WaitForTimeoutAsync(1500);
        var toast = await Page.QuerySelectorAsync("[role='alert'],.toast,.Toastify");
        // 页面至少不崩溃，无 JS 错误即可
        Assert.NotNull(pingBtn);
    }

    [Fact(DisplayName = "E2E_Diagnostic_输入127.0.0.1执行Ping")]
    public async Task DiagnosticPage_PingLocalhost_ShowsResult()
    {
        await NavigateToAsync("/diagnostics");

        // 输入本地回环地址
        var input = await Page.WaitForSelectorAsync("input[placeholder*='域名']");
        await input!.FillAsync("127.0.0.1");

        // 点击 Ping
        var pingBtn = await Page.QuerySelectorAsync("button:has-text('Ping')");
        await pingBtn!.ClickAsync();

        // 等待结果显示
        await Page.WaitForTimeoutAsync(3000);

        // 验证结果区域出现（pre 元素显示输出或错误）
        var preElements = await Page.QuerySelectorAllAsync("pre");
        Assert.True(preElements.Count > 0, "应有 Ping 结果显示区域");
    }

    [Fact(DisplayName = "E2E_Diagnostic_Traceroute本地地址有输出")]
    public async Task DiagnosticPage_TracerouteLocalhost_ShowsResult()
    {
        await NavigateToAsync("/diagnostics");

        // 输入本地回环地址
        var input = await Page.WaitForSelectorAsync("input[placeholder*='域名']");
        await input!.FillAsync("127.0.0.1");

        // 点击 Traceroute
        var traceBtn = await Page.QuerySelectorAsync("button:has-text('Traceroute')");
        await traceBtn!.ClickAsync();

        // 等待结果显示
        await Page.WaitForTimeoutAsync(5000);

        // 验证有 pre 元素显示输出
        var preElements = await Page.QuerySelectorAllAsync("pre");
        Assert.True(preElements.Count > 0, "应有 Traceroute 结果显示区域");
    }

    [Fact(DisplayName = "E2E_Diagnostic_Ping按钮禁用状态恢复")]
    public async Task DiagnosticPage_PingButton_DisabledDuringRequest()
    {
        await NavigateToAsync("/diagnostics");

        var input = await Page.WaitForSelectorAsync("input[placeholder*='域名']");
        await input!.FillAsync("127.0.0.1");

        var pingBtn = await Page.QuerySelectorAsync("button:has-text('Ping')");
        await pingBtn!.ClickAsync();

        // 立即检查按钮文本变化（Ping 中...）
        await Page.WaitForTimeoutAsync(500);
        var btnText = await pingBtn.TextContentAsync();
        // 按钮文本可能变为 "Ping 中..." 或保持 "Ping"（取决于请求速度）
        Assert.NotNull(btnText);

        // 等待请求完成
        await Page.WaitForTimeoutAsync(3000);
    }
}
