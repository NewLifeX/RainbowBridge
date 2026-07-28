using System.Text;
using NewLife.Http;
using NewLife.Log;

namespace Rainbow.Web;

/// <summary>拦截提示页服务。监听独立端口 9080，返回被拦截页面</summary>
/// <remarks>
/// 架构：
/// 用户访问被屏蔽域名 → dnsmasq 解析为路由器 LAN IP
/// → iptables REDIRECT tcp 80,443 → 127.0.0.1:9080
/// → 本服务返回拦截提示页
///
/// 不冲突设计：独立端口 9080，不影响 Rainbow Web（8080）和 Cube /admin。
/// </remarks>
public class BlockPageService : IHostedService
{
    private HttpServer? _server;

    /// <summary>日志</summary>
    public ILog Log { get; set; } = Logger.Null;

    /// <summary>启动拦截页服务</summary>
    public Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            _server = new HttpServer
            {
                Port = 9080,
                Log = Log,
                LogSend = false,
                LogReceive = false,
            };
            // 所有路径均返回拦截提示页
            _server.Map("/*", (IHttpContext ctx) =>
            {
                var host = ctx.Request?.Host ?? "未知网站";
                ctx.Response.SetResult(BuildBlockPage(host), "text/html; charset=utf-8");
            });
            _server.Start();

            Log.Info("拦截提示页服务已启动，监听 http://+:{0}/", 9080);
        }
        catch (Exception ex)
        {
            Log.Warn("拦截提示页服务启动失败（可能需 root 权限）：{0}", ex.Message);
        }

        return Task.CompletedTask;
    }

    /// <summary>停止服务</summary>
    public Task StopAsync(CancellationToken cancellationToken)
    {
        _server?.Stop("BlockPageService.StopAsync");
        _server?.Dispose();
        Log.Info("拦截提示页服务已停止");
        return Task.CompletedTask;
    }

    /// <summary>构建拦截提示页 HTML</summary>
    private static String BuildBlockPage(String host)
    {
        return $@"<!DOCTYPE html>
<html lang=""zh-CN"">
<head>
<meta charset=""UTF-8"">
<meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
<title>🚫 网站已拦截 — Rainbow</title>
<style>
  * {{ margin:0; padding:0; box-sizing:border-box; }}
  body {{
    font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif;
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    min-height: 100vh;
    display: flex; align-items: center; justify-content: center;
  }}
  .card {{
    background: white;
    border-radius: 16px;
    padding: 48px 40px;
    max-width: 520px;
    width: 90%;
    text-align: center;
    box-shadow: 0 20px 60px rgba(0,0,0,0.3);
  }}
  .icon {{ font-size: 64px; margin-bottom: 20px; }}
  h1 {{ font-size: 24px; color: #333; margin-bottom: 12px; }}
  .domain {{
    font-size: 14px; color: #999; margin-bottom: 24px;
    word-break: break-all;
  }}
  p {{ font-size: 15px; color: #666; line-height: 1.8; margin-bottom: 8px; }}
  .footer {{
    margin-top: 32px; padding-top: 20px;
    border-top: 1px solid #eee;
    font-size: 12px; color: #ccc;
  }}
  .brand {{
    background: linear-gradient(135deg, #667eea, #764ba2);
    -webkit-background-clip: text;
    -webkit-text-fill-color: transparent;
    font-weight: bold;
  }}
</style>
</head>
<body>
<div class=""card"">
  <div class=""icon"">🚫</div>
  <h1>此网站已被 Rainbow 拦截</h1>
  <div class=""domain"">{host}</div>
  <p>该网站已被 DNS 黑名单或域名规则屏蔽。</p>
  <p>如需解除限制，请联系网络管理员。</p>
  <div class=""footer"">
    Powered by <span class=""brand"">🌈 Rainbow 彩虹桥</span>
  </div>
</div>
</body>
</html>";
    }
}
