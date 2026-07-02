using System;
using System.Collections.Generic;
using System.Linq;
using NewLife;
using NewLife.Log;
using NewLife.Threading;
using Rainbow.Entity;

namespace Rainbow.Services;

/// <summary>成员配额管理。检查月度流量配额，超出后自动处理</summary>
public class MemberQuotaService
{
    private TimerX? _timer;

    /// <summary>启动配额检查，每小时检查一次</summary>
    public void Start()
    {
        if (_timer != null) return;

        _timer = new TimerX(CheckAllMembers, null, 60_000, 3600_000) { Async = true };
        XTrace.WriteLine("MemberQuotaService: 已启动，每小时检查成员配额");
    }

    /// <summary>停止配额检查</summary>
    public void Stop()
    {
        _timer?.Dispose();
        _timer = null;
    }

    /// <summary>检查所有成员配额</summary>
    public void CheckAllMembers(Object? state)
    {
        try
        {
            var members = Member.FindAll(Member._.Enable == true);
            if (members == null || members.Count == 0) return;

            var monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var now = DateTime.Now;

            foreach (var member in members)
            {
                try
                {
                    CheckMemberQuota(member, monthStart, now);
                }
                catch (Exception ex)
                {
                    XTrace.WriteException(ex);
                }
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }
    }

    /// <summary>检查单个成员配额，返回是否超限</summary>
    /// <param name="member">成员</param>
    /// <returns>是否超出月度配额</returns>
    public Boolean CheckMemberQuota(Member member)
    {
        var monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        return CheckMemberQuota(member, monthStart, DateTime.Now);
    }

    private Boolean CheckMemberQuota(Member member, DateTime monthStart, DateTime now)
    {
        // 配额为 0 表示不限
        if (member.MonthlyQuota <= 0) return false;

        // 查询当月该成员的总流量（从 MemberDayStat 汇总）
        var totalBytes = GetMonthlyUsage(member.Id, monthStart, now);

        if (totalBytes > member.MonthlyQuota)
        {
            XTrace.WriteLine("MemberQuotaService: 成员 {0} 已超出月度配额 {1:n0} / {2:n0} 字节",
                member.DisplayName ?? member.Name, totalBytes, member.MonthlyQuota);

            // 超出配额：拉黑该成员的所有在线设备
            BlockMemberDevices(member.Id);

            return true;
        }

        return false;
    }

    /// <summary>获取成员本月已用流量（字节）</summary>
    /// <param name="memberId">成员 ID</param>
    /// <param name="monthStart">月初时间</param>
    /// <param name="now">当前时间</param>
    /// <returns>已用字节数</returns>
    public Int64 GetMonthlyUsage(Int32 memberId, DateTime monthStart, DateTime now)
    {
        var totalBytes = 0L;

        try
        {
            // 从 MemberDayStat 汇总当月流量
            var stats = MemberDayStat.FindAll(
                MemberDayStat._.MemberId == memberId &
                MemberDayStat._.StatDay >= monthStart &
                MemberDayStat._.StatDay <= now);

            if (stats != null && stats.Count > 0)
            {
                foreach (var stat in stats)
                {
                    if (stat.RxBytes > 0) totalBytes += stat.RxBytes;
                    if (stat.TxBytes > 0) totalBytes += stat.TxBytes;
                }
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        return totalBytes;
    }

    /// <summary>拉黑成员的所有在线设备</summary>
    /// <param name="memberId">成员 ID</param>
    public Int32 BlockMemberDevices(Int32 memberId)
    {
        var blocked = 0;

        try
        {
            var devices = Device.FindAll(
                Device._.MemberId == memberId &
                Device._.Online == true &
                Device._.Enable == true);

            if (devices == null || devices.Count == 0) return 0;

            foreach (var device in devices)
            {
                try
                {
                    device.Enable = false;
                    device.Save();
                    blocked++;
                }
                catch (Exception ex)
                {
                    XTrace.WriteException(ex);
                }
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        if (blocked > 0)
            XTrace.WriteLine("MemberQuotaService: 已拉黑成员 {0} 的 {1} 个设备", memberId, blocked);

        return blocked;
    }
}
