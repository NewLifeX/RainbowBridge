using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>DNS 页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class DnsE2ETests : RainbowE2ETests
{
    [Fact(DisplayName = "E2E_DNS_加载DNS页面")]
    public async Task DnsPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/firewall/dns");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }
}
