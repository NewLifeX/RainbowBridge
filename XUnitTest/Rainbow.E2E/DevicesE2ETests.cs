using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>设备管理页面 E2E 测试</summary>
[Trait("Category", "E2E")]
public class DevicesE2ETests : RainbowE2ETests
{
    [Fact(DisplayName = "E2E_Devices_加载设备页面")]
    public async Task DevicesPage_LoadsSuccessfully()
    {
        await NavigateToAsync("/devices");

        var title = await Page.TitleAsync();
        Assert.NotEmpty(title);
    }

    [Fact(DisplayName = "E2E_Devices_页面无JS错误")]
    public async Task DevicesPage_NoJavaScriptErrors()
    {
        var errors = new List<String>();
        Page.Console += (_, msg) =>
        {
            if (msg.Type == "error") errors.Add(msg.Text);
        };

        await NavigateToAsync("/devices");
        await Page.WaitForTimeoutAsync(2000);

        var realErrors = errors.Where(e =>
            !e.Contains("favicon") &&
            !e.Contains("webkit") &&
            !e.Contains("googleapis") &&
            !e.Contains("fonts.googleapis") &&
            !e.Contains("net::ERR_") &&
            !e.Contains("Failed to load resource")
        ).ToList();
        Assert.Empty(realErrors);
    }
}
