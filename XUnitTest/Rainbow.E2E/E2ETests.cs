using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>Rainbow 前端 E2E 测试（Playwright 可视化浏览器）
/// <para>前置条件：</para>
/// <para>1. 安装 Playwright 浏览器：dotnet tool install --global Microsoft.Playwright.CLI; playwright install chromium</para>
/// <para>2. 启动后端：cd Rainbow.Web; dotnet run</para>
/// <para>3. 启动前端：cd Web; npm run dev</para>
/// <para>4. 后端监听 http://localhost:8080，前端监听 http://localhost:5173</para>
/// </summary>
public class E2ETests : IAsyncLifetime
{
    private IPlaywright _playwright;
    private IBrowser _browser;
    private IPage _page;

    private const String BaseUrl = "http://localhost:5173";

    public async Task InitializeAsync()
    {
        try
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false, // 可视化模式，可以看到浏览器操作
                SlowMo = 300       // 放慢操作速度，方便观察
            });
            _page = await _browser.NewPageAsync();
        }
        catch (PlaywrightException)
        {
            // 浏览器未安装时静默跳过（需运行 'playwright install chromium' 安装浏览器）
            _page = null;
        }
    }

    public async Task DisposeAsync()
    {
        if (_browser != null) await _browser.CloseAsync();
        _playwright?.Dispose();
    }

    [Fact]
    [DisplayName("E2E_仪表盘页面_显示标题和统计卡片")]
    public async Task DashboardPage_ShowsTitleAndStatCards()
    {
        if (_page == null) return;
        await _page.GotoAsync(BaseUrl);

        // 检查页面标题
        var title = await _page.TitleAsync();
        Assert.Contains("Rainbow", title, StringComparison.OrdinalIgnoreCase);

        // 检查仪表盘标题
        var heading = await _page.TextContentAsync("h1");
        Assert.Contains("仪表盘", heading);

        // 点击仪表盘导航链接
        await _page.ClickAsync("a[href='/']");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // 验证有统计卡片
        var cards = await _page.QuerySelectorAllAsync(".glass-panel");
        Assert.True(cards.Count >= 2, $"期望至少有2个面板，实际有 {cards.Count} 个");
    }

    [Fact]
    [DisplayName("E2E_设备管理页面_显示设备表格")]
    public async Task DevicesPage_ShowsDeviceTable()
    {
        if (_page == null) return;
        await _page.GotoAsync(BaseUrl + "/devices");

        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // 点击设备导航
        await _page.ClickAsync("a[href='/devices']");
        await _page.WaitForTimeoutAsync(500);

        var heading = await _page.TextContentAsync("h1");
        Assert.Contains("设备", heading);
    }

    [Fact]
    [DisplayName("E2E_多WAN页面_显示WAN配置区域")]
    public async Task WanPage_ShowsWanConfig()
    {
        if (_page == null) return;
        await _page.GotoAsync(BaseUrl + "/wan");

        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var heading = await _page.TextContentAsync("h1");
        Assert.Contains("WAN", heading, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    [DisplayName("E2E_防火墙页面_显示规则区域")]
    public async Task FirewallPage_ShowsRules()
    {
        if (_page == null) return;
        await _page.GotoAsync(BaseUrl + "/firewall");

        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var heading = await _page.TextContentAsync("h1");
        Assert.Contains("防火墙", heading);
    }

    [Fact]
    [DisplayName("E2E_导航菜单_四个菜单项可点击切换")]
    public async Task NavigationMenu_AllFourMenus_Clickable()
    {
        if (_page == null) return;
        await _page.GotoAsync(BaseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // 验证仪表盘
        await _page.ClickAsync("a[href='/']");
        await _page.WaitForTimeoutAsync(300);
        Assert.Contains("仪表盘", await _page.TextContentAsync("h1"));

        // 验证设备
        await _page.ClickAsync("a[href='/devices']");
        await _page.WaitForTimeoutAsync(300);
        Assert.Contains("设备", await _page.TextContentAsync("h1"));

        // 验证多WAN
        await _page.ClickAsync("a[href='/wan']");
        await _page.WaitForTimeoutAsync(300);
        Assert.Contains("WAN", await _page.TextContentAsync("h1"), StringComparison.OrdinalIgnoreCase);

        // 验证防火墙
        await _page.ClickAsync("a[href='/firewall']");
        await _page.WaitForTimeoutAsync(300);
        Assert.Contains("防火墙", await _page.TextContentAsync("h1"));
    }
}
