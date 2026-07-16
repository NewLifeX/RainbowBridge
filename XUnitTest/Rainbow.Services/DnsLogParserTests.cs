using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class DnsLogParserTests
{
    [Fact(DisplayName = "DnsLogParser_构造_创建成功")]
    public void Constructor_Success()
    {
        var parser = new DnsLogParser();
        Assert.NotNull(parser);
    }

    [Fact(DisplayName = "DnsLogParser_StartStop_不抛异常")]
    public void StartStop_NoException()
    {
        var parser = new DnsLogParser();
        // Start 和 Stop 不会抛出异常（即使日志文件不存在）
        parser.Start();
        parser.Stop();
    }

    [Fact(DisplayName = "DnsLogParser_重复Start_不抛异常")]
    public void StartTwice_NoException()
    {
        var parser = new DnsLogParser();
        parser.Start();
        parser.Start(); // 第二次调用应跳过
        parser.Stop();
    }
}
