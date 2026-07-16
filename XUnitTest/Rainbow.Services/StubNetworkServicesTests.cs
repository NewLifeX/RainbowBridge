using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class StubNetworkServicesTests
{
    [Fact(DisplayName = "StubNetworkInterfaceManager_构造_创建成功")]
    public void StubInterfaceManager_Constructor()
    {
        var mgr = new StubNetworkInterfaceManager();
        Assert.NotNull(mgr);
    }

    [Fact(DisplayName = "StubNetworkRouteManager_构造_创建成功")]
    public void StubRouteManager_Constructor()
    {
        var mgr = new StubNetworkRouteManager();
        Assert.NotNull(mgr);
    }

    [Fact(DisplayName = "StubNetworkStatProvider_构造_创建成功")]
    public void StubStatProvider_Constructor()
    {
        var provider = new StubNetworkStatProvider();
        Assert.NotNull(provider);
    }
}
