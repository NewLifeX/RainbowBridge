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

/// <summary>成员分钟统计。汇总该成员所有设备每分钟行为。用于成员级流量账单和家长控制</summary>
[Serializable]
[DataObject]
[Description("成员分钟统计。汇总该成员所有设备每分钟行为。用于成员级流量账单和家长控制")]
[BindIndex("IX_MemberStat_MemberId_Id", false, "MemberId,Id")]
[BindIndex("IX_MemberStat_StatTime", false, "StatTime")]
[BindTable("MemberStat", Description = "成员分钟统计。汇总该成员所有设备每分钟行为。用于成员级流量账单和家长控制", ConnName = "RainbowStat", DbType = DatabaseType.None)]
public partial class MemberStat
{
    #region 属性
    private Int64 _Id;
    /// <summary>编号。雪花ID，按天分表</summary>
    [DisplayName("编号")]
    [Description("编号。雪花ID，按天分表")]
    [DataObjectField(true, false, false, 0)]
    [BindColumn("Id", "编号。雪花ID，按天分表", "", DataScale = "time")]
    public Int64 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private Int32 _MemberId;
    /// <summary>关联成员。汇总该成员所有Device的DeviceStat</summary>
    [DisplayName("关联成员")]
    [Description("关联成员。汇总该成员所有Device的DeviceStat")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("MemberId", "关联成员。汇总该成员所有Device的DeviceStat", "")]
    public Int32 MemberId { get => _MemberId; set { if (OnPropertyChanging("MemberId", value)) { _MemberId = value; OnPropertyChanged("MemberId"); } } }

    private Int32 _DeviceCount;
    /// <summary>当前在线设备数。一人多设备同时在线。突然增加→新设备接入，关注是否未经授权</summary>
    [DisplayName("当前在线设备数")]
    [Description("当前在线设备数。一人多设备同时在线。突然增加→新设备接入，关注是否未经授权")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("DeviceCount", "当前在线设备数。一人多设备同时在线。突然增加→新设备接入，关注是否未经授权", "")]
    public Int32 DeviceCount { get => _DeviceCount; set { if (OnPropertyChanging("DeviceCount", value)) { _DeviceCount = value; OnPropertyChanged("DeviceCount"); } } }

