using System;
using System.Collections.Generic;
using System.Linq;
using NewLife;
using XCode;
using XCode.Configuration;

namespace Rainbow.Entity;

public partial class DnsQueryLog : Entity<DnsQueryLog>
{
    #region 对象操作
    static DnsQueryLog()
    {
    }
    #endregion

    #region 扩展查询
    /// <summary>按条件查询 DNS 查询日志</summary>
    /// <param name="start">开始时间</param>
    /// <param name="end">结束时间</param>
    /// <param name="clientIp">客户端 IP</param>
    /// <param name="domain">域名</param>
    /// <param name="pageIndex">页码</param>
    /// <param name="pageSize">每页条数</param>
    /// <returns>查询结果列表</returns>
    public static IList<DnsQueryLog> Search(DateTime? start, DateTime? end, String? clientIp, String? domain, Int32 pageIndex = 1, Int32 pageSize = 50)
    {
        var exp = new WhereExpression();
        if (start.HasValue) exp &= _.QueryTime >= start.Value;
        if (end.HasValue) exp &= _.QueryTime <= end.Value;
        if (!clientIp.IsNullOrEmpty()) exp &= _.ClientIP.Contains(clientIp);
        if (!domain.IsNullOrEmpty()) exp &= _.Domain.Contains(domain);
        return FindAll(exp, _.QueryTime.Desc(), null, (pageIndex - 1) * pageSize, pageSize);
    }

    /// <summary>按条件统计总数</summary>
    public static Int32 SearchCount(DateTime? start, DateTime? end, String? clientIp, String? domain)
    {
        var exp = new WhereExpression();
        if (start.HasValue) exp &= _.QueryTime >= start.Value;
        if (end.HasValue) exp &= _.QueryTime <= end.Value;
        if (!clientIp.IsNullOrEmpty()) exp &= _.ClientIP.Contains(clientIp);
        if (!domain.IsNullOrEmpty()) exp &= _.Domain.Contains(domain);
        return (Int32)FindCount(exp);
    }
    #endregion
}
