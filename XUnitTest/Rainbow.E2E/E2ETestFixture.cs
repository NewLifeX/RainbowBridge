using System.Net;
using Microsoft.AspNetCore.Builder;
using Rainbow.Web;
using Xunit;

namespace XUnitTest.Rainbow.E2E;

/// <summary>E2E 测试共享夹具。使用 WebApplicationFactory 自动启动 Rainbow.Web 服务（随机端口），测试结束后自动停止。</summary>
/// <remarks>
/// 所有 E2E 测试类通过 IClassFixture&lt;E2ETestFixture&gt; 共享同一个夹具实例，
/// 避免每个测试类重复启停 Web 服务。
///
/// 启动流程：
/// 1. 调用 Program.CreateApp 构建 WebApplication
/// 2. 绑定到随机端口（0）
/// 3. 等待 /api/health 返回 200 确认服务就绪
/// 4. 测试执行完毕后停止服务
/// </remarks>
public class E2ETestFixture : IAsyncLifetime
{
    private WebApplication _app = null!;

    /// <summary>Rainbow Web 服务的基础 URL（如 http://127.0.0.1:54321 ）</summary>
    public String BaseUrl { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        // 创建应用实例
        _app = Program.CreateApp([]);

        // 绑定随机端口
        _app.Urls.Add("http://127.0.0.1:0");

        // 启动服务
        await _app.StartAsync();

        // 获取实际绑定的地址
        BaseUrl = _app.Urls.First();

        // 等待服务就绪（最多 30 秒）
        using var client = new HttpClient { BaseAddress = new Uri(BaseUrl), Timeout = TimeSpan.FromSeconds(5) };
        for (var i = 0; i < 30; i++)
        {
            try
            {
                var response = await client.GetAsync("/api/health");
                if (response.StatusCode == HttpStatusCode.OK)
                    return;
            }
            catch
            {
                // 服务尚未就绪，继续等待
            }
            await Task.Delay(1000);
        }

        throw new TimeoutException("Rainbow.Web 服务启动超时（30s）");
    }

    public async Task DisposeAsync()
    {
        try
        {
            await _app.StopAsync();
        }
        finally
        {
            await _app.DisposeAsync();
        }
    }
}
