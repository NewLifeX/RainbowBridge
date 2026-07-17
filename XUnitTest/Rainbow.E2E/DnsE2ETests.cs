using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>DNS 页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class DnsE2ETests : RainbowE2ETests
{
    public DnsE2ETests(E2ETestFixture fixture) : base(fixture) { }

    [Fact(DisplayName = "E2E_DNS_加载DNS页面")]
    public async Task DnsPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/dns");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }

    [Fact(DisplayName = "E2E_DNS_页面无JS错误和API错误")]
    public async Task DnsPage_NoErrors()
    {
        await AssertNoJavaScriptErrorsAsync(() => NavigateToAsync("/dns"));
        await AssertNoApiErrorsAsync();
    }
}
