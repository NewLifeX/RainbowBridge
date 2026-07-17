using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>DHCP 页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class DhcpE2ETests : RainbowE2ETests
{
    public DhcpE2ETests(E2ETestFixture fixture) : base(fixture) { }

    [Fact(DisplayName = "E2E_DHCP_加载DHCP页面")]
    public async Task DhcpPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/dhcp");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }

    [Fact(DisplayName = "E2E_DHCP_页面无JS错误和API错误")]
    public async Task DhcpPage_NoErrors()
    {
        await AssertNoJavaScriptErrorsAsync(() => NavigateToAsync("/dhcp"));
        await AssertNoApiErrorsAsync();
    }
}
