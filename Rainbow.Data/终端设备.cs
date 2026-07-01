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

/// <summary>终端设备。记录所有DHCP设备，含在线和历史，支持分组和策略</summary>
[Serializable]
[DataObject]
[Description("终端设备。记录所有DHCP设备，含在线和历史，支持分组和策略")]
[BindIndex("IU_Device_MacAddress", true, "MacAddress")]
[BindIndex("IX_Device_IsOnline_LastSeen", false, "IsOnline,LastSeen")]
[BindIndex("IX_Device_IsBlocked", false, "IsBlocked")]
[BindIndex("IX_Device_OwnerName", false, "OwnerName")]
[BindIndex("IX_Device_GroupId", false, "GroupId")]
[BindIndex("IX_Device_DeviceType", false, "DeviceType")]
[BindTable("Device", Description = "终端设备。记录所有DHCP设备，含在线和历史，支持分组和策略", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class Device
{
    #region 属性
    private Int64 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, false, false, 0)]
    [BindColumn("Id", "编号", "", DataScale = "time")]
    public Int64 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _MacAddress;
    /// <summary>MAC地址。格式 AA:BB:CC:DD:EE:FF</summary>
    [DisplayName("MAC地址")]
    [Description("MAC地址。格式 AA:BB:CC:DD:EE:FF")]
    [DataObjectField(false, false, true, 17)]
    [BindColumn("MacAddress", "MAC地址。格式 AA:BB:CC:DD:EE:FF", "", Master = true)]
    public String? MacAddress { get => _MacAddress; set { if (OnPropertyChanging("MacAddress", value)) { _MacAddress = value; OnPropertyChanged("MacAddress"); } } }

    private String? _IpAddress;
    /// <summary>IPv4/IPv6地址</summary>
    [DisplayName("IPv4_IPv6地址")]
    [Description("IPv4/IPv6地址")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("IpAddress", "IPv4/IPv6地址", "")]
    public String? IpAddress { get => _IpAddress; set { if (OnPropertyChanging("IpAddress", value)) { _IpAddress = value; OnPropertyChanged("IpAddress"); } } }

    private String? _HostName;
    /// <summary>主机名。DHCP上报的主机名</summary>
    [DisplayName("主机名")]
    [Description("主机名。DHCP上报的主机名")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("HostName", "主机名。DHCP上报的主机名", "")]
    public String? HostName { get => _HostName; set { if (OnPropertyChanging("HostName", value)) { _HostName = value; OnPropertyChanged("HostName"); } } }

    private String? _Alias;
    /// <summary>中文名。用户自定义的设备名称，如'小明的手机'</summary>
    [DisplayName("中文名")]
    [Description("中文名。用户自定义的设备名称，如'小明的手机'")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("Alias", "中文名。用户自定义的设备名称，如'小明的手机'", "")]
    public String? Alias { get => _Alias; set { if (OnPropertyChanging("Alias", value)) { _Alias = value; OnPropertyChanged("Alias"); } } }

    private String? _OwnerName;
    /// <summary>所属人。设备归属的用户姓名，一人可有多台终端</summary>
    [DisplayName("所属人")]
    [Description("所属人。设备归属的用户姓名，一人可有多台终端")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("OwnerName", "所属人。设备归属的用户姓名，一人可有多台终端", "")]
    public String? OwnerName { get => _OwnerName; set { if (OnPropertyChanging("OwnerName", value)) { _OwnerName = value; OnPropertyChanged("OwnerName"); } } }

    private String? _DeviceType;
    /// <summary>设备种类。Phone/PC/Tablet/IoT/TV/Other</summary>
    [DisplayName("设备种类")]
    [Description("设备种类。Phone/PC/Tablet/IoT/TV/Other")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("DeviceType", "设备种类。Phone/PC/Tablet/IoT/TV/Other", "")]
    public String? DeviceType { get => _DeviceType; set { if (OnPropertyChanging("DeviceType", value)) { _DeviceType = value; OnPropertyChanged("DeviceType"); } } }

    private String? _Icon;
    /// <summary>图标。CSS类名或图标URL，如'fa-mobile'</summary>
    [DisplayName("图标")]
    [Description("图标。CSS类名或图标URL，如'fa-mobile'")]
    [DataObjectField(false, false, true, 200)]
    [BindColumn("Icon", "图标。CSS类名或图标URL，如'fa-mobile'", "")]
    public String? Icon { get => _Icon; set { if (OnPropertyChanging("Icon", value)) { _Icon = value; OnPropertyChanged("Icon"); } } }

    private String? _Vendor;
    /// <summary>厂商。通过MAC前缀识别的设备厂商</summary>
    [DisplayName("厂商")]
    [Description("厂商。通过MAC前缀识别的设备厂商")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("Vendor", "厂商。通过MAC前缀识别的设备厂商", "")]
    public String? Vendor { get => _Vendor; set { if (OnPropertyChanging("Vendor", value)) { _Vendor = value; OnPropertyChanged("Vendor"); } } }

    private Int64 _GroupId;
    /// <summary>分组。关联DeviceGroup.Id，0=未分组</summary>
    [DisplayName("分组")]
    [Description("分组。关联DeviceGroup.Id，0=未分组")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("GroupId", "分组。关联DeviceGroup.Id，0=未分组", "")]
    public Int64 GroupId { get => _GroupId; set { if (OnPropertyChanging("GroupId", value)) { _GroupId = value; OnPropertyChanged("GroupId"); } } }

    private String? _GroupName;
    /// <summary>分组名。冗余字段，方便列表展示</summary>
    [DisplayName("分组名")]
    [Description("分组名。冗余字段，方便列表展示")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("GroupName", "分组名。冗余字段，方便列表展示", "")]
    public String? GroupName { get => _GroupName; set { if (OnPropertyChanging("GroupName", value)) { _GroupName = value; OnPropertyChanged("GroupName"); } } }

    private DateTime _FirstSeen;
    /// <summary>首次在线时间</summary>
    [DisplayName("首次在线时间")]
    [Description("首次在线时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("FirstSeen", "首次在线时间", "")]
    public DateTime FirstSeen { get => _FirstSeen; set { if (OnPropertyChanging("FirstSeen", value)) { _FirstSeen = value; OnPropertyChanged("FirstSeen"); } } }

    private DateTime _LastSeen;
    /// <summary>最后在线时间</summary>
    [DisplayName("最后在线时间")]
    [Description("最后在线时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("LastSeen", "最后在线时间", "")]
    public DateTime LastSeen { get => _LastSeen; set { if (OnPropertyChanging("LastSeen", value)) { _LastSeen = value; OnPropertyChanged("LastSeen"); } } }

    private Boolean _IsOnline;
    /// <summary>是否在线</summary>
    [DisplayName("是否在线")]
    [Description("是否在线")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("IsOnline", "是否在线", "", DefaultValue = "false")]
    public Boolean IsOnline { get => _IsOnline; set { if (OnPropertyChanging("IsOnline", value)) { _IsOnline = value; OnPropertyChanged("IsOnline"); } } }

    private Boolean _IsBlocked;
    /// <summary>是否拉黑。拉黑后DHCP不分发IP，iptables DROP全部流量</summary>
    [DisplayName("是否拉黑")]
    [Description("是否拉黑。拉黑后DHCP不分发IP，iptables DROP全部流量")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("IsBlocked", "是否拉黑。拉黑后DHCP不分发IP，iptables DROP全部流量", "", DefaultValue = "false")]
    public Boolean IsBlocked { get => _IsBlocked; set { if (OnPropertyChanging("IsBlocked", value)) { _IsBlocked = value; OnPropertyChanged("IsBlocked"); } } }

    private Int64 _DailyOnlineSeconds;
    /// <summary>今日在线秒数</summary>
    [DisplayName("今日在线秒数")]
    [Description("今日在线秒数")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("DailyOnlineSeconds", "今日在线秒数", "")]
    public Int64 DailyOnlineSeconds { get => _DailyOnlineSeconds; set { if (OnPropertyChanging("DailyOnlineSeconds", value)) { _DailyOnlineSeconds = value; OnPropertyChanged("DailyOnlineSeconds"); } } }

    private Int64 _DailyTrafficBytes;
    /// <summary>今日流量（字节）</summary>
    [DisplayName("今日流量（字节）")]
    [Description("今日流量（字节）")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("DailyTrafficBytes", "今日流量（字节）", "")]
    public Int64 DailyTrafficBytes { get => _DailyTrafficBytes; set { if (OnPropertyChanging("DailyTrafficBytes", value)) { _DailyTrafficBytes = value; OnPropertyChanged("DailyTrafficBytes"); } } }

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
            "MacAddress" => _MacAddress,
            "IpAddress" => _IpAddress,
            "HostName" => _HostName,
            "Alias" => _Alias,
            "OwnerName" => _OwnerName,
            "DeviceType" => _DeviceType,
            "Icon" => _Icon,
            "Vendor" => _Vendor,
            "GroupId" => _GroupId,
            "GroupName" => _GroupName,
            "FirstSeen" => _FirstSeen,
            "LastSeen" => _LastSeen,
            "IsOnline" => _IsOnline,
            "IsBlocked" => _IsBlocked,
            "DailyOnlineSeconds" => _DailyOnlineSeconds,
            "DailyTrafficBytes" => _DailyTrafficBytes,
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
                case "MacAddress": _MacAddress = Convert.ToString(value); break;
                case "IpAddress": _IpAddress = Convert.ToString(value); break;
                case "HostName": _HostName = Convert.ToString(value); break;
                case "Alias": _Alias = Convert.ToString(value); break;
                case "OwnerName": _OwnerName = Convert.ToString(value); break;
                case "DeviceType": _DeviceType = Convert.ToString(value); break;
                case "Icon": _Icon = Convert.ToString(value); break;
                case "Vendor": _Vendor = Convert.ToString(value); break;
                case "GroupId": _GroupId = value.ToLong(); break;
                case "GroupName": _GroupName = Convert.ToString(value); break;
                case "FirstSeen": _FirstSeen = value.ToDateTime(); break;
                case "LastSeen": _LastSeen = value.ToDateTime(); break;
                case "IsOnline": _IsOnline = value.ToBoolean(); break;
                case "IsBlocked": _IsBlocked = value.ToBoolean(); break;
                case "DailyOnlineSeconds": _DailyOnlineSeconds = value.ToLong(); break;
                case "DailyTrafficBytes": _DailyTrafficBytes = value.ToLong(); break;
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
    public static Device? FindById(Int64 id)
    {
        if (id < 0) return null;

        return Find(_.Id == id);
    }

    /// <summary>根据MAC地址查找</summary>
    /// <param name="macAddress">MAC地址</param>
    /// <returns>实体对象</returns>
    public static Device? FindByMacAddress(String? macAddress)
    {
        if (macAddress == null) return null;

        return Find(_.MacAddress == macAddress);
    }

    /// <summary>根据所属人查找</summary>
    /// <param name="ownerName">所属人</param>
    /// <returns>实体列表</returns>
    public static IList<Device> FindAllByOwnerName(String? ownerName)
    {
        if (ownerName == null) return [];

        return FindAll(_.OwnerName == ownerName);
    }

    /// <summary>根据分组查找</summary>
    /// <param name="groupId">分组</param>
    /// <returns>实体列表</returns>
    public static IList<Device> FindAllByGroupId(Int64 groupId)
    {
        if (groupId < 0) return [];

        return FindAll(_.GroupId == groupId);
    }

    /// <summary>根据设备种类查找</summary>
    /// <param name="deviceType">设备种类</param>
    /// <returns>实体列表</returns>
    public static IList<Device> FindAllByDeviceType(String? deviceType)
    {
        if (deviceType == null) return [];

        return FindAll(_.DeviceType == deviceType);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="ownerName">所属人。设备归属的用户姓名，一人可有多台终端</param>
    /// <param name="deviceType">设备种类。Phone/PC/Tablet/IoT/TV/Other</param>
    /// <param name="groupId">分组。关联DeviceGroup.Id，0=未分组</param>
    /// <param name="lastSeen">最后在线时间</param>
    /// <param name="isOnline">是否在线</param>
    /// <param name="isBlocked">是否拉黑。拉黑后DHCP不分发IP，iptables DROP全部流量</param>
    /// <param name="enable">启用</param>
    /// <param name="start">编号开始</param>
    /// <param name="end">编号结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<Device> Search(String? ownerName, String? deviceType, Int64 groupId, DateTime lastSeen, Boolean? isOnline, Boolean? isBlocked, Boolean? enable, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (!ownerName.IsNullOrEmpty()) exp &= _.OwnerName == ownerName;
        if (!deviceType.IsNullOrEmpty()) exp &= _.DeviceType == deviceType;
        if (groupId >= 0) exp &= _.GroupId == groupId;
        if (isOnline != null) exp &= _.IsOnline == isOnline;
        if (isBlocked != null) exp &= _.IsBlocked == isBlocked;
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
    /// <summary>取得终端设备字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>MAC地址。格式 AA:BB:CC:DD:EE:FF</summary>
        public static readonly Field MacAddress = FindByName("MacAddress");

        /// <summary>IPv4/IPv6地址</summary>
        public static readonly Field IpAddress = FindByName("IpAddress");

        /// <summary>主机名。DHCP上报的主机名</summary>
        public static readonly Field HostName = FindByName("HostName");

        /// <summary>中文名。用户自定义的设备名称，如'小明的手机'</summary>
        public static readonly Field Alias = FindByName("Alias");

        /// <summary>所属人。设备归属的用户姓名，一人可有多台终端</summary>
        public static readonly Field OwnerName = FindByName("OwnerName");

        /// <summary>设备种类。Phone/PC/Tablet/IoT/TV/Other</summary>
        public static readonly Field DeviceType = FindByName("DeviceType");

        /// <summary>图标。CSS类名或图标URL，如'fa-mobile'</summary>
        public static readonly Field Icon = FindByName("Icon");

        /// <summary>厂商。通过MAC前缀识别的设备厂商</summary>
        public static readonly Field Vendor = FindByName("Vendor");

        /// <summary>分组。关联DeviceGroup.Id，0=未分组</summary>
        public static readonly Field GroupId = FindByName("GroupId");

        /// <summary>分组名。冗余字段，方便列表展示</summary>
        public static readonly Field GroupName = FindByName("GroupName");

        /// <summary>首次在线时间</summary>
        public static readonly Field FirstSeen = FindByName("FirstSeen");

        /// <summary>最后在线时间</summary>
        public static readonly Field LastSeen = FindByName("LastSeen");

        /// <summary>是否在线</summary>
        public static readonly Field IsOnline = FindByName("IsOnline");

        /// <summary>是否拉黑。拉黑后DHCP不分发IP，iptables DROP全部流量</summary>
        public static readonly Field IsBlocked = FindByName("IsBlocked");

        /// <summary>今日在线秒数</summary>
        public static readonly Field DailyOnlineSeconds = FindByName("DailyOnlineSeconds");

        /// <summary>今日流量（字节）</summary>
        public static readonly Field DailyTrafficBytes = FindByName("DailyTrafficBytes");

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

    /// <summary>取得终端设备字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>MAC地址。格式 AA:BB:CC:DD:EE:FF</summary>
        public const String MacAddress = "MacAddress";

        /// <summary>IPv4/IPv6地址</summary>
        public const String IpAddress = "IpAddress";

        /// <summary>主机名。DHCP上报的主机名</summary>
        public const String HostName = "HostName";

        /// <summary>中文名。用户自定义的设备名称，如'小明的手机'</summary>
        public const String Alias = "Alias";

        /// <summary>所属人。设备归属的用户姓名，一人可有多台终端</summary>
        public const String OwnerName = "OwnerName";

        /// <summary>设备种类。Phone/PC/Tablet/IoT/TV/Other</summary>
        public const String DeviceType = "DeviceType";

        /// <summary>图标。CSS类名或图标URL，如'fa-mobile'</summary>
        public const String Icon = "Icon";

        /// <summary>厂商。通过MAC前缀识别的设备厂商</summary>
        public const String Vendor = "Vendor";

        /// <summary>分组。关联DeviceGroup.Id，0=未分组</summary>
        public const String GroupId = "GroupId";

        /// <summary>分组名。冗余字段，方便列表展示</summary>
        public const String GroupName = "GroupName";

        /// <summary>首次在线时间</summary>
        public const String FirstSeen = "FirstSeen";

        /// <summary>最后在线时间</summary>
        public const String LastSeen = "LastSeen";

        /// <summary>是否在线</summary>
        public const String IsOnline = "IsOnline";

        /// <summary>是否拉黑。拉黑后DHCP不分发IP，iptables DROP全部流量</summary>
        public const String IsBlocked = "IsBlocked";

        /// <summary>今日在线秒数</summary>
        public const String DailyOnlineSeconds = "DailyOnlineSeconds";

        /// <summary>今日流量（字节）</summary>
        public const String DailyTrafficBytes = "DailyTrafficBytes";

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
