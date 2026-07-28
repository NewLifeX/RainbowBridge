using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Xml.Serialization;
using NewLife;
using NewLife.Data;
using NewLife.Log;
using NewLife.Model;
using NewLife.Reflection;
using NewLife.Threading;
using NewLife.Web;
using XCode;
using XCode.Cache;
using XCode.Configuration;
using XCode.DataAccessLayer;
using XCode.Membership;
using XCode.Shards;

namespace Rainbow.Entity;

public partial class DnsResolution : Entity<DnsResolution>
{
    #region 对象操作
    // 控制最大缓存数量，Find/FindAll查询方法在表行数小于该值时走实体缓存
    private static Int32 MaxCacheCount = 1000;

    static DnsResolution()
    {
        // 累加字段，生成 Update xx Set Count=Count+1234 Where xxx
        //var df = Meta.Factory.AdditionalFields;
        //df.Add(nameof(HitCount));

        // 拦截器 UserInterceptor、TimeInterceptor、IPInterceptor
        Meta.Interceptors.Add<TimeInterceptor>();

        // 实体缓存
        // var ec = Meta.Cache;
        // ec.Expire = 60;
    }

    /// <summary>验证并修补数据，返回验证结果，或者通过抛出异常的方式提示验证失败。</summary>
    /// <param name="method">添删改方法</param>
    public override Boolean Valid(DataMethod method)
    {
        //if (method == DataMethod.Delete) return true;
        // 如果没有脏数据，则不需要进行任何处理
        if (!HasDirty) return true;

        // 建议先调用基类方法，基类方法会做一些统一处理
        if (!base.Valid(method)) return false;

        // 在新插入数据或者修改了指定字段时进行修正
        //if (method == DataMethod.Insert && !Dirtys[nameof(CreateTime)]) CreateTime = DateTime.Now;
        //if (!Dirtys[nameof(UpdateTime)]) UpdateTime = DateTime.Now;

        // 检查唯一索引
        // CheckExist(method == DataMethod.Insert, nameof(Domain), nameof(IP), nameof(QueryType));

        return true;
    }

    ///// <summary>首次连接数据库时初始化数据，仅用于实体类重载，用户不应该调用该方法</summary>
    //[EditorBrowsable(EditorBrowsableState.Never)]
    //protected override void InitData()
    //{
    //    // InitData一般用于当数据表没有数据时添加一些默认数据，该实体类的任何第一次数据库操作都会触发该方法，默认异步调用
    //    if (Meta.Session.Count > 0) return;

    //    if (XTrace.Debug) XTrace.WriteLine("开始初始化DnsResolution[DNS解析表]数据……");

    //    var entity = new DnsResolution();
    //    entity.Domain = "abc";
    //    entity.IP = "abc";
    //    entity.QueryType = "abc";
    //    entity.LastSeen = DateTime.Now;
    //    entity.HitCount = 0;
    //    entity.Insert();

    //    if (XTrace.Debug) XTrace.WriteLine("完成初始化DnsResolution[DNS解析表]数据！");
    //}

    ///// <summary>已重载。基类先调用Valid(true)验证数据，然后在事务保护内调用OnInsert</summary>
    ///// <returns></returns>
    //public override Int32 Insert()
    //{
    //    return base.Insert();
    //}

    ///// <summary>已重载。在事务保护范围内处理业务，位于Valid之后</summary>
    ///// <returns></returns>
    //protected override Int32 OnDelete()
    //{
    //    return base.OnDelete();
    //}
    #endregion

    #region 扩展属性
    #endregion

    #region 高级查询

    // Select Count(Id) as Id,Domain From DnsResolution Where CreateTime>'2020-01-24 00:00:00' Group By Domain Order By Id Desc limit 20
    static readonly FieldCache<DnsResolution> _DomainCache = new(nameof(Domain))
    {
        //Where = _.CreateTime > DateTime.Today.AddDays(-30) & Expression.Empty
    };

