using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>设备管理页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class DevicesE2ETests : RainbowE2ETests
{
    public DevicesE2ETests(E2ETestFixture fixture) : base(fixture) { }

    [Fact(DisplayName = "E2E_Devices_加载设备页面")]
    public async Task DevicesPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/devices");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }

    [Fact(DisplayName = "E2E_Devices_页面无JS错误和API错误")]
    public async Task DevicesPage_NoErrors()
    {
        await AssertNoJavaScriptErrorsAsync(() => NavigateToAsync("/devices"));
        await AssertNoApiErrorsAsync();
    }
}
