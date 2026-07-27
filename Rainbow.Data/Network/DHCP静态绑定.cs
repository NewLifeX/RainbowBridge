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

/// <summary>DHCP静态绑定。MAC绑定指定IP</summary>
[Serializable]
[DataObject]
[Description("DHCP静态绑定。MAC绑定指定IP")]
[BindIndex("IU_DhcpBinding_Mac", true, "Mac")]
[BindIndex("IX_DhcpBinding_IP", false, "IP")]
[BindIndex("IX_DhcpBinding_UpdateTime", false, "UpdateTime")]
[BindTable("DhcpBinding", Description = "DHCP静态绑定。MAC绑定指定IP", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class DhcpBinding
{
    #region 属性
    private Int32 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("Id", "编号", "")]
    public Int32 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _Mac;
    /// <summary>MAC地址</summary>
    [DisplayName("MAC地址")]
    [Description("MAC地址")]
    [DataObjectField(false, false, true, 17)]
    [BindColumn("Mac", "MAC地址", "", Master = true)]
    public String? Mac { get => _Mac; set { if (OnPropertyChanging("Mac", value)) { _Mac = value; OnPropertyChanged("Mac"); } } }

    private String? _IP;
    /// <summary>绑定IP</summary>
    [DisplayName("绑定IP")]
    [Description("绑定IP")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("IP", "绑定IP", "")]
    public String? IP { get => _IP; set { if (OnPropertyChanging("IP", value)) { _IP = value; OnPropertyChanged("IP"); } } }

    private String? _HostName;
    /// <summary>主机名</summary>
    [DisplayName("主机名")]
    [Description("主机名")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("HostName", "主机名", "")]
    public String? HostName { get => _HostName; set { if (OnPropertyChanging("HostName", value)) { _HostName = value; OnPropertyChanged("HostName"); } } }

    private Int32 _AuthStatus;
    /// <summary>授权状态。0已授权/1待审核/2已拉黑/3访客</summary>
    [DisplayName("授权状态")]
    [Description("授权状态。0已授权/1待审核/2已拉黑/3访客")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("AuthStatus", "授权状态。0已授权/1待审核/2已拉黑/3访客", "")]
    public Int32 AuthStatus { get => _AuthStatus; set { if (OnPropertyChanging("AuthStatus", value)) { _AuthStatus = value; OnPropertyChanged("AuthStatus"); } } }

    private Int32 _DeviceId;
    /// <summary>关联设备</summary>
    [DisplayName("关联设备")]
    [Description("关联设备")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("DeviceId", "关联设备", "")]
    public Int32 DeviceId { get => _DeviceId; set { if (OnPropertyChanging("DeviceId", value)) { _DeviceId = value; OnPropertyChanged("DeviceId"); } } }

    private Boolean _Enable;
    /// <summary>启用</summary>
    [DisplayName("启用")]
    [Description("启用")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Enable", "启用", "")]
    public Boolean Enable { get => _Enable; set { if (OnPropertyChanging("Enable", value)) { _Enable = value; OnPropertyChanged("Enable"); } } }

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
            "Mac" => _Mac,
            "IP" => _IP,
            "HostName" => _HostName,
            "AuthStatus" => _AuthStatus,
            "DeviceId" => _DeviceId,
            "Enable" => _Enable,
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
                case "Mac": _Mac = Convert.ToString(value); break;
                case "IP": _IP = Convert.ToString(value); break;
                case "HostName": _HostName = Convert.ToString(value); break;
                case "AuthStatus": _AuthStatus = value.ToInt(); break;
                case "DeviceId": _DeviceId = value.ToInt(); break;
                case "Enable": _Enable = value.ToBoolean(); break;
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
    public static DhcpBinding? FindById(Int32 id)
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
    public static DhcpBinding? FindByMac(String? mac)
    {
        if (mac == null) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Mac.EqualIgnoreCase(mac));

        // 单对象缓存
        return Meta.SingleCache.GetItemWithSlaveKey(mac) as DhcpBinding;

        //return Find(_.Mac == mac);
    }

    /// <summary>根据绑定IP查找</summary>
    /// <param name="ip">绑定IP</param>
    /// <returns>实体列表</returns>
    public static IList<DhcpBinding> FindAllByIP(String? ip)
    {
        if (ip == null) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.IP.EqualIgnoreCase(ip));

        return FindAll(_.IP == ip);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="ip">绑定IP</param>
    /// <param name="deviceId">关联设备</param>
    /// <param name="enable">启用</param>
    /// <param name="start">更新时间开始</param>
    /// <param name="end">更新时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<DhcpBinding> Search(String? ip, Int32 deviceId, Boolean? enable, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (!ip.IsNullOrEmpty()) exp &= _.IP == ip;
        if (deviceId >= 0) exp &= _.DeviceId == deviceId;
        if (enable != null) exp &= _.Enable == enable;
        exp &= _.UpdateTime.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得DHCP静态绑定字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>MAC地址</summary>
        public static readonly Field Mac = FindByName("Mac");

        /// <summary>绑定IP</summary>
        public static readonly Field IP = FindByName("IP");

        /// <summary>主机名</summary>
        public static readonly Field HostName = FindByName("HostName");

        /// <summary>授权状态。0已授权/1待审核/2已拉黑/3访客</summary>
        public static readonly Field AuthStatus = FindByName("AuthStatus");

        /// <summary>关联设备</summary>
        public static readonly Field DeviceId = FindByName("DeviceId");

        /// <summary>启用</summary>
        public static readonly Field Enable = FindByName("Enable");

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

    /// <summary>取得DHCP静态绑定字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>MAC地址</summary>
        public const String Mac = "Mac";

        /// <summary>绑定IP</summary>
        public const String IP = "IP";

        /// <summary>主机名</summary>
        public const String HostName = "HostName";

        /// <summary>授权状态。0已授权/1待审核/2已拉黑/3访客</summary>
        public const String AuthStatus = "AuthStatus";

        /// <summary>关联设备</summary>
        public const String DeviceId = "DeviceId";

        /// <summary>启用</summary>
        public const String Enable = "Enable";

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
