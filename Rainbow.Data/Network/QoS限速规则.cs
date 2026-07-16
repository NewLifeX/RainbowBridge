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

/// <summary>QoS限速规则。基于 tc 的流量整形，支持 fq_codel/CAKE</summary>
[Serializable]
[DataObject]
[Description("QoS限速规则。基于 tc 的流量整形，支持 fq_codel/CAKE")]
[BindIndex("IU_QosRule_Name", true, "Name")]
[BindIndex("IX_QosRule_Interface_Enable", false, "Interface,Enable")]
[BindIndex("IX_QosRule_Priority", false, "Priority")]
[BindTable("QosRule", Description = "QoS限速规则。基于 tc 的流量整形，支持 fq_codel/CAKE", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class QosRule
{
    #region 属性
    private Int32 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("Id", "编号", "")]
    public Int32 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _Name;
    /// <summary>规则名称。如'限速P2P'</summary>
    [DisplayName("规则名称")]
    [Description("规则名称。如'限速P2P'")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("Name", "规则名称。如'限速P2P'", "", Master = true)]
    public String? Name { get => _Name; set { if (OnPropertyChanging("Name", value)) { _Name = value; OnPropertyChanged("Name"); } } }

    private String? _Interface;
    /// <summary>应用网口。如 eth0, br-lan，空=所有网口</summary>
    [DisplayName("应用网口")]
    [Description("应用网口。如 eth0, br-lan，空=所有网口")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("Interface", "应用网口。如 eth0, br-lan，空=所有网口", "")]
    public String? Interface { get => _Interface; set { if (OnPropertyChanging("Interface", value)) { _Interface = value; OnPropertyChanged("Interface"); } } }

    private Int32 _Direction;
    /// <summary>方向。0双向/1上行/2下行</summary>
    [DisplayName("方向")]
    [Description("方向。0双向/1上行/2下行")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Direction", "方向。0双向/1上行/2下行", "")]
    public Int32 Direction { get => _Direction; set { if (OnPropertyChanging("Direction", value)) { _Direction = value; OnPropertyChanged("Direction"); } } }

    private String? _SrcIP;
    /// <summary>源IP。支持CIDR如 192.168.1.0/24</summary>
    [DisplayName("源IP")]
    [Description("源IP。支持CIDR如 192.168.1.0/24")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("SrcIP", "源IP。支持CIDR如 192.168.1.0/24", "")]
    public String? SrcIP { get => _SrcIP; set { if (OnPropertyChanging("SrcIP", value)) { _SrcIP = value; OnPropertyChanged("SrcIP"); } } }

    private String? _DstIP;
    /// <summary>目标IP。支持CIDR</summary>
    [DisplayName("目标IP")]
    [Description("目标IP。支持CIDR")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("DstIP", "目标IP。支持CIDR", "")]
    public String? DstIP { get => _DstIP; set { if (OnPropertyChanging("DstIP", value)) { _DstIP = value; OnPropertyChanged("DstIP"); } } }

    private Int32 _Protocol;
    /// <summary>协议。0任意/1TCP/2UDP/3ICMP</summary>
    [DisplayName("协议")]
    [Description("协议。0任意/1TCP/2UDP/3ICMP")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Protocol", "协议。0任意/1TCP/2UDP/3ICMP", "")]
    public Int32 Protocol { get => _Protocol; set { if (OnPropertyChanging("Protocol", value)) { _Protocol = value; OnPropertyChanged("Protocol"); } } }

    private Int32 _SrcPort;
    /// <summary>源端口。0=任意</summary>
    [DisplayName("源端口")]
    [Description("源端口。0=任意")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("SrcPort", "源端口。0=任意", "")]
    public Int32 SrcPort { get => _SrcPort; set { if (OnPropertyChanging("SrcPort", value)) { _SrcPort = value; OnPropertyChanged("SrcPort"); } } }

    private Int32 _DstPort;
    /// <summary>目标端口。0=任意</summary>
    [DisplayName("目标端口")]
    [Description("目标端口。0=任意")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("DstPort", "目标端口。0=任意", "")]
    public Int32 DstPort { get => _DstPort; set { if (OnPropertyChanging("DstPort", value)) { _DstPort = value; OnPropertyChanged("DstPort"); } } }

    private Int32 _BandwidthUp;
    /// <summary>上行带宽。Kbps，0=不限制</summary>
    [DisplayName("上行带宽")]
    [Description("上行带宽。Kbps，0=不限制")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("BandwidthUp", "上行带宽。Kbps，0=不限制", "")]
    public Int32 BandwidthUp { get => _BandwidthUp; set { if (OnPropertyChanging("BandwidthUp", value)) { _BandwidthUp = value; OnPropertyChanged("BandwidthUp"); } } }

    private Int32 _BandwidthDown;
    /// <summary>下行带宽。Kbps，0=不限制</summary>
    [DisplayName("下行带宽")]
    [Description("下行带宽。Kbps，0=不限制")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("BandwidthDown", "下行带宽。Kbps，0=不限制", "")]
    public Int32 BandwidthDown { get => _BandwidthDown; set { if (OnPropertyChanging("BandwidthDown", value)) { _BandwidthDown = value; OnPropertyChanged("BandwidthDown"); } } }

    private Int32 _CeilUp;
    /// <summary>上行峰值。Kbps，允许突发超过BandwidthUp，0=同BandwidthUp</summary>
    [DisplayName("上行峰值")]
    [Description("上行峰值。Kbps，允许突发超过BandwidthUp，0=同BandwidthUp")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("CeilUp", "上行峰值。Kbps，允许突发超过BandwidthUp，0=同BandwidthUp", "")]
    public Int32 CeilUp { get => _CeilUp; set { if (OnPropertyChanging("CeilUp", value)) { _CeilUp = value; OnPropertyChanged("CeilUp"); } } }

    private Int32 _CeilDown;
    /// <summary>下行峰值。Kbps</summary>
    [DisplayName("下行峰值")]
    [Description("下行峰值。Kbps")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("CeilDown", "下行峰值。Kbps", "")]
    public Int32 CeilDown { get => _CeilDown; set { if (OnPropertyChanging("CeilDown", value)) { _CeilDown = value; OnPropertyChanged("CeilDown"); } } }

    private Int32 _QueueType;
    /// <summary>队列算法。0fq_codel/1CAKE</summary>
    [DisplayName("队列算法")]
    [Description("队列算法。0fq_codel/1CAKE")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("QueueType", "队列算法。0fq_codel/1CAKE", "")]
    public Int32 QueueType { get => _QueueType; set { if (OnPropertyChanging("QueueType", value)) { _QueueType = value; OnPropertyChanged("QueueType"); } } }

    private Int32 _Priority;
    /// <summary>优先级。数值越小优先级越高</summary>
    [DisplayName("优先级")]
    [Description("优先级。数值越小优先级越高")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Priority", "优先级。数值越小优先级越高", "")]
    public Int32 Priority { get => _Priority; set { if (OnPropertyChanging("Priority", value)) { _Priority = value; OnPropertyChanged("Priority"); } } }

    private String? _Statistics;
    /// <summary>统计信息。JSON，实时队列统计</summary>
    [DisplayName("统计信息")]
    [Description("统计信息。JSON，实时队列统计")]
    [DataObjectField(false, false, true, 200)]
    [BindColumn("Statistics", "统计信息。JSON，实时队列统计", "")]
    public String? Statistics { get => _Statistics; set { if (OnPropertyChanging("Statistics", value)) { _Statistics = value; OnPropertyChanged("Statistics"); } } }

    private Boolean _Enable;
    /// <summary>启用</summary>
    [DisplayName("启用")]
    [Description("启用")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Enable", "启用", "")]
    public Boolean Enable { get => _Enable; set { if (OnPropertyChanging("Enable", value)) { _Enable = value; OnPropertyChanged("Enable"); } } }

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
            "Name" => _Name,
            "Interface" => _Interface,
            "Direction" => _Direction,
            "SrcIP" => _SrcIP,
            "DstIP" => _DstIP,
            "Protocol" => _Protocol,
            "SrcPort" => _SrcPort,
            "DstPort" => _DstPort,
            "BandwidthUp" => _BandwidthUp,
            "BandwidthDown" => _BandwidthDown,
            "CeilUp" => _CeilUp,
            "CeilDown" => _CeilDown,
            "QueueType" => _QueueType,
            "Priority" => _Priority,
            "Statistics" => _Statistics,
            "Enable" => _Enable,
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
                case "Name": _Name = Convert.ToString(value); break;
                case "Interface": _Interface = Convert.ToString(value); break;
                case "Direction": _Direction = value.ToInt(); break;
                case "SrcIP": _SrcIP = Convert.ToString(value); break;
                case "DstIP": _DstIP = Convert.ToString(value); break;
                case "Protocol": _Protocol = value.ToInt(); break;
                case "SrcPort": _SrcPort = value.ToInt(); break;
                case "DstPort": _DstPort = value.ToInt(); break;
                case "BandwidthUp": _BandwidthUp = value.ToInt(); break;
                case "BandwidthDown": _BandwidthDown = value.ToInt(); break;
                case "CeilUp": _CeilUp = value.ToInt(); break;
                case "CeilDown": _CeilDown = value.ToInt(); break;
                case "QueueType": _QueueType = value.ToInt(); break;
                case "Priority": _Priority = value.ToInt(); break;
                case "Statistics": _Statistics = Convert.ToString(value); break;
                case "Enable": _Enable = value.ToBoolean(); break;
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
    public static QosRule? FindById(Int32 id)
    {
        if (id < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Id == id);

        // 单对象缓存
        return Meta.SingleCache[id];

        //return Find(_.Id == id);
    }

    /// <summary>根据规则名称查找</summary>
    /// <param name="name">规则名称</param>
    /// <returns>实体对象</returns>
    public static QosRule? FindByName(String? name)
    {
        if (name == null) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Name.EqualIgnoreCase(name));

        // 单对象缓存
        return Meta.SingleCache.GetItemWithSlaveKey(name) as QosRule;

        //return Find(_.Name == name);
    }

    /// <summary>根据优先级查找</summary>
    /// <param name="priority">优先级</param>
    /// <returns>实体列表</returns>
    public static IList<QosRule> FindAllByPriority(Int32 priority)
    {
        if (priority < 0) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.Priority == priority);

        return FindAll(_.Priority == priority);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="@interface">应用网口。如 eth0, br-lan，空=所有网口</param>
    /// <param name="priority">优先级。数值越小优先级越高</param>
    /// <param name="enable">启用</param>
    /// <param name="start">更新时间开始</param>
    /// <param name="end">更新时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<QosRule> Search(String? @interface, Int32 priority, Boolean? enable, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (!@interface.IsNullOrEmpty()) exp &= _.Interface == @interface;
        if (priority >= 0) exp &= _.Priority == priority;
        if (enable != null) exp &= _.Enable == enable;
        exp &= _.UpdateTime.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得QoS限速规则字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>规则名称。如'限速P2P'</summary>
        public static readonly Field Name = FindByName("Name");

        /// <summary>应用网口。如 eth0, br-lan，空=所有网口</summary>
        public static readonly Field Interface = FindByName("Interface");

        /// <summary>方向。0双向/1上行/2下行</summary>
        public static readonly Field Direction = FindByName("Direction");

        /// <summary>源IP。支持CIDR如 192.168.1.0/24</summary>
        public static readonly Field SrcIP = FindByName("SrcIP");

        /// <summary>目标IP。支持CIDR</summary>
        public static readonly Field DstIP = FindByName("DstIP");

        /// <summary>协议。0任意/1TCP/2UDP/3ICMP</summary>
        public static readonly Field Protocol = FindByName("Protocol");

        /// <summary>源端口。0=任意</summary>
        public static readonly Field SrcPort = FindByName("SrcPort");

        /// <summary>目标端口。0=任意</summary>
        public static readonly Field DstPort = FindByName("DstPort");

        /// <summary>上行带宽。Kbps，0=不限制</summary>
        public static readonly Field BandwidthUp = FindByName("BandwidthUp");

        /// <summary>下行带宽。Kbps，0=不限制</summary>
        public static readonly Field BandwidthDown = FindByName("BandwidthDown");

        /// <summary>上行峰值。Kbps，允许突发超过BandwidthUp，0=同BandwidthUp</summary>
        public static readonly Field CeilUp = FindByName("CeilUp");

        /// <summary>下行峰值。Kbps</summary>
        public static readonly Field CeilDown = FindByName("CeilDown");

        /// <summary>队列算法。0fq_codel/1CAKE</summary>
        public static readonly Field QueueType = FindByName("QueueType");

        /// <summary>优先级。数值越小优先级越高</summary>
        public static readonly Field Priority = FindByName("Priority");

        /// <summary>统计信息。JSON，实时队列统计</summary>
        public static readonly Field Statistics = FindByName("Statistics");

        /// <summary>启用</summary>
        public static readonly Field Enable = FindByName("Enable");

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

    /// <summary>取得QoS限速规则字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>规则名称。如'限速P2P'</summary>
        public const String Name = "Name";

        /// <summary>应用网口。如 eth0, br-lan，空=所有网口</summary>
        public const String Interface = "Interface";

        /// <summary>方向。0双向/1上行/2下行</summary>
        public const String Direction = "Direction";

        /// <summary>源IP。支持CIDR如 192.168.1.0/24</summary>
        public const String SrcIP = "SrcIP";

        /// <summary>目标IP。支持CIDR</summary>
        public const String DstIP = "DstIP";

        /// <summary>协议。0任意/1TCP/2UDP/3ICMP</summary>
        public const String Protocol = "Protocol";

        /// <summary>源端口。0=任意</summary>
        public const String SrcPort = "SrcPort";

        /// <summary>目标端口。0=任意</summary>
        public const String DstPort = "DstPort";

        /// <summary>上行带宽。Kbps，0=不限制</summary>
        public const String BandwidthUp = "BandwidthUp";

        /// <summary>下行带宽。Kbps，0=不限制</summary>
        public const String BandwidthDown = "BandwidthDown";

        /// <summary>上行峰值。Kbps，允许突发超过BandwidthUp，0=同BandwidthUp</summary>
        public const String CeilUp = "CeilUp";

        /// <summary>下行峰值。Kbps</summary>
        public const String CeilDown = "CeilDown";

        /// <summary>队列算法。0fq_codel/1CAKE</summary>
        public const String QueueType = "QueueType";

        /// <summary>优先级。数值越小优先级越高</summary>
        public const String Priority = "Priority";

        /// <summary>统计信息。JSON，实时队列统计</summary>
        public const String Statistics = "Statistics";

        /// <summary>启用</summary>
        public const String Enable = "Enable";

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
