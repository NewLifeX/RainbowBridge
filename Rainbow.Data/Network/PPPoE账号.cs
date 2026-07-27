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

/// <summary>PPPoE账号。宽带拨号账号配置</summary>
[Serializable]
[DataObject]
[Description("PPPoE账号。宽带拨号账号配置")]
[BindIndex("IU_PppoeAccount_Interface", true, "Interface")]
[BindIndex("IX_PppoeAccount_UpdateTime", false, "UpdateTime")]
[BindTable("PppoeAccount", Description = "PPPoE账号。宽带拨号账号配置", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class PppoeAccount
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
    /// <summary>名称。宽带账号</summary>
    [DisplayName("名称")]
    [Description("名称。宽带账号")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("Name", "名称。宽带账号", "")]
    public String? Name { get => _Name; set { if (OnPropertyChanging("Name", value)) { _Name = value; OnPropertyChanged("Name"); } } }

    private String? _Password;
    /// <summary>密码</summary>
    [DisplayName("密码")]
    [Description("密码")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("Password", "密码", "")]
    public String? Password { get => _Password; set { if (OnPropertyChanging("Password", value)) { _Password = value; OnPropertyChanged("Password"); } } }

    private String? _Interface;
    /// <summary>网口。物理网口如eth0</summary>
    [DisplayName("网口")]
    [Description("网口。物理网口如eth0")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("Interface", "网口。物理网口如eth0", "", Master = true)]
    public String? Interface { get => _Interface; set { if (OnPropertyChanging("Interface", value)) { _Interface = value; OnPropertyChanged("Interface"); } } }

    private String? _ServiceName;
    /// <summary>服务名。ISP提供，可选</summary>
    [DisplayName("服务名")]
    [Description("服务名。ISP提供，可选")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("ServiceName", "服务名。ISP提供，可选", "")]
    public String? ServiceName { get => _ServiceName; set { if (OnPropertyChanging("ServiceName", value)) { _ServiceName = value; OnPropertyChanged("ServiceName"); } } }

    private Boolean _AutoReconnect;
    /// <summary>自动重拨。断线后自动重连</summary>
    [DisplayName("自动重拨")]
    [Description("自动重拨。断线后自动重连")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("AutoReconnect", "自动重拨。断线后自动重连", "")]
    public Boolean AutoReconnect { get => _AutoReconnect; set { if (OnPropertyChanging("AutoReconnect", value)) { _AutoReconnect = value; OnPropertyChanged("AutoReconnect"); } } }

    private Int32 _ReconnectDelay;
    /// <summary>重拨间隔。秒，默认30</summary>
    [DisplayName("重拨间隔")]
    [Description("重拨间隔。秒，默认30")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("ReconnectDelay", "重拨间隔。秒，默认30", "")]
    public Int32 ReconnectDelay { get => _ReconnectDelay; set { if (OnPropertyChanging("ReconnectDelay", value)) { _ReconnectDelay = value; OnPropertyChanged("ReconnectDelay"); } } }

    private Boolean _Enable;
    /// <summary>启用</summary>
    [DisplayName("启用")]
    [Description("启用")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Enable", "启用", "")]
    public Boolean Enable { get => _Enable; set { if (OnPropertyChanging("Enable", value)) { _Enable = value; OnPropertyChanged("Enable"); } } }

    private Boolean _Connected;
    /// <summary>已连接。当前是否在线</summary>
    [DisplayName("已连接")]
    [Description("已连接。当前是否在线")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Connected", "已连接。当前是否在线", "")]
    public Boolean Connected { get => _Connected; set { if (OnPropertyChanging("Connected", value)) { _Connected = value; OnPropertyChanged("Connected"); } } }

    private String? _PublicIP;
    /// <summary>公网IP。拨号获取的IP地址</summary>
    [DisplayName("公网IP")]
    [Description("公网IP。拨号获取的IP地址")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("PublicIP", "公网IP。拨号获取的IP地址", "")]
    public String? PublicIP { get => _PublicIP; set { if (OnPropertyChanging("PublicIP", value)) { _PublicIP = value; OnPropertyChanged("PublicIP"); } } }

    private DateTime _ConnectTime;
    /// <summary>连接时间。本次拨号连接时间</summary>
    [DisplayName("连接时间")]
    [Description("连接时间。本次拨号连接时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("ConnectTime", "连接时间。本次拨号连接时间", "")]
    public DateTime ConnectTime { get => _ConnectTime; set { if (OnPropertyChanging("ConnectTime", value)) { _ConnectTime = value; OnPropertyChanged("ConnectTime"); } } }

    private Int64 _Uptime;
    /// <summary>在线时长。秒</summary>
    [DisplayName("在线时长")]
    [Description("在线时长。秒")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Uptime", "在线时长。秒", "")]
    public Int64 Uptime { get => _Uptime; set { if (OnPropertyChanging("Uptime", value)) { _Uptime = value; OnPropertyChanged("Uptime"); } } }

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
            "Name" => _Name,
            "Password" => _Password,
            "Interface" => _Interface,
            "ServiceName" => _ServiceName,
            "AutoReconnect" => _AutoReconnect,
            "ReconnectDelay" => _ReconnectDelay,
            "Enable" => _Enable,
            "Connected" => _Connected,
            "PublicIP" => _PublicIP,
            "ConnectTime" => _ConnectTime,
            "Uptime" => _Uptime,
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
                case "Name": _Name = Convert.ToString(value); break;
                case "Password": _Password = Convert.ToString(value); break;
                case "Interface": _Interface = Convert.ToString(value); break;
                case "ServiceName": _ServiceName = Convert.ToString(value); break;
                case "AutoReconnect": _AutoReconnect = value.ToBoolean(); break;
                case "ReconnectDelay": _ReconnectDelay = value.ToInt(); break;
                case "Enable": _Enable = value.ToBoolean(); break;
                case "Connected": _Connected = value.ToBoolean(); break;
                case "PublicIP": _PublicIP = Convert.ToString(value); break;
                case "ConnectTime": _ConnectTime = value.ToDateTime(); break;
                case "Uptime": _Uptime = value.ToLong(); break;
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
    #endregion

    #region 扩展查询
    /// <summary>根据编号查找</summary>
    /// <param name="id">编号</param>
    /// <returns>实体对象</returns>
    public static PppoeAccount? FindById(Int32 id)
    {
        if (id < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Id == id);

        // 单对象缓存
        return Meta.SingleCache[id];

        //return Find(_.Id == id);
    }

    /// <summary>根据网口查找</summary>
    /// <param name="@interface">网口</param>
    /// <returns>实体对象</returns>
    public static PppoeAccount? FindByInterface(String? @interface)
    {
        if (@interface == null) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Interface.EqualIgnoreCase(@interface));

        // 单对象缓存
        return Meta.SingleCache.GetItemWithSlaveKey(@interface) as PppoeAccount;

        //return Find(_.Interface == @interface);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="autoReconnect">自动重拨。断线后自动重连</param>
    /// <param name="connected">已连接。当前是否在线</param>
    /// <param name="enable">启用</param>
    /// <param name="start">更新时间开始</param>
    /// <param name="end">更新时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<PppoeAccount> Search(Boolean? autoReconnect, Boolean? connected, Boolean? enable, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (autoReconnect != null) exp &= _.AutoReconnect == autoReconnect;
        if (connected != null) exp &= _.Connected == connected;
        if (enable != null) exp &= _.Enable == enable;
        exp &= _.UpdateTime.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得PPPoE账号字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>名称。宽带账号</summary>
        public static readonly Field Name = FindByName("Name");

        /// <summary>密码</summary>
        public static readonly Field Password = FindByName("Password");

        /// <summary>网口。物理网口如eth0</summary>
        public static readonly Field Interface = FindByName("Interface");

        /// <summary>服务名。ISP提供，可选</summary>
        public static readonly Field ServiceName = FindByName("ServiceName");

        /// <summary>自动重拨。断线后自动重连</summary>
        public static readonly Field AutoReconnect = FindByName("AutoReconnect");

        /// <summary>重拨间隔。秒，默认30</summary>
        public static readonly Field ReconnectDelay = FindByName("ReconnectDelay");

        /// <summary>启用</summary>
        public static readonly Field Enable = FindByName("Enable");

        /// <summary>已连接。当前是否在线</summary>
        public static readonly Field Connected = FindByName("Connected");

        /// <summary>公网IP。拨号获取的IP地址</summary>
        public static readonly Field PublicIP = FindByName("PublicIP");

        /// <summary>连接时间。本次拨号连接时间</summary>
        public static readonly Field ConnectTime = FindByName("ConnectTime");

        /// <summary>在线时长。秒</summary>
        public static readonly Field Uptime = FindByName("Uptime");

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

    /// <summary>取得PPPoE账号字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>名称。宽带账号</summary>
        public const String Name = "Name";

        /// <summary>密码</summary>
        public const String Password = "Password";

        /// <summary>网口。物理网口如eth0</summary>
        public const String Interface = "Interface";

        /// <summary>服务名。ISP提供，可选</summary>
        public const String ServiceName = "ServiceName";

        /// <summary>自动重拨。断线后自动重连</summary>
        public const String AutoReconnect = "AutoReconnect";

        /// <summary>重拨间隔。秒，默认30</summary>
        public const String ReconnectDelay = "ReconnectDelay";

        /// <summary>启用</summary>
        public const String Enable = "Enable";

        /// <summary>已连接。当前是否在线</summary>
        public const String Connected = "Connected";

        /// <summary>公网IP。拨号获取的IP地址</summary>
        public const String PublicIP = "PublicIP";

        /// <summary>连接时间。本次拨号连接时间</summary>
        public const String ConnectTime = "ConnectTime";

        /// <summary>在线时长。秒</summary>
        public const String Uptime = "Uptime";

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
