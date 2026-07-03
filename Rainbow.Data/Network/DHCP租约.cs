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

/// <summary>DHCP租约。设备DHCP租约持久化记录</summary>
[Serializable]
[DataObject]
[Description("DHCP租约。设备DHCP租约持久化记录")]
[BindIndex("IX_DhcpLease_Mac_IP", false, "Mac,IP")]
[BindIndex("IX_DhcpLease_MAC", false, "MAC")]
[BindIndex("IX_DhcpLease_ExpiryTime_IsOnline", false, "ExpiryTime,IsOnline")]
[BindIndex("IX_DhcpLease_UpdateTime", false, "UpdateTime")]
[BindTable("DhcpLease", Description = "DHCP租约。设备DHCP租约持久化记录", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class DhcpLease
{
    #region 属性
    private Int64 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, false, false, 0)]
    [BindColumn("Id", "编号", "", DataScale = "time")]
    public Int64 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _Mac;
    /// <summary>MAC地址</summary>
    [DisplayName("MAC地址")]
    [Description("MAC地址")]
    [DataObjectField(false, false, true, 17)]
    [BindColumn("Mac", "MAC地址", "", Master = true)]
    public String? Mac { get => _Mac; set { if (OnPropertyChanging("Mac", value)) { _Mac = value; OnPropertyChanged("Mac"); } } }

    private String? _IP;
    /// <summary>IP地址</summary>
    [DisplayName("IP地址")]
    [Description("IP地址")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("IP", "IP地址", "")]
    public String? IP { get => _IP; set { if (OnPropertyChanging("IP", value)) { _IP = value; OnPropertyChanged("IP"); } } }

    private String? _HostName;
    /// <summary>主机名</summary>
    [DisplayName("主机名")]
    [Description("主机名")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("HostName", "主机名", "")]
    public String? HostName { get => _HostName; set { if (OnPropertyChanging("HostName", value)) { _HostName = value; OnPropertyChanged("HostName"); } } }

    private Int32 _DeviceId;
    /// <summary>关联设备</summary>
    [DisplayName("关联设备")]
    [Description("关联设备")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("DeviceId", "关联设备", "")]
    public Int32 DeviceId { get => _DeviceId; set { if (OnPropertyChanging("DeviceId", value)) { _DeviceId = value; OnPropertyChanged("DeviceId"); } } }

    private String? _Interface;
    /// <summary>接口。DHCP请求接口</summary>
    [DisplayName("接口")]
    [Description("接口。DHCP请求接口")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("Interface", "接口。DHCP请求接口", "")]
    public String? Interface { get => _Interface; set { if (OnPropertyChanging("Interface", value)) { _Interface = value; OnPropertyChanged("Interface"); } } }

    private DateTime _ExpiryTime;
    /// <summary>到期时间</summary>
    [DisplayName("到期时间")]
    [Description("到期时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("ExpiryTime", "到期时间", "")]
    public DateTime ExpiryTime { get => _ExpiryTime; set { if (OnPropertyChanging("ExpiryTime", value)) { _ExpiryTime = value; OnPropertyChanged("ExpiryTime"); } } }

    private Boolean _IsOnline;
    /// <summary>是否在线</summary>
    [DisplayName("是否在线")]
    [Description("是否在线")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("IsOnline", "是否在线", "")]
    public Boolean IsOnline { get => _IsOnline; set { if (OnPropertyChanging("IsOnline", value)) { _IsOnline = value; OnPropertyChanged("IsOnline"); } } }

    private Int32 _LeaseType;
    /// <summary>租约类型。0动态/1静态</summary>
    [DisplayName("租约类型")]
    [Description("租约类型。0动态/1静态")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("LeaseType", "租约类型。0动态/1静态", "")]
    public Int32 LeaseType { get => _LeaseType; set { if (OnPropertyChanging("LeaseType", value)) { _LeaseType = value; OnPropertyChanged("LeaseType"); } } }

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
            "Mac" => _Mac,
            "IP" => _IP,
            "HostName" => _HostName,
            "DeviceId" => _DeviceId,
            "Interface" => _Interface,
            "ExpiryTime" => _ExpiryTime,
            "IsOnline" => _IsOnline,
            "LeaseType" => _LeaseType,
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
                case "Id": _Id = value.ToLong(); break;
                case "Mac": _Mac = Convert.ToString(value); break;
                case "IP": _IP = Convert.ToString(value); break;
                case "HostName": _HostName = Convert.ToString(value); break;
                case "DeviceId": _DeviceId = value.ToInt(); break;
                case "Interface": _Interface = Convert.ToString(value); break;
                case "ExpiryTime": _ExpiryTime = value.ToDateTime(); break;
                case "IsOnline": _IsOnline = value.ToBoolean(); break;
                case "LeaseType": _LeaseType = value.ToInt(); break;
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
    /// <summary>关联设备</summary>
    [XmlIgnore, IgnoreDataMember, ScriptIgnore]
    public Device? Device => Extends.Get(nameof(Device), k => Device.FindById(DeviceId));

    /// <summary>关联设备</summary>
    [Map(nameof(DeviceId), typeof(Device), "Id")]
    public String? DeviceName => Device?.Name;

    #endregion

    #region 扩展查询
    /// <summary>根据编号查找</summary>
    /// <param name="id">编号</param>
    /// <returns>实体对象</returns>
    public static DhcpLease? FindById(Int64 id)
    {
        if (id < 0) return null;

        return Find(_.Id == id);
    }

    /// <summary>根据MAC地址、IP地址查找</summary>
    /// <param name="mac">MAC地址</param>
    /// <param name="ip">IP地址</param>
    /// <returns>实体列表</returns>
    public static IList<DhcpLease> FindAllByMacAndIP(String? mac, String? ip)
    {
        if (mac == null) return [];
        if (ip == null) return [];

        return FindAll(_.Mac == mac & _.IP == ip);
    }

    /// <summary>根据MAC地址查找</summary>
    /// <param name="mac">MAC地址</param>
    /// <returns>实体列表</returns>
    public static IList<DhcpLease> FindAllByMac(String? mac)
    {
        if (mac == null) return [];

        return FindAll(_.Mac == mac);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="ip">IP地址</param>
    /// <param name="expiryTime">到期时间</param>
    /// <param name="isOnline">是否在线</param>
    /// <param name="updateTime">更新时间</param>
    /// <param name="deviceId">关联设备</param>
    /// <param name="start">编号开始</param>
    /// <param name="end">编号结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<DhcpLease> Search(String? ip, DateTime expiryTime, Boolean? isOnline, DateTime updateTime, Int32 deviceId, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (!ip.IsNullOrEmpty()) exp &= _.IP == ip;
        if (isOnline != null) exp &= _.IsOnline == isOnline;
        if (deviceId >= 0) exp &= _.DeviceId == deviceId;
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
    /// <summary>取得DHCP租约字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>MAC地址</summary>
        public static readonly Field Mac = FindByName("Mac");

        /// <summary>IP地址</summary>
        public static readonly Field IP = FindByName("IP");

        /// <summary>主机名</summary>
        public static readonly Field HostName = FindByName("HostName");

        /// <summary>关联设备</summary>
        public static readonly Field DeviceId = FindByName("DeviceId");

        /// <summary>接口。DHCP请求接口</summary>
        public static readonly Field Interface = FindByName("Interface");

        /// <summary>到期时间</summary>
        public static readonly Field ExpiryTime = FindByName("ExpiryTime");

        /// <summary>是否在线</summary>
        public static readonly Field IsOnline = FindByName("IsOnline");

        /// <summary>租约类型。0动态/1静态</summary>
        public static readonly Field LeaseType = FindByName("LeaseType");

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

    /// <summary>取得DHCP租约字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>MAC地址</summary>
        public const String Mac = "Mac";

        /// <summary>IP地址</summary>
        public const String IP = "IP";

        /// <summary>主机名</summary>
        public const String HostName = "HostName";

        /// <summary>关联设备</summary>
        public const String DeviceId = "DeviceId";

        /// <summary>接口。DHCP请求接口</summary>
        public const String Interface = "Interface";

        /// <summary>到期时间</summary>
        public const String ExpiryTime = "ExpiryTime";

        /// <summary>是否在线</summary>
        public const String IsOnline = "IsOnline";

        /// <summary>租约类型。0动态/1静态</summary>
        public const String LeaseType = "LeaseType";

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
