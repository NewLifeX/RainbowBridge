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

/// <summary>网口日统计。从InterfaceHourStat按天汇总，含日峰值。用于周报和月度趋势分析</summary>
[Serializable]
[DataObject]
[Description("网口日统计。从InterfaceHourStat按天汇总，含日峰值。用于周报和月度趋势分析")]
[BindIndex("IU_InterfaceDayStat_InterfaceName_StatDay", true, "InterfaceName,StatDay")]
[BindTable("InterfaceDayStat", Description = "网口日统计。从InterfaceHourStat按天汇总，含日峰值。用于周报和月度趋势分析", ConnName = "RainbowStat", DbType = DatabaseType.None)]
public partial class InterfaceDayStat
{
    #region 属性
    private Int32 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("Id", "编号", "")]
    public Int32 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _InterfaceName;
    /// <summary>网口名</summary>
    [DisplayName("网口名")]
    [Description("网口名")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("InterfaceName", "网口名", "")]
    public String? InterfaceName { get => _InterfaceName; set { if (OnPropertyChanging("InterfaceName", value)) { _InterfaceName = value; OnPropertyChanged("InterfaceName"); } } }

    private DateTime _StatDay;
    /// <summary>统计日。如2026-07-02</summary>
    [DisplayName("统计日")]
    [Description("统计日。如2026-07-02")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("StatDay", "统计日。如2026-07-02", "")]
    public DateTime StatDay { get => _StatDay; set { if (OnPropertyChanging("StatDay", value)) { _StatDay = value; OnPropertyChanged("StatDay"); } } }

    private Int64 _RxBytes;
    /// <summary>日接收字节合计</summary>
    [DisplayName("日接收字节合计")]
    [Description("日接收字节合计")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxBytes", "日接收字节合计", "")]
    public Int64 RxBytes { get => _RxBytes; set { if (OnPropertyChanging("RxBytes", value)) { _RxBytes = value; OnPropertyChanged("RxBytes"); } } }

    private Int64 _TxBytes;
    /// <summary>日发送字节合计</summary>
    [DisplayName("日发送字节合计")]
    [Description("日发送字节合计")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxBytes", "日发送字节合计", "")]
    public Int64 TxBytes { get => _TxBytes; set { if (OnPropertyChanging("TxBytes", value)) { _TxBytes = value; OnPropertyChanged("TxBytes"); } } }

    private Int64 _RxBytesMax;
    /// <summary>小时接收峰值。字节/小时。定位每日流量高峰时段</summary>
    [DisplayName("小时接收峰值")]
    [Description("小时接收峰值。字节/小时。定位每日流量高峰时段")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxBytesMax", "小时接收峰值。字节/小时。定位每日流量高峰时段", "")]
    public Int64 RxBytesMax { get => _RxBytesMax; set { if (OnPropertyChanging("RxBytesMax", value)) { _RxBytesMax = value; OnPropertyChanged("RxBytesMax"); } } }

    private Int64 _TxBytesMax;
    /// <summary>小时发送峰值</summary>
    [DisplayName("小时发送峰值")]
    [Description("小时发送峰值")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxBytesMax", "小时发送峰值", "")]
    public Int64 TxBytesMax { get => _TxBytesMax; set { if (OnPropertyChanging("TxBytesMax", value)) { _TxBytesMax = value; OnPropertyChanged("TxBytesMax"); } } }

    private Int64 _RxErrors;
    /// <summary>日接收错误合计</summary>
    [DisplayName("日接收错误合计")]
    [Description("日接收错误合计")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxErrors", "日接收错误合计", "")]
    public Int64 RxErrors { get => _RxErrors; set { if (OnPropertyChanging("RxErrors", value)) { _RxErrors = value; OnPropertyChanged("RxErrors"); } } }

    private Int64 _RxDropped;
    /// <summary>日接收丢包合计</summary>
    [DisplayName("日接收丢包合计")]
    [Description("日接收丢包合计")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxDropped", "日接收丢包合计", "")]
    public Int64 RxDropped { get => _RxDropped; set { if (OnPropertyChanging("RxDropped", value)) { _RxDropped = value; OnPropertyChanged("RxDropped"); } } }

    private Int64 _TxErrors;
    /// <summary>日发送错误合计</summary>
    [DisplayName("日发送错误合计")]
    [Description("日发送错误合计")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxErrors", "日发送错误合计", "")]
    public Int64 TxErrors { get => _TxErrors; set { if (OnPropertyChanging("TxErrors", value)) { _TxErrors = value; OnPropertyChanged("TxErrors"); } } }

    private Int64 _TxDropped;
    /// <summary>日发送丢包合计</summary>
    [DisplayName("日发送丢包合计")]
    [Description("日发送丢包合计")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxDropped", "日发送丢包合计", "")]
    public Int64 TxDropped { get => _TxDropped; set { if (OnPropertyChanging("TxDropped", value)) { _TxDropped = value; OnPropertyChanged("TxDropped"); } } }

    private Int64 _TxCarrier;
    /// <summary>日载波丢失次数</summary>
    [DisplayName("日载波丢失次数")]
    [Description("日载波丢失次数")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxCarrier", "日载波丢失次数", "")]
    public Int64 TxCarrier { get => _TxCarrier; set { if (OnPropertyChanging("TxCarrier", value)) { _TxCarrier = value; OnPropertyChanged("TxCarrier"); } } }

    private Int32 _OfflineCount;
    /// <summary>日掉线次数。>10次→严重不稳定，需排查链路</summary>
    [DisplayName("日掉线次数")]
    [Description("日掉线次数。>10次→严重不稳定，需排查链路")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("OfflineCount", "日掉线次数。>10次→严重不稳定，需排查链路", "")]
    public Int32 OfflineCount { get => _OfflineCount; set { if (OnPropertyChanging("OfflineCount", value)) { _OfflineCount = value; OnPropertyChanged("OfflineCount"); } } }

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
            "InterfaceName" => _InterfaceName,
            "StatDay" => _StatDay,
            "RxBytes" => _RxBytes,
            "TxBytes" => _TxBytes,
            "RxBytesMax" => _RxBytesMax,
            "TxBytesMax" => _TxBytesMax,
            "RxErrors" => _RxErrors,
            "RxDropped" => _RxDropped,
            "TxErrors" => _TxErrors,
            "TxDropped" => _TxDropped,
            "TxCarrier" => _TxCarrier,
            "OfflineCount" => _OfflineCount,
            "CreateTime" => _CreateTime,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToInt(); break;
                case "InterfaceName": _InterfaceName = Convert.ToString(value); break;
                case "StatDay": _StatDay = value.ToDateTime(); break;
                case "RxBytes": _RxBytes = value.ToLong(); break;
                case "TxBytes": _TxBytes = value.ToLong(); break;
                case "RxBytesMax": _RxBytesMax = value.ToLong(); break;
                case "TxBytesMax": _TxBytesMax = value.ToLong(); break;
                case "RxErrors": _RxErrors = value.ToLong(); break;
                case "RxDropped": _RxDropped = value.ToLong(); break;
                case "TxErrors": _TxErrors = value.ToLong(); break;
                case "TxDropped": _TxDropped = value.ToLong(); break;
                case "TxCarrier": _TxCarrier = value.ToLong(); break;
                case "OfflineCount": _OfflineCount = value.ToInt(); break;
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
    public static InterfaceDayStat? FindById(Int32 id)
    {
        if (id < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Id == id);

        // 单对象缓存
        return Meta.SingleCache[id];

        //return Find(_.Id == id);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="interfaceName">网口名</param>
    /// <param name="start">统计日开始</param>
    /// <param name="end">统计日结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<InterfaceDayStat> Search(String? interfaceName, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (!interfaceName.IsNullOrEmpty()) exp &= _.InterfaceName == interfaceName;
        exp &= _.StatDay.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得网口日统计字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>网口名</summary>
        public static readonly Field InterfaceName = FindByName("InterfaceName");

        /// <summary>统计日。如2026-07-02</summary>
        public static readonly Field StatDay = FindByName("StatDay");

        /// <summary>日接收字节合计</summary>
        public static readonly Field RxBytes = FindByName("RxBytes");

        /// <summary>日发送字节合计</summary>
        public static readonly Field TxBytes = FindByName("TxBytes");

        /// <summary>小时接收峰值。字节/小时。定位每日流量高峰时段</summary>
        public static readonly Field RxBytesMax = FindByName("RxBytesMax");

        /// <summary>小时发送峰值</summary>
        public static readonly Field TxBytesMax = FindByName("TxBytesMax");

        /// <summary>日接收错误合计</summary>
        public static readonly Field RxErrors = FindByName("RxErrors");

        /// <summary>日接收丢包合计</summary>
        public static readonly Field RxDropped = FindByName("RxDropped");

        /// <summary>日发送错误合计</summary>
        public static readonly Field TxErrors = FindByName("TxErrors");

        /// <summary>日发送丢包合计</summary>
        public static readonly Field TxDropped = FindByName("TxDropped");

        /// <summary>日载波丢失次数</summary>
        public static readonly Field TxCarrier = FindByName("TxCarrier");

        /// <summary>日掉线次数。>10次→严重不稳定，需排查链路</summary>
        public static readonly Field OfflineCount = FindByName("OfflineCount");

        /// <summary>创建时间</summary>
        public static readonly Field CreateTime = FindByName("CreateTime");

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }

    /// <summary>取得网口日统计字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>网口名</summary>
        public const String InterfaceName = "InterfaceName";

        /// <summary>统计日。如2026-07-02</summary>
        public const String StatDay = "StatDay";

        /// <summary>日接收字节合计</summary>
        public const String RxBytes = "RxBytes";

        /// <summary>日发送字节合计</summary>
        public const String TxBytes = "TxBytes";

        /// <summary>小时接收峰值。字节/小时。定位每日流量高峰时段</summary>
        public const String RxBytesMax = "RxBytesMax";

        /// <summary>小时发送峰值</summary>
        public const String TxBytesMax = "TxBytesMax";

        /// <summary>日接收错误合计</summary>
        public const String RxErrors = "RxErrors";

        /// <summary>日接收丢包合计</summary>
        public const String RxDropped = "RxDropped";

        /// <summary>日发送错误合计</summary>
        public const String TxErrors = "TxErrors";

        /// <summary>日发送丢包合计</summary>
        public const String TxDropped = "TxDropped";

        /// <summary>日载波丢失次数</summary>
        public const String TxCarrier = "TxCarrier";

        /// <summary>日掉线次数。>10次→严重不稳定，需排查链路</summary>
        public const String OfflineCount = "OfflineCount";

        /// <summary>创建时间</summary>
        public const String CreateTime = "CreateTime";
    }
    #endregion
}
