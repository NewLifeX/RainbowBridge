using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>Rainbow 前端 E2E 测试基类。使用 Playwright 浏览器自动化验证前端页面。</summary>
/// <remarks>
/// 运行前提：Rainbow.Web 服务已在 http://localhost:5000 启动。
/// 启动方式：dotnet run --project Rainbow.Web
/// </remarks>
public abstract class RainbowE2ETests : IAsyncLifetime
{
    protected IPlaywright Playwright = null!;
    protected IBrowser Browser = null!;
    protected IBrowserContext Context = null!;
    protected IPage Page = null!;

    /// <summary>Rainbow 前端地址（默认 localhost:5000，可通过环境变量 RAINBOW_URL 覆盖）</summary>
    protected static String BaseUrl =>
        Environment.GetEnvironmentVariable("RAINBOW_URL") ?? "http://localhost:5000";

    public async Task InitializeAsync()
    {
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        Browser = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true
        });
        Context = await Browser.NewContextAsync(new BrowserNewContextOptions
        {
            IgnoreHTTPSErrors = true
        });
        Page = await Context.NewPageAsync();
    }

    public async Task DisposeAsync()
    {
        if (Context != null) await Context.DisposeAsync();
        if (Browser != null) await Browser.DisposeAsync();
        Playwright?.Dispose();
    }

    /// <summary>导航到指定路径并等待页面加载完成</summary>
    protected async Task NavigateToAsync(String path = "/")
    {
        await Page.GotoAsync($"{BaseUrl}{path}", new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle,
            Timeout = 30_000
        });
    }
}
