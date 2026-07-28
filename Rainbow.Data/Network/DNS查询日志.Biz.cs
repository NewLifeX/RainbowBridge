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

public partial class DnsQueryLog : Entity<DnsQueryLog>
{
    #region 对象操作
    static DnsQueryLog()
    {
        Meta.Table.DataTable.InsertOnly = true;

        // 拦截器 UserInterceptor、TimeInterceptor、IPInterceptor
        Meta.Interceptors.Add<TimeInterceptor>();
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

        return true;
    }

    ///// <summary>首次连接数据库时初始化数据，仅用于实体类重载，用户不应该调用该方法</summary>
    //[EditorBrowsable(EditorBrowsableState.Never)]
    //protected override void InitData()
    //{
    //    // InitData一般用于当数据表没有数据时添加一些默认数据，该实体类的任何第一次数据库操作都会触发该方法，默认异步调用
    //    if (Meta.Session.Count > 0) return;

    //    if (XTrace.Debug) XTrace.WriteLine("开始初始化DnsQueryLog[DNS查询日志]数据……");

    //    var entity = new DnsQueryLog();
    //    entity.Id = 0;
    //    entity.QueryTime = DateTime.Now;
    //    entity.ClientIP = "abc";
    //    entity.Domain = "abc";
    //    entity.QueryType = "abc";
    //    entity.ReplyIP = "abc";
    //    entity.ReplyCode = "abc";
    //    entity.Insert();

    //    if (XTrace.Debug) XTrace.WriteLine("完成初始化DnsQueryLog[DNS查询日志]数据！");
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

    #region 高级查询
    // 以下为仅为方便调试 Box 用的 Select 方法，无需发布
    // Select Count(Id) as Id,ClientIP From DnsQueryLog Where QueryTime>'2020-01-24 00:00:00' Group By ClientIP Order By Id Desc limit 20
    #endregion

    #region 数据清理
    #endregion
}
