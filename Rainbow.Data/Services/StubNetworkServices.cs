using System.Runtime.InteropServices;

namespace Rainbow.Services;

/// <summary>网口管理桩实现。非 Linux 平台或无具体实现时使用</summary>
public class StubNetworkInterfaceManager : INetworkInterfaceManager
{
    /// <summary>获取所有网口（桩实现返回空列表）</summary>
    public Task<List<NetworkInterfaceInfo>> GetInterfacesAsync() => Task.FromResult(new List<NetworkInterfaceInfo>());

    /// <summary>获取指定网口（桩实现返回 null）</summary>
    public Task<NetworkInterfaceInfo?> GetInterfaceAsync(String name) => Task.FromResult<NetworkInterfaceInfo?>(null);

    /// <summary>启用网口（桩实现返回 false）</summary>
    public Task<Boolean> EnableAsync(String name) => Task.FromResult(false);

    /// <summary>禁用网口（桩实现返回 false）</summary>
    public Task<Boolean> DisableAsync(String name) => Task.FromResult(false);
}

/// <summary>路由管理桩实现。非 Linux 平台或无具体实现时使用</summary>
public class StubNetworkRouteManager : INetworkRouteManager
{
    /// <summary>获取路由表（桩实现返回空列表）</summary>
    public Task<List<RouteInfo>> GetRoutesAsync() => Task.FromResult(new List<RouteInfo>());

    /// <summary>获取默认路由（桩实现返回 null）</summary>
    public Task<RouteInfo?> GetDefaultRouteAsync() => Task.FromResult<RouteInfo?>(null);

    /// <summary>添加路由（桩实现返回 false）</summary>
    public Task<Boolean> AddRouteAsync(String network, String gateway, String? interfaceName = null, Int32 metric = 0) => Task.FromResult(false);

    /// <summary>删除路由（桩实现返回 false）</summary>
    public Task<Boolean> DeleteRouteAsync(String network, String? gateway = null) => Task.FromResult(false);

    /// <summary>设置默认路由（桩实现返回 false）</summary>
    public Task<Boolean> SetDefaultRouteAsync(String gateway, Int32 metric = 0) => Task.FromResult(false);
}

/// <summary>网口流量统计桩实现。非 Linux 平台或无具体实现时使用</summary>
public class StubNetworkStatProvider : INetworkStatProvider
{
    /// <summary>获取网口流量统计（桩实现返回空列表）</summary>
    public Task<List<InterfaceStatData>> GetInterfaceStatsAsync() => Task.FromResult(new List<InterfaceStatData>());

    /// <summary>获取连接数（桩实现返回 0）</summary>
    public Int32 GetConnectionCount() => 0;
}
