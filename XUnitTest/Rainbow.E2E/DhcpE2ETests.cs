using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>DHCP 页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class DhcpE2ETests : RainbowE2ETests
{
    [Fact(DisplayName = "E2E_DHCP_加载DHCP页面")]
    public async Task DhcpPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/wan/dhcp");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }
}
