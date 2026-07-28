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
[BindIndex("IX_Device_MemberId", false, "MemberId")]
[BindIndex("IX_Device_GroupId", false, "GroupId")]
[BindIndex("IX_Device_Kind", false, "Kind")]
[BindIndex("IX_Device_UpdateTime", false, "UpdateTime")]
[BindTable("Device", Description = "终端设备。记录所有DHCP设备，含在线和历史，支持分组和策略", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class Device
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

    private Int64 _IP2Int;
    /// <summary>IP整数。IP地址转为整数值，仅用于排序</summary>
    [DisplayName("IP整数")]
    [Description("IP整数。IP地址转为整数值，仅用于排序")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("IP2Int", "IP整数。IP地址转为整数值，仅用于排序", "", ShowIn = "None", DefaultValue = "0")]
    public Int64 IP2Int { get => _IP2Int; set { if (OnPropertyChanging("IP2Int", value)) { _IP2Int = value; OnPropertyChanged("IP2Int"); } } }

    private String? _HostName;
    /// <summary>主机名。DHCP上报的主机名</summary>
    [DisplayName("主机名")]
    [Description("主机名。DHCP上报的主机名")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("HostName", "主机名。DHCP上报的主机名", "")]
    public String? HostName { get => _HostName; set { if (OnPropertyChanging("HostName", value)) { _HostName = value; OnPropertyChanged("HostName"); } } }

    private Rainbow.Entity.Models.DeviceKinds _Kind;
    /// <summary>设备种类。0未知/1手机/2电脑/3平板/4电视/5IoT/6其它</summary>
    [DisplayName("设备种类")]
    [Description("设备种类。0未知/1手机/2电脑/3平板/4电视/5IoT/6其它")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Kind", "设备种类。0未知/1手机/2电脑/3平板/4电视/5IoT/6其它", "")]
    public Rainbow.Entity.Models.DeviceKinds Kind { get => _Kind; set { if (OnPropertyChanging("Kind", value)) { _Kind = value; OnPropertyChanged("Kind"); } } }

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

    private Int32 _MemberId;
    /// <summary>所属用户。关联用户档案表，一人可有多台终端</summary>
    [DisplayName("所属用户")]
    [Description("所属用户。关联用户档案表，一人可有多台终端")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("MemberId", "所属用户。关联用户档案表，一人可有多台终端", "")]
    public Int32 MemberId { get => _MemberId; set { if (OnPropertyChanging("MemberId", value)) { _MemberId = value; OnPropertyChanged("MemberId"); } } }

    private Int32 _GroupId;
    /// <summary>分组。关联DeviceGroup</summary>
    [DisplayName("分组")]
    [Description("分组。关联DeviceGroup")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("GroupId", "分组。关联DeviceGroup", "")]
    public Int32 GroupId { get => _GroupId; set { if (OnPropertyChanging("GroupId", value)) { _GroupId = value; OnPropertyChanged("GroupId"); } } }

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
    [BindColumn("OnlineTime", "在线时间。今日在线秒数", "", ItemType = "TimeSpan")]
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
    /// <summary>创建时间。首次发现在线</summary>
    [Category("扩展")]
    [DisplayName("创建时间")]
    [Description("创建时间。首次发现在线")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("CreateTime", "创建时间。首次发现在线", "")]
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

    private Boolean _StaticIP;
    /// <summary>静态IP。勾选后锁定IP，自动同步DHCP绑定</summary>
    [DisplayName("静态IP")]
    [Description("静态IP。勾选后锁定IP，自动同步DHCP绑定")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("StaticIP", "静态IP。勾选后锁定IP，自动同步DHCP绑定", "")]
    public Boolean StaticIP { get => _StaticIP; set { if (OnPropertyChanging("StaticIP", value)) { _StaticIP = value; OnPropertyChanged("StaticIP"); } } }

    private Int32 _DailyQuotaMinutes;
    /// <summary>每日上网配额。分钟数，0=不限制</summary>
    [DisplayName("每日上网配额")]
    [Description("每日上网配额。分钟数，0=不限制")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("DailyQuotaMinutes", "每日上网配额。分钟数，0=不限制", "", DefaultValue = "0")]
    public Int32 DailyQuotaMinutes { get => _DailyQuotaMinutes; set { if (OnPropertyChanging("DailyQuotaMinutes", value)) { _DailyQuotaMinutes = value; OnPropertyChanged("DailyQuotaMinutes"); } } }

    private DateTime _QuotaResetTime;
    /// <summary>配额重置时间。最后重置每日配额的日期</summary>
    [DisplayName("配额重置时间")]
    [Description("配额重置时间。最后重置每日配额的日期")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("QuotaResetTime", "配额重置时间。最后重置每日配额的日期", "")]
    public DateTime QuotaResetTime { get => _QuotaResetTime; set { if (OnPropertyChanging("QuotaResetTime", value)) { _QuotaResetTime = value; OnPropertyChanged("QuotaResetTime"); } } }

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
            "Mac" => _Mac,
            "IP" => _IP,
            "IP2Int" => _IP2Int,
            "HostName" => _HostName,
            "Kind" => _Kind,
            "Vendor" => _Vendor,
            "Icon" => _Icon,
            "MemberId" => _MemberId,
            "GroupId" => _GroupId,
            "Online" => _Online,
            "LastOnline" => _LastOnline,
            "OnlineTime" => _OnlineTime,
            "Traffic" => _Traffic,
            "Logins" => _Logins,
            "Enable" => _Enable,
            "CreateUserId" => _CreateUserId,
            "CreateIp" => _CreateIp,
            "CreateTime" => _CreateTime,
            "UpdateUserId" => _UpdateUserId,
            "UpdateIp" => _UpdateIp,
            "UpdateTime" => _UpdateTime,
            "StaticIP" => _StaticIP,
            "DailyQuotaMinutes" => _DailyQuotaMinutes,
            "QuotaResetTime" => _QuotaResetTime,
            "Remark" => _Remark,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToInt(); break;
                case "Name": _Name = Convert.ToString(value); break;
                case "Mac": _Mac = Convert.ToString(value); break;
                case "IP": _IP = Convert.ToString(value); break;
                case "IP2Int": _IP2Int = value.ToLong(); break;
                case "HostName": _HostName = Convert.ToString(value); break;
                case "Kind": _Kind = (Rainbow.Entity.Models.DeviceKinds)value.ToInt(); break;
                case "Vendor": _Vendor = Convert.ToString(value); break;
                case "Icon": _Icon = Convert.ToString(value); break;
                case "MemberId": _MemberId = value.ToInt(); break;
                case "GroupId": _GroupId = value.ToInt(); break;
                case "Online": _Online = value.ToBoolean(); break;
                case "LastOnline": _LastOnline = value.ToDateTime(); break;
                case "OnlineTime": _OnlineTime = value.ToInt(); break;
                case "Traffic": _Traffic = value.ToLong(); break;
                case "Logins": _Logins = value.ToInt(); break;
                case "Enable": _Enable = value.ToBoolean(); break;
                case "CreateUserId": _CreateUserId = value.ToInt(); break;
                case "CreateIp": _CreateIp = Convert.ToString(value); break;
                case "CreateTime": _CreateTime = value.ToDateTime(); break;
                case "UpdateUserId": _UpdateUserId = value.ToInt(); break;
                case "UpdateIp": _UpdateIp = Convert.ToString(value); break;
                case "UpdateTime": _UpdateTime = value.ToDateTime(); break;
                case "StaticIP": _StaticIP = value.ToBoolean(); break;
                case "DailyQuotaMinutes": _DailyQuotaMinutes = value.ToInt(); break;
                case "QuotaResetTime": _QuotaResetTime = value.ToDateTime(); break;
                case "Remark": _Remark = Convert.ToString(value); break;
                default: base[name] = value; break;
            }
        }
    }
    #endregion

    #region 关联映射
    /// <summary>所属用户</summary>
    [XmlIgnore, IgnoreDataMember, ScriptIgnore]
    public Member? Member => Extends.Get(nameof(Member), k => Member.FindById(MemberId));

    /// <summary>所属用户</summary>
    [Map(nameof(MemberId), typeof(Member), "Id")]
    public String? MemberName => Member?.Name;

    /// <summary>分组</summary>
    [XmlIgnore, IgnoreDataMember, ScriptIgnore]
    public DeviceGroup? Group => Extends.Get(nameof(Group), k => DeviceGroup.FindById(GroupId));

    /// <summary>分组</summary>
    [Map(nameof(GroupId), typeof(DeviceGroup), "Id")]
    public String? GroupName => Group?.Name;

    #endregion

    #region 扩展查询
    /// <summary>根据编号查找</summary>
    /// <param name="id">编号</param>
    /// <returns>实体对象</returns>
    public static Device? FindById(Int32 id)
    {
        if (id < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Id == id);

        // 单对象缓存
        return Meta.SingleCache[id];

        //return Find(_.Id == id);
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

    /// <summary>根据所属用户查找</summary>
    /// <param name="memberId">所属用户</param>
    /// <returns>实体列表</returns>
    public static IList<Device> FindAllByMemberId(Int32 memberId)
    {
        if (memberId < 0) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.MemberId == memberId);

        return FindAll(_.MemberId == memberId);
    }

    /// <summary>根据分组查找</summary>
    /// <param name="groupId">分组</param>
    /// <returns>实体列表</returns>
    public static IList<Device> FindAllByGroupId(Int32 groupId)
    {
        if (groupId < 0) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.GroupId == groupId);

        return FindAll(_.GroupId == groupId);
    }

    /// <summary>根据设备种类查找</summary>
    /// <param name="kind">设备种类</param>
    /// <returns>实体列表</returns>
    public static IList<Device> FindAllByKind(Rainbow.Entity.Models.DeviceKinds kind)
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
    /// <param name="memberId">所属用户。关联用户档案表，一人可有多台终端</param>
    /// <param name="groupId">分组。关联DeviceGroup</param>
    /// <param name="online">在线</param>
    /// <param name="enable">启用。拉黑时禁用</param>
    /// <param name="updateTime">更新时间</param>
    /// <param name="staticIP">静态IP。勾选后锁定IP，自动同步DHCP绑定</param>
    /// <param name="start">最后在线开始</param>
    /// <param name="end">最后在线结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<Device> Search(Rainbow.Entity.Models.DeviceKinds kind, Int32 memberId, Int32 groupId, Boolean? online, Boolean? enable, DateTime updateTime, Boolean? staticIP, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (kind >= 0) exp &= _.Kind == kind;
        if (memberId >= 0) exp &= _.MemberId == memberId;
        if (groupId >= 0) exp &= _.GroupId == groupId;
        if (online != null) exp &= _.Online == online;
        if (enable != null) exp &= _.Enable == enable;
        if (staticIP != null) exp &= _.StaticIP == staticIP;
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
        public static readonly Field Id = FindByName("Id");

        /// <summary>名称。用户自定义的设备名，如'小明的手机'</summary>
        public static readonly Field Name = FindByName("Name");

        /// <summary>MAC地址。格式 AA:BB:CC:DD:EE:FF</summary>
        public static readonly Field Mac = FindByName("Mac");

        /// <summary>IP地址。IPv4/IPv6</summary>
        public static readonly Field IP = FindByName("IP");

        /// <summary>IP整数。IP地址转为整数值，仅用于排序</summary>
        public static readonly Field IP2Int = FindByName("IP2Int");

        /// <summary>主机名。DHCP上报的主机名</summary>
        public static readonly Field HostName = FindByName("HostName");

        /// <summary>设备种类。0未知/1手机/2电脑/3平板/4电视/5IoT/6其它</summary>
        public static readonly Field Kind = FindByName("Kind");

        /// <summary>厂商。通过MAC前缀识别的设备厂商</summary>
        public static readonly Field Vendor = FindByName("Vendor");

        /// <summary>图标。CSS类名或图标URL，如'fa-mobile'</summary>
        public static readonly Field Icon = FindByName("Icon");

        /// <summary>所属用户。关联用户档案表，一人可有多台终端</summary>
        public static readonly Field MemberId = FindByName("MemberId");

        /// <summary>分组。关联DeviceGroup</summary>
        public static readonly Field GroupId = FindByName("GroupId");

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
        public static readonly Field CreateUserId = FindByName("CreateUserId");

        /// <summary>创建地址</summary>
        public static readonly Field CreateIp = FindByName("CreateIp");

        /// <summary>创建时间。首次发现在线</summary>
        public static readonly Field CreateTime = FindByName("CreateTime");

        /// <summary>更新用户</summary>
        public static readonly Field UpdateUserId = FindByName("UpdateUserId");

        /// <summary>更新地址</summary>
        public static readonly Field UpdateIp = FindByName("UpdateIp");

        /// <summary>更新时间</summary>
        public static readonly Field UpdateTime = FindByName("UpdateTime");

        /// <summary>静态IP。勾选后锁定IP，自动同步DHCP绑定</summary>
        public static readonly Field StaticIP = FindByName("StaticIP");

        /// <summary>每日上网配额。分钟数，0=不限制</summary>
        public static readonly Field DailyQuotaMinutes = FindByName("DailyQuotaMinutes");

        /// <summary>配额重置时间。最后重置每日配额的日期</summary>
        public static readonly Field QuotaResetTime = FindByName("QuotaResetTime");

        /// <summary>备注</summary>
        public static readonly Field Remark = FindByName("Remark");

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }

    /// <summary>取得终端设备字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>名称。用户自定义的设备名，如'小明的手机'</summary>
        public const String Name = "Name";

        /// <summary>MAC地址。格式 AA:BB:CC:DD:EE:FF</summary>
        public const String Mac = "Mac";

        /// <summary>IP地址。IPv4/IPv6</summary>
        public const String IP = "IP";

        /// <summary>IP整数。IP地址转为整数值，仅用于排序</summary>
        public const String IP2Int = "IP2Int";

        /// <summary>主机名。DHCP上报的主机名</summary>
        public const String HostName = "HostName";

        /// <summary>设备种类。0未知/1手机/2电脑/3平板/4电视/5IoT/6其它</summary>
        public const String Kind = "Kind";

        /// <summary>厂商。通过MAC前缀识别的设备厂商</summary>
        public const String Vendor = "Vendor";

        /// <summary>图标。CSS类名或图标URL，如'fa-mobile'</summary>
        public const String Icon = "Icon";

        /// <summary>所属用户。关联用户档案表，一人可有多台终端</summary>
        public const String MemberId = "MemberId";

        /// <summary>分组。关联DeviceGroup</summary>
        public const String GroupId = "GroupId";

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
        public const String CreateUserId = "CreateUserId";

        /// <summary>创建地址</summary>
        public const String CreateIp = "CreateIp";

        /// <summary>创建时间。首次发现在线</summary>
        public const String CreateTime = "CreateTime";

        /// <summary>更新用户</summary>
        public const String UpdateUserId = "UpdateUserId";

        /// <summary>更新地址</summary>
        public const String UpdateIp = "UpdateIp";

        /// <summary>更新时间</summary>
        public const String UpdateTime = "UpdateTime";

        /// <summary>静态IP。勾选后锁定IP，自动同步DHCP绑定</summary>
        public const String StaticIP = "StaticIP";

        /// <summary>每日上网配额。分钟数，0=不限制</summary>
        public const String DailyQuotaMinutes = "DailyQuotaMinutes";

        /// <summary>配额重置时间。最后重置每日配额的日期</summary>
        public const String QuotaResetTime = "QuotaResetTime";

        /// <summary>备注</summary>
        public const String Remark = "Remark";
    }
    #endregion
}
