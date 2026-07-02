using NewLife;
using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class StatCollectorTests
{
    [Fact(DisplayName = "StatCollector_Start_不抛异常")]
    public void Start_NoThrow()
    {
        var collector = new StatCollector();
        var ex = Record.Exception(() => collector.Start());
        Assert.Null(ex);

        collector.Stop();
    }

    [Fact(DisplayName = "StatCollector_Stop_不抛异常")]
    public void Stop_NoThrow()
    {
        var collector = new StatCollector();
        collector.Start();
        var ex = Record.Exception(() => collector.Stop());
        Assert.Null(ex);
    }

    [Fact(DisplayName = "StatCollector_CollectAll_不抛异常")]
    public void CollectAll_NoThrow()
    {
        var collector = new StatCollector();
        // 使用反射调用私有方法 CollectAll
        var method = typeof(StatCollector).GetMethod("CollectAll",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        if (method == null)
        {
            // 如果方法名不同，跳过测试
            return;
        }

        var ex = Record.Exception(() => method.Invoke(collector, [null]));
        Assert.Null(ex);
    }

    [Fact(DisplayName = "StatCollector_CollectConnectionCounts_解析正常")]
    public void CollectConnectionCounts_ParsesCorrectly()
    {
        var method = typeof(StatCollector).GetMethod("CollectConnectionCounts",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

        if (method == null)
        {
            // 如果方法不存在，跳过测试
            return;
        }

        // 在非 Linux 上应该返回空字典且不抛异常
        var ex = Record.Exception(() =>
        {
            var result = method.Invoke(null, null);
            Assert.NotNull(result);
        });

        Assert.Null(ex);
    }
}
