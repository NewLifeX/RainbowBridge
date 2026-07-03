using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rainbow.Services;

/// <summary>路由管理接口。各平台实现路由表的增删查操作</summary>
public interface INetworkRouteManager
{
    /// <summary>获取所有路由条目</summary>
    /// <returns>路由信息列表</returns>
    Task<List<RouteInfo>> GetRoutesAsync();

    /// <summary>获取默认路由</summary>
    /// <returns>默认路由信息，无默认路由返回 null</returns>
    Task<RouteInfo?> GetDefaultRouteAsync();

    /// <summary>添加路由</summary>
    /// <param name="network">目标网段（CIDR 格式，如 192.168.1.0/24）</param>
    /// <param name="gateway">网关地址</param>
    /// <param name="interfaceName">出接口名称，可选</param>
    /// <param name="metric">路由 metric，默认 0</param>
    /// <returns>是否成功</returns>
    Task<Boolean> AddRouteAsync(String network, String gateway, String? interfaceName = null, Int32 metric = 0);

    /// <summary>删除路由</summary>
    /// <param name="network">目标网段</param>
    /// <param name="gateway">网关地址，可选</param>
    /// <returns>是否成功</returns>
    Task<Boolean> DeleteRouteAsync(String network, String? gateway = null);

    /// <summary>修改默认路由</summary>
    /// <param name="gateway">新网关地址</param>
    /// <param name="metric">路由 metric</param>
    /// <returns>是否成功</returns>
    Task<Boolean> SetDefaultRouteAsync(String gateway, Int32 metric = 0);
}

/// <summary>路由条目 DTO</summary>
public class RouteInfo
{
    /// <summary>目标网段</summary>
    public String Network { get; set; } = String.Empty;

    /// <summary>网关地址</summary>
    public String Gateway { get; set; } = String.Empty;

    /// <summary>出接口</summary>
    public String InterfaceName { get; set; } = String.Empty;

    /// <summary>路由 metric</summary>
    public Int32 Metric { get; set; }

    /// <summary>路由来源（如 kernel/static/dhcp）</summary>
    public String Source { get; set; } = String.Empty;

    /// <summary>是否为默认路由</summary>
    public Boolean IsDefault { get; set; }
}
