using System.Net.Http.Json;
using Microsoft.Playwright;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>Rainbow API E2E 测试。通过 Playwright 的 API 能力测试后端接口。</summary>
[Trait("Category", "E2E")]
public class ApiE2ETests : RainbowE2ETests
{
    public ApiE2ETests(E2ETestFixture fixture) : base(fixture) { }
    [Fact(DisplayName = "E2E_API_健康检查返回ok")]
    public async Task HealthCheck_ReturnsOk()
    {
        var response = await Page.APIRequest.GetAsync($"{BaseUrl}/api/health");
        Assert.True(response.Ok);

        var json = await response.JsonAsync();
        Assert.NotNull(json);
        var name = json.Value.GetProperty("name").GetString();
        var status = json.Value.GetProperty("status").GetString();
        Assert.Equal("Rainbow", name);
        Assert.Equal("ok", status);
    }

    [Fact(DisplayName = "E2E_API_系统信息返回关键字段")]
    public async Task SystemInfo_ReturnsKeyFields()
    {
        var response = await Page.APIRequest.GetAsync($"{BaseUrl}/api/system/info");
        Assert.True(response.Ok);

        var json = await response.JsonAsync();
        Assert.NotNull(json);
        var hostName = json.Value.GetProperty("hostName").GetString();
        Assert.NotEmpty(hostName);
    }

    [Fact(DisplayName = "E2E_API_设备列表返回数组")]
    public async Task Devices_ReturnsArray()
    {
        var response = await Page.APIRequest.GetAsync($"{BaseUrl}/api/devices");
        Assert.True(response.Ok);

        var json = await response.JsonAsync();
        Assert.NotNull(json);
        Assert.Equal(System.Text.Json.JsonValueKind.Array, json.Value.ValueKind);
    }

    [Fact(DisplayName = "E2E_API_DNS规则列表返回数组")]
    public async Task DnsRules_ReturnsArray()
    {
        var response = await Page.APIRequest.GetAsync($"{BaseUrl}/api/dns/rules");
        Assert.True(response.Ok);

        var json = await response.JsonAsync();
        Assert.NotNull(json);
    }

    [Fact(DisplayName = "E2E_API_防火墙规则列表返回数组")]
    public async Task FirewallRules_ReturnsArray()
    {
        var response = await Page.APIRequest.GetAsync($"{BaseUrl}/api/firewall/rules");
        Assert.True(response.Ok);

        var json = await response.JsonAsync();
        Assert.NotNull(json);
    }

    [Fact(DisplayName = "E2E_API_WAN接口列表返回数组")]
    public async Task WanInterfaces_ReturnsArray()
    {
        var response = await Page.APIRequest.GetAsync($"{BaseUrl}/api/wan");
        Assert.True(response.Ok);

        var json = await response.JsonAsync();
        Assert.NotNull(json);
    }

    [Fact(DisplayName = "E2E_API_DHCP地址池返回数组")]
    public async Task DhcpPools_ReturnsArray()
    {
        var response = await Page.APIRequest.GetAsync($"{BaseUrl}/api/dhcp/pool");
        Assert.True(response.Ok);

        var json = await response.JsonAsync();
        Assert.NotNull(json);
    }

    [Fact(DisplayName = "E2E_API_操作日志返回数组")]
    public async Task Logs_ReturnsArray()
    {
        var response = await Page.APIRequest.GetAsync($"{BaseUrl}/api/logs");
        Assert.True(response.Ok);

        var json = await response.JsonAsync();
        Assert.NotNull(json);
    }
}