    private Int64 _RxBytes;
    /// <summary>所有设备接收字节汇总。家庭流量账单依据，可设置月度配额告警</summary>
    [DisplayName("所有设备接收字节汇总")]
    [Description("所有设备接收字节汇总。家庭流量账单依据，可设置月度配额告警")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxBytes", "所有设备接收字节汇总。家庭流量账单依据，可设置月度配额告警", "")]
    public Int64 RxBytes { get => _RxBytes; set { if (OnPropertyChanging("RxBytes", value)) { _RxBytes = value; OnPropertyChanged("RxBytes"); } } }

    private Int64 _TxBytes;
    /// <summary>所有设备发送字节汇总</summary>
    [DisplayName("所有设备发送字节汇总")]
    [Description("所有设备发送字节汇总")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxBytes", "所有设备发送字节汇总", "")]
    public Int64 TxBytes { get => _TxBytes; set { if (OnPropertyChanging("TxBytes", value)) { _TxBytes = value; OnPropertyChanged("TxBytes"); } } }

    private Int64 _RxPackets;
    /// <summary>接收包汇总</summary>
    [DisplayName("接收包汇总")]
    [Description("接收包汇总")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxPackets", "接收包汇总", "")]
    public Int64 RxPackets { get => _RxPackets; set { if (OnPropertyChanging("RxPackets", value)) { _RxPackets = value; OnPropertyChanged("RxPackets"); } } }

    private Int64 _TxPackets;
    /// <summary>发送包汇总</summary>
    [DisplayName("发送包汇总")]
    [Description("发送包汇总")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxPackets", "发送包汇总", "")]
    public Int64 TxPackets { get => _TxPackets; set { if (OnPropertyChanging("TxPackets", value)) { _TxPackets = value; OnPropertyChanged("TxPackets"); } } }

    private Int32 _TotalConns;
    /// <summary>所有设备总连接数。异常高→某设备可能在跑P2P或被控</summary>
    [DisplayName("所有设备总连接数")]
    [Description("所有设备总连接数。异常高→某设备可能在跑P2P或被控")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TotalConns", "所有设备总连接数。异常高→某设备可能在跑P2P或被控", "")]
    public Int32 TotalConns { get => _TotalConns; set { if (OnPropertyChanging("TotalConns", value)) { _TotalConns = value; OnPropertyChanged("TotalConns"); } } }

    private Int32 _NewConnRate;
    /// <summary>每分钟新建连接汇总</summary>
    [DisplayName("每分钟新建连接汇总")]
    [Description("每分钟新建连接汇总")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("NewConnRate", "每分钟新建连接汇总", "")]
    public Int32 NewConnRate { get => _NewConnRate; set { if (OnPropertyChanging("NewConnRate", value)) { _NewConnRate = value; OnPropertyChanged("NewConnRate"); } } }

    private Int32 _DnsQueries;
    /// <summary>DNS查询汇总。分析该成员的域名访问模式，异常域名可关联到具体成员</summary>
    [DisplayName("DNS查询汇总")]
    [Description("DNS查询汇总。分析该成员的域名访问模式，异常域名可关联到具体成员")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("DnsQueries", "DNS查询汇总。分析该成员的域名访问模式，异常域名可关联到具体成员", "")]
    public Int32 DnsQueries { get => _DnsQueries; set { if (OnPropertyChanging("DnsQueries", value)) { _DnsQueries = value; OnPropertyChanged("DnsQueries"); } } }

    private Int32 _BlockedCount;
    /// <summary>防火墙拦截汇总。反映该成员的安全风险等级：持续高→可能误入钓鱼/恶意网站</summary>
    [DisplayName("防火墙拦截汇总")]
    [Description("防火墙拦截汇总。反映该成员的安全风险等级：持续高→可能误入钓鱼/恶意网站")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("BlockedCount", "防火墙拦截汇总。反映该成员的安全风险等级：持续高→可能误入钓鱼/恶意网站", "")]
    public Int32 BlockedCount { get => _BlockedCount; set { if (OnPropertyChanging("BlockedCount", value)) { _BlockedCount = value; OnPropertyChanged("BlockedCount"); } } }

    private Int32 _TcpRetrans;
    /// <summary>TCP重传汇总。重传集中在某成员→该成员WiFi环境差。可推送APP提醒靠近路由器</summary>
    [DisplayName("TCP重传汇总")]
    [Description("TCP重传汇总。重传集中在某成员→该成员WiFi环境差。可推送APP提醒靠近路由器")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TcpRetrans", "TCP重传汇总。重传集中在某成员→该成员WiFi环境差。可推送APP提醒靠近路由器", "")]
    public Int32 TcpRetrans { get => _TcpRetrans; set { if (OnPropertyChanging("TcpRetrans", value)) { _TcpRetrans = value; OnPropertyChanged("TcpRetrans"); } } }

    private Int32 _AvgRtt;
    /// <summary>平均时延。加权平均，反映该成员整体上网流畅度</summary>
    [DisplayName("平均时延")]
    [Description("平均时延。加权平均，反映该成员整体上网流畅度")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("AvgRtt", "平均时延。加权平均，反映该成员整体上网流畅度", "")]
    public Int32 AvgRtt { get => _AvgRtt; set { if (OnPropertyChanging("AvgRtt", value)) { _AvgRtt = value; OnPropertyChanged("AvgRtt"); } } }

    private Int32 _OnlineSeconds;
    /// <summary>本分钟在线秒数。0-60。60=全程在线；<60=该分钟有设备断网或休眠</summary>
    [DisplayName("本分钟在线秒数")]
    [Description("本分钟在线秒数。0-60。60=全程在线；<60=该分钟有设备断网或休眠")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("OnlineSeconds", "本分钟在线秒数。0-60。60=全程在线；<60=该分钟有设备断网或休眠", "", ItemType = "TimeSpan")]
    public Int32 OnlineSeconds { get => _OnlineSeconds; set { if (OnPropertyChanging("OnlineSeconds", value)) { _OnlineSeconds = value; OnPropertyChanged("OnlineSeconds"); } } }

    private DateTime _StatTime;
    /// <summary>统计时间</summary>
    [DisplayName("统计时间")]
    [Description("统计时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("StatTime", "统计时间", "")]
    public DateTime StatTime { get => _StatTime; set { if (OnPropertyChanging("StatTime", value)) { _StatTime = value; OnPropertyChanged("StatTime"); } } }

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
            "MemberId" => _MemberId,
            "DeviceCount" => _DeviceCount,
            "RxBytes" => _RxBytes,
            "TxBytes" => _TxBytes,
            "RxPackets" => _RxPackets,
            "TxPackets" => _TxPackets,
            "TotalConns" => _TotalConns,
            "NewConnRate" => _NewConnRate,
            "DnsQueries" => _DnsQueries,
            "BlockedCount" => _BlockedCount,
            "TcpRetrans" => _TcpRetrans,
            "AvgRtt" => _AvgRtt,
            "OnlineSeconds" => _OnlineSeconds,
            "StatTime" => _StatTime,
            "CreateTime" => _CreateTime,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToLong(); break;
                case "MemberId": _MemberId = value.ToInt(); break;
                case "DeviceCount": _DeviceCount = value.ToInt(); break;
                case "RxBytes": _RxBytes = value.ToLong(); break;
                case "TxBytes": _TxBytes = value.ToLong(); break;
                case "RxPackets": _RxPackets = value.ToLong(); break;
                case "TxPackets": _TxPackets = value.ToLong(); break;
                case "TotalConns": _TotalConns = value.ToInt(); break;
                case "NewConnRate": _NewConnRate = value.ToInt(); break;
                case "DnsQueries": _DnsQueries = value.ToInt(); break;
                case "BlockedCount": _BlockedCount = value.ToInt(); break;
                case "TcpRetrans": _TcpRetrans = value.ToInt(); break;
                case "AvgRtt": _AvgRtt = value.ToInt(); break;
                case "OnlineSeconds": _OnlineSeconds = value.ToInt(); break;
                case "StatTime": _StatTime = value.ToDateTime(); break;
                case "CreateTime": _CreateTime = value.ToDateTime(); break;
                default: base[name] = value; break;
            }
        }
    }
    #endregion

    #region 关联映射
    /// <summary>关联成员</summary>
    [XmlIgnore, IgnoreDataMember, ScriptIgnore]
    public Member? Member => Extends.Get(nameof(Member), k => Member.FindById(MemberId));

    /// <summary>关联成员</summary>
    [Map(nameof(MemberId), typeof(Member), "Id")]
    public String? MemberName => Member?.Name;

    #endregion

    #region 扩展查询
    /// <summary>根据编号查找</summary>
    /// <param name="id">编号</param>
    /// <returns>实体对象</returns>
    public static MemberStat? FindById(Int64 id)
    {
        if (id < 0) return null;

        return Find(_.Id == id);
    }

    /// <summary>根据关联成员查找</summary>
    /// <param name="memberId">关联成员</param>
    /// <returns>实体列表</returns>
    public static IList<MemberStat> FindAllByMemberId(Int32 memberId)
    {
        if (memberId < 0) return [];

        return FindAll(_.MemberId == memberId);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="memberId">关联成员。汇总该成员所有Device的DeviceStat</param>
    /// <param name="statTime">统计时间</param>
    /// <param name="start">编号开始</param>
    /// <param name="end">编号结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<MemberStat> Search(Int32 memberId, DateTime statTime, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (memberId >= 0) exp &= _.MemberId == memberId;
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
    /// <summary>取得成员分钟统计字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号。雪花ID，按天分表</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>关联成员。汇总该成员所有Device的DeviceStat</summary>
        public static readonly Field MemberId = FindByName("MemberId");

        /// <summary>当前在线设备数。一人多设备同时在线。突然增加→新设备接入，关注是否未经授权</summary>
        public static readonly Field DeviceCount = FindByName("DeviceCount");

        /// <summary>所有设备接收字节汇总。家庭流量账单依据，可设置月度配额告警</summary>
        public static readonly Field RxBytes = FindByName("RxBytes");

        /// <summary>所有设备发送字节汇总</summary>
        public static readonly Field TxBytes = FindByName("TxBytes");

        /// <summary>接收包汇总</summary>
        public static readonly Field RxPackets = FindByName("RxPackets");

        /// <summary>发送包汇总</summary>
        public static readonly Field TxPackets = FindByName("TxPackets");

        /// <summary>所有设备总连接数。异常高→某设备可能在跑P2P或被控</summary>
        public static readonly Field TotalConns = FindByName("TotalConns");

        /// <summary>每分钟新建连接汇总</summary>
        public static readonly Field NewConnRate = FindByName("NewConnRate");

        /// <summary>DNS查询汇总。分析该成员的域名访问模式，异常域名可关联到具体成员</summary>
        public static readonly Field DnsQueries = FindByName("DnsQueries");

        /// <summary>防火墙拦截汇总。反映该成员的安全风险等级：持续高→可能误入钓鱼/恶意网站</summary>
        public static readonly Field BlockedCount = FindByName("BlockedCount");

        /// <summary>TCP重传汇总。重传集中在某成员→该成员WiFi环境差。可推送APP提醒靠近路由器</summary>
        public static readonly Field TcpRetrans = FindByName("TcpRetrans");

        /// <summary>平均时延。加权平均，反映该成员整体上网流畅度</summary>
        public static readonly Field AvgRtt = FindByName("AvgRtt");

        /// <summary>本分钟在线秒数。0-60。60=全程在线；<60=该分钟有设备断网或休眠</summary>
        public static readonly Field OnlineSeconds = FindByName("OnlineSeconds");

        /// <summary>统计时间</summary>
        public static readonly Field StatTime = FindByName("StatTime");

        /// <summary>创建时间</summary>
        public static readonly Field CreateTime = FindByName("CreateTime");

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }

    /// <summary>取得成员分钟统计字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号。雪花ID，按天分表</summary>
        public const String Id = "Id";

        /// <summary>关联成员。汇总该成员所有Device的DeviceStat</summary>
        public const String MemberId = "MemberId";

        /// <summary>当前在线设备数。一人多设备同时在线。突然增加→新设备接入，关注是否未经授权</summary>
        public const String DeviceCount = "DeviceCount";

        /// <summary>所有设备接收字节汇总。家庭流量账单依据，可设置月度配额告警</summary>
        public const String RxBytes = "RxBytes";

        /// <summary>所有设备发送字节汇总</summary>
        public const String TxBytes = "TxBytes";

        /// <summary>接收包汇总</summary>
        public const String RxPackets = "RxPackets";

        /// <summary>发送包汇总</summary>
        public const String TxPackets = "TxPackets";

        /// <summary>所有设备总连接数。异常高→某设备可能在跑P2P或被控</summary>
        public const String TotalConns = "TotalConns";

        /// <summary>每分钟新建连接汇总</summary>
        public const String NewConnRate = "NewConnRate";

        /// <summary>DNS查询汇总。分析该成员的域名访问模式，异常域名可关联到具体成员</summary>
        public const String DnsQueries = "DnsQueries";

        /// <summary>防火墙拦截汇总。反映该成员的安全风险等级：持续高→可能误入钓鱼/恶意网站</summary>
        public const String BlockedCount = "BlockedCount";

        /// <summary>TCP重传汇总。重传集中在某成员→该成员WiFi环境差。可推送APP提醒靠近路由器</summary>
        public const String TcpRetrans = "TcpRetrans";

        /// <summary>平均时延。加权平均，反映该成员整体上网流畅度</summary>
        public const String AvgRtt = "AvgRtt";

        /// <summary>本分钟在线秒数。0-60。60=全程在线；<60=该分钟有设备断网或休眠</summary>
        public const String OnlineSeconds = "OnlineSeconds";

        /// <summary>统计时间</summary>
        public const String StatTime = "StatTime";

        /// <summary>创建时间</summary>
        public const String CreateTime = "CreateTime";
    }
    #endregion
}
