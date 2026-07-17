using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>防火墙页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class FirewallE2ETests : RainbowE2ETests
{
    public FirewallE2ETests(E2ETestFixture fixture) : base(fixture) { }

    [Fact(DisplayName = "E2E_Firewall_加载防火墙页面")]
    public async Task FirewallPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/firewall");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }

    [Fact(DisplayName = "E2E_Firewall_页面无JS错误和API错误")]
    public async Task FirewallPage_NoErrors()
    {
        await AssertNoJavaScriptErrorsAsync(() => NavigateToAsync("/firewall"));
        await AssertNoApiErrorsAsync();
    }
}
