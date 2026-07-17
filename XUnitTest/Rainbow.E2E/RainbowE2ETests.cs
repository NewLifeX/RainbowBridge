using System.Net;
using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>Rainbow 前端 E2E 测试基类。使用 Playwright 浏览器自动化验证前端页面。</summary>
/// <remarks>
/// 继承 IClassFixture&lt;E2ETestFixture&gt; 自动获得自启动的 Rainbow.Web 服务实例，
/// 无需手动启动外部服务。
/// </remarks>
public abstract class RainbowE2ETests : IAsyncLifetime, IClassFixture<E2ETestFixture>
{
    protected IPlaywright Playwright = null!;
    protected IBrowser Browser = null!;
    protected IBrowserContext Context = null!;
    protected IPage Page = null!;

    /// <summary>Rainbow Web 服务的基础 URL（由 E2ETestFixture 提供）</summary>
    protected String BaseUrl { get; }

    protected RainbowE2ETests(E2ETestFixture fixture)
    {
        BaseUrl = fixture.BaseUrl;
    }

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

    /// <summary>断言页面加载后无 JS 错误。自动过滤已知非阻塞错误（favicon、googleapis、Failed to load resource 等）</summary>
    /// <param name="navigate">可选的导航操作（如已 NavigateToAsync 则传 null）</param>
    /// <param name="extraFilters">额外过滤规则：返回 true 表示忽略该错误</param>
    protected async Task AssertNoJavaScriptErrorsAsync(Func<Task>? navigate = null, Func<String, Boolean>? extraFilters = null)
    {
        var errors = new List<String>();
        Page.Console += (_, msg) =>
        {
            if (msg.Type == "error") errors.Add(msg.Text);
        };

        if (navigate != null)
            await navigate();

        // 等待页面执行
        await Page.WaitForTimeoutAsync(2000);

        var realErrors = errors.Where(e =>
            !e.Contains("favicon") &&
            !e.Contains("webkit") &&
            !e.Contains("googleapis") &&
            !e.Contains("fonts.googleapis") &&
            !e.Contains("fonts.gstatic") &&
            !e.Contains("net::ERR_") &&
            !e.Contains("Failed to load resource") &&
            (extraFilters == null || extraFilters(e))
        ).ToList();

        Assert.Empty(realErrors);
    }

    /// <summary>断言页面加载时后端 API 无错误响应（4xx/5xx）。监听网络请求，收集非忽略的失败请求。</summary>
    /// <param name="navigate">可选的导航操作（如已 NavigateToAsync 则传 null）</param>
    /// <param name="ignorePaths">路径包含这些关键字的请求忽略状态码检查</param>
    protected async Task AssertNoApiErrorsAsync(Func<Task>? navigate = null, String[]? ignorePaths = null)
    {
        var failures = new List<(String url, Int32 status)>();
        Page.Response += (_, response) =>
        {
            var status = response.Status;
            if (status >= 400)
            {
                var url = response.Url;
                // 忽略指定路径
                if (ignorePaths != null && ignorePaths.Any(p => url.Contains(p)))
                    return;
                // 忽略非 API 请求（静态资源、外部 CDN 等）
                if (!url.Contains(BaseUrl))
                    return;
                // 忽略 auth 重定向（401 → 登录页）
                if (status == 401 && url.Contains("/Admin/User/Login"))
                    return;
                failures.Add((url, status));
            }
        };

        if (navigate != null)
            await navigate();

        await Page.WaitForTimeoutAsync(2000);

        if (failures.Count > 0)
        {
            var detail = String.Join("\n  ", failures.Select(f => $"{f.status} {f.url}"));
            Assert.Fail($"发现 {failures.Count} 个失败的 API 请求：\n  {detail}");
        }
    }
}
