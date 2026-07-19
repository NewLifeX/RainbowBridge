namespace Rainbow.Entity.Models;

/// <summary>上游 DNS 协议类型</summary>
public enum DnsUpstreamProtocol
{
    /// <summary>明文 UDP/TCP DNS（标准 dnsmasq server=）</summary>
    Plain = 0,

    /// <summary>DNS-over-HTTPS（需 .NET 转发器或外部代理）</summary>
    DOH = 1,

    /// <summary>DNS-over-TLS（需 .NET 转发器或外部代理）</summary>
    DOT = 2,
}
