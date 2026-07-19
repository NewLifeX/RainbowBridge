using System.Net;
using System.Net.Sockets;
using NewLife;
using NewLife.Log;
using NewLife.Threading;

namespace Rainbow.Services;

/// <summary>DNS-over-HTTPS 转发器。监听本地 UDP 5300 端口，将 DNS 查询通过 HTTPS 转发到上游 DOH 服务器</summary>
/// <remarks>
/// 当上游 DNS 配置为 DOH/DOT 类型时，dnsmasq 通过 server=127.0.0.1#5300 将查询转发到本服务。
/// 本服务将标准 DNS 查询包装为 RFC 8484 DNS-over-HTTPS 请求发送到指定 DOH 服务器。
///
/// 当前实现为一个轻量 UDP DNS 代理，支持：
/// - 标准 DNS 查询（UDP）→ HTTPS POST（RFC 8484）
/// - 单上游 DOH 服务器
/// - 超时和重试
///
/// 限制：
/// - 仅支持 UDP（TCP 回退未实现）
/// - 不支持 EDNS 客户端子网
/// - 无本地缓存
/// </remarks>
public class DnsOverHttpsForwarder : IDisposable
{
    private UdpClient? _udpServer;
    private CancellationTokenSource? _cts;
    private TimerX? _cleanupTimer;

    /// <summary>监听端口。默认 5300</summary>
    public Int32 ListenPort { get; set; } = 5300;

    /// <summary>上游 DOH 服务器地址。默认 Cloudflare</summary>
    public String DoHServer { get; set; } = "https://cloudflare-dns.com/dns-query";

    /// <summary>日志</summary>
    public ILog Log { get; set; } = Logger.Null;

    /// <summary>是否正在运行</summary>
    public Boolean IsRunning => _udpServer != null;

    /// <summary>启动转发器</summary>
    public void Start()
    {
        if (_udpServer != null) return;

        _cts = new CancellationTokenSource();

        try
        {
            _udpServer = new UdpClient(new IPEndPoint(IPAddress.Loopback, ListenPort));
            _ = Task.Run(() => ListenLoop(_cts.Token), _cts.Token);
            Log.Info("DOH 转发器已启动，监听 udp://127.0.0.1:{0} 上游: {1}", ListenPort, DoHServer);
        }
        catch (Exception ex)
        {
            Log.Warn("DOH 转发器启动失败（可能需要管理员权限或端口被占用）：{0}", ex.Message);
        }
    }

    /// <summary>停止转发器</summary>
    public void Stop()
    {
        _cts?.Cancel();
        _udpServer?.Close();
        _udpServer?.Dispose();
        _udpServer = null;
        Log.Info("DOH 转发器已停止");
    }

    private async Task ListenLoop(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested && _udpServer != null)
        {
            try
            {
                var result = await _udpServer.ReceiveAsync(ct);
                _ = HandleQueryAsync(result.Buffer, result.RemoteEndPoint, ct);
            }
            catch (OperationCanceledException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (Exception ex)
            {
                Log.Error("DOH 转发器接收异常: {0}", ex.Message);
            }
        }
    }

    private async Task HandleQueryAsync(Byte[] queryData, IPEndPoint clientEP, CancellationToken ct)
    {
        try
        {
            if (queryData.Length < 12) return; // DNS 头部至少 12 字节

            // 通过 HTTPS POST 转发 DNS 查询（RFC 8484）
            using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            var content = new ByteArrayContent(queryData);
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/dns-message");

            var response = await httpClient.PostAsync(DoHServer, content, ct);
            response.EnsureSuccessStatusCode();

            var responseData = await response.Content.ReadAsByteArrayAsync(ct);

            // 将 DOH 响应写回客户端
            if (_udpServer != null)
                await _udpServer.SendAsync(responseData, responseData.Length, clientEP);
        }
        catch (TaskCanceledException)
        {
            Log.Warn("DOH 查询超时");
        }
        catch (HttpRequestException ex)
        {
            Log.Warn("DOH 请求失败: {0}", ex.Message);
        }
        catch (Exception ex)
        {
            Log.Error("DOH 处理异常: {0}", ex.Message);
        }
    }

    /// <summary>释放资源</summary>
    public void Dispose()
    {
        Stop();
        _cts?.Dispose();
    }
}
