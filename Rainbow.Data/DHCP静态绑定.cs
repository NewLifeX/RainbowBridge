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
[BindIndex("IU_DhcpBinding_MacAddress", true, "MacAddress")]
[BindIndex("IX_DhcpBinding_IpAddress", false, "IpAddress")]
[BindTable("DhcpBinding", Description = "DHCP静态绑定。MAC绑定指定IP", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class DhcpBinding
{
    #region 属性
    private Int32 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, false, false, 0)]
    [BindColumn("Id", "编号", "")]
    public Int32 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _MacAddress;
    /// <summary>MAC地址</summary>
    [DisplayName("MAC地址")]
    [Description("MAC地址")]
    [DataObjectField(false, false, true, 17)]
    [BindColumn("MacAddress", "MAC地址", "", Master = true)]
    public String? MacAddress { get => _MacAddress; set { if (OnPropertyChanging("MacAddress", value)) { _MacAddress = value; OnPropertyChanged("MacAddress"); } } }

    private String? _IpAddress;
    /// <summary>绑定IP</summary>
    [DisplayName("绑定IP")]
    [Description("绑定IP")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("IpAddress", "绑定IP", "")]
    public String? IpAddress { get => _IpAddress; set { if (OnPropertyChanging("IpAddress", value)) { _IpAddress = value; OnPropertyChanged("IpAddress"); } } }

    private String? _HostName;
    /// <summary>主机名</summary>
    [DisplayName("主机名")]
    [Description("主机名")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("HostName", "主机名", "")]
    public String? HostName { get => _HostName; set { if (OnPropertyChanging("HostName", value)) { _HostName = value; OnPropertyChanged("HostName"); } } }

    private Int64 _DeviceId;
    /// <summary>关联设备Id</summary>
    [DisplayName("关联设备Id")]
    [Description("关联设备Id")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("DeviceId", "关联设备Id", "")]
    public Int64 DeviceId { get => _DeviceId; set { if (OnPropertyChanging("DeviceId", value)) { _DeviceId = value; OnPropertyChanged("DeviceId"); } } }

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
            "DeviceId" => _DeviceId,
            "IsEnabled" => _IsEnabled,
            "Enable" => _Enable,
            "TraceId" => _TraceId,
            "CreateUserID" => _CreateUserID,
            "CreateIP" => _CreateIP,
            "CreateTime" => _CreateTime,
            "Remark" => _Remark,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToInt(); break;
                case "MacAddress": _MacAddress = Convert.ToString(value); break;
                case "IpAddress": _IpAddress = Convert.ToString(value); break;
                case "HostName": _HostName = Convert.ToString(value); break;
                case "DeviceId": _DeviceId = value.ToLong(); break;
                case "IsEnabled": _IsEnabled = value.ToBoolean(); break;
                case "Enable": _Enable = value.ToBoolean(); break;
                case "TraceId": _TraceId = Convert.ToString(value); break;
                case "CreateUserID": _CreateUserID = value.ToInt(); break;
                case "CreateIP": _CreateIP = Convert.ToString(value); break;
                case "CreateTime": _CreateTime = value.ToDateTime(); break;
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
    /// <param name="macAddress">MAC地址</param>
    /// <returns>实体对象</returns>
    public static DhcpBinding? FindByMacAddress(String? macAddress)
    {
        if (macAddress == null) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.MacAddress.EqualIgnoreCase(macAddress));

        // 单对象缓存
        return Meta.SingleCache.GetItemWithSlaveKey(macAddress) as DhcpBinding;

        //return Find(_.MacAddress == macAddress);
    }

    /// <summary>根据绑定IP查找</summary>
    /// <param name="ipAddress">绑定IP</param>
    /// <returns>实体列表</returns>
    public static IList<DhcpBinding> FindAllByIpAddress(String? ipAddress)
    {
        if (ipAddress == null) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.IpAddress.EqualIgnoreCase(ipAddress));

        return FindAll(_.IpAddress == ipAddress);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="ipAddress">绑定IP</param>
    /// <param name="isEnabled">是否启用</param>
    /// <param name="enable">启用</param>
    /// <param name="start">创建时间开始</param>
    /// <param name="end">创建时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<DhcpBinding> Search(String? ipAddress, Boolean? isEnabled, Boolean? enable, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (!ipAddress.IsNullOrEmpty()) exp &= _.IpAddress == ipAddress;
        if (isEnabled != null) exp &= _.IsEnabled == isEnabled;
        if (enable != null) exp &= _.Enable == enable;
        exp &= _.CreateTime.Between(start, end);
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
        public static readonly Field MacAddress = FindByName("MacAddress");

        /// <summary>绑定IP</summary>
        public static readonly Field IpAddress = FindByName("IpAddress");

        /// <summary>主机名</summary>
        public static readonly Field HostName = FindByName("HostName");

        /// <summary>关联设备Id</summary>
        public static readonly Field DeviceId = FindByName("DeviceId");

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
        public const String MacAddress = "MacAddress";

        /// <summary>绑定IP</summary>
        public const String IpAddress = "IpAddress";

        /// <summary>主机名</summary>
        public const String HostName = "HostName";

        /// <summary>关联设备Id</summary>
        public const String DeviceId = "DeviceId";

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

        /// <summary>备注</summary>
        public const String Remark = "Remark";
    }
    #endregion
}
