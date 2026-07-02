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

/// <summary>DHCP地址池。IPv4/IPv6地址分配配置</summary>
[Serializable]
[DataObject]
[Description("DHCP地址池。IPv4/IPv6地址分配配置")]
[BindIndex("IU_DhcpPool_Name", true, "Name")]
[BindIndex("IX_DhcpPool_UpdateTime", false, "UpdateTime")]
[BindTable("DhcpPool", Description = "DHCP地址池。IPv4/IPv6地址分配配置", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class DhcpPool
{
    #region 属性
    private Int32 _ID;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("ID", "编号", "")]
    public Int32 ID { get => _ID; set { if (OnPropertyChanging("ID", value)) { _ID = value; OnPropertyChanged("ID"); } } }

    private String? _Name;
    /// <summary>名称。子网地址如192.168.1.0</summary>
    [DisplayName("名称")]
    [Description("名称。子网地址如192.168.1.0")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("Name", "名称。子网地址如192.168.1.0", "", Master = true)]
    public String? Name { get => _Name; set { if (OnPropertyChanging("Name", value)) { _Name = value; OnPropertyChanged("Name"); } } }

    private String? _Netmask;
    /// <summary>子网掩码。如255.255.255.0</summary>
    [DisplayName("子网掩码")]
    [Description("子网掩码。如255.255.255.0")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("Netmask", "子网掩码。如255.255.255.0", "")]
    public String? Netmask { get => _Netmask; set { if (OnPropertyChanging("Netmask", value)) { _Netmask = value; OnPropertyChanged("Netmask"); } } }

    private String? _RangeStart;
    /// <summary>起始IP</summary>
    [DisplayName("起始IP")]
    [Description("起始IP")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("RangeStart", "起始IP", "")]
    public String? RangeStart { get => _RangeStart; set { if (OnPropertyChanging("RangeStart", value)) { _RangeStart = value; OnPropertyChanged("RangeStart"); } } }

    private String? _RangeEnd;
    /// <summary>结束IP</summary>
    [DisplayName("结束IP")]
    [Description("结束IP")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("RangeEnd", "结束IP", "")]
    public String? RangeEnd { get => _RangeEnd; set { if (OnPropertyChanging("RangeEnd", value)) { _RangeEnd = value; OnPropertyChanged("RangeEnd"); } } }

    private String? _Gateway;
    /// <summary>网关</summary>
    [DisplayName("网关")]
    [Description("网关")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("Gateway", "网关", "")]
    public String? Gateway { get => _Gateway; set { if (OnPropertyChanging("Gateway", value)) { _Gateway = value; OnPropertyChanged("Gateway"); } } }

    private Int32 _LeaseTime;
    /// <summary>租约时间。秒，默认86400</summary>
    [DisplayName("租约时间")]
    [Description("租约时间。秒，默认86400")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("LeaseTime", "租约时间。秒，默认86400", "")]
    public Int32 LeaseTime { get => _LeaseTime; set { if (OnPropertyChanging("LeaseTime", value)) { _LeaseTime = value; OnPropertyChanged("LeaseTime"); } } }

    private String? _DnsServers;
    /// <summary>DNS服务器。逗号分隔</summary>
    [DisplayName("DNS服务器")]
    [Description("DNS服务器。逗号分隔")]
    [DataObjectField(false, false, true, 500)]
    [BindColumn("DnsServers", "DNS服务器。逗号分隔", "")]
    public String? DnsServers { get => _DnsServers; set { if (OnPropertyChanging("DnsServers", value)) { _DnsServers = value; OnPropertyChanged("DnsServers"); } } }

    private String? _Interface;
    /// <summary>绑定接口。如eth0</summary>
    [DisplayName("绑定接口")]
    [Description("绑定接口。如eth0")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("Interface", "绑定接口。如eth0", "")]
    public String? Interface { get => _Interface; set { if (OnPropertyChanging("Interface", value)) { _Interface = value; OnPropertyChanged("Interface"); } } }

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
            "Name" => _Name,
            "Netmask" => _Netmask,
            "RangeStart" => _RangeStart,
            "RangeEnd" => _RangeEnd,
            "Gateway" => _Gateway,
            "LeaseTime" => _LeaseTime,
            "DnsServers" => _DnsServers,
            "Interface" => _Interface,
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
                case "Name": _Name = Convert.ToString(value); break;
                case "Netmask": _Netmask = Convert.ToString(value); break;
                case "RangeStart": _RangeStart = Convert.ToString(value); break;
                case "RangeEnd": _RangeEnd = Convert.ToString(value); break;
                case "Gateway": _Gateway = Convert.ToString(value); break;
                case "LeaseTime": _LeaseTime = value.ToInt(); break;
                case "DnsServers": _DnsServers = Convert.ToString(value); break;
                case "Interface": _Interface = Convert.ToString(value); break;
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
    public static DhcpPool? FindByID(Int32 id)
    {
        if (id < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.ID == id);

        // 单对象缓存
        return Meta.SingleCache[id];

        //return Find(_.ID == id);
    }

    /// <summary>根据名称查找</summary>
    /// <param name="name">名称</param>
    /// <returns>实体对象</returns>
    public static DhcpPool? FindByName(String? name)
    {
        if (name == null) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Name.EqualIgnoreCase(name));

        // 单对象缓存
        return Meta.SingleCache.GetItemWithSlaveKey(name) as DhcpPool;

        //return Find(_.Name == name);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="enable">启用</param>
    /// <param name="start">更新时间开始</param>
    /// <param name="end">更新时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<DhcpPool> Search(Boolean? enable, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (enable != null) exp &= _.Enable == enable;
        exp &= _.UpdateTime.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得DHCP地址池字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field ID = FindByName("ID");

        /// <summary>名称。子网地址如192.168.1.0</summary>
        public static readonly Field Name = FindByName("Name");

        /// <summary>子网掩码。如255.255.255.0</summary>
        public static readonly Field Netmask = FindByName("Netmask");

        /// <summary>起始IP</summary>
        public static readonly Field RangeStart = FindByName("RangeStart");

        /// <summary>结束IP</summary>
        public static readonly Field RangeEnd = FindByName("RangeEnd");

        /// <summary>网关</summary>
        public static readonly Field Gateway = FindByName("Gateway");

        /// <summary>租约时间。秒，默认86400</summary>
        public static readonly Field LeaseTime = FindByName("LeaseTime");

        /// <summary>DNS服务器。逗号分隔</summary>
        public static readonly Field DnsServers = FindByName("DnsServers");

        /// <summary>绑定接口。如eth0</summary>
        public static readonly Field Interface = FindByName("Interface");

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

    /// <summary>取得DHCP地址池字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String ID = "ID";

        /// <summary>名称。子网地址如192.168.1.0</summary>
        public const String Name = "Name";

        /// <summary>子网掩码。如255.255.255.0</summary>
        public const String Netmask = "Netmask";

        /// <summary>起始IP</summary>
        public const String RangeStart = "RangeStart";

        /// <summary>结束IP</summary>
        public const String RangeEnd = "RangeEnd";

        /// <summary>网关</summary>
        public const String Gateway = "Gateway";

        /// <summary>租约时间。秒，默认86400</summary>
        public const String LeaseTime = "LeaseTime";

        /// <summary>DNS服务器。逗号分隔</summary>
        public const String DnsServers = "DnsServers";

        /// <summary>绑定接口。如eth0</summary>
        public const String Interface = "Interface";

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
