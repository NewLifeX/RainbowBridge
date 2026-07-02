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
[BindIndex("IU_Device_Mac", true, "Mac")]
[BindIndex("IX_Device_Online_LastOnline", false, "Online,LastOnline")]
[BindIndex("IX_Device_Enable", false, "Enable")]
[BindIndex("IX_Device_Owner", false, "Owner")]
[BindIndex("IX_Device_GroupID", false, "GroupID")]
[BindIndex("IX_Device_Kind", false, "Kind")]
[BindIndex("IX_Device_UpdateTime", false, "UpdateTime")]
[BindTable("Device", Description = "终端设备。记录所有DHCP设备，含在线和历史，支持分组和策略", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class Device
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
    /// <summary>名称。用户自定义的设备名，如'小明的手机'</summary>
    [DisplayName("名称")]
    [Description("名称。用户自定义的设备名，如'小明的手机'")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("Name", "名称。用户自定义的设备名，如'小明的手机'", "")]
    public String? Name { get => _Name; set { if (OnPropertyChanging("Name", value)) { _Name = value; OnPropertyChanged("Name"); } } }

    private String? _Mac;
    /// <summary>MAC地址。格式 AA:BB:CC:DD:EE:FF</summary>
    [DisplayName("MAC地址")]
    [Description("MAC地址。格式 AA:BB:CC:DD:EE:FF")]
    [DataObjectField(false, false, true, 17)]
    [BindColumn("Mac", "MAC地址。格式 AA:BB:CC:DD:EE:FF", "", Master = true)]
    public String? Mac { get => _Mac; set { if (OnPropertyChanging("Mac", value)) { _Mac = value; OnPropertyChanged("Mac"); } } }

    private String? _IP;
    /// <summary>IP地址。IPv4/IPv6</summary>
    [DisplayName("IP地址")]
    [Description("IP地址。IPv4/IPv6")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("IP", "IP地址。IPv4/IPv6", "")]
    public String? IP { get => _IP; set { if (OnPropertyChanging("IP", value)) { _IP = value; OnPropertyChanged("IP"); } } }

    private String? _HostName;
    /// <summary>主机名。DHCP上报的主机名</summary>
    [DisplayName("主机名")]
    [Description("主机名。DHCP上报的主机名")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("HostName", "主机名。DHCP上报的主机名", "")]
    public String? HostName { get => _HostName; set { if (OnPropertyChanging("HostName", value)) { _HostName = value; OnPropertyChanged("HostName"); } } }

    private Rainbow.Entity.DeviceKinds _Kind;
    /// <summary>设备种类。0未知/1手机/2电脑/3平板/4电视/5IoT/6其它</summary>
    [DisplayName("设备种类")]
    [Description("设备种类。0未知/1手机/2电脑/3平板/4电视/5IoT/6其它")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Kind", "设备种类。0未知/1手机/2电脑/3平板/4电视/5IoT/6其它", "")]
    public Rainbow.Entity.DeviceKinds Kind { get => _Kind; set { if (OnPropertyChanging("Kind", value)) { _Kind = value; OnPropertyChanged("Kind"); } } }

    private String? _Vendor;
    /// <summary>厂商。通过MAC前缀识别的设备厂商</summary>
    [DisplayName("厂商")]
    [Description("厂商。通过MAC前缀识别的设备厂商")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("Vendor", "厂商。通过MAC前缀识别的设备厂商", "")]
    public String? Vendor { get => _Vendor; set { if (OnPropertyChanging("Vendor", value)) { _Vendor = value; OnPropertyChanged("Vendor"); } } }

    private String? _Icon;
    /// <summary>图标。CSS类名或图标URL，如'fa-mobile'</summary>
    [DisplayName("图标")]
    [Description("图标。CSS类名或图标URL，如'fa-mobile'")]
    [DataObjectField(false, false, true, 200)]
    [BindColumn("Icon", "图标。CSS类名或图标URL，如'fa-mobile'", "")]
    public String? Icon { get => _Icon; set { if (OnPropertyChanging("Icon", value)) { _Icon = value; OnPropertyChanged("Icon"); } } }

    private String? _Owner;
    /// <summary>所属人。设备归属的用户姓名，一人可有多台终端</summary>
    [DisplayName("所属人")]
    [Description("所属人。设备归属的用户姓名，一人可有多台终端")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("Owner", "所属人。设备归属的用户姓名，一人可有多台终端", "")]
    public String? Owner { get => _Owner; set { if (OnPropertyChanging("Owner", value)) { _Owner = value; OnPropertyChanged("Owner"); } } }

    private Int32 _GroupID;
    /// <summary>分组。关联DeviceGroup</summary>
    [DisplayName("分组")]
    [Description("分组。关联DeviceGroup")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("GroupID", "分组。关联DeviceGroup", "")]
    public Int32 GroupID { get => _GroupID; set { if (OnPropertyChanging("GroupID", value)) { _GroupID = value; OnPropertyChanged("GroupID"); } } }

    private Boolean _Online;
    /// <summary>在线</summary>
    [DisplayName("在线")]
    [Description("在线")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Online", "在线", "")]
    public Boolean Online { get => _Online; set { if (OnPropertyChanging("Online", value)) { _Online = value; OnPropertyChanged("Online"); } } }

    private DateTime _LastOnline;
    /// <summary>最后在线</summary>
    [DisplayName("最后在线")]
    [Description("最后在线")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("LastOnline", "最后在线", "")]
    public DateTime LastOnline { get => _LastOnline; set { if (OnPropertyChanging("LastOnline", value)) { _LastOnline = value; OnPropertyChanged("LastOnline"); } } }

    private Int32 _OnlineTime;
    /// <summary>在线时间。今日在线秒数</summary>
    [DisplayName("在线时间")]
    [Description("在线时间。今日在线秒数")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("OnlineTime", "在线时间。今日在线秒数", "")]
    public Int32 OnlineTime { get => _OnlineTime; set { if (OnPropertyChanging("OnlineTime", value)) { _OnlineTime = value; OnPropertyChanged("OnlineTime"); } } }

    private Int64 _Traffic;
    /// <summary>流量。今日流量（字节）</summary>
    [DisplayName("流量")]
    [Description("流量。今日流量（字节）")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Traffic", "流量。今日流量（字节）", "")]
    public Int64 Traffic { get => _Traffic; set { if (OnPropertyChanging("Traffic", value)) { _Traffic = value; OnPropertyChanged("Traffic"); } } }

    private Int32 _Logins;
    /// <summary>上线次数。累计上线次数</summary>
    [DisplayName("上线次数")]
    [Description("上线次数。累计上线次数")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Logins", "上线次数。累计上线次数", "")]
    public Int32 Logins { get => _Logins; set { if (OnPropertyChanging("Logins", value)) { _Logins = value; OnPropertyChanged("Logins"); } } }

    private Boolean _Enable;
    /// <summary>启用。拉黑时禁用</summary>
    [DisplayName("启用")]
    [Description("启用。拉黑时禁用")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Enable", "启用。拉黑时禁用", "")]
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
    /// <summary>创建时间。首次发现在线</summary>
    [Category("扩展")]
    [DisplayName("创建时间")]
    [Description("创建时间。首次发现在线")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("CreateTime", "创建时间。首次发现在线", "")]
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
            "Mac" => _Mac,
            "IP" => _IP,
            "HostName" => _HostName,
            "Kind" => _Kind,
            "Vendor" => _Vendor,
            "Icon" => _Icon,
            "Owner" => _Owner,
            "GroupID" => _GroupID,
            "Online" => _Online,
            "LastOnline" => _LastOnline,
            "OnlineTime" => _OnlineTime,
            "Traffic" => _Traffic,
            "Logins" => _Logins,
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
                case "Mac": _Mac = Convert.ToString(value); break;
                case "IP": _IP = Convert.ToString(value); break;
                case "HostName": _HostName = Convert.ToString(value); break;
                case "Kind": _Kind = (Rainbow.Entity.DeviceKinds)value.ToInt(); break;
                case "Vendor": _Vendor = Convert.ToString(value); break;
                case "Icon": _Icon = Convert.ToString(value); break;
                case "Owner": _Owner = Convert.ToString(value); break;
                case "GroupID": _GroupID = value.ToInt(); break;
                case "Online": _Online = value.ToBoolean(); break;
                case "LastOnline": _LastOnline = value.ToDateTime(); break;
                case "OnlineTime": _OnlineTime = value.ToInt(); break;
                case "Traffic": _Traffic = value.ToLong(); break;
                case "Logins": _Logins = value.ToInt(); break;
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
    /// <summary>分组</summary>
    [XmlIgnore, IgnoreDataMember, ScriptIgnore]
    public DeviceGroup? Group => Extends.Get(nameof(Group), k => DeviceGroup.FindByID(GroupID));

    /// <summary>分组</summary>
    [Map(nameof(GroupID), typeof(DeviceGroup), "ID")]
    public String? GroupName => Group?.Name;

    #endregion

    #region 扩展查询
    /// <summary>根据编号查找</summary>
    /// <param name="id">编号</param>
    /// <returns>实体对象</returns>
    public static Device? FindByID(Int32 id)
    {
        if (id < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.ID == id);

        // 单对象缓存
        return Meta.SingleCache[id];

        //return Find(_.ID == id);
    }

    /// <summary>根据MAC地址查找</summary>
    /// <param name="mac">MAC地址</param>
    /// <returns>实体对象</returns>
    public static Device? FindByMac(String? mac)
    {
        if (mac == null) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Mac.EqualIgnoreCase(mac));

        // 单对象缓存
        return Meta.SingleCache.GetItemWithSlaveKey(mac) as Device;

        //return Find(_.Mac == mac);
    }

    /// <summary>根据所属人查找</summary>
    /// <param name="owner">所属人</param>
    /// <returns>实体列表</returns>
    public static IList<Device> FindAllByOwner(String? owner)
    {
        if (owner == null) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.Owner.EqualIgnoreCase(owner));

        return FindAll(_.Owner == owner);
    }

    /// <summary>根据分组查找</summary>
    /// <param name="groupId">分组</param>
    /// <returns>实体列表</returns>
    public static IList<Device> FindAllByGroupID(Int32 groupId)
    {
        if (groupId < 0) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.GroupID == groupId);

        return FindAll(_.GroupID == groupId);
    }

    /// <summary>根据设备种类查找</summary>
    /// <param name="kind">设备种类</param>
    /// <returns>实体列表</returns>
    public static IList<Device> FindAllByKind(Rainbow.Entity.DeviceKinds kind)
    {
        if (kind < 0) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.Kind == kind);

        return FindAll(_.Kind == kind);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="kind">设备种类。0未知/1手机/2电脑/3平板/4电视/5IoT/6其它</param>
    /// <param name="owner">所属人。设备归属的用户姓名，一人可有多台终端</param>
    /// <param name="groupId">分组。关联DeviceGroup</param>
    /// <param name="online">在线</param>
    /// <param name="enable">启用。拉黑时禁用</param>
    /// <param name="updateTime">更新时间</param>
    /// <param name="start">最后在线开始</param>
    /// <param name="end">最后在线结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<Device> Search(Rainbow.Entity.DeviceKinds kind, String? owner, Int32 groupId, Boolean? online, Boolean? enable, DateTime updateTime, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (kind >= 0) exp &= _.Kind == kind;
        if (!owner.IsNullOrEmpty()) exp &= _.Owner == owner;
        if (groupId >= 0) exp &= _.GroupID == groupId;
        if (online != null) exp &= _.Online == online;
        if (enable != null) exp &= _.Enable == enable;
        exp &= _.LastOnline.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得终端设备字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field ID = FindByName("ID");

        /// <summary>名称。用户自定义的设备名，如'小明的手机'</summary>
        public static readonly Field Name = FindByName("Name");

        /// <summary>MAC地址。格式 AA:BB:CC:DD:EE:FF</summary>
        public static readonly Field Mac = FindByName("Mac");

        /// <summary>IP地址。IPv4/IPv6</summary>
        public static readonly Field IP = FindByName("IP");

        /// <summary>主机名。DHCP上报的主机名</summary>
        public static readonly Field HostName = FindByName("HostName");

        /// <summary>设备种类。0未知/1手机/2电脑/3平板/4电视/5IoT/6其它</summary>
        public static readonly Field Kind = FindByName("Kind");

        /// <summary>厂商。通过MAC前缀识别的设备厂商</summary>
        public static readonly Field Vendor = FindByName("Vendor");

        /// <summary>图标。CSS类名或图标URL，如'fa-mobile'</summary>
        public static readonly Field Icon = FindByName("Icon");

        /// <summary>所属人。设备归属的用户姓名，一人可有多台终端</summary>
        public static readonly Field Owner = FindByName("Owner");

        /// <summary>分组。关联DeviceGroup</summary>
        public static readonly Field GroupID = FindByName("GroupID");

        /// <summary>在线</summary>
        public static readonly Field Online = FindByName("Online");

        /// <summary>最后在线</summary>
        public static readonly Field LastOnline = FindByName("LastOnline");

        /// <summary>在线时间。今日在线秒数</summary>
        public static readonly Field OnlineTime = FindByName("OnlineTime");

        /// <summary>流量。今日流量（字节）</summary>
        public static readonly Field Traffic = FindByName("Traffic");

        /// <summary>上线次数。累计上线次数</summary>
        public static readonly Field Logins = FindByName("Logins");

        /// <summary>启用。拉黑时禁用</summary>
        public static readonly Field Enable = FindByName("Enable");

        /// <summary>创建用户</summary>
        public static readonly Field CreateUserID = FindByName("CreateUserID");

        /// <summary>创建地址</summary>
        public static readonly Field CreateIP = FindByName("CreateIP");

        /// <summary>创建时间。首次发现在线</summary>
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
        public const String ID = "ID";

        /// <summary>名称。用户自定义的设备名，如'小明的手机'</summary>
        public const String Name = "Name";

        /// <summary>MAC地址。格式 AA:BB:CC:DD:EE:FF</summary>
        public const String Mac = "Mac";

        /// <summary>IP地址。IPv4/IPv6</summary>
        public const String IP = "IP";

        /// <summary>主机名。DHCP上报的主机名</summary>
        public const String HostName = "HostName";

        /// <summary>设备种类。0未知/1手机/2电脑/3平板/4电视/5IoT/6其它</summary>
        public const String Kind = "Kind";

        /// <summary>厂商。通过MAC前缀识别的设备厂商</summary>
        public const String Vendor = "Vendor";

        /// <summary>图标。CSS类名或图标URL，如'fa-mobile'</summary>
        public const String Icon = "Icon";

        /// <summary>所属人。设备归属的用户姓名，一人可有多台终端</summary>
        public const String Owner = "Owner";

        /// <summary>分组。关联DeviceGroup</summary>
        public const String GroupID = "GroupID";

        /// <summary>在线</summary>
        public const String Online = "Online";

        /// <summary>最后在线</summary>
        public const String LastOnline = "LastOnline";

        /// <summary>在线时间。今日在线秒数</summary>
        public const String OnlineTime = "OnlineTime";

        /// <summary>流量。今日流量（字节）</summary>
        public const String Traffic = "Traffic";

        /// <summary>上线次数。累计上线次数</summary>
        public const String Logins = "Logins";

        /// <summary>启用。拉黑时禁用</summary>
        public const String Enable = "Enable";

        /// <summary>创建用户</summary>
        public const String CreateUserID = "CreateUserID";

        /// <summary>创建地址</summary>
        public const String CreateIP = "CreateIP";

        /// <summary>创建时间。首次发现在线</summary>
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
