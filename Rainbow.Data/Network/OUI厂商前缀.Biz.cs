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

public partial class OuiPrefix : Entity<OuiPrefix>
{
    #region 对象操作
    // 控制最大缓存数量，Find/FindAll查询方法在表行数小于该值时走实体缓存
    private static Int32 MaxCacheCount = 1000;

    static OuiPrefix()
    {
        // 累加字段，生成 Update xx Set Count=Count+1234 Where xxx
        //var df = Meta.Factory.AdditionalFields;
        //df.Add(nameof(Source));

        // 拦截器 UserInterceptor、TimeInterceptor、IPInterceptor
        Meta.Interceptors.Add<TimeInterceptor>();

        // 实体缓存
        // var ec = Meta.Cache;
        // ec.Expire = 60;

        // 单对象缓存
        var sc = Meta.SingleCache;
        // sc.Expire = 60;
        sc.FindSlaveKeyMethod = k => Find(_.Oui == k);
        sc.GetSlaveKeyMethod = e => e.Oui;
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
        // CheckExist(method == DataMethod.Insert, nameof(Oui));

        return true;
    }

    ///// <summary>首次连接数据库时初始化数据，仅用于实体类重载，用户不应该调用该方法</summary>
    //[EditorBrowsable(EditorBrowsableState.Never)]
    //protected override void InitData()
    //{
    //    // InitData一般用于当数据表没有数据时添加一些默认数据，该实体类的任何第一次数据库操作都会触发该方法，默认异步调用
    //    if (Meta.Session.Count > 0) return;

    //    if (XTrace.Debug) XTrace.WriteLine("开始初始化OuiPrefix[OUI厂商前缀]数据……");

    //    var entity = new OuiPrefix();
    //    entity.Oui = "abc";
    //    entity.Vendor = "abc";
    //    entity.Source = 0;
    //    entity.Insert();

    //    if (XTrace.Debug) XTrace.WriteLine("完成初始化OuiPrefix[OUI厂商前缀]数据！");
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

    // Select Count(Id) as Id,Category From OuiPrefix Where CreateTime>'2020-01-24 00:00:00' Group By Category Order By Id Desc limit 20
    //static readonly FieldCache<OuiPrefix> _CategoryCache = new(nameof(Category))
    //{
    //Where = _.CreateTime > DateTime.Today.AddDays(-30) & Expression.Empty
    //};

    ///// <summary>获取类别列表，字段缓存10分钟，分组统计数据最多的前20种，用于魔方前台下拉选择</summary>
    ///// <returns></returns>
    //public static IDictionary<String, String> GetCategoryList() => _CategoryCache.FindAllName();
    #endregion

    #region 业务操作

    /// <summary>批量 Upsert OUI 记录。已存在的更新厂商名和来源，不存在的插入</summary>
    /// <param name="records">OUI → 厂商名 映射</param>
    /// <param name="source">数据来源（0=内嵌，1=IEEE）</param>
    /// <returns>写入记录数</returns>
    public static Int32 BatchUpsert(Dictionary<String, String> records, Int32 source)
    {
        if (records == null || records.Count == 0) return 0;

        var count = 0;
        var now = DateTime.Now;

        foreach (var kv in records)
        {
            var oui = kv.Key;
            var vendor = kv.Value;
            if (oui.IsNullOrEmpty() || vendor.IsNullOrEmpty()) continue;

            var entity = FindByOui(oui);
            if (entity != null)
            {
                // 更新
                entity.Vendor = vendor;
                entity.Source = source;
                entity.UpdateTime = now;
                entity.Update();
            }
            else
            {
                // 插入
                entity = new OuiPrefix
                {
                    Oui = oui,
                    Vendor = vendor,
                    Source = source,
                    CreateTime = now,
                    UpdateTime = now,
                };
                entity.Insert();
            }
            count++;
        }

        return count;
    }

    /// <summary>批量插入 OUI 记录。配合 DeleteBySource 使用，先删后插，避免唯一索引冲突</summary>
    /// <param name="records">OUI → 厂商名 映射</param>
    /// <param name="source">数据来源</param>
    /// <returns>写入记录数</returns>
    public static Int32 BatchInsert(Dictionary<String, String> records, Int32 source)
    {
        if (records == null || records.Count == 0) return 0;

        var now = DateTime.Now;
        var list = new List<OuiPrefix>(records.Count);

        foreach (var kv in records)
        {
            var oui = kv.Key;
            var vendor = kv.Value;
            if (oui.IsNullOrEmpty() || vendor.IsNullOrEmpty()) continue;

            list.Add(new OuiPrefix
            {
                Oui = oui,
                Vendor = vendor,
                Source = source,
                CreateTime = now,
                UpdateTime = now,
            });
        }

        if (list.Count == 0) return 0;

        // XCode 集合扩展方法，内部走 BatchInsert 批量 SQL
        list.Insert();

        return list.Count;
    }

    /// <summary>清空指定来源的所有记录</summary>
    /// <param name="source">数据来源</param>
    /// <returns>删除记录数</returns>
    public static Int32 DeleteBySource(Int32 source)
    {
        return (Int32)Delete(_.Source == source);
    }

    /// <summary>获取指定来源的记录数</summary>
    /// <param name="source">数据来源</param>
    /// <returns>记录数</returns>
    public static Int32 GetCountBySource(Int32 source)
    {
        return (Int32)FindCount(_.Source == source);
    }

    /// <summary>获取全量 OUI 字典（OUI → 厂商名）</summary>
    /// <returns>OUI 映射字典</returns>
    public static Dictionary<String, String> GetAllAsDictionary()
    {
        var list = FindAll();
        var dict = new Dictionary<String, String>(list.Count, StringComparer.OrdinalIgnoreCase);
        foreach (var item in list)
        {
            if (!item.Oui.IsNullOrEmpty() && !item.Vendor.IsNullOrEmpty())
                dict[item.Oui] = item.Vendor;
        }
        return dict;
    }
    #endregion
}
