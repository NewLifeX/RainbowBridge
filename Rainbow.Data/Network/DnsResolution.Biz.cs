using System;
using System.Collections.Generic;
using System.Linq;
using NewLife;
using XCode;
using XCode.Configuration;
using XCode.Membership;

namespace Rainbow.Entity;

public partial class DnsResolution : Entity<DnsResolution>
{
    #region 对象操作
    static DnsResolution()
    {
        var df = Meta.Factory.AdditionalFields;
        df.Add(nameof(HitCount));

        Meta.Interceptors.Add(new UserInterceptor { AllowEmpty = false });
        Meta.Interceptors.Add<TimeInterceptor>();
        Meta.Interceptors.Add<TraceInterceptor>();
    }
    #endregion

    #region 扩展查询
    /// <summary>按 IP 查找所有关联域名，按最后观测时间降序</summary>
    public static IList<DnsResolution> FindByIp(String ip)
    {
        if (ip.IsNullOrEmpty()) return [];
        return FindAll(_.IP == ip, _.LastSeen.Desc(), null, 0, 0);
    }

    /// <summary>按 IP 查找最新一条域名</summary>
    public static DnsResolution? FindLatestByIp(String ip)
    {
        if (ip.IsNullOrEmpty()) return null;
        return Find(_.IP == ip, _.LastSeen.Desc());
    }

    /// <summary>按条件查询 DNS 解析记录</summary>
    public static IList<DnsResolution> Search(String? domain, String? ip, Int32 pageIndex = 1, Int32 pageSize = 50)
    {
        var exp = new WhereExpression();
        if (!domain.IsNullOrEmpty()) exp &= _.Domain.Contains(domain);
        if (!ip.IsNullOrEmpty()) exp &= _.IP.Contains(ip);
        return FindAll(exp, _.LastSeen.Desc(), null, (pageIndex - 1) * pageSize, pageSize);
    }

    /// <summary>按条件统计总数</summary>
    public static Int32 SearchCount(String? domain, String? ip)
    {
        var exp = new WhereExpression();
        if (!domain.IsNullOrEmpty()) exp &= _.Domain.Contains(domain);
        if (!ip.IsNullOrEmpty()) exp &= _.IP.Contains(ip);
        return (Int32)FindCount(exp);
    }

    /// <summary>按域名和 IP 查找或创建解析记录</summary>
    public static DnsResolution Upsert(String domain, String ip, String queryType)
    {
        if (domain.IsNullOrEmpty() || ip.IsNullOrEmpty()) return null!;
        var entity = Find(_.Domain == domain & _.IP == ip & _.QueryType == queryType);
        if (entity != null)
        {
            entity.HitCount++;
            entity.LastSeen = DateTime.Now;
            entity.Update();
            return entity;
        }
        entity = new DnsResolution { Domain = domain, IP = ip, QueryType = queryType ?? "A", LastSeen = DateTime.Now, HitCount = 1 };
        entity.Insert();
        return entity;
    }
    #endregion
}
