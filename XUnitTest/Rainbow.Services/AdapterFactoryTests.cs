using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class AdapterFactoryTests
{
    [Fact(DisplayName = "AdapterFactory_Create_返回适配器实例")]
    public void Create_ReturnsAdapter()
    {
        var adapter = AdapterFactory.Create();
        Assert.NotNull(adapter);
    }

    [Fact(DisplayName = "AdapterFactory_Create_两次调用返回同一实例")]
    public void Create_Twice_ReturnsSame()
    {
        var adapter1 = AdapterFactory.Create();
        var adapter2 = AdapterFactory.Create();
        Assert.Same(adapter1, adapter2);
    }

    [Fact(DisplayName = "AdapterFactory_Create_实例支持GetSystemInfo")]
    public void Create_GetSystemInfo_Works()
    {
        var adapter = AdapterFactory.Create();
        var info = adapter.GetSystemInfo();
        Assert.NotNull(info);
    }

    [Fact(DisplayName = "AdapterFactory_Create_实例支持GetCapabilities")]
    public void Create_GetCapabilities_Works()
    {
        var adapter = AdapterFactory.Create();
        var caps = adapter.GetCapabilities();
        Assert.NotNull(caps);
    }
}
