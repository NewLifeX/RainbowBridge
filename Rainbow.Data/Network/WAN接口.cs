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
[BindIndex("IX_WanInterface_Enable_IsDefault", false, "Enable,IsDefault")]
[BindIndex("IX_WanInterface_UpdateTime", false, "UpdateTime")]
[BindTable("WanInterface", Description = "WAN接口。多线路接入配置", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class WanInterface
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
    /// <summary>名称。如 eth0, ppp0</summary>
    [DisplayName("名称")]
    [Description("名称。如 eth0, ppp0")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("Name", "名称。如 eth0, ppp0", "", Master = true)]
    public String? Name { get => _Name; set { if (OnPropertyChanging("Name", value)) { _Name = value; OnPropertyChanged("Name"); } } }

    private Rainbow.Entity.Models.WanKinds _Kind;
    /// <summary>接入类型。0DHCP/1PPPoE/2Static</summary>
    [DisplayName("接入类型")]
    [Description("接入类型。0DHCP/1PPPoE/2Static")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Kind", "接入类型。0DHCP/1PPPoE/2Static", "")]
    public Rainbow.Entity.Models.WanKinds Kind { get => _Kind; set { if (OnPropertyChanging("Kind", value)) { _Kind = value; OnPropertyChanged("Kind"); } } }

    private String? _IP;
    /// <summary>IPv4地址</summary>
    [DisplayName("IPv4地址")]
    [Description("IPv4地址")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("IP", "IPv4地址", "")]
    public String? IP { get => _IP; set { if (OnPropertyChanging("IP", value)) { _IP = value; OnPropertyChanged("IP"); } } }

    private String? _Ip6;
    /// <summary>IPv6地址</summary>
    [DisplayName("IPv6地址")]
    [Description("IPv6地址")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("Ip6", "IPv6地址", "")]
    public String? Ip6 { get => _Ip6; set { if (OnPropertyChanging("Ip6", value)) { _Ip6 = value; OnPropertyChanged("Ip6"); } } }

    private String? _Gateway;
    /// <summary>网关</summary>
    [DisplayName("网关")]
    [Description("网关")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("Gateway", "网关", "")]
    public String? Gateway { get => _Gateway; set { if (OnPropertyChanging("Gateway", value)) { _Gateway = value; OnPropertyChanged("Gateway"); } } }

    private String? _Netmask;
    /// <summary>子网掩码</summary>
    [DisplayName("子网掩码")]
    [Description("子网掩码")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("Netmask", "子网掩码", "")]
    public String? Netmask { get => _Netmask; set { if (OnPropertyChanging("Netmask", value)) { _Netmask = value; OnPropertyChanged("Netmask"); } } }

    private Int32 _Weight;
    /// <summary>权重。负载均衡权重，数值越大流量越多</summary>
    [DisplayName("权重")]
    [Description("权重。负载均衡权重，数值越大流量越多")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Weight", "权重。负载均衡权重，数值越大流量越多", "")]
    public Int32 Weight { get => _Weight; set { if (OnPropertyChanging("Weight", value)) { _Weight = value; OnPropertyChanged("Weight"); } } }

    private Int32 _RouteTable;
    /// <summary>路由表。编号如100/200</summary>
    [DisplayName("路由表")]
    [Description("路由表。编号如100/200")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RouteTable", "路由表。编号如100/200", "")]
    public Int32 RouteTable { get => _RouteTable; set { if (OnPropertyChanging("RouteTable", value)) { _RouteTable = value; OnPropertyChanged("RouteTable"); } } }

    private Boolean _IsDefault;
    /// <summary>默认路由</summary>
    [DisplayName("默认路由")]
    [Description("默认路由")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("IsDefault", "默认路由", "")]
    public Boolean IsDefault { get => _IsDefault; set { if (OnPropertyChanging("IsDefault", value)) { _IsDefault = value; OnPropertyChanged("IsDefault"); } } }

    private Int64 _RxSpeed;
    /// <summary>下载速率。当前字节/秒</summary>
    [DisplayName("下载速率")]
    [Description("下载速率。当前字节/秒")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxSpeed", "下载速率。当前字节/秒", "")]
    public Int64 RxSpeed { get => _RxSpeed; set { if (OnPropertyChanging("RxSpeed", value)) { _RxSpeed = value; OnPropertyChanged("RxSpeed"); } } }

    private Int64 _TxSpeed;
    /// <summary>上传速率。当前字节/秒</summary>
    [DisplayName("上传速率")]
    [Description("上传速率。当前字节/秒")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxSpeed", "上传速率。当前字节/秒", "")]
    public Int64 TxSpeed { get => _TxSpeed; set { if (OnPropertyChanging("TxSpeed", value)) { _TxSpeed = value; OnPropertyChanged("TxSpeed"); } } }

    private Int64 _TotalRx;
    /// <summary>累计下载。字节</summary>
    [DisplayName("累计下载")]
    [Description("累计下载。字节")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TotalRx", "累计下载。字节", "")]
    public Int64 TotalRx { get => _TotalRx; set { if (OnPropertyChanging("TotalRx", value)) { _TotalRx = value; OnPropertyChanged("TotalRx"); } } }

    private Int64 _TotalTx;
    /// <summary>累计上传。字节</summary>
    [DisplayName("累计上传")]
    [Description("累计上传。字节")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TotalTx", "累计上传。字节", "")]
    public Int64 TotalTx { get => _TotalTx; set { if (OnPropertyChanging("TotalTx", value)) { _TotalTx = value; OnPropertyChanged("TotalTx"); } } }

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
            "Kind" => _Kind,
            "IP" => _IP,
            "Ip6" => _Ip6,
            "Gateway" => _Gateway,
            "Netmask" => _Netmask,
            "Weight" => _Weight,
            "RouteTable" => _RouteTable,
            "IsDefault" => _IsDefault,
            "RxSpeed" => _RxSpeed,
            "TxSpeed" => _TxSpeed,
            "TotalRx" => _TotalRx,
            "TotalTx" => _TotalTx,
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
                case "Kind": _Kind = (Rainbow.Entity.Models.WanKinds)value.ToInt(); break;
                case "IP": _IP = Convert.ToString(value); break;
                case "Ip6": _Ip6 = Convert.ToString(value); break;
                case "Gateway": _Gateway = Convert.ToString(value); break;
                case "Netmask": _Netmask = Convert.ToString(value); break;
                case "Weight": _Weight = value.ToInt(); break;
                case "RouteTable": _RouteTable = value.ToInt(); break;
                case "IsDefault": _IsDefault = value.ToBoolean(); break;
                case "RxSpeed": _RxSpeed = value.ToLong(); break;
                case "TxSpeed": _TxSpeed = value.ToLong(); break;
                case "TotalRx": _TotalRx = value.ToLong(); break;
                case "TotalTx": _TotalTx = value.ToLong(); break;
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
    public static WanInterface? FindById(Int32 id)
    {
        if (id < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Id == id);

        // 单对象缓存
        return Meta.SingleCache[id];

        //return Find(_.Id == id);
    }

    /// <summary>根据名称查找</summary>
    /// <param name="name">名称</param>
    /// <returns>实体对象</returns>
    public static WanInterface? FindByName(String? name)
    {
        if (name == null) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Name.EqualIgnoreCase(name));

        // 单对象缓存
        return Meta.SingleCache.GetItemWithSlaveKey(name) as WanInterface;

        //return Find(_.Name == name);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="isDefault">默认路由</param>
    /// <param name="enable">启用</param>
    /// <param name="kind">接入类型。0DHCP/1PPPoE/2Static</param>
    /// <param name="start">更新时间开始</param>
    /// <param name="end">更新时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<WanInterface> Search(Boolean? isDefault, Boolean? enable, Rainbow.Entity.Models.WanKinds kind, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (isDefault != null) exp &= _.IsDefault == isDefault;
        if (enable != null) exp &= _.Enable == enable;
        if (kind >= 0) exp &= _.Kind == kind;
        exp &= _.UpdateTime.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得WAN接口字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>名称。如 eth0, ppp0</summary>
        public static readonly Field Name = FindByName("Name");

        /// <summary>接入类型。0DHCP/1PPPoE/2Static</summary>
        public static readonly Field Kind = FindByName("Kind");

        /// <summary>IPv4地址</summary>
        public static readonly Field IP = FindByName("IP");

        /// <summary>IPv6地址</summary>
        public static readonly Field Ip6 = FindByName("Ip6");

        /// <summary>网关</summary>
        public static readonly Field Gateway = FindByName("Gateway");

        /// <summary>子网掩码</summary>
        public static readonly Field Netmask = FindByName("Netmask");

        /// <summary>权重。负载均衡权重，数值越大流量越多</summary>
        public static readonly Field Weight = FindByName("Weight");

        /// <summary>路由表。编号如100/200</summary>
        public static readonly Field RouteTable = FindByName("RouteTable");

        /// <summary>默认路由</summary>
        public static readonly Field IsDefault = FindByName("IsDefault");

        /// <summary>下载速率。当前字节/秒</summary>
        public static readonly Field RxSpeed = FindByName("RxSpeed");

        /// <summary>上传速率。当前字节/秒</summary>
        public static readonly Field TxSpeed = FindByName("TxSpeed");

        /// <summary>累计下载。字节</summary>
        public static readonly Field TotalRx = FindByName("TotalRx");

        /// <summary>累计上传。字节</summary>
        public static readonly Field TotalTx = FindByName("TotalTx");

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

    /// <summary>取得WAN接口字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>名称。如 eth0, ppp0</summary>
        public const String Name = "Name";

        /// <summary>接入类型。0DHCP/1PPPoE/2Static</summary>
        public const String Kind = "Kind";

        /// <summary>IPv4地址</summary>
        public const String IP = "IP";

        /// <summary>IPv6地址</summary>
        public const String Ip6 = "Ip6";

        /// <summary>网关</summary>
        public const String Gateway = "Gateway";

        /// <summary>子网掩码</summary>
        public const String Netmask = "Netmask";

        /// <summary>权重。负载均衡权重，数值越大流量越多</summary>
        public const String Weight = "Weight";

        /// <summary>路由表。编号如100/200</summary>
        public const String RouteTable = "RouteTable";

        /// <summary>默认路由</summary>
        public const String IsDefault = "IsDefault";

        /// <summary>下载速率。当前字节/秒</summary>
        public const String RxSpeed = "RxSpeed";

        /// <summary>上传速率。当前字节/秒</summary>
        public const String TxSpeed = "TxSpeed";

        /// <summary>累计下载。字节</summary>
        public const String TotalRx = "TotalRx";

        /// <summary>累计上传。字节</summary>
        public const String TotalTx = "TotalTx";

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
