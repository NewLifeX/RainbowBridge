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

/// <summary>设备日统计。从DeviceHourStat按天汇总。用于周报和单设备长期行为分析</summary>
[Serializable]
[DataObject]
[Description("设备日统计。从DeviceHourStat按天汇总。用于周报和单设备长期行为分析")]
[BindIndex("IU_DeviceDayStat_DeviceId_StatDay", true, "DeviceId,StatDay")]
[BindTable("DeviceDayStat", Description = "设备日统计。从DeviceHourStat按天汇总。用于周报和单设备长期行为分析", ConnName = "RainbowStat", DbType = DatabaseType.None)]
public partial class DeviceDayStat
{
    #region 属性
    private Int32 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("Id", "编号", "")]
    public Int32 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private Int32 _DeviceId;
    /// <summary>关联设备</summary>
    [DisplayName("关联设备")]
    [Description("关联设备")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("DeviceId", "关联设备", "")]
    public Int32 DeviceId { get => _DeviceId; set { if (OnPropertyChanging("DeviceId", value)) { _DeviceId = value; OnPropertyChanged("DeviceId"); } } }

    private Int32 _MemberId;
    /// <summary>冗余所属用户。便于按用户筛选统计</summary>
    [DisplayName("冗余所属用户")]
    [Description("冗余所属用户。便于按用户筛选统计")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("MemberId", "冗余所属用户。便于按用户筛选统计", "")]
    public Int32 MemberId { get => _MemberId; set { if (OnPropertyChanging("MemberId", value)) { _MemberId = value; OnPropertyChanged("MemberId"); } } }

    private Int32 _GroupId;
    /// <summary>冗余所属分组。便于按分组筛选统计</summary>
    [DisplayName("冗余所属分组")]
    [Description("冗余所属分组。便于按分组筛选统计")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("GroupId", "冗余所属分组。便于按分组筛选统计", "")]
    public Int32 GroupId { get => _GroupId; set { if (OnPropertyChanging("GroupId", value)) { _GroupId = value; OnPropertyChanged("GroupId"); } } }

    private DateTime _StatDay;
    /// <summary>统计日</summary>
    [DisplayName("统计日")]
    [Description("统计日")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("StatDay", "统计日", "")]
    public DateTime StatDay { get => _StatDay; set { if (OnPropertyChanging("StatDay", value)) { _StatDay = value; OnPropertyChanged("StatDay"); } } }

    private Int64 _RxBytes;
    /// <summary>日接收字节合计。日流量>10GB→大量视频下载，可能超出月度配额</summary>
    [DisplayName("日接收字节合计")]
    [Description("日接收字节合计。日流量>10GB→大量视频下载，可能超出月度配额")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxBytes", "日接收字节合计。日流量>10GB→大量视频下载，可能超出月度配额", "")]
    public Int64 RxBytes { get => _RxBytes; set { if (OnPropertyChanging("RxBytes", value)) { _RxBytes = value; OnPropertyChanged("RxBytes"); } } }

    private Int64 _TxBytes;
    /// <summary>日发送字节合计</summary>
    [DisplayName("日发送字节合计")]
    [Description("日发送字节合计")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxBytes", "日发送字节合计", "")]
    public Int64 TxBytes { get => _TxBytes; set { if (OnPropertyChanging("TxBytes", value)) { _TxBytes = value; OnPropertyChanged("TxBytes"); } } }

    private Int64 _RxBytesMax;
    /// <summary>小时接收峰值。定位每日流量高峰时段(通常是晚间19-22点)</summary>
    [DisplayName("小时接收峰值")]
    [Description("小时接收峰值。定位每日流量高峰时段(通常是晚间19-22点)")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxBytesMax", "小时接收峰值。定位每日流量高峰时段(通常是晚间19-22点)", "")]
    public Int64 RxBytesMax { get => _RxBytesMax; set { if (OnPropertyChanging("RxBytesMax", value)) { _RxBytesMax = value; OnPropertyChanged("RxBytesMax"); } } }

    private Int64 _TxBytesMax;
    /// <summary>小时发送峰值</summary>
    [DisplayName("小时发送峰值")]
    [Description("小时发送峰值")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxBytesMax", "小时发送峰值", "")]
    public Int64 TxBytesMax { get => _TxBytesMax; set { if (OnPropertyChanging("TxBytesMax", value)) { _TxBytesMax = value; OnPropertyChanged("TxBytesMax"); } } }

    private Int64 _TotalConns;
    /// <summary>日总连接数。异常暴增(>10万)→设备可能中病毒发起扫描</summary>
    [DisplayName("日总连接数")]
    [Description("日总连接数。异常暴增(>10万)→设备可能中病毒发起扫描")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TotalConns", "日总连接数。异常暴增(>10万)→设备可能中病毒发起扫描", "")]
    public Int64 TotalConns { get => _TotalConns; set { if (OnPropertyChanging("TotalConns", value)) { _TotalConns = value; OnPropertyChanged("TotalConns"); } } }

    private Int32 _TcpRetrans;
    /// <summary>TCP重传合计。日重传>1000→设备网络质量长期差，建议检查网线/WiFi信道</summary>
    [DisplayName("TCP重传合计")]
    [Description("TCP重传合计。日重传>1000→设备网络质量长期差，建议检查网线/WiFi信道")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TcpRetrans", "TCP重传合计。日重传>1000→设备网络质量长期差，建议检查网线/WiFi信道", "")]
    public Int32 TcpRetrans { get => _TcpRetrans; set { if (OnPropertyChanging("TcpRetrans", value)) { _TcpRetrans = value; OnPropertyChanged("TcpRetrans"); } } }

    private Int32 _BlockedCount;
    /// <summary>日防火墙拦截合计</summary>
    [DisplayName("日防火墙拦截合计")]
    [Description("日防火墙拦截合计")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("BlockedCount", "日防火墙拦截合计", "")]
    public Int32 BlockedCount { get => _BlockedCount; set { if (OnPropertyChanging("BlockedCount", value)) { _BlockedCount = value; OnPropertyChanged("BlockedCount"); } } }

    private Int32 _OnlineSeconds;
    /// <summary>日在线秒数。反映设备使用时长。异常短(<600秒)→设备可能故障或用户外出</summary>
    [DisplayName("日在线秒数")]
    [Description("日在线秒数。反映设备使用时长。异常短(<600秒)→设备可能故障或用户外出")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("OnlineSeconds", "日在线秒数。反映设备使用时长。异常短(<600秒)→设备可能故障或用户外出", "", ItemType = "TimeSpan")]
    public Int32 OnlineSeconds { get => _OnlineSeconds; set { if (OnPropertyChanging("OnlineSeconds", value)) { _OnlineSeconds = value; OnPropertyChanged("OnlineSeconds"); } } }

    private Int32 _OfflineCount;
    /// <summary>日掉线次数</summary>
    [DisplayName("日掉线次数")]
    [Description("日掉线次数")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("OfflineCount", "日掉线次数", "")]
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
            "DeviceId" => _DeviceId,
            "MemberId" => _MemberId,
            "GroupId" => _GroupId,
            "StatDay" => _StatDay,
            "RxBytes" => _RxBytes,
            "TxBytes" => _TxBytes,
            "RxBytesMax" => _RxBytesMax,
            "TxBytesMax" => _TxBytesMax,
            "TotalConns" => _TotalConns,
            "TcpRetrans" => _TcpRetrans,
            "BlockedCount" => _BlockedCount,
            "OnlineSeconds" => _OnlineSeconds,
            "OfflineCount" => _OfflineCount,
            "CreateTime" => _CreateTime,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToInt(); break;
                case "DeviceId": _DeviceId = value.ToInt(); break;
                case "MemberId": _MemberId = value.ToInt(); break;
                case "GroupId": _GroupId = value.ToInt(); break;
                case "StatDay": _StatDay = value.ToDateTime(); break;
                case "RxBytes": _RxBytes = value.ToLong(); break;
                case "TxBytes": _TxBytes = value.ToLong(); break;
                case "RxBytesMax": _RxBytesMax = value.ToLong(); break;
                case "TxBytesMax": _TxBytesMax = value.ToLong(); break;
                case "TotalConns": _TotalConns = value.ToLong(); break;
                case "TcpRetrans": _TcpRetrans = value.ToInt(); break;
                case "BlockedCount": _BlockedCount = value.ToInt(); break;
                case "OnlineSeconds": _OnlineSeconds = value.ToInt(); break;
                case "OfflineCount": _OfflineCount = value.ToInt(); break;
                case "CreateTime": _CreateTime = value.ToDateTime(); break;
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
    public static DeviceDayStat? FindById(Int32 id)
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
    /// <param name="deviceId">关联设备</param>
    /// <param name="start">统计日开始</param>
    /// <param name="end">统计日结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<DeviceDayStat> Search(Int32 deviceId, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (deviceId >= 0) exp &= _.DeviceId == deviceId;
        exp &= _.StatDay.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得设备日统计字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>关联设备</summary>
        public static readonly Field DeviceId = FindByName("DeviceId");

        /// <summary>冗余所属用户。便于按用户筛选统计</summary>
        public static readonly Field MemberId = FindByName("MemberId");

        /// <summary>冗余所属分组。便于按分组筛选统计</summary>
        public static readonly Field GroupId = FindByName("GroupId");

        /// <summary>统计日</summary>
        public static readonly Field StatDay = FindByName("StatDay");

        /// <summary>日接收字节合计。日流量>10GB→大量视频下载，可能超出月度配额</summary>
        public static readonly Field RxBytes = FindByName("RxBytes");

        /// <summary>日发送字节合计</summary>
        public static readonly Field TxBytes = FindByName("TxBytes");

        /// <summary>小时接收峰值。定位每日流量高峰时段(通常是晚间19-22点)</summary>
        public static readonly Field RxBytesMax = FindByName("RxBytesMax");

        /// <summary>小时发送峰值</summary>
        public static readonly Field TxBytesMax = FindByName("TxBytesMax");

        /// <summary>日总连接数。异常暴增(>10万)→设备可能中病毒发起扫描</summary>
        public static readonly Field TotalConns = FindByName("TotalConns");

        /// <summary>TCP重传合计。日重传>1000→设备网络质量长期差，建议检查网线/WiFi信道</summary>
        public static readonly Field TcpRetrans = FindByName("TcpRetrans");

        /// <summary>日防火墙拦截合计</summary>
        public static readonly Field BlockedCount = FindByName("BlockedCount");

        /// <summary>日在线秒数。反映设备使用时长。异常短(<600秒)→设备可能故障或用户外出</summary>
        public static readonly Field OnlineSeconds = FindByName("OnlineSeconds");

        /// <summary>日掉线次数</summary>
        public static readonly Field OfflineCount = FindByName("OfflineCount");

        /// <summary>创建时间</summary>
        public static readonly Field CreateTime = FindByName("CreateTime");

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }

    /// <summary>取得设备日统计字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>关联设备</summary>
        public const String DeviceId = "DeviceId";

        /// <summary>冗余所属用户。便于按用户筛选统计</summary>
        public const String MemberId = "MemberId";

        /// <summary>冗余所属分组。便于按分组筛选统计</summary>
        public const String GroupId = "GroupId";

        /// <summary>统计日</summary>
        public const String StatDay = "StatDay";

        /// <summary>日接收字节合计。日流量>10GB→大量视频下载，可能超出月度配额</summary>
        public const String RxBytes = "RxBytes";

        /// <summary>日发送字节合计</summary>
        public const String TxBytes = "TxBytes";

        /// <summary>小时接收峰值。定位每日流量高峰时段(通常是晚间19-22点)</summary>
        public const String RxBytesMax = "RxBytesMax";

        /// <summary>小时发送峰值</summary>
        public const String TxBytesMax = "TxBytesMax";

        /// <summary>日总连接数。异常暴增(>10万)→设备可能中病毒发起扫描</summary>
        public const String TotalConns = "TotalConns";

        /// <summary>TCP重传合计。日重传>1000→设备网络质量长期差，建议检查网线/WiFi信道</summary>
        public const String TcpRetrans = "TcpRetrans";

        /// <summary>日防火墙拦截合计</summary>
        public const String BlockedCount = "BlockedCount";

        /// <summary>日在线秒数。反映设备使用时长。异常短(<600秒)→设备可能故障或用户外出</summary>
        public const String OnlineSeconds = "OnlineSeconds";

        /// <summary>日掉线次数</summary>
        public const String OfflineCount = "OfflineCount";

        /// <summary>创建时间</summary>
        public const String CreateTime = "CreateTime";
    }
    #endregion
}
