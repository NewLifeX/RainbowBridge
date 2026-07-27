using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Web.Script.Serialization;
using System.Xml.Serialization;
using NewLife;
using NewLife.Data;
using XCode;
using XCode.Cache;
using XCode.Configuration;
using XCode.DataAccessLayer;

namespace Rainbow.Entity;

/// <summary>DNS黑名单。分类域名黑名单，内置+自定义</summary>
[Serializable]
[DataObject]
[Description("DNS黑名单。分类域名黑名单，内置+自定义")]
[BindIndex("IX_DnsBlacklist_Domain", false, "Domain")]
[BindIndex("IX_DnsBlacklist_Category_Enable", false, "Category,Enable")]
[BindIndex("IX_DnsBlacklist_Source", false, "Source")]
[BindIndex("IX_DnsBlacklist_Hits", false, "Hits")]
[BindIndex("IX_DnsBlacklist_UpdateTime", false, "UpdateTime")]
[BindTable("DnsBlacklist", Description = "DNS黑名单。分类域名黑名单，内置+自定义", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class DnsBlacklist
{
    #region 属性
    private Int32 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("Id", "编号", "")]
    public Int32 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _Domain;
    /// <summary>域名</summary>
    [DisplayName("域名")]
    [Description("域名")]
    [DataObjectField(false, false, true, 200)]
    [BindColumn("Domain", "域名", "", Master = true)]
    public String? Domain { get => _Domain; set { if (OnPropertyChanging("Domain", value)) { _Domain = value; OnPropertyChanged("Domain"); } } }

    private Rainbow.Entity.Models.MatchKinds _Kind;
    /// <summary>匹配方式。0精确/1通配/2正则/3关键词</summary>
    [DisplayName("匹配方式")]
    [Description("匹配方式。0精确/1通配/2正则/3关键词")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Kind", "匹配方式。0精确/1通配/2正则/3关键词", "")]
    public Rainbow.Entity.Models.MatchKinds Kind { get => _Kind; set { if (OnPropertyChanging("Kind", value)) { _Kind = value; OnPropertyChanged("Kind"); } } }

    private String? _Category;
    /// <summary>分类。Ad/Tracker/Malware/Adult/Custom</summary>
    [DisplayName("分类")]
    [Description("分类。Ad/Tracker/Malware/Adult/Custom")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("Category", "分类。Ad/Tracker/Malware/Adult/Custom", "")]
    public String? Category { get => _Category; set { if (OnPropertyChanging("Category", value)) { _Category = value; OnPropertyChanged("Category"); } } }

    private String? _Source;
    /// <summary>来源。BuiltIn/User</summary>
    [DisplayName("来源")]
    [Description("来源。BuiltIn/User")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("Source", "来源。BuiltIn/User", "")]
    public String? Source { get => _Source; set { if (OnPropertyChanging("Source", value)) { _Source = value; OnPropertyChanged("Source"); } } }

    private Int64 _Hits;
    /// <summary>命中次数</summary>
    [DisplayName("命中次数")]
    [Description("命中次数")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Hits", "命中次数", "")]
    public Int64 Hits { get => _Hits; set { if (OnPropertyChanging("Hits", value)) { _Hits = value; OnPropertyChanged("Hits"); } } }

    private DateTime _LastHit;
    /// <summary>最后命中</summary>
    [DisplayName("最后命中")]
    [Description("最后命中")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("LastHit", "最后命中", "")]
    public DateTime LastHit { get => _LastHit; set { if (OnPropertyChanging("LastHit", value)) { _LastHit = value; OnPropertyChanged("LastHit"); } } }

    private Int32 _Sort;
    /// <summary>排序</summary>
    [DisplayName("排序")]
    [Description("排序")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Sort", "排序", "")]
    public Int32 Sort { get => _Sort; set { if (OnPropertyChanging("Sort", value)) { _Sort = value; OnPropertyChanged("Sort"); } } }

    private Boolean _Enable;
    /// <summary>启用</summary>
    [DisplayName("启用")]
    [Description("启用")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Enable", "启用", "")]
    public Boolean Enable { get => _Enable; set { if (OnPropertyChanging("Enable", value)) { _Enable = value; OnPropertyChanged("Enable"); } } }

    private DateTime _LastSyncTime;
    /// <summary>最后扫描。最后一次从OS扫描同步到DB的时间</summary>
    [Category("扩展")]
    [DisplayName("最后扫描")]
    [Description("最后扫描。最后一次从OS扫描同步到DB的时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("LastSyncTime", "最后扫描。最后一次从OS扫描同步到DB的时间", "")]
    public DateTime LastSyncTime { get => _LastSyncTime; set { if (OnPropertyChanging("LastSyncTime", value)) { _LastSyncTime = value; OnPropertyChanged("LastSyncTime"); } } }

    private DateTime _LastWriteTime;
    /// <summary>最后写入。最后一次从DB写入OS系统的时间</summary>
    [Category("扩展")]
    [DisplayName("最后写入")]
    [Description("最后写入。最后一次从DB写入OS系统的时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("LastWriteTime", "最后写入。最后一次从DB写入OS系统的时间", "")]
    public DateTime LastWriteTime { get => _LastWriteTime; set { if (OnPropertyChanging("LastWriteTime", value)) { _LastWriteTime = value; OnPropertyChanged("LastWriteTime"); } } }

    private Int32 _CreateUserId;
    /// <summary>创建用户</summary>
    [Category("扩展")]
    [DisplayName("创建用户")]
    [Description("创建用户")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("CreateUserId", "创建用户", "")]
    public Int32 CreateUserId { get => _CreateUserId; set { if (OnPropertyChanging("CreateUserId", value)) { _CreateUserId = value; OnPropertyChanged("CreateUserId"); } } }

    private String? _CreateIp;
    /// <summary>创建地址</summary>
    [Category("扩展")]
    [DisplayName("创建地址")]
    [Description("创建地址")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("CreateIp", "创建地址", "")]
    public String? CreateIp { get => _CreateIp; set { if (OnPropertyChanging("CreateIp", value)) { _CreateIp = value; OnPropertyChanged("CreateIp"); } } }

    private DateTime _CreateTime;
    /// <summary>创建时间</summary>
    [Category("扩展")]
    [DisplayName("创建时间")]
    [Description("创建时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("CreateTime", "创建时间", "")]
    public DateTime CreateTime { get => _CreateTime; set { if (OnPropertyChanging("CreateTime", value)) { _CreateTime = value; OnPropertyChanged("CreateTime"); } } }

    private Int32 _UpdateUserId;
    /// <summary>更新用户</summary>
    [Category("扩展")]
    [DisplayName("更新用户")]
    [Description("更新用户")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("UpdateUserId", "更新用户", "")]
    public Int32 UpdateUserId { get => _UpdateUserId; set { if (OnPropertyChanging("UpdateUserId", value)) { _UpdateUserId = value; OnPropertyChanged("UpdateUserId"); } } }

    private String? _UpdateIp;
    /// <summary>更新地址</summary>
    [Category("扩展")]
    [DisplayName("更新地址")]
    [Description("更新地址")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("UpdateIp", "更新地址", "")]
    public String? UpdateIp { get => _UpdateIp; set { if (OnPropertyChanging("UpdateIp", value)) { _UpdateIp = value; OnPropertyChanged("UpdateIp"); } } }

    private DateTime _UpdateTime;
    /// <summary>更新时间</summary>
    [Category("扩展")]
    [DisplayName("更新时间")]
    [Description("更新时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("UpdateTime", "更新时间", "")]
    public DateTime UpdateTime { get => _UpdateTime; set { if (OnPropertyChanging("UpdateTime", value)) { _UpdateTime = value; OnPropertyChanged("UpdateTime"); } } }

    private String? _Remark;
    /// <summary>备注</summary>
    [Category("扩展")]
    [DisplayName("备注")]
    [Description("备注")]
    [DataObjectField(false, false, true, 500)]
    [BindColumn("Remark", "备注", "")]
    public String? Remark { get => _Remark; set { if (OnPropertyChanging("Remark", value)) { _Remark = value; OnPropertyChanged("Remark"); } } }
    #endregion

    #region 获取/设置 字段值
    /// <summary>获取/设置 字段值</summary>
    /// <param name="name">字段名</param>
    /// <returns></returns>
    public override Object? this[String name]
    {
        get => name switch
        {
            "Id" => _Id,
            "Domain" => _Domain,
            "Kind" => _Kind,
            "Category" => _Category,
            "Source" => _Source,
            "Hits" => _Hits,
            "LastHit" => _LastHit,
            "Sort" => _Sort,
            "Enable" => _Enable,
            "LastSyncTime" => _LastSyncTime,
            "LastWriteTime" => _LastWriteTime,
            "CreateUserId" => _CreateUserId,
            "CreateIp" => _CreateIp,
            "CreateTime" => _CreateTime,
            "UpdateUserId" => _UpdateUserId,
            "UpdateIp" => _UpdateIp,
            "UpdateTime" => _UpdateTime,
            "Remark" => _Remark,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToInt(); break;
                case "Domain": _Domain = Convert.ToString(value); break;
                case "Kind": _Kind = (Rainbow.Entity.Models.MatchKinds)value.ToInt(); break;
                case "Category": _Category = Convert.ToString(value); break;
                case "Source": _Source = Convert.ToString(value); break;
                case "Hits": _Hits = value.ToLong(); break;
                case "LastHit": _LastHit = value.ToDateTime(); break;
                case "Sort": _Sort = value.ToInt(); break;
                case "Enable": _Enable = value.ToBoolean(); break;
                case "LastSyncTime": _LastSyncTime = value.ToDateTime(); break;
                case "LastWriteTime": _LastWriteTime = value.ToDateTime(); break;
                case "CreateUserId": _CreateUserId = value.ToInt(); break;
                case "CreateIp": _CreateIp = Convert.ToString(value); break;
                case "CreateTime": _CreateTime = value.ToDateTime(); break;
                case "UpdateUserId": _UpdateUserId = value.ToInt(); break;
                case "UpdateIp": _UpdateIp = Convert.ToString(value); break;
                case "UpdateTime": _UpdateTime = value.ToDateTime(); break;
                case "Remark": _Remark = Convert.ToString(value); break;
                default: base[name] = value; break;
            }
        }
    }
    #endregion

    #region 关联映射
    #endregion

    #region 扩展查询
    /// <summary>根据编号查找</summary>
    /// <param name="id">编号</param>
    /// <returns>实体对象</returns>
    public static DnsBlacklist? FindById(Int32 id)
    {
        if (id < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Id == id);

        // 单对象缓存
        return Meta.SingleCache[id];

        //return Find(_.Id == id);
    }

    /// <summary>根据域名查找</summary>
    /// <param name="domain">域名</param>
    /// <returns>实体列表</returns>
    public static IList<DnsBlacklist> FindAllByDomain(String? domain)
    {
        if (domain == null) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.Domain.EqualIgnoreCase(domain));

        return FindAll(_.Domain == domain);
    }

    /// <summary>根据来源查找</summary>
    /// <param name="source">来源</param>
    /// <returns>实体列表</returns>
    public static IList<DnsBlacklist> FindAllBySource(String? source)
    {
        if (source == null) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.Source.EqualIgnoreCase(source));

        return FindAll(_.Source == source);
    }

    /// <summary>根据命中次数查找</summary>
    /// <param name="hits">命中次数</param>
    /// <returns>实体列表</returns>
    public static IList<DnsBlacklist> FindAllByHits(Int64 hits)
    {
        if (hits < 0) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.Hits == hits);

        return FindAll(_.Hits == hits);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="category">分类。Ad/Tracker/Malware/Adult/Custom</param>
    /// <param name="source">来源。BuiltIn/User</param>
    /// <param name="hits">命中次数</param>
    /// <param name="enable">启用</param>
    /// <param name="kind">匹配方式。0精确/1通配/2正则/3关键词</param>
    /// <param name="start">更新时间开始</param>
    /// <param name="end">更新时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<DnsBlacklist> Search(String? category, String? source, Int64 hits, Boolean? enable, Rainbow.Entity.Models.MatchKinds kind, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (!category.IsNullOrEmpty()) exp &= _.Category == category;
        if (!source.IsNullOrEmpty()) exp &= _.Source == source;
        if (hits >= 0) exp &= _.Hits == hits;
        if (enable != null) exp &= _.Enable == enable;
        if (kind >= 0) exp &= _.Kind == kind;
        exp &= _.UpdateTime.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得DNS黑名单字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>域名</summary>
        public static readonly Field Domain = FindByName("Domain");

        /// <summary>匹配方式。0精确/1通配/2正则/3关键词</summary>
        public static readonly Field Kind = FindByName("Kind");

        /// <summary>分类。Ad/Tracker/Malware/Adult/Custom</summary>
        public static readonly Field Category = FindByName("Category");

        /// <summary>来源。BuiltIn/User</summary>
        public static readonly Field Source = FindByName("Source");

        /// <summary>命中次数</summary>
        public static readonly Field Hits = FindByName("Hits");

        /// <summary>最后命中</summary>
        public static readonly Field LastHit = FindByName("LastHit");

        /// <summary>排序</summary>
        public static readonly Field Sort = FindByName("Sort");

        /// <summary>启用</summary>
        public static readonly Field Enable = FindByName("Enable");

        /// <summary>最后扫描。最后一次从OS扫描同步到DB的时间</summary>
        public static readonly Field LastSyncTime = FindByName("LastSyncTime");

        /// <summary>最后写入。最后一次从DB写入OS系统的时间</summary>
        public static readonly Field LastWriteTime = FindByName("LastWriteTime");

        /// <summary>创建用户</summary>
        public static readonly Field CreateUserId = FindByName("CreateUserId");

        /// <summary>创建地址</summary>
        public static readonly Field CreateIp = FindByName("CreateIp");

        /// <summary>创建时间</summary>
        public static readonly Field CreateTime = FindByName("CreateTime");

        /// <summary>更新用户</summary>
        public static readonly Field UpdateUserId = FindByName("UpdateUserId");

        /// <summary>更新地址</summary>
        public static readonly Field UpdateIp = FindByName("UpdateIp");

        /// <summary>更新时间</summary>
        public static readonly Field UpdateTime = FindByName("UpdateTime");

        /// <summary>备注</summary>
        public static readonly Field Remark = FindByName("Remark");

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }

    /// <summary>取得DNS黑名单字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>域名</summary>
        public const String Domain = "Domain";

        /// <summary>匹配方式。0精确/1通配/2正则/3关键词</summary>
        public const String Kind = "Kind";

        /// <summary>分类。Ad/Tracker/Malware/Adult/Custom</summary>
        public const String Category = "Category";

        /// <summary>来源。BuiltIn/User</summary>
        public const String Source = "Source";

        /// <summary>命中次数</summary>
        public const String Hits = "Hits";

        /// <summary>最后命中</summary>
        public const String LastHit = "LastHit";

        /// <summary>排序</summary>
        public const String Sort = "Sort";

        /// <summary>启用</summary>
        public const String Enable = "Enable";

        /// <summary>最后扫描。最后一次从OS扫描同步到DB的时间</summary>
        public const String LastSyncTime = "LastSyncTime";

        /// <summary>最后写入。最后一次从DB写入OS系统的时间</summary>
        public const String LastWriteTime = "LastWriteTime";

        /// <summary>创建用户</summary>
        public const String CreateUserId = "CreateUserId";

        /// <summary>创建地址</summary>
        public const String CreateIp = "CreateIp";

        /// <summary>创建时间</summary>
        public const String CreateTime = "CreateTime";

        /// <summary>更新用户</summary>
        public const String UpdateUserId = "UpdateUserId";

        /// <summary>更新地址</summary>
        public const String UpdateIp = "UpdateIp";

        /// <summary>更新时间</summary>
        public const String UpdateTime = "UpdateTime";

        /// <summary>备注</summary>
        public const String Remark = "Remark";
    }
    #endregion
}
