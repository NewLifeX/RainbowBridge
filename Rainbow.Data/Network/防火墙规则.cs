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
[BindIndex("IX_FirewallRule_Kind_Enable", false, "Kind,Enable")]
[BindIndex("IX_FirewallRule_Chain_Enable", false, "Chain,Enable")]
[BindIndex("IX_FirewallRule_ExtPort_IntPort", false, "ExtPort,IntPort")]
[BindIndex("IX_FirewallRule_UpdateTime", false, "UpdateTime")]
[BindTable("FirewallRule", Description = "防火墙规则。iptables DNAT/SNAT/Filter", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class FirewallRule
{
    #region 属性
    private Int32 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("Id", "编号", "")]
    public Int32 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private Rainbow.Entity.Models.FirewallKinds _Kind;
    /// <summary>规则类型。0DNAT/1SNAT/2Filter</summary>
    [DisplayName("规则类型")]
    [Description("规则类型。0DNAT/1SNAT/2Filter")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Kind", "规则类型。0DNAT/1SNAT/2Filter", "")]
    public Rainbow.Entity.Models.FirewallKinds Kind { get => _Kind; set { if (OnPropertyChanging("Kind", value)) { _Kind = value; OnPropertyChanged("Kind"); } } }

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

    private String? _Interface;
    /// <summary>绑定接口。如eth0</summary>
    [DisplayName("绑定接口")]
    [Description("绑定接口。如eth0")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("Interface", "绑定接口。如eth0", "")]
    public String? Interface { get => _Interface; set { if (OnPropertyChanging("Interface", value)) { _Interface = value; OnPropertyChanged("Interface"); } } }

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

    private String? _Chain;
    /// <summary>链名。如 INPUT/OUTPUT/FORWARD</summary>
    [DisplayName("链名")]
    [Description("链名。如 INPUT/OUTPUT/FORWARD")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("Chain", "链名。如 INPUT/OUTPUT/FORWARD", "")]
    public String? Chain { get => _Chain; set { if (OnPropertyChanging("Chain", value)) { _Chain = value; OnPropertyChanged("Chain"); } } }

    private String? _Action;
    /// <summary>动作。如 ACCEPT/DROP/REJECT</summary>
    [DisplayName("动作")]
    [Description("动作。如 ACCEPT/DROP/REJECT")]
    [DataObjectField(false, false, true, 10)]
    [BindColumn("Action", "动作。如 ACCEPT/DROP/REJECT", "")]
    public String? Action { get => _Action; set { if (OnPropertyChanging("Action", value)) { _Action = value; OnPropertyChanged("Action"); } } }

    private String? _Source;
    /// <summary>来源IP。来源 IP/网段</summary>
    [DisplayName("来源IP")]
    [Description("来源IP。来源 IP/网段")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("Source", "来源IP。来源 IP/网段", "")]
    public String? Source { get => _Source; set { if (OnPropertyChanging("Source", value)) { _Source = value; OnPropertyChanged("Source"); } } }

    private String? _Description;
    /// <summary>规则描述。便于人类理解的规则说明</summary>
    [DisplayName("规则描述")]
    [Description("规则描述。便于人类理解的规则说明")]
    [DataObjectField(false, false, true, 200)]
    [BindColumn("Description", "规则描述。便于人类理解的规则说明", "")]
    public String? Description { get => _Description; set { if (OnPropertyChanging("Description", value)) { _Description = value; OnPropertyChanged("Description"); } } }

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
            "Kind" => _Kind,
            "Protocol" => _Protocol,
            "ExtPort" => _ExtPort,
            "IntIp" => _IntIp,
            "IntPort" => _IntPort,
            "Interface" => _Interface,
            "Sort" => _Sort,
            "Enable" => _Enable,
            "Chain" => _Chain,
            "Action" => _Action,
            "Source" => _Source,
            "Description" => _Description,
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
                case "Kind": _Kind = (Rainbow.Entity.Models.FirewallKinds)value.ToInt(); break;
                case "Protocol": _Protocol = Convert.ToString(value); break;
                case "ExtPort": _ExtPort = value.ToInt(); break;
                case "IntIp": _IntIp = Convert.ToString(value); break;
                case "IntPort": _IntPort = value.ToInt(); break;
                case "Interface": _Interface = Convert.ToString(value); break;
                case "Sort": _Sort = value.ToInt(); break;
                case "Enable": _Enable = value.ToBoolean(); break;
                case "Chain": _Chain = Convert.ToString(value); break;
                case "Action": _Action = Convert.ToString(value); break;
                case "Source": _Source = Convert.ToString(value); break;
                case "Description": _Description = Convert.ToString(value); break;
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
    public static FirewallRule? FindById(Int32 id)
    {
        if (id < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Id == id);

        // 单对象缓存
        return Meta.SingleCache[id];

        //return Find(_.Id == id);
    }

    /// <summary>根据外部端口、内网端口查找</summary>
    /// <param name="extPort">外部端口</param>
    /// <param name="intPort">内网端口</param>
    /// <returns>实体列表</returns>
    public static IList<FirewallRule> FindAllByExtPortAndIntPort(Int32 extPort, Int32 intPort)
    {
        if (extPort < 0) return [];
        if (intPort < 0) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.ExtPort == extPort && e.IntPort == intPort);

        return FindAll(_.ExtPort == extPort & _.IntPort == intPort);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="kind">规则类型。0DNAT/1SNAT/2Filter</param>
    /// <param name="extPort">外部端口</param>
    /// <param name="intPort">内网端口</param>
    /// <param name="enable">启用</param>
    /// <param name="chain">链名。如 INPUT/OUTPUT/FORWARD</param>
    /// <param name="start">更新时间开始</param>
    /// <param name="end">更新时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<FirewallRule> Search(Rainbow.Entity.Models.FirewallKinds kind, Int32 extPort, Int32 intPort, Boolean? enable, String? chain, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (kind >= 0) exp &= _.Kind == kind;
        if (extPort >= 0) exp &= _.ExtPort == extPort;
        if (intPort >= 0) exp &= _.IntPort == intPort;
        if (enable != null) exp &= _.Enable == enable;
        if (!chain.IsNullOrEmpty()) exp &= _.Chain == chain;
        exp &= _.UpdateTime.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得防火墙规则字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>规则类型。0DNAT/1SNAT/2Filter</summary>
        public static readonly Field Kind = FindByName("Kind");

        /// <summary>协议。tcp/udp/both</summary>
        public static readonly Field Protocol = FindByName("Protocol");

        /// <summary>外部端口</summary>
        public static readonly Field ExtPort = FindByName("ExtPort");

        /// <summary>内网IP</summary>
        public static readonly Field IntIp = FindByName("IntIp");

        /// <summary>内网端口</summary>
        public static readonly Field IntPort = FindByName("IntPort");

        /// <summary>绑定接口。如eth0</summary>
        public static readonly Field Interface = FindByName("Interface");

        /// <summary>排序。越小越优先</summary>
        public static readonly Field Sort = FindByName("Sort");

        /// <summary>启用</summary>
        public static readonly Field Enable = FindByName("Enable");

        /// <summary>链名。如 INPUT/OUTPUT/FORWARD</summary>
        public static readonly Field Chain = FindByName("Chain");

        /// <summary>动作。如 ACCEPT/DROP/REJECT</summary>
        public static readonly Field Action = FindByName("Action");

        /// <summary>来源IP。来源 IP/网段</summary>
        public static readonly Field Source = FindByName("Source");

        /// <summary>规则描述。便于人类理解的规则说明</summary>
        public static readonly Field Description = FindByName("Description");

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

    /// <summary>取得防火墙规则字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>规则类型。0DNAT/1SNAT/2Filter</summary>
        public const String Kind = "Kind";

        /// <summary>协议。tcp/udp/both</summary>
        public const String Protocol = "Protocol";

        /// <summary>外部端口</summary>
        public const String ExtPort = "ExtPort";

        /// <summary>内网IP</summary>
        public const String IntIp = "IntIp";

        /// <summary>内网端口</summary>
        public const String IntPort = "IntPort";

        /// <summary>绑定接口。如eth0</summary>
        public const String Interface = "Interface";

        /// <summary>排序。越小越优先</summary>
        public const String Sort = "Sort";

        /// <summary>启用</summary>
        public const String Enable = "Enable";

        /// <summary>链名。如 INPUT/OUTPUT/FORWARD</summary>
        public const String Chain = "Chain";

        /// <summary>动作。如 ACCEPT/DROP/REJECT</summary>
        public const String Action = "Action";

        /// <summary>来源IP。来源 IP/网段</summary>
        public const String Source = "Source";

        /// <summary>规则描述。便于人类理解的规则说明</summary>
        public const String Description = "Description";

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
