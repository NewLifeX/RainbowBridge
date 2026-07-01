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
[BindIndex("IU_PppoeAccount_InterfaceName", true, "InterfaceName")]
[BindTable("PppoeAccount", Description = "PPPoE账号。宽带拨号账号配置", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class PppoeAccount
{
    #region 属性
    private Int64 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, false, false, 0)]
    [BindColumn("Id", "编号", "", DataScale = "time")]
    public Int64 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _UserName;
    /// <summary>宽带账号</summary>
    [DisplayName("宽带账号")]
    [Description("宽带账号")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("UserName", "宽带账号", "")]
    public String? UserName { get => _UserName; set { if (OnPropertyChanging("UserName", value)) { _UserName = value; OnPropertyChanged("UserName"); } } }

    private String? _Password;
    /// <summary>宽带密码</summary>
    [DisplayName("宽带密码")]
    [Description("宽带密码")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("Password", "宽带密码", "")]
    public String? Password { get => _Password; set { if (OnPropertyChanging("Password", value)) { _Password = value; OnPropertyChanged("Password"); } } }

    private String? _InterfaceName;
    /// <summary>物理网口。如 eth0</summary>
    [DisplayName("物理网口")]
    [Description("物理网口。如 eth0")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("InterfaceName", "物理网口。如 eth0", "", Master = true)]
    public String? InterfaceName { get => _InterfaceName; set { if (OnPropertyChanging("InterfaceName", value)) { _InterfaceName = value; OnPropertyChanged("InterfaceName"); } } }

    private String? _ServiceName;
    /// <summary>服务名。ISP提供的服务名，可选</summary>
    [DisplayName("服务名")]
    [Description("服务名。ISP提供的服务名，可选")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("ServiceName", "服务名。ISP提供的服务名，可选", "")]
    public String? ServiceName { get => _ServiceName; set { if (OnPropertyChanging("ServiceName", value)) { _ServiceName = value; OnPropertyChanged("ServiceName"); } } }

    private Boolean _AutoReconnect;
    /// <summary>自动重拨。断线后自动重连</summary>
    [DisplayName("自动重拨")]
    [Description("自动重拨。断线后自动重连")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("AutoReconnect", "自动重拨。断线后自动重连", "", DefaultValue = "true")]
    public Boolean AutoReconnect { get => _AutoReconnect; set { if (OnPropertyChanging("AutoReconnect", value)) { _AutoReconnect = value; OnPropertyChanged("AutoReconnect"); } } }

    private Int32 _ReconnectDelay;
    /// <summary>重拨间隔（秒）。默认30</summary>
    [DisplayName("重拨间隔（秒）")]
    [Description("重拨间隔（秒）。默认30")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("ReconnectDelay", "重拨间隔（秒）。默认30", "")]
    public Int32 ReconnectDelay { get => _ReconnectDelay; set { if (OnPropertyChanging("ReconnectDelay", value)) { _ReconnectDelay = value; OnPropertyChanged("ReconnectDelay"); } } }

    private Boolean _IsConnected;
    /// <summary>是否已连接</summary>
    [DisplayName("是否已连接")]
    [Description("是否已连接")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("IsConnected", "是否已连接", "", DefaultValue = "false")]
    public Boolean IsConnected { get => _IsConnected; set { if (OnPropertyChanging("IsConnected", value)) { _IsConnected = value; OnPropertyChanged("IsConnected"); } } }

    private String? _PublicIp;
    /// <summary>公网IP。拨号成功后获取的IP</summary>
    [DisplayName("公网IP")]
    [Description("公网IP。拨号成功后获取的IP")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("PublicIp", "公网IP。拨号成功后获取的IP", "")]
    public String? PublicIp { get => _PublicIp; set { if (OnPropertyChanging("PublicIp", value)) { _PublicIp = value; OnPropertyChanged("PublicIp"); } } }

    private DateTime _ConnectedTime;
    /// <summary>最近连接时间</summary>
    [DisplayName("最近连接时间")]
    [Description("最近连接时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("ConnectedTime", "最近连接时间", "")]
    public DateTime ConnectedTime { get => _ConnectedTime; set { if (OnPropertyChanging("ConnectedTime", value)) { _ConnectedTime = value; OnPropertyChanged("ConnectedTime"); } } }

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
            "UserName" => _UserName,
            "Password" => _Password,
            "InterfaceName" => _InterfaceName,
            "ServiceName" => _ServiceName,
            "AutoReconnect" => _AutoReconnect,
            "ReconnectDelay" => _ReconnectDelay,
            "IsConnected" => _IsConnected,
            "PublicIp" => _PublicIp,
            "ConnectedTime" => _ConnectedTime,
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
                case "UserName": _UserName = Convert.ToString(value); break;
                case "Password": _Password = Convert.ToString(value); break;
                case "InterfaceName": _InterfaceName = Convert.ToString(value); break;
                case "ServiceName": _ServiceName = Convert.ToString(value); break;
                case "AutoReconnect": _AutoReconnect = value.ToBoolean(); break;
                case "ReconnectDelay": _ReconnectDelay = value.ToInt(); break;
                case "IsConnected": _IsConnected = value.ToBoolean(); break;
                case "PublicIp": _PublicIp = Convert.ToString(value); break;
                case "ConnectedTime": _ConnectedTime = value.ToDateTime(); break;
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
    public static PppoeAccount? FindById(Int64 id)
    {
        if (id < 0) return null;

        return Find(_.Id == id);
    }

    /// <summary>根据物理网口查找</summary>
    /// <param name="interfaceName">物理网口</param>
    /// <returns>实体对象</returns>
    public static PppoeAccount? FindByInterfaceName(String? interfaceName)
    {
        if (interfaceName == null) return null;

        return Find(_.InterfaceName == interfaceName);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="autoReconnect">自动重拨。断线后自动重连</param>
    /// <param name="isConnected">是否已连接</param>
    /// <param name="enable">启用</param>
    /// <param name="start">编号开始</param>
    /// <param name="end">编号结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<PppoeAccount> Search(Boolean? autoReconnect, Boolean? isConnected, Boolean? enable, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (autoReconnect != null) exp &= _.AutoReconnect == autoReconnect;
        if (isConnected != null) exp &= _.IsConnected == isConnected;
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
    /// <summary>取得PPPoE账号字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>宽带账号</summary>
        public static readonly Field UserName = FindByName("UserName");

        /// <summary>宽带密码</summary>
        public static readonly Field Password = FindByName("Password");

        /// <summary>物理网口。如 eth0</summary>
        public static readonly Field InterfaceName = FindByName("InterfaceName");

        /// <summary>服务名。ISP提供的服务名，可选</summary>
        public static readonly Field ServiceName = FindByName("ServiceName");

        /// <summary>自动重拨。断线后自动重连</summary>
        public static readonly Field AutoReconnect = FindByName("AutoReconnect");

        /// <summary>重拨间隔（秒）。默认30</summary>
        public static readonly Field ReconnectDelay = FindByName("ReconnectDelay");

        /// <summary>是否已连接</summary>
        public static readonly Field IsConnected = FindByName("IsConnected");

        /// <summary>公网IP。拨号成功后获取的IP</summary>
        public static readonly Field PublicIp = FindByName("PublicIp");

        /// <summary>最近连接时间</summary>
        public static readonly Field ConnectedTime = FindByName("ConnectedTime");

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

    /// <summary>取得PPPoE账号字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>宽带账号</summary>
        public const String UserName = "UserName";

        /// <summary>宽带密码</summary>
        public const String Password = "Password";

        /// <summary>物理网口。如 eth0</summary>
        public const String InterfaceName = "InterfaceName";

        /// <summary>服务名。ISP提供的服务名，可选</summary>
        public const String ServiceName = "ServiceName";

        /// <summary>自动重拨。断线后自动重连</summary>
        public const String AutoReconnect = "AutoReconnect";

        /// <summary>重拨间隔（秒）。默认30</summary>
        public const String ReconnectDelay = "ReconnectDelay";

        /// <summary>是否已连接</summary>
        public const String IsConnected = "IsConnected";

        /// <summary>公网IP。拨号成功后获取的IP</summary>
        public const String PublicIp = "PublicIp";

        /// <summary>最近连接时间</summary>
        public const String ConnectedTime = "ConnectedTime";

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
