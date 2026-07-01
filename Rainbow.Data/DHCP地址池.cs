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
[BindIndex("IU_DhcpPool_Subnet", true, "Subnet")]
[BindTable("DhcpPool", Description = "DHCP地址池。IPv4/IPv6地址分配配置", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class DhcpPool
{
    #region 属性
    private Int64 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, false, false, 0)]
    [BindColumn("Id", "编号", "", DataScale = "time")]
    public Int64 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _Subnet;
    /// <summary>子网地址。如 192.168.1.0</summary>
    [DisplayName("子网地址")]
    [Description("子网地址。如 192.168.1.0")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("Subnet", "子网地址。如 192.168.1.0", "", Master = true)]
    public String? Subnet { get => _Subnet; set { if (OnPropertyChanging("Subnet", value)) { _Subnet = value; OnPropertyChanged("Subnet"); } } }

    private String? _Netmask;
    /// <summary>子网掩码。如 255.255.255.0</summary>
    [DisplayName("子网掩码")]
    [Description("子网掩码。如 255.255.255.0")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("Netmask", "子网掩码。如 255.255.255.0", "")]
    public String? Netmask { get => _Netmask; set { if (OnPropertyChanging("Netmask", value)) { _Netmask = value; OnPropertyChanged("Netmask"); } } }

    private String? _RangeStart;
    /// <summary>地址池起始IP</summary>
    [DisplayName("地址池起始IP")]
    [Description("地址池起始IP")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("RangeStart", "地址池起始IP", "")]
    public String? RangeStart { get => _RangeStart; set { if (OnPropertyChanging("RangeStart", value)) { _RangeStart = value; OnPropertyChanged("RangeStart"); } } }

    private String? _RangeEnd;
    /// <summary>地址池结束IP</summary>
    [DisplayName("地址池结束IP")]
    [Description("地址池结束IP")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("RangeEnd", "地址池结束IP", "")]
    public String? RangeEnd { get => _RangeEnd; set { if (OnPropertyChanging("RangeEnd", value)) { _RangeEnd = value; OnPropertyChanged("RangeEnd"); } } }

    private String? _Gateway;
    /// <summary>默认网关</summary>
    [DisplayName("默认网关")]
    [Description("默认网关")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("Gateway", "默认网关", "")]
    public String? Gateway { get => _Gateway; set { if (OnPropertyChanging("Gateway", value)) { _Gateway = value; OnPropertyChanged("Gateway"); } } }

    private Int32 _LeaseTime;
    /// <summary>租约时间（秒）。默认86400</summary>
    [DisplayName("租约时间（秒）")]
    [Description("租约时间（秒）。默认86400")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("LeaseTime", "租约时间（秒）。默认86400", "")]
    public Int32 LeaseTime { get => _LeaseTime; set { if (OnPropertyChanging("LeaseTime", value)) { _LeaseTime = value; OnPropertyChanged("LeaseTime"); } } }

    private String? _DnsServers;
    /// <summary>DNS服务器（逗号分隔）</summary>
    [DisplayName("DNS服务器（逗号分隔）")]
    [Description("DNS服务器（逗号分隔）")]
    [DataObjectField(false, false, true, 500)]
    [BindColumn("DnsServers", "DNS服务器（逗号分隔）", "")]
    public String? DnsServers { get => _DnsServers; set { if (OnPropertyChanging("DnsServers", value)) { _DnsServers = value; OnPropertyChanged("DnsServers"); } } }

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
            "Subnet" => _Subnet,
            "Netmask" => _Netmask,
            "RangeStart" => _RangeStart,
            "RangeEnd" => _RangeEnd,
            "Gateway" => _Gateway,
            "LeaseTime" => _LeaseTime,
            "DnsServers" => _DnsServers,
            "InterfaceName" => _InterfaceName,
            "IsEnabled" => _IsEnabled,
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
                case "Subnet": _Subnet = Convert.ToString(value); break;
                case "Netmask": _Netmask = Convert.ToString(value); break;
                case "RangeStart": _RangeStart = Convert.ToString(value); break;
                case "RangeEnd": _RangeEnd = Convert.ToString(value); break;
                case "Gateway": _Gateway = Convert.ToString(value); break;
                case "LeaseTime": _LeaseTime = value.ToInt(); break;
                case "DnsServers": _DnsServers = Convert.ToString(value); break;
                case "InterfaceName": _InterfaceName = Convert.ToString(value); break;
                case "IsEnabled": _IsEnabled = value.ToBoolean(); break;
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
    public static DhcpPool? FindById(Int64 id)
    {
        if (id < 0) return null;

        return Find(_.Id == id);
    }

    /// <summary>根据子网地址查找</summary>
    /// <param name="subnet">子网地址</param>
    /// <returns>实体对象</returns>
    public static DhcpPool? FindBySubnet(String? subnet)
    {
        if (subnet == null) return null;

        return Find(_.Subnet == subnet);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="isEnabled">是否启用</param>
    /// <param name="enable">启用</param>
    /// <param name="start">编号开始</param>
    /// <param name="end">编号结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<DhcpPool> Search(Boolean? isEnabled, Boolean? enable, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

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
    /// <summary>取得DHCP地址池字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>子网地址。如 192.168.1.0</summary>
        public static readonly Field Subnet = FindByName("Subnet");

        /// <summary>子网掩码。如 255.255.255.0</summary>
        public static readonly Field Netmask = FindByName("Netmask");

        /// <summary>地址池起始IP</summary>
        public static readonly Field RangeStart = FindByName("RangeStart");

        /// <summary>地址池结束IP</summary>
        public static readonly Field RangeEnd = FindByName("RangeEnd");

        /// <summary>默认网关</summary>
        public static readonly Field Gateway = FindByName("Gateway");

        /// <summary>租约时间（秒）。默认86400</summary>
        public static readonly Field LeaseTime = FindByName("LeaseTime");

        /// <summary>DNS服务器（逗号分隔）</summary>
        public static readonly Field DnsServers = FindByName("DnsServers");

        /// <summary>绑定接口。如 eth0</summary>
        public static readonly Field InterfaceName = FindByName("InterfaceName");

        /// <summary>是否启用</summary>
        public static readonly Field IsEnabled = FindByName("IsEnabled");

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

    /// <summary>取得DHCP地址池字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>子网地址。如 192.168.1.0</summary>
        public const String Subnet = "Subnet";

        /// <summary>子网掩码。如 255.255.255.0</summary>
        public const String Netmask = "Netmask";

        /// <summary>地址池起始IP</summary>
        public const String RangeStart = "RangeStart";

        /// <summary>地址池结束IP</summary>
        public const String RangeEnd = "RangeEnd";

        /// <summary>默认网关</summary>
        public const String Gateway = "Gateway";

        /// <summary>租约时间（秒）。默认86400</summary>
        public const String LeaseTime = "LeaseTime";

        /// <summary>DNS服务器（逗号分隔）</summary>
        public const String DnsServers = "DnsServers";

        /// <summary>绑定接口。如 eth0</summary>
        public const String InterfaceName = "InterfaceName";

        /// <summary>是否启用</summary>
        public const String IsEnabled = "IsEnabled";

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
