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

/// <summary>家庭定时断网调度。按 MAC 地址的每日定时断网/恢复配置</summary>
[Serializable]
[DataObject]
[Description("家庭定时断网调度。按 MAC 地址的每日定时断网/恢复配置")]
[BindIndex("IU_FamilySchedule_DeviceMac", true, "DeviceMac")]
[BindIndex("IX_FamilySchedule_Enable", false, "Enable")]
[BindTable("FamilySchedule", Description = "家庭定时断网调度。按 MAC 地址的每日定时断网/恢复配置", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class FamilySchedule
{
    #region 属性
    private Int32 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("Id", "编号", "")]
    public Int32 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String _DeviceMac = null!;
    /// <summary>设备MAC地址。格式 AA:BB:CC:DD:EE:FF</summary>
    [DisplayName("设备MAC地址")]
    [Description("设备MAC地址。格式 AA:BB:CC:DD:EE:FF")]
    [DataObjectField(false, false, false, 17)]
    [BindColumn("DeviceMac", "设备MAC地址。格式 AA:BB:CC:DD:EE:FF", "", Master = true)]
    public String DeviceMac { get => _DeviceMac; set { if (OnPropertyChanging("DeviceMac", value)) { _DeviceMac = value; OnPropertyChanged("DeviceMac"); } } }

    private String _StartTime = null!;
    /// <summary>断网开始时间。HH:mm 格式，如 22:00</summary>
    [DisplayName("断网开始时间")]
    [Description("断网开始时间。HH:mm 格式，如 22:00")]
    [DataObjectField(false, false, false, 5)]
    [BindColumn("StartTime", "断网开始时间。HH:mm 格式，如 22:00", "")]
    public String StartTime { get => _StartTime; set { if (OnPropertyChanging("StartTime", value)) { _StartTime = value; OnPropertyChanged("StartTime"); } } }

    private String _EndTime = null!;
    /// <summary>断网结束时间。HH:mm 格式，如 07:00</summary>
    [DisplayName("断网结束时间")]
    [Description("断网结束时间。HH:mm 格式，如 07:00")]
    [DataObjectField(false, false, false, 5)]
    [BindColumn("EndTime", "断网结束时间。HH:mm 格式，如 07:00", "")]
    public String EndTime { get => _EndTime; set { if (OnPropertyChanging("EndTime", value)) { _EndTime = value; OnPropertyChanged("EndTime"); } } }

    private Int32 _WeekDays;
    /// <summary>星期位标记。周日=1，周一=2，周二=4，周三=8，周四=16，周五=32，周六=64；默认127=每天</summary>
    [DisplayName("星期位标记")]
    [Description("星期位标记。周日=1，周一=2，周二=4，周三=8，周四=16，周五=32，周六=64；默认127=每天")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("WeekDays", "星期位标记。周日=1，周一=2，周二=4，周三=8，周四=16，周五=32，周六=64；默认127=每天", "", DefaultValue = "127")]
    public Int32 WeekDays { get => _WeekDays; set { if (OnPropertyChanging("WeekDays", value)) { _WeekDays = value; OnPropertyChanged("WeekDays"); } } }

    private Boolean _Enable;
    /// <summary>是否启用</summary>
    [DisplayName("是否启用")]
    [Description("是否启用")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Enable", "是否启用", "", DefaultValue = "True")]
    public Boolean Enable { get => _Enable; set { if (OnPropertyChanging("Enable", value)) { _Enable = value; OnPropertyChanged("Enable"); } } }

    private DateTime _CreateTime;
    /// <summary>创建时间</summary>
    [Category("扩展")]
    [DisplayName("创建时间")]
    [Description("创建时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("CreateTime", "创建时间", "")]
    public DateTime CreateTime { get => _CreateTime; set { if (OnPropertyChanging("CreateTime", value)) { _CreateTime = value; OnPropertyChanged("CreateTime"); } } }

    private DateTime _UpdateTime;
    /// <summary>更新时间</summary>
    [Category("扩展")]
    [DisplayName("更新时间")]
    [Description("更新时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("UpdateTime", "更新时间", "")]
    public DateTime UpdateTime { get => _UpdateTime; set { if (OnPropertyChanging("UpdateTime", value)) { _UpdateTime = value; OnPropertyChanged("UpdateTime"); } } }

    private String? _CreateUser;
    /// <summary>创建者</summary>
    [Category("扩展")]
    [DisplayName("创建者")]
    [Description("创建者")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("CreateUser", "创建者", "")]
    public String? CreateUser { get => _CreateUser; set { if (OnPropertyChanging("CreateUser", value)) { _CreateUser = value; OnPropertyChanged("CreateUser"); } } }

    private String? _UpdateUser;
    /// <summary>更新者</summary>
    [Category("扩展")]
    [DisplayName("更新者")]
    [Description("更新者")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("UpdateUser", "更新者", "")]
    public String? UpdateUser { get => _UpdateUser; set { if (OnPropertyChanging("UpdateUser", value)) { _UpdateUser = value; OnPropertyChanged("UpdateUser"); } } }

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
            "DeviceMac" => _DeviceMac,
            "StartTime" => _StartTime,
            "EndTime" => _EndTime,
            "WeekDays" => _WeekDays,
            "Enable" => _Enable,
            "CreateTime" => _CreateTime,
            "UpdateTime" => _UpdateTime,
            "CreateUser" => _CreateUser,
            "UpdateUser" => _UpdateUser,
            "Remark" => _Remark,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToInt(); break;
                case "DeviceMac": _DeviceMac = Convert.ToString(value); break;
                case "StartTime": _StartTime = Convert.ToString(value); break;
                case "EndTime": _EndTime = Convert.ToString(value); break;
                case "WeekDays": _WeekDays = value.ToInt(); break;
                case "Enable": _Enable = value.ToBoolean(); break;
                case "CreateTime": _CreateTime = value.ToDateTime(); break;
                case "UpdateTime": _UpdateTime = value.ToDateTime(); break;
                case "CreateUser": _CreateUser = Convert.ToString(value); break;
                case "UpdateUser": _UpdateUser = Convert.ToString(value); break;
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
    public static FamilySchedule? FindById(Int32 id)
    {
        if (id < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Id == id);

        // 单对象缓存
        return Meta.SingleCache[id];

        //return Find(_.Id == id);
    }

    /// <summary>根据设备MAC地址查找</summary>
    /// <param name="deviceMac">设备MAC地址</param>
    /// <returns>实体对象</returns>
    public static FamilySchedule? FindByDeviceMac(String deviceMac)
    {
        if (deviceMac.IsNullOrEmpty()) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.DeviceMac.EqualIgnoreCase(deviceMac));

        // 单对象缓存
        return Meta.SingleCache.GetItemWithSlaveKey(deviceMac) as FamilySchedule;

        //return Find(_.DeviceMac == deviceMac);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="enable">是否启用</param>
    /// <param name="start">更新时间开始</param>
    /// <param name="end">更新时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<FamilySchedule> Search(Boolean? enable, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (enable != null) exp &= _.Enable == enable;
        exp &= _.UpdateTime.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得家庭定时断网调度字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>设备MAC地址。格式 AA:BB:CC:DD:EE:FF</summary>
        public static readonly Field DeviceMac = FindByName("DeviceMac");

        /// <summary>断网开始时间。HH:mm 格式，如 22:00</summary>
        public static readonly Field StartTime = FindByName("StartTime");

        /// <summary>断网结束时间。HH:mm 格式，如 07:00</summary>
        public static readonly Field EndTime = FindByName("EndTime");

        /// <summary>星期位标记。周日=1，周一=2，周二=4，周三=8，周四=16，周五=32，周六=64；默认127=每天</summary>
        public static readonly Field WeekDays = FindByName("WeekDays");

        /// <summary>是否启用</summary>
        public static readonly Field Enable = FindByName("Enable");

        /// <summary>创建时间</summary>
        public static readonly Field CreateTime = FindByName("CreateTime");

        /// <summary>更新时间</summary>
        public static readonly Field UpdateTime = FindByName("UpdateTime");

        /// <summary>创建者</summary>
        public static readonly Field CreateUser = FindByName("CreateUser");

        /// <summary>更新者</summary>
        public static readonly Field UpdateUser = FindByName("UpdateUser");

        /// <summary>备注</summary>
        public static readonly Field Remark = FindByName("Remark");

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }

    /// <summary>取得家庭定时断网调度字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>设备MAC地址。格式 AA:BB:CC:DD:EE:FF</summary>
        public const String DeviceMac = "DeviceMac";

        /// <summary>断网开始时间。HH:mm 格式，如 22:00</summary>
        public const String StartTime = "StartTime";

        /// <summary>断网结束时间。HH:mm 格式，如 07:00</summary>
        public const String EndTime = "EndTime";

        /// <summary>星期位标记。周日=1，周一=2，周二=4，周三=8，周四=16，周五=32，周六=64；默认127=每天</summary>
        public const String WeekDays = "WeekDays";

        /// <summary>是否启用</summary>
        public const String Enable = "Enable";

        /// <summary>创建时间</summary>
        public const String CreateTime = "CreateTime";

        /// <summary>更新时间</summary>
        public const String UpdateTime = "UpdateTime";

        /// <summary>创建者</summary>
        public const String CreateUser = "CreateUser";

        /// <summary>更新者</summary>
        public const String UpdateUser = "UpdateUser";

        /// <summary>备注</summary>
        public const String Remark = "Remark";
    }
    #endregion
}
