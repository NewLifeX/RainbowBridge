using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class StatAggregatorTests
{
    [Fact(DisplayName = "StatAggregator_构造_创建成功")]
    public void Constructor_Success()
    {
        var aggregator = new StatAggregator();
        Assert.NotNull(aggregator);
    }

    [Fact(DisplayName = "StatAggregator_StartStop_不抛异常")]
    public void StartStop_NoException()
    {
        var aggregator = new StatAggregator();
        aggregator.Start();
        aggregator.Stop();
    }

    [Fact(DisplayName = "StatAggregator_重复Start_不抛异常")]
    public void StartTwice_NoException()
    {
        var aggregator = new StatAggregator();
        aggregator.Start();
        aggregator.Start(); // 重复启动应安全跳过
        aggregator.Stop();
    }

    [Fact(DisplayName = "StatAggregator_连续StartStop_不抛异常")]
    public void MultipleStartStop_NoException()
    {
        var aggregator = new StatAggregator();
        aggregator.Start();
        aggregator.Stop();
        aggregator.Start();
        aggregator.Stop();
    }
}
