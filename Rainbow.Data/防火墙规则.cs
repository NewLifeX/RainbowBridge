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

/// <summary>防火墙规则。iptables DNAT/SNAT/Filter</summary>
[Serializable]
[DataObject]
[Description("防火墙规则。iptables DNAT/SNAT/Filter")]
[BindIndex("IX_FirewallRule_RuleType_IsEnabled", false, "RuleType,IsEnabled")]
[BindIndex("IX_FirewallRule_ExtPort_IntPort", false, "ExtPort,IntPort")]
[BindTable("FirewallRule", Description = "防火墙规则。iptables DNAT/SNAT/Filter", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class FirewallRule
{
    #region 属性
    private Int64 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, false, false, 0)]
    [BindColumn("Id", "编号", "", DataScale = "time")]
    public Int64 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _RuleType;
    /// <summary>规则类型。DNAT/SNAT/Filter</summary>
    [DisplayName("规则类型")]
    [Description("规则类型。DNAT/SNAT/Filter")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("RuleType", "规则类型。DNAT/SNAT/Filter", "")]
    public String? RuleType { get => _RuleType; set { if (OnPropertyChanging("RuleType", value)) { _RuleType = value; OnPropertyChanged("RuleType"); } } }

    private String? _Protocol;
    /// <summary>协议。tcp/udp/both</summary>
    [DisplayName("协议")]
    [Description("协议。tcp/udp/both")]
    [DataObjectField(false, false, true, 10)]
    [BindColumn("Protocol", "协议。tcp/udp/both", "")]
    public String? Protocol { get => _Protocol; set { if (OnPropertyChanging("Protocol", value)) { _Protocol = value; OnPropertyChanged("Protocol"); } } }

    private Int32 _ExtPort;
    /// <summary>外部端口</summary>
    [DisplayName("外部端口")]
    [Description("外部端口")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("ExtPort", "外部端口", "")]
    public Int32 ExtPort { get => _ExtPort; set { if (OnPropertyChanging("ExtPort", value)) { _ExtPort = value; OnPropertyChanged("ExtPort"); } } }

    private String? _IntIp;
    /// <summary>内网IP</summary>
    [DisplayName("内网IP")]
    [Description("内网IP")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("IntIp", "内网IP", "")]
    public String? IntIp { get => _IntIp; set { if (OnPropertyChanging("IntIp", value)) { _IntIp = value; OnPropertyChanged("IntIp"); } } }

    private Int32 _IntPort;
    /// <summary>内网端口</summary>
    [DisplayName("内网端口")]
    [Description("内网端口")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("IntPort", "内网端口", "")]
    public Int32 IntPort { get => _IntPort; set { if (OnPropertyChanging("IntPort", value)) { _IntPort = value; OnPropertyChanged("IntPort"); } } }

    private String? _InterfaceName;
    /// <summary>绑定接口。如 eth0</summary>
    [DisplayName("绑定接口")]
    [Description("绑定接口。如 eth0")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("InterfaceName", "绑定接口。如 eth0", "")]
    public String? InterfaceName { get => _InterfaceName; set { if (OnPropertyChanging("InterfaceName", value)) { _InterfaceName = value; OnPropertyChanged("InterfaceName"); } } }

    private Boolean _IsEnabled;
    /// <summary>是否启用</summary>
    [DisplayName("是否启用")]
    [Description("是否启用")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("IsEnabled", "是否启用", "", DefaultValue = "true")]
    public Boolean IsEnabled { get => _IsEnabled; set { if (OnPropertyChanging("IsEnabled", value)) { _IsEnabled = value; OnPropertyChanged("IsEnabled"); } } }

    private Int32 _SortOrder;
    /// <summary>排序。越小越优先</summary>
    [DisplayName("排序")]
    [Description("排序。越小越优先")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("SortOrder", "排序。越小越优先", "")]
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
            "RuleType" => _RuleType,
            "Protocol" => _Protocol,
            "ExtPort" => _ExtPort,
            "IntIp" => _IntIp,
            "IntPort" => _IntPort,
            "InterfaceName" => _InterfaceName,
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
                case "Id": _Id = value.ToLong(); break;
                case "RuleType": _RuleType = Convert.ToString(value); break;
                case "Protocol": _Protocol = Convert.ToString(value); break;
                case "ExtPort": _ExtPort = value.ToInt(); break;
                case "IntIp": _IntIp = Convert.ToString(value); break;
                case "IntPort": _IntPort = value.ToInt(); break;
                case "InterfaceName": _InterfaceName = Convert.ToString(value); break;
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
    public static FirewallRule? FindById(Int64 id)
    {
        if (id < 0) return null;

        return Find(_.Id == id);
    }

    /// <summary>根据外部端口、内网端口查找</summary>
    /// <param name="extPort">外部端口</param>
    /// <param name="intPort">内网端口</param>
    /// <returns>实体列表</returns>
    public static IList<FirewallRule> FindAllByExtPortAndIntPort(Int32 extPort, Int32 intPort)
    {
        if (extPort < 0) return [];
        if (intPort < 0) return [];

        return FindAll(_.ExtPort == extPort & _.IntPort == intPort);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="ruleType">规则类型。DNAT/SNAT/Filter</param>
    /// <param name="extPort">外部端口</param>
    /// <param name="intPort">内网端口</param>
    /// <param name="isEnabled">是否启用</param>
    /// <param name="enable">启用</param>
    /// <param name="start">编号开始</param>
    /// <param name="end">编号结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<FirewallRule> Search(String? ruleType, Int32 extPort, Int32 intPort, Boolean? isEnabled, Boolean? enable, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (!ruleType.IsNullOrEmpty()) exp &= _.RuleType == ruleType;
        if (extPort >= 0) exp &= _.ExtPort == extPort;
        if (intPort >= 0) exp &= _.IntPort == intPort;
        if (isEnabled != null) exp &= _.IsEnabled == isEnabled;
        if (enable != null) exp &= _.Enable == enable;
        exp &= _.Id.Between(start, end, Meta.Factory.Snow);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 数据清理
    /// <summary>清理指定时间段内的数据</summary>
    /// <param name="start">开始时间。未指定时清理小于指定时间的所有数据</param>
    /// <param name="end">结束时间</param>
    /// <param name="maximumRows">最大删除行数。清理历史数据时，避免一次性删除过多导致数据库IO跟不上，0表示所有</param>
    /// <returns>清理行数</returns>
    public static Int32 DeleteWith(DateTime start, DateTime end, Int32 maximumRows = 0)
    {
        return Delete(_.Id.Between(start, end, Meta.Factory.Snow), maximumRows);
    }
    #endregion

    #region 字段名
    /// <summary>取得防火墙规则字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>规则类型。DNAT/SNAT/Filter</summary>
        public static readonly Field RuleType = FindByName("RuleType");

        /// <summary>协议。tcp/udp/both</summary>
        public static readonly Field Protocol = FindByName("Protocol");

        /// <summary>外部端口</summary>
        public static readonly Field ExtPort = FindByName("ExtPort");

        /// <summary>内网IP</summary>
        public static readonly Field IntIp = FindByName("IntIp");

        /// <summary>内网端口</summary>
        public static readonly Field IntPort = FindByName("IntPort");

        /// <summary>绑定接口。如 eth0</summary>
        public static readonly Field InterfaceName = FindByName("InterfaceName");

        /// <summary>是否启用</summary>
        public static readonly Field IsEnabled = FindByName("IsEnabled");

        /// <summary>排序。越小越优先</summary>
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

    /// <summary>取得防火墙规则字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>规则类型。DNAT/SNAT/Filter</summary>
        public const String RuleType = "RuleType";

        /// <summary>协议。tcp/udp/both</summary>
        public const String Protocol = "Protocol";

        /// <summary>外部端口</summary>
        public const String ExtPort = "ExtPort";

        /// <summary>内网IP</summary>
        public const String IntIp = "IntIp";

        /// <summary>内网端口</summary>
        public const String IntPort = "IntPort";

        /// <summary>绑定接口。如 eth0</summary>
        public const String InterfaceName = "InterfaceName";

        /// <summary>是否启用</summary>
        public const String IsEnabled = "IsEnabled";

        /// <summary>排序。越小越优先</summary>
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
