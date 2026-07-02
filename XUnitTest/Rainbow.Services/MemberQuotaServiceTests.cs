using Rainbow.Entity;
using Rainbow.Services;
using Xunit;

namespace XUnitTest.Rainbow.Services;

public class MemberQuotaServiceTests : IDisposable
{
    private readonly MemberQuotaService _service;

    public MemberQuotaServiceTests()
    {
        _service = new MemberQuotaService();
    }

    public void Dispose()
    {
        _service.Stop();

        // 清理测试数据
        try
        {
            var testMembers = Member.FindAll(Member._.Name.StartsWith("QUOTA_TEST_"));
            foreach (var m in testMembers) m.Delete();

            var testDevices = Device.FindAll(Device._.Name.StartsWith("QUOTA_TEST_"));
            foreach (var d in testDevices) d.Delete();
        }
        catch
        {
            // 忽略
        }
    }

    [Fact(DisplayName = "MemberQuotaService_配额为0_不限流量返回false")]
    public void QuotaZero_ReturnsFalse()
    {
        var member = new Member
        {
            Name = $"QUOTA_TEST_{Guid.NewGuid():N}"[..20],
            DisplayName = "无限流量用户",
            Role = "Child",
            MonthlyQuota = 0,
            Enable = true
        };
        member.Insert();

        var result = _service.CheckMemberQuota(member);

        Assert.False(result);

        member.Delete();
    }

    [Fact(DisplayName = "MemberQuotaService_配额未超_返回false")]
    public void QuotaNotExceeded_ReturnsFalse()
    {
        var member = new Member
        {
            Name = $"QUOTA_TEST_{Guid.NewGuid():N}"[..20],
            DisplayName = "未超流量用户",
            Role = "Child",
            MonthlyQuota = 1024L * 1024 * 1024 * 100, // 100GB
            Enable = true
        };
        member.Insert();

        // 没有流量数据，不会超限
        var result = _service.CheckMemberQuota(member);

        Assert.False(result);

        member.Delete();
    }

    [Fact(DisplayName = "MemberQuotaService_GetMonthlyUsage_无数据返回0")]
    public void GetMonthlyUsage_NoData_ReturnsZero()
    {
        var monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        var usage = _service.GetMonthlyUsage(-1, monthStart, DateTime.Now);

        Assert.Equal(0, usage);
    }

    [Fact(DisplayName = "MemberQuotaService_Start_不抛异常")]
    public void Start_NoThrow()
    {
        var ex = Record.Exception(() => _service.Start());
        Assert.Null(ex);
    }

    [Fact(DisplayName = "MemberQuotaService_CheckAllMembers_不抛异常")]
    public void CheckAllMembers_NoThrow()
    {
        var ex = Record.Exception(() => _service.CheckAllMembers(null));
        Assert.Null(ex);
    }
}
