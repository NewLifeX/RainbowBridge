using Rainbow;
using Xunit;

namespace XUnitTest.Rainbow;

public class DtoModelsTests
{
    [Fact(DisplayName = "PppoeStatus_默认构造")]
    public void PppoeStatus_Default() { var s = new PppoeStatus(); Assert.False(s.IsConnected); Assert.Equal("", s.PublicIp); Assert.Equal("", s.InterfaceName); Assert.Equal(0L, s.ConnectedSeconds); }
    [Fact(DisplayName = "PppoeStatus_设置属性")]
    public void PppoeStatus_SetProperties() { var s = new PppoeStatus { IsConnected = true, PublicIp = "1.2.3.4", InterfaceName = "ppp0", ConnectedSeconds = 3600 }; Assert.True(s.IsConnected); Assert.Equal("1.2.3.4", s.PublicIp); Assert.Equal("ppp0", s.InterfaceName); Assert.Equal(3600, s.ConnectedSeconds); }
    [Fact(DisplayName = "NetworkStats_默认构造")]
    public void NetworkStats_Default() { var s = new NetworkStats(); Assert.Equal(0L, s.RxSpeed); Assert.Equal(0L, s.TxSpeed); }
    [Fact(DisplayName = "SystemInfo_默认构造")]
    public void SystemInfo_Default() { var s = new SystemInfo(); Assert.Equal(0.0, s.CpuUsage); }
}
