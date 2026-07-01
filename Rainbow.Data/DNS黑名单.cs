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
[BindIndex("IX_DnsBlacklist_Category_IsEnabled", false, "Category,IsEnabled")]
[BindIndex("IX_DnsBlacklist_Source", false, "Source")]
[BindIndex("IX_DnsBlacklist_HitCount", false, "HitCount")]
[BindTable("DnsBlacklist", Description = "DNS黑名单。分类域名黑名单，内置+自定义", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class DnsBlacklist
{
    #region 属性
    private Int32 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, false, false, 0)]
    [BindColumn("Id", "编号", "")]
    public Int32 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _Domain;
    /// <summary>域名/关键词</summary>
    [DisplayName("域名_关键词")]
    [Description("域名/关键词")]
    [DataObjectField(false, false, true, 200)]
    [BindColumn("Domain", "域名/关键词", "", Master = true)]
    public String? Domain { get => _Domain; set { if (OnPropertyChanging("Domain", value)) { _Domain = value; OnPropertyChanged("Domain"); } } }

    private String? _MatchType;
    /// <summary>匹配方式。Exact/Wildcard/Regex/Keyword</summary>
    [DisplayName("匹配方式")]
    [Description("匹配方式。Exact/Wildcard/Regex/Keyword")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("MatchType", "匹配方式。Exact/Wildcard/Regex/Keyword", "")]
    public String? MatchType { get => _MatchType; set { if (OnPropertyChanging("MatchType", value)) { _MatchType = value; OnPropertyChanged("MatchType"); } } }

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

    private Int64 _HitCount;
    /// <summary>命中次数</summary>
    [DisplayName("命中次数")]
    [Description("命中次数")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("HitCount", "命中次数", "")]
    public Int64 HitCount { get => _HitCount; set { if (OnPropertyChanging("HitCount", value)) { _HitCount = value; OnPropertyChanged("HitCount"); } } }

    private DateTime _LastHitTime;
    /// <summary>最后命中时间</summary>
    [DisplayName("最后命中时间")]
    [Description("最后命中时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("LastHitTime", "最后命中时间", "")]
    public DateTime LastHitTime { get => _LastHitTime; set { if (OnPropertyChanging("LastHitTime", value)) { _LastHitTime = value; OnPropertyChanged("LastHitTime"); } } }

    private Boolean _IsEnabled;
    /// <summary>是否启用</summary>
    [DisplayName("是否启用")]
    [Description("是否启用")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("IsEnabled", "是否启用", "", DefaultValue = "true")]
    public Boolean IsEnabled { get => _IsEnabled; set { if (OnPropertyChanging("IsEnabled", value)) { _IsEnabled = value; OnPropertyChanged("IsEnabled"); } } }

    private Int32 _SortOrder;
    /// <summary>排序</summary>
    [DisplayName("排序")]
    [Description("排序")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("SortOrder", "排序", "")]
    public Int32 SortOrder { get => _SortOrder; set { if (OnPropertyChanging("SortOrder", value)) { _SortOrder = value; OnPropertyChanged("SortOrder"); } } }

    private Boolean _Enable;
    /// <summary>启用</summary>
    [DisplayName("启用")]
    [Description("启用")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Enable", "启用", "", DefaultValue = "true")]
    public Boolean Enable { get => _Enable; set { if (OnPropertyChanging("Enable", value)) { _Enable = value; OnPropertyChanged("Enable"); } } }

    private String? _TraceId;
    /// <summary>链路</summary>
    [Category("扩展")]
    [DisplayName("链路")]
    [Description("链路")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("TraceId", "链路", "")]
    public String? TraceId { get => _TraceId; set { if (OnPropertyChanging("TraceId", value)) { _TraceId = value; OnPropertyChanged("TraceId"); } } }

    private Int32 _CreateUserID;
    /// <summary>创建用户</summary>
    [Category("扩展")]
    [DisplayName("创建用户")]
    [Description("创建用户")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("CreateUserID", "创建用户", "")]
    public Int32 CreateUserID { get => _CreateUserID; set { if (OnPropertyChanging("CreateUserID", value)) { _CreateUserID = value; OnPropertyChanged("CreateUserID"); } } }

    private String? _CreateIP;
    /// <summary>创建地址</summary>
    [Category("扩展")]
    [DisplayName("创建地址")]
    [Description("创建地址")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("CreateIP", "创建地址", "")]
    public String? CreateIP { get => _CreateIP; set { if (OnPropertyChanging("CreateIP", value)) { _CreateIP = value; OnPropertyChanged("CreateIP"); } } }

    private DateTime _CreateTime;
    /// <summary>创建时间</summary>
    [Category("扩展")]
    [DisplayName("创建时间")]
    [Description("创建时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("CreateTime", "创建时间", "")]
    public DateTime CreateTime { get => _CreateTime; set { if (OnPropertyChanging("CreateTime", value)) { _CreateTime = value; OnPropertyChanged("CreateTime"); } } }

    private Int32 _UpdateUserID;
    /// <summary>更新用户</summary>
    [Category("扩展")]
    [DisplayName("更新用户")]
    [Description("更新用户")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("UpdateUserID", "更新用户", "")]
    public Int32 UpdateUserID { get => _UpdateUserID; set { if (OnPropertyChanging("UpdateUserID", value)) { _UpdateUserID = value; OnPropertyChanged("UpdateUserID"); } } }

    private String? _UpdateIP;
    /// <summary>更新地址</summary>
    [Category("扩展")]
    [DisplayName("更新地址")]
    [Description("更新地址")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("UpdateIP", "更新地址", "")]
    public String? UpdateIP { get => _UpdateIP; set { if (OnPropertyChanging("UpdateIP", value)) { _UpdateIP = value; OnPropertyChanged("UpdateIP"); } } }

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
            "MatchType" => _MatchType,
            "Category" => _Category,
            "Source" => _Source,
            "HitCount" => _HitCount,
            "LastHitTime" => _LastHitTime,
            "IsEnabled" => _IsEnabled,
            "SortOrder" => _SortOrder,
            "Enable" => _Enable,
            "TraceId" => _TraceId,
            "CreateUserID" => _CreateUserID,
            "CreateIP" => _CreateIP,
            "CreateTime" => _CreateTime,
            "UpdateUserID" => _UpdateUserID,
            "UpdateIP" => _UpdateIP,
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
                case "MatchType": _MatchType = Convert.ToString(value); break;
                case "Category": _Category = Convert.ToString(value); break;
                case "Source": _Source = Convert.ToString(value); break;
                case "HitCount": _HitCount = value.ToLong(); break;
                case "LastHitTime": _LastHitTime = value.ToDateTime(); break;
                case "IsEnabled": _IsEnabled = value.ToBoolean(); break;
                case "SortOrder": _SortOrder = value.ToInt(); break;
                case "Enable": _Enable = value.ToBoolean(); break;
                case "TraceId": _TraceId = Convert.ToString(value); break;
                case "CreateUserID": _CreateUserID = value.ToInt(); break;
                case "CreateIP": _CreateIP = Convert.ToString(value); break;
                case "CreateTime": _CreateTime = value.ToDateTime(); break;
                case "UpdateUserID": _UpdateUserID = value.ToInt(); break;
                case "UpdateIP": _UpdateIP = Convert.ToString(value); break;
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

    /// <summary>根据域名_关键词查找</summary>
    /// <param name="domain">域名_关键词</param>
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
    /// <param name="hitCount">命中次数</param>
    /// <returns>实体列表</returns>
    public static IList<DnsBlacklist> FindAllByHitCount(Int64 hitCount)
    {
        if (hitCount < 0) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.HitCount == hitCount);

        return FindAll(_.HitCount == hitCount);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="category">分类。Ad/Tracker/Malware/Adult/Custom</param>
    /// <param name="source">来源。BuiltIn/User</param>
    /// <param name="hitCount">命中次数</param>
    /// <param name="isEnabled">是否启用</param>
    /// <param name="enable">启用</param>
    /// <param name="start">更新时间开始</param>
    /// <param name="end">更新时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<DnsBlacklist> Search(String? category, String? source, Int64 hitCount, Boolean? isEnabled, Boolean? enable, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (!category.IsNullOrEmpty()) exp &= _.Category == category;
        if (!source.IsNullOrEmpty()) exp &= _.Source == source;
        if (hitCount >= 0) exp &= _.HitCount == hitCount;
        if (isEnabled != null) exp &= _.IsEnabled == isEnabled;
        if (enable != null) exp &= _.Enable == enable;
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

        /// <summary>域名/关键词</summary>
        public static readonly Field Domain = FindByName("Domain");

        /// <summary>匹配方式。Exact/Wildcard/Regex/Keyword</summary>
        public static readonly Field MatchType = FindByName("MatchType");

        /// <summary>分类。Ad/Tracker/Malware/Adult/Custom</summary>
        public static readonly Field Category = FindByName("Category");

        /// <summary>来源。BuiltIn/User</summary>
        public static readonly Field Source = FindByName("Source");

        /// <summary>命中次数</summary>
        public static readonly Field HitCount = FindByName("HitCount");

        /// <summary>最后命中时间</summary>
        public static readonly Field LastHitTime = FindByName("LastHitTime");

        /// <summary>是否启用</summary>
        public static readonly Field IsEnabled = FindByName("IsEnabled");

        /// <summary>排序</summary>
        public static readonly Field SortOrder = FindByName("SortOrder");

        /// <summary>启用</summary>
        public static readonly Field Enable = FindByName("Enable");

        /// <summary>链路</summary>
        public static readonly Field TraceId = FindByName("TraceId");

        /// <summary>创建用户</summary>
        public static readonly Field CreateUserID = FindByName("CreateUserID");

        /// <summary>创建地址</summary>
        public static readonly Field CreateIP = FindByName("CreateIP");

        /// <summary>创建时间</summary>
        public static readonly Field CreateTime = FindByName("CreateTime");

        /// <summary>更新用户</summary>
        public static readonly Field UpdateUserID = FindByName("UpdateUserID");

        /// <summary>更新地址</summary>
        public static readonly Field UpdateIP = FindByName("UpdateIP");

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

        /// <summary>域名/关键词</summary>
        public const String Domain = "Domain";

        /// <summary>匹配方式。Exact/Wildcard/Regex/Keyword</summary>
        public const String MatchType = "MatchType";

        /// <summary>分类。Ad/Tracker/Malware/Adult/Custom</summary>
        public const String Category = "Category";

        /// <summary>来源。BuiltIn/User</summary>
        public const String Source = "Source";

        /// <summary>命中次数</summary>
        public const String HitCount = "HitCount";

        /// <summary>最后命中时间</summary>
        public const String LastHitTime = "LastHitTime";

        /// <summary>是否启用</summary>
        public const String IsEnabled = "IsEnabled";

        /// <summary>排序</summary>
        public const String SortOrder = "SortOrder";

        /// <summary>启用</summary>
        public const String Enable = "Enable";

        /// <summary>链路</summary>
        public const String TraceId = "TraceId";

        /// <summary>创建用户</summary>
        public const String CreateUserID = "CreateUserID";

        /// <summary>创建地址</summary>
        public const String CreateIP = "CreateIP";

        /// <summary>创建时间</summary>
        public const String CreateTime = "CreateTime";

        /// <summary>更新用户</summary>
        public const String UpdateUserID = "UpdateUserID";

        /// <summary>更新地址</summary>
        public const String UpdateIP = "UpdateIP";

        /// <summary>更新时间</summary>
        public const String UpdateTime = "UpdateTime";

        /// <summary>备注</summary>
        public const String Remark = "Remark";
    }
    #endregion
}
