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

/// <summary>DNS规则。上游DNS/域名劫持/广告屏蔽</summary>
[Serializable]
[DataObject]
[Description("DNS规则。上游DNS/域名劫持/广告屏蔽")]
[BindIndex("IX_DnsRule_Domain_RuleKind", false, "Domain,RuleKind")]
[BindIndex("IX_DnsRule_RuleKind_Enable", false, "RuleKind,Enable")]
[BindIndex("IX_DnsRule_UpdateTime", false, "UpdateTime")]
[BindTable("DnsRule", Description = "DNS规则。上游DNS/域名劫持/广告屏蔽", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class DnsRule
{
    #region 属性
    private Int32 _ID;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("ID", "编号", "")]
    public Int32 ID { get => _ID; set { if (OnPropertyChanging("ID", value)) { _ID = value; OnPropertyChanged("ID"); } } }

    private String? _Domain;
    /// <summary>域名。如example.com或*.example.com</summary>
    [DisplayName("域名")]
    [Description("域名。如example.com或*.example.com")]
    [DataObjectField(false, false, true, 200)]
    [BindColumn("Domain", "域名。如example.com或*.example.com", "", Master = true)]
    public String? Domain { get => _Domain; set { if (OnPropertyChanging("Domain", value)) { _Domain = value; OnPropertyChanged("Domain"); } } }

    private String? _TargetIP;
    /// <summary>目标IP。劫持目标或上游DNS服务器IP</summary>
    [DisplayName("目标IP")]
    [Description("目标IP。劫持目标或上游DNS服务器IP")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("TargetIP", "目标IP。劫持目标或上游DNS服务器IP", "")]
    public String? TargetIP { get => _TargetIP; set { if (OnPropertyChanging("TargetIP", value)) { _TargetIP = value; OnPropertyChanged("TargetIP"); } } }

    private Rainbow.Entity.MatchKinds _Kind;
    /// <summary>匹配方式。0精确/1通配/2正则</summary>
    [DisplayName("匹配方式")]
    [Description("匹配方式。0精确/1通配/2正则")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Kind", "匹配方式。0精确/1通配/2正则", "")]
    public Rainbow.Entity.MatchKinds Kind { get => _Kind; set { if (OnPropertyChanging("Kind", value)) { _Kind = value; OnPropertyChanged("Kind"); } } }

    private Rainbow.Entity.RuleKinds _RuleKind;
    /// <summary>规则类型。0上游/1劫持/2屏蔽</summary>
    [DisplayName("规则类型")]
    [Description("规则类型。0上游/1劫持/2屏蔽")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RuleKind", "规则类型。0上游/1劫持/2屏蔽", "")]
    public Rainbow.Entity.RuleKinds RuleKind { get => _RuleKind; set { if (OnPropertyChanging("RuleKind", value)) { _RuleKind = value; OnPropertyChanged("RuleKind"); } } }

    private Int32 _Sort;
    /// <summary>排序。越小越优先</summary>
    [DisplayName("排序")]
    [Description("排序。越小越优先")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Sort", "排序。越小越优先", "")]
    public Int32 Sort { get => _Sort; set { if (OnPropertyChanging("Sort", value)) { _Sort = value; OnPropertyChanged("Sort"); } } }

    private Boolean _Enable;
    /// <summary>启用</summary>
    [DisplayName("启用")]
    [Description("启用")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Enable", "启用", "")]
    public Boolean Enable { get => _Enable; set { if (OnPropertyChanging("Enable", value)) { _Enable = value; OnPropertyChanged("Enable"); } } }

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
            "ID" => _ID,
            "Domain" => _Domain,
            "TargetIP" => _TargetIP,
            "Kind" => _Kind,
            "RuleKind" => _RuleKind,
            "Sort" => _Sort,
            "Enable" => _Enable,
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
                case "ID": _ID = value.ToInt(); break;
                case "Domain": _Domain = Convert.ToString(value); break;
                case "TargetIP": _TargetIP = Convert.ToString(value); break;
                case "Kind": _Kind = (Rainbow.Entity.MatchKinds)value.ToInt(); break;
                case "RuleKind": _RuleKind = (Rainbow.Entity.RuleKinds)value.ToInt(); break;
                case "Sort": _Sort = value.ToInt(); break;
                case "Enable": _Enable = value.ToBoolean(); break;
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
    public static DnsRule? FindByID(Int32 id)
    {
        if (id < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.ID == id);

        // 单对象缓存
        return Meta.SingleCache[id];

        //return Find(_.ID == id);
    }

    /// <summary>根据域名、规则类型查找</summary>
    /// <param name="domain">域名</param>
    /// <param name="ruleKind">规则类型</param>
    /// <returns>实体列表</returns>
    public static IList<DnsRule> FindAllByDomainAndRuleKind(String? domain, Rainbow.Entity.RuleKinds ruleKind)
    {
        if (domain == null) return [];
        if (ruleKind < 0) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.Domain.EqualIgnoreCase(domain) && e.RuleKind == ruleKind);

        return FindAll(_.Domain == domain & _.RuleKind == ruleKind);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="ruleKind">规则类型。0上游/1劫持/2屏蔽</param>
    /// <param name="enable">启用</param>
    /// <param name="kind">匹配方式。0精确/1通配/2正则</param>
    /// <param name="start">更新时间开始</param>
    /// <param name="end">更新时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<DnsRule> Search(Rainbow.Entity.RuleKinds ruleKind, Boolean? enable, Rainbow.Entity.MatchKinds kind, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (ruleKind >= 0) exp &= _.RuleKind == ruleKind;
        if (enable != null) exp &= _.Enable == enable;
        if (kind >= 0) exp &= _.Kind == kind;
        exp &= _.UpdateTime.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得DNS规则字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field ID = FindByName("ID");

        /// <summary>域名。如example.com或*.example.com</summary>
        public static readonly Field Domain = FindByName("Domain");

        /// <summary>目标IP。劫持目标或上游DNS服务器IP</summary>
        public static readonly Field TargetIP = FindByName("TargetIP");

        /// <summary>匹配方式。0精确/1通配/2正则</summary>
        public static readonly Field Kind = FindByName("Kind");

        /// <summary>规则类型。0上游/1劫持/2屏蔽</summary>
        public static readonly Field RuleKind = FindByName("RuleKind");

        /// <summary>排序。越小越优先</summary>
        public static readonly Field Sort = FindByName("Sort");

        /// <summary>启用</summary>
        public static readonly Field Enable = FindByName("Enable");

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

    /// <summary>取得DNS规则字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String ID = "ID";

        /// <summary>域名。如example.com或*.example.com</summary>
        public const String Domain = "Domain";

        /// <summary>目标IP。劫持目标或上游DNS服务器IP</summary>
        public const String TargetIP = "TargetIP";

        /// <summary>匹配方式。0精确/1通配/2正则</summary>
        public const String Kind = "Kind";

        /// <summary>规则类型。0上游/1劫持/2屏蔽</summary>
        public const String RuleKind = "RuleKind";

        /// <summary>排序。越小越优先</summary>
        public const String Sort = "Sort";

        /// <summary>启用</summary>
        public const String Enable = "Enable";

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
