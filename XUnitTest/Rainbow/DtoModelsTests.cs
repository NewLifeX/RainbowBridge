using Rainbow;
using Xunit;

namespace XUnitTest.Rainbow;

public class DtoModelsTests
{
    [Fact(DisplayName = "PppoeStatus_默认构造")]
    public void PppoeStatus_Default() { var s = new PppoeStatus(); Assert.False(s.IsConnected); Assert.Equal("", s.PublicIp); }
    [Fact(DisplayName = "NetworkStats_默认构造")]
    public void NetworkStats_Default() { var s = new NetworkStats(); Assert.Equal(0L, s.RxSpeed); Assert.Equal(0L, s.TxSpeed); }
    [Fact(DisplayName = "SystemInfo_默认构造")]
    public void SystemInfo_Default() { var s = new SystemInfo(); Assert.Equal(0.0, s.CpuUsage); }
}