    /// <summary>获取域名列表，字段缓存10分钟，分组统计数据最多的前20种，用于魔方前台下拉选择</summary>
    /// <returns></returns>
    public static IDictionary<String, String> GetDomainList() => _DomainCache.FindAllName();

    // Select Count(Id) as Id,IP From DnsResolution Where CreateTime>'2020-01-24 00:00:00' Group By IP Order By Id Desc limit 20
    static readonly FieldCache<DnsResolution> _IPCache = new(nameof(IP))
    {
        //Where = _.CreateTime > DateTime.Today.AddDays(-30) & Expression.Empty
    };

    /// <summary>获取解析IP列表，字段缓存10分钟，分组统计数据最多的前20种，用于魔方前台下拉选择</summary>
    /// <returns></returns>
    public static IDictionary<String, String> GetIPList() => _IPCache.FindAllName();
    #endregion

    #region 业务操作
    /// <summary>搜索 DNS 解析记录（分页）</summary>
    /// <param name="domain">域名（模糊匹配）</param>
    /// <param name="ip">IP 地址（模糊匹配）</param>
    /// <param name="pageIndex">页码</param>
    /// <param name="pageSize">每页条数</param>
    /// <returns>解析记录列表</returns>
    public static IList<DnsResolution> Search(String? domain, String? ip, Int32 pageIndex = 1, Int32 pageSize = 50)
    {
        var exp = new WhereExpression();
        if (!domain.IsNullOrEmpty()) exp &= _.Domain.Contains(domain);
        if (!ip.IsNullOrEmpty()) exp &= _.IP.Contains(ip);
        return FindAll(exp, _.LastSeen.Desc(), null, 0, pageSize);
    }

    /// <summary>搜索 DNS 解析记录总数</summary>
    /// <param name="domain">域名（模糊匹配）</param>
    /// <param name="ip">IP 地址（模糊匹配）</param>
    /// <returns>记录总数</returns>
    public static Int64 SearchCount(String? domain, String? ip)
    {
        var exp = new WhereExpression();
        if (!domain.IsNullOrEmpty()) exp &= _.Domain.Contains(domain);
        if (!ip.IsNullOrEmpty()) exp &= _.IP.Contains(ip);
        return FindCount(exp, null, null, 0, 0);
    }

    /// <summary>按 IP 查询最新的域名解析记录</summary>
    /// <param name="ip">IP 地址</param>
    /// <returns>解析记录，未找到返回 null</returns>
    public static DnsResolution? FindLatestByIp(String ip)
    {
        if (ip.IsNullOrEmpty()) return null;
        var list = FindAll(_.IP == ip, _.LastSeen.Desc(), null, 0, 1);
        return list?.FirstOrDefault();
    }

    /// <summary>更新或插入解析记录（域名+IP+查询类型唯一）</summary>
    /// <param name="domain">域名</param>
    /// <param name="ip">解析到的 IP</param>
    /// <param name="queryType">查询类型（A/AAAA/MX 等）</param>
    /// <returns>更新后的实体</returns>
    public static DnsResolution Upsert(String domain, String ip, String queryType)
    {
        if (domain.IsNullOrEmpty() || ip.IsNullOrEmpty()) throw new ArgumentNullException(domain.IsNullOrEmpty() ? nameof(domain) : nameof(ip));

        var entity = Find(_.Domain == domain & _.IP == ip & _.QueryType == queryType);
        if (entity != null)
        {
            entity.HitCount = (entity.HitCount + 1);
            entity.LastSeen = DateTime.Now;
            entity.Update();
            return entity;
        }

        entity = new DnsResolution
        {
            Domain = domain,
            IP = ip,
            QueryType = queryType,
            LastSeen = DateTime.Now,
            HitCount = 1,
        };
        entity.Insert();
        return entity;
    }
    #endregion
}
