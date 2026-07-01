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

/// <summary>WAN接口。多线路接入配置</summary>
[Serializable]
[DataObject]
[Description("WAN接口。多线路接入配置")]
[BindIndex("IU_WanInterface_Name", true, "Name")]
[BindIndex("IX_WanInterface_IsEnabled_IsDefault", false, "IsEnabled,IsDefault")]
[BindTable("WanInterface", Description = "WAN接口。多线路接入配置", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class WanInterface
{
    #region 属性
    private Int64 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, false, false, 0)]
    [BindColumn("Id", "编号", "", DataScale = "time")]
    public Int64 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _Name;
    /// <summary>接口名称。如 eth0, ppp0</summary>
    [DisplayName("接口名称")]
    [Description("接口名称。如 eth0, ppp0")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("Name", "接口名称。如 eth0, ppp0", "", Master = true)]
    public String? Name { get => _Name; set { if (OnPropertyChanging("Name", value)) { _Name = value; OnPropertyChanged("Name"); } } }

    private String? _Type;
    /// <summary>接入类型。DHCP/PPPoE/Static</summary>
    [DisplayName("接入类型")]
    [Description("接入类型。DHCP/PPPoE/Static")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("Type", "接入类型。DHCP/PPPoE/Static", "")]
    public String? Type { get => _Type; set { if (OnPropertyChanging("Type", value)) { _Type = value; OnPropertyChanged("Type"); } } }

    private String? _IPv4;
    /// <summary>IPv4地址</summary>
    [DisplayName("IPv4地址")]
    [Description("IPv4地址")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("IPv4", "IPv4地址", "")]
    public String? IPv4 { get => _IPv4; set { if (OnPropertyChanging("IPv4", value)) { _IPv4 = value; OnPropertyChanged("IPv4"); } } }

    private String? _IPv6;
    /// <summary>IPv6地址</summary>
    [DisplayName("IPv6地址")]
    [Description("IPv6地址")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("IPv6", "IPv6地址", "")]
    public String? IPv6 { get => _IPv6; set { if (OnPropertyChanging("IPv6", value)) { _IPv6 = value; OnPropertyChanged("IPv6"); } } }

    private String? _Gateway;
    /// <summary>网关地址</summary>
    [DisplayName("网关地址")]
    [Description("网关地址")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("Gateway", "网关地址", "")]
    public String? Gateway { get => _Gateway; set { if (OnPropertyChanging("Gateway", value)) { _Gateway = value; OnPropertyChanged("Gateway"); } } }

    private String? _Netmask;
    /// <summary>子网掩码</summary>
    [DisplayName("子网掩码")]
    [Description("子网掩码")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("Netmask", "子网掩码", "")]
    public String? Netmask { get => _Netmask; set { if (OnPropertyChanging("Netmask", value)) { _Netmask = value; OnPropertyChanged("Netmask"); } } }

    private Int32 _Weight;
    /// <summary>负载均衡权重。数值越大流量越多</summary>
    [DisplayName("负载均衡权重")]
    [Description("负载均衡权重。数值越大流量越多")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Weight", "负载均衡权重。数值越大流量越多", "")]
    public Int32 Weight { get => _Weight; set { if (OnPropertyChanging("Weight", value)) { _Weight = value; OnPropertyChanged("Weight"); } } }

    private Int32 _RouteTable;
    /// <summary>路由表编号。如 100, 200</summary>
    [DisplayName("路由表编号")]
    [Description("路由表编号。如 100, 200")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RouteTable", "路由表编号。如 100, 200", "")]
    public Int32 RouteTable { get => _RouteTable; set { if (OnPropertyChanging("RouteTable", value)) { _RouteTable = value; OnPropertyChanged("RouteTable"); } } }

    private Boolean _IsDefault;
    /// <summary>是否默认路由</summary>
    [DisplayName("是否默认路由")]
    [Description("是否默认路由")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("IsDefault", "是否默认路由", "", DefaultValue = "false")]
    public Boolean IsDefault { get => _IsDefault; set { if (OnPropertyChanging("IsDefault", value)) { _IsDefault = value; OnPropertyChanged("IsDefault"); } } }

    private Boolean _IsEnabled;
    /// <summary>是否启用</summary>
    [DisplayName("是否启用")]
    [Description("是否启用")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("IsEnabled", "是否启用", "", DefaultValue = "true")]
    public Boolean IsEnabled { get => _IsEnabled; set { if (OnPropertyChanging("IsEnabled", value)) { _IsEnabled = value; OnPropertyChanged("IsEnabled"); } } }

    private Int64 _RxSpeed;
    /// <summary>当前下载速率（字节/秒）</summary>
    [DisplayName("当前下载速率（字节_秒）")]
    [Description("当前下载速率（字节/秒）")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxSpeed", "当前下载速率（字节/秒）", "")]
    public Int64 RxSpeed { get => _RxSpeed; set { if (OnPropertyChanging("RxSpeed", value)) { _RxSpeed = value; OnPropertyChanged("RxSpeed"); } } }

    private Int64 _TxSpeed;
    /// <summary>当前上传速率（字节/秒）</summary>
    [DisplayName("当前上传速率（字节_秒）")]
    [Description("当前上传速率（字节/秒）")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxSpeed", "当前上传速率（字节/秒）", "")]
    public Int64 TxSpeed { get => _TxSpeed; set { if (OnPropertyChanging("TxSpeed", value)) { _TxSpeed = value; OnPropertyChanged("TxSpeed"); } } }

    private Int64 _TotalRx;
    /// <summary>累计下载流量（字节）</summary>
    [DisplayName("累计下载流量（字节）")]
    [Description("累计下载流量（字节）")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TotalRx", "累计下载流量（字节）", "")]
    public Int64 TotalRx { get => _TotalRx; set { if (OnPropertyChanging("TotalRx", value)) { _TotalRx = value; OnPropertyChanged("TotalRx"); } } }

    private Int64 _TotalTx;
    /// <summary>累计上传流量（字节）</summary>
    [DisplayName("累计上传流量（字节）")]
    [Description("累计上传流量（字节）")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TotalTx", "累计上传流量（字节）", "")]
    public Int64 TotalTx { get => _TotalTx; set { if (OnPropertyChanging("TotalTx", value)) { _TotalTx = value; OnPropertyChanged("TotalTx"); } } }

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
            "Name" => _Name,
            "Type" => _Type,
            "IPv4" => _IPv4,
            "IPv6" => _IPv6,
            "Gateway" => _Gateway,
            "Netmask" => _Netmask,
            "Weight" => _Weight,
            "RouteTable" => _RouteTable,
            "IsDefault" => _IsDefault,
            "IsEnabled" => _IsEnabled,
            "RxSpeed" => _RxSpeed,
            "TxSpeed" => _TxSpeed,
            "TotalRx" => _TotalRx,
            "TotalTx" => _TotalTx,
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
                case "Name": _Name = Convert.ToString(value); break;
                case "Type": _Type = Convert.ToString(value); break;
                case "IPv4": _IPv4 = Convert.ToString(value); break;
                case "IPv6": _IPv6 = Convert.ToString(value); break;
                case "Gateway": _Gateway = Convert.ToString(value); break;
                case "Netmask": _Netmask = Convert.ToString(value); break;
                case "Weight": _Weight = value.ToInt(); break;
                case "RouteTable": _RouteTable = value.ToInt(); break;
                case "IsDefault": _IsDefault = value.ToBoolean(); break;
                case "IsEnabled": _IsEnabled = value.ToBoolean(); break;
                case "RxSpeed": _RxSpeed = value.ToLong(); break;
                case "TxSpeed": _TxSpeed = value.ToLong(); break;
                case "TotalRx": _TotalRx = value.ToLong(); break;
                case "TotalTx": _TotalTx = value.ToLong(); break;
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
    public static WanInterface? FindById(Int64 id)
    {
        if (id < 0) return null;

        return Find(_.Id == id);
    }

    /// <summary>根据接口名称查找</summary>
    /// <param name="name">接口名称</param>
    /// <returns>实体对象</returns>
    public static WanInterface? FindByName(String? name)
    {
        if (name == null) return null;

        return Find(_.Name == name);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="isDefault">是否默认路由</param>
    /// <param name="isEnabled">是否启用</param>
    /// <param name="enable">启用</param>
    /// <param name="start">编号开始</param>
    /// <param name="end">编号结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<WanInterface> Search(Boolean? isDefault, Boolean? isEnabled, Boolean? enable, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (isDefault != null) exp &= _.IsDefault == isDefault;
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
    /// <summary>取得WAN接口字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>接口名称。如 eth0, ppp0</summary>
        public static readonly Field Name = FindByName("Name");

        /// <summary>接入类型。DHCP/PPPoE/Static</summary>
        public static readonly Field Type = FindByName("Type");

        /// <summary>IPv4地址</summary>
        public static readonly Field IPv4 = FindByName("IPv4");

        /// <summary>IPv6地址</summary>
        public static readonly Field IPv6 = FindByName("IPv6");

        /// <summary>网关地址</summary>
        public static readonly Field Gateway = FindByName("Gateway");

        /// <summary>子网掩码</summary>
        public static readonly Field Netmask = FindByName("Netmask");

        /// <summary>负载均衡权重。数值越大流量越多</summary>
        public static readonly Field Weight = FindByName("Weight");

        /// <summary>路由表编号。如 100, 200</summary>
        public static readonly Field RouteTable = FindByName("RouteTable");

        /// <summary>是否默认路由</summary>
        public static readonly Field IsDefault = FindByName("IsDefault");

        /// <summary>是否启用</summary>
        public static readonly Field IsEnabled = FindByName("IsEnabled");

        /// <summary>当前下载速率（字节/秒）</summary>
        public static readonly Field RxSpeed = FindByName("RxSpeed");

        /// <summary>当前上传速率（字节/秒）</summary>
        public static readonly Field TxSpeed = FindByName("TxSpeed");

        /// <summary>累计下载流量（字节）</summary>
        public static readonly Field TotalRx = FindByName("TotalRx");

        /// <summary>累计上传流量（字节）</summary>
        public static readonly Field TotalTx = FindByName("TotalTx");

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

    /// <summary>取得WAN接口字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>接口名称。如 eth0, ppp0</summary>
        public const String Name = "Name";

        /// <summary>接入类型。DHCP/PPPoE/Static</summary>
        public const String Type = "Type";

        /// <summary>IPv4地址</summary>
        public const String IPv4 = "IPv4";

        /// <summary>IPv6地址</summary>
        public const String IPv6 = "IPv6";

        /// <summary>网关地址</summary>
        public const String Gateway = "Gateway";

        /// <summary>子网掩码</summary>
        public const String Netmask = "Netmask";

        /// <summary>负载均衡权重。数值越大流量越多</summary>
        public const String Weight = "Weight";

        /// <summary>路由表编号。如 100, 200</summary>
        public const String RouteTable = "RouteTable";

        /// <summary>是否默认路由</summary>
        public const String IsDefault = "IsDefault";

        /// <summary>是否启用</summary>
        public const String IsEnabled = "IsEnabled";

        /// <summary>当前下载速率（字节/秒）</summary>
        public const String RxSpeed = "RxSpeed";

        /// <summary>当前上传速率（字节/秒）</summary>
        public const String TxSpeed = "TxSpeed";

        /// <summary>累计下载流量（字节）</summary>
        public const String TotalRx = "TotalRx";

        /// <summary>累计上传流量（字节）</summary>
        public const String TotalTx = "TotalTx";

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
