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

/// <summary>网络日志。记录所有Shell命令执行和关键操作</summary>
[Serializable]
[DataObject]
[Description("网络日志。记录所有Shell命令执行和关键操作")]
[BindIndex("IX_NetworkLog_Action_CreateTime", false, "Action,CreateTime")]
[BindIndex("IX_NetworkLog_Success_CreateTime", false, "Success,CreateTime")]
[BindTable("NetworkLog", Description = "网络日志。记录所有Shell命令执行和关键操作", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class NetworkLog
{
    #region 属性
    private Int64 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, false, false, 0)]
    [BindColumn("Id", "编号", "", DataScale = "time")]
    public Int64 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _Action;
    /// <summary>操作类型。如 PppoeConnect/FirewallAdd/DeviceBlock</summary>
    [DisplayName("操作类型")]
    [Description("操作类型。如 PppoeConnect/FirewallAdd/DeviceBlock")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("Action", "操作类型。如 PppoeConnect/FirewallAdd/DeviceBlock", "")]
    public String? Action { get => _Action; set { if (OnPropertyChanging("Action", value)) { _Action = value; OnPropertyChanged("Action"); } } }

    private String? _Command;
    /// <summary>执行的命令</summary>
    [DisplayName("执行的命令")]
    [Description("执行的命令")]
    [DataObjectField(false, false, true, 200)]
    [BindColumn("Command", "执行的命令", "")]
    public String? Command { get => _Command; set { if (OnPropertyChanging("Command", value)) { _Command = value; OnPropertyChanged("Command"); } } }

    private String? _Arguments;
    /// <summary>命令参数</summary>
    [DisplayName("命令参数")]
    [Description("命令参数")]
    [DataObjectField(false, false, true, 1000)]
    [BindColumn("Arguments", "命令参数", "")]
    public String? Arguments { get => _Arguments; set { if (OnPropertyChanging("Arguments", value)) { _Arguments = value; OnPropertyChanged("Arguments"); } } }

    private Int32 _ExitCode;
    /// <summary>退出码。0成功</summary>
    [DisplayName("退出码")]
    [Description("退出码。0成功")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("ExitCode", "退出码。0成功", "")]
    public Int32 ExitCode { get => _ExitCode; set { if (OnPropertyChanging("ExitCode", value)) { _ExitCode = value; OnPropertyChanged("ExitCode"); } } }

    private String? _Stdout;
    /// <summary>标准输出</summary>
    [DisplayName("标准输出")]
    [Description("标准输出")]
    [DataObjectField(false, false, true, -1)]
    [BindColumn("Stdout", "标准输出", "")]
    public String? Stdout { get => _Stdout; set { if (OnPropertyChanging("Stdout", value)) { _Stdout = value; OnPropertyChanged("Stdout"); } } }

    private String? _Stderr;
    /// <summary>标准错误</summary>
    [DisplayName("标准错误")]
    [Description("标准错误")]
    [DataObjectField(false, false, true, -1)]
    [BindColumn("Stderr", "标准错误", "")]
    public String? Stderr { get => _Stderr; set { if (OnPropertyChanging("Stderr", value)) { _Stderr = value; OnPropertyChanged("Stderr"); } } }

    private Int32 _ElapsedMs;
    /// <summary>耗时（毫秒）</summary>
    [DisplayName("耗时（毫秒）")]
    [Description("耗时（毫秒）")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("ElapsedMs", "耗时（毫秒）", "")]
    public Int32 ElapsedMs { get => _ElapsedMs; set { if (OnPropertyChanging("ElapsedMs", value)) { _ElapsedMs = value; OnPropertyChanged("ElapsedMs"); } } }

    private Boolean _Success;
    /// <summary>是否成功</summary>
    [DisplayName("是否成功")]
    [Description("是否成功")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Success", "是否成功", "", DefaultValue = "false")]
    public Boolean Success { get => _Success; set { if (OnPropertyChanging("Success", value)) { _Success = value; OnPropertyChanged("Success"); } } }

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
            "Action" => _Action,
            "Command" => _Command,
            "Arguments" => _Arguments,
            "ExitCode" => _ExitCode,
            "Stdout" => _Stdout,
            "Stderr" => _Stderr,
            "ElapsedMs" => _ElapsedMs,
            "Success" => _Success,
            "Enable" => _Enable,
            "TraceId" => _TraceId,
            "CreateUserID" => _CreateUserID,
            "CreateIP" => _CreateIP,
            "CreateTime" => _CreateTime,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToLong(); break;
                case "Action": _Action = Convert.ToString(value); break;
                case "Command": _Command = Convert.ToString(value); break;
                case "Arguments": _Arguments = Convert.ToString(value); break;
                case "ExitCode": _ExitCode = value.ToInt(); break;
                case "Stdout": _Stdout = Convert.ToString(value); break;
                case "Stderr": _Stderr = Convert.ToString(value); break;
                case "ElapsedMs": _ElapsedMs = value.ToInt(); break;
                case "Success": _Success = value.ToBoolean(); break;
                case "Enable": _Enable = value.ToBoolean(); break;
                case "TraceId": _TraceId = Convert.ToString(value); break;
                case "CreateUserID": _CreateUserID = value.ToInt(); break;
                case "CreateIP": _CreateIP = Convert.ToString(value); break;
                case "CreateTime": _CreateTime = value.ToDateTime(); break;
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
    public static NetworkLog? FindById(Int64 id)
    {
        if (id < 0) return null;

        return Find(_.Id == id);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="action">操作类型。如 PppoeConnect/FirewallAdd/DeviceBlock</param>
    /// <param name="success">是否成功</param>
    /// <param name="createTime">创建时间</param>
    /// <param name="enable">启用</param>
    /// <param name="start">编号开始</param>
    /// <param name="end">编号结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<NetworkLog> Search(String? action, Boolean? success, DateTime createTime, Boolean? enable, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (!action.IsNullOrEmpty()) exp &= _.Action == action;
        if (success != null) exp &= _.Success == success;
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
    /// <summary>取得网络日志字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>操作类型。如 PppoeConnect/FirewallAdd/DeviceBlock</summary>
        public static readonly Field Action = FindByName("Action");

        /// <summary>执行的命令</summary>
        public static readonly Field Command = FindByName("Command");

        /// <summary>命令参数</summary>
        public static readonly Field Arguments = FindByName("Arguments");

        /// <summary>退出码。0成功</summary>
        public static readonly Field ExitCode = FindByName("ExitCode");

        /// <summary>标准输出</summary>
        public static readonly Field Stdout = FindByName("Stdout");

        /// <summary>标准错误</summary>
        public static readonly Field Stderr = FindByName("Stderr");

        /// <summary>耗时（毫秒）</summary>
        public static readonly Field ElapsedMs = FindByName("ElapsedMs");

        /// <summary>是否成功</summary>
        public static readonly Field Success = FindByName("Success");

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

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }

    /// <summary>取得网络日志字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>操作类型。如 PppoeConnect/FirewallAdd/DeviceBlock</summary>
        public const String Action = "Action";

        /// <summary>执行的命令</summary>
        public const String Command = "Command";

        /// <summary>命令参数</summary>
        public const String Arguments = "Arguments";

        /// <summary>退出码。0成功</summary>
        public const String ExitCode = "ExitCode";

        /// <summary>标准输出</summary>
        public const String Stdout = "Stdout";

        /// <summary>标准错误</summary>
        public const String Stderr = "Stderr";

        /// <summary>耗时（毫秒）</summary>
        public const String ElapsedMs = "ElapsedMs";

        /// <summary>是否成功</summary>
        public const String Success = "Success";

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
    }
    #endregion
}
