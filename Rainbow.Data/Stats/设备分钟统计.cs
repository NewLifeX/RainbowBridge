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

/// <summary>设备分钟统计。每分钟从iptables/conntrack采集，按天分表。记录每台终端的上网行为和连接质量</summary>
[Serializable]
[DataObject]
[Description("设备分钟统计。每分钟从iptables/conntrack采集，按天分表。记录每台终端的上网行为和连接质量")]
[BindIndex("IX_DeviceStat_DeviceId_Id", false, "DeviceId,Id")]
[BindIndex("IX_DeviceStat_IP_Id", false, "IP,Id")]
[BindIndex("IX_DeviceStat_StatTime", false, "StatTime")]
[BindTable("DeviceStat", Description = "设备分钟统计。每分钟从iptables/conntrack采集，按天分表。记录每台终端的上网行为和连接质量", ConnName = "RainbowStat", DbType = DatabaseType.None)]
public partial class DeviceStat
{
    #region 属性
    private Int64 _Id;
    /// <summary>编号。雪花ID，按天分表</summary>
    [DisplayName("编号")]
    [Description("编号。雪花ID，按天分表")]
    [DataObjectField(true, false, false, 0)]
    [BindColumn("Id", "编号。雪花ID，按天分表", "", DataScale = "time")]
    public Int64 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private Int32 _DeviceId;
    /// <summary>关联设备。映射优先级：1.MAC精确匹配 2.DeviceOnline.IP查DeviceOnline.DeviceId 3.Device.FindByIp取最近</summary>
    [DisplayName("关联设备")]
    [Description("关联设备。映射优先级：1.MAC精确匹配 2.DeviceOnline.IP查DeviceOnline.DeviceId 3.Device.FindByIp取最近")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("DeviceId", "关联设备。映射优先级：1.MAC精确匹配 2.DeviceOnline.IP查DeviceOnline.DeviceId 3.Device.FindByIp取最近", "")]
    public Int32 DeviceId { get => _DeviceId; set { if (OnPropertyChanging("DeviceId", value)) { _DeviceId = value; OnPropertyChanged("DeviceId"); } } }

    private Int32 _MemberId;
    /// <summary>冗余所属用户。便于按用户筛选统计，避免联表查询</summary>
    [DisplayName("冗余所属用户")]
    [Description("冗余所属用户。便于按用户筛选统计，避免联表查询")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("MemberId", "冗余所属用户。便于按用户筛选统计，避免联表查询", "")]
    public Int32 MemberId { get => _MemberId; set { if (OnPropertyChanging("MemberId", value)) { _MemberId = value; OnPropertyChanged("MemberId"); } } }

    private Int32 _GroupId;
    /// <summary>冗余所属分组。便于按分组筛选统计</summary>
    [DisplayName("冗余所属分组")]
    [Description("冗余所属分组。便于按分组筛选统计")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("GroupId", "冗余所属分组。便于按分组筛选统计", "")]
    public Int32 GroupId { get => _GroupId; set { if (OnPropertyChanging("GroupId", value)) { _GroupId = value; OnPropertyChanged("GroupId"); } } }

    private String? _IP;
    /// <summary>采集时的IP。冗余存储，事后若发现映射错误可按IP+时间修正。次要映射键</summary>
    [DisplayName("采集时的IP")]
    [Description("采集时的IP。冗余存储，事后若发现映射错误可按IP+时间修正。次要映射键")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("IP", "采集时的IP。冗余存储，事后若发现映射错误可按IP+时间修正。次要映射键", "")]
    public String? IP { get => _IP; set { if (OnPropertyChanging("IP", value)) { _IP = value; OnPropertyChanged("IP"); } } }

    private Int64 _RxBytes;
    /// <summary>本分钟接收字节。每分钟差值=该设备下行速率。峰值时刻与视频播放/大文件下载时段重合</summary>
    [DisplayName("本分钟接收字节")]
    [Description("本分钟接收字节。每分钟差值=该设备下行速率。峰值时刻与视频播放/大文件下载时段重合")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxBytes", "本分钟接收字节。每分钟差值=该设备下行速率。峰值时刻与视频播放/大文件下载时段重合", "")]
    public Int64 RxBytes { get => _RxBytes; set { if (OnPropertyChanging("RxBytes", value)) { _RxBytes = value; OnPropertyChanged("RxBytes"); } } }

    private Int64 _TxBytes;
    /// <summary>本分钟发送字节。上行/下行比例反转→P2P上传或直播推流</summary>
    [DisplayName("本分钟发送字节")]
    [Description("本分钟发送字节。上行/下行比例反转→P2P上传或直播推流")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxBytes", "本分钟发送字节。上行/下行比例反转→P2P上传或直播推流", "")]
    public Int64 TxBytes { get => _TxBytes; set { if (OnPropertyChanging("TxBytes", value)) { _TxBytes = value; OnPropertyChanged("TxBytes"); } } }

    private Int64 _RxPackets;
    /// <summary>本分钟接收包数。小包率=RxPackets*512<RxBytes→大包下载正常；反之为小包应用(DNS/游戏/聊天)</summary>
    [DisplayName("本分钟接收包数")]
    [Description("本分钟接收包数。小包率=RxPackets*512<RxBytes→大包下载正常；反之为小包应用(DNS/游戏/聊天)")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxPackets", "本分钟接收包数。小包率=RxPackets*512<RxBytes→大包下载正常；反之为小包应用(DNS/游戏/聊天)", "")]
    public Int64 RxPackets { get => _RxPackets; set { if (OnPropertyChanging("RxPackets", value)) { _RxPackets = value; OnPropertyChanged("RxPackets"); } } }

    private Int64 _TxPackets;
    /// <summary>本分钟发送包数</summary>
    [DisplayName("本分钟发送包数")]
    [Description("本分钟发送包数")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxPackets", "本分钟发送包数", "")]
    public Int64 TxPackets { get => _TxPackets; set { if (OnPropertyChanging("TxPackets", value)) { _TxPackets = value; OnPropertyChanged("TxPackets"); } } }

    private Int32 _ConnCount;
    /// <summary>当前活跃连接数。来自Linux nf_conntrack，每分钟采集。设备列表页面的连接数即为此字段每分钟同步到DeviceOnline的ConnCount。手机正常50-150；>500→P2P/BT下载；>2000→疑似DDoS僵尸或挖矿木马</summary>
    [DisplayName("当前活跃连接数")]
    [Description("当前活跃连接数。来自Linux nf_conntrack，每分钟采集。设备列表页面的连接数即为此字段每分钟同步到DeviceOnline的ConnCount。手机正常50-150；>500→P2P/BT下载；>2000→疑似DDoS僵尸或挖矿木马")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("ConnCount", "当前活跃连接数。来自Linux nf_conntrack，每分钟采集。设备列表页面的连接数即为此字段每分钟同步到DeviceOnline的ConnCount。手机正常50-150；>500→P2P/BT下载；>2000→疑似DDoS僵尸或挖矿木马", "")]
    public Int32 ConnCount { get => _ConnCount; set { if (OnPropertyChanging("ConnCount", value)) { _ConnCount = value; OnPropertyChanged("ConnCount"); } } }

    private Int32 _NewConnRate;
    /// <summary>本分钟新建连接数。正常<100；>300→P2P连接建立；>1000→端口扫描攻击特征，需立即关注</summary>
    [DisplayName("本分钟新建连接数")]
    [Description("本分钟新建连接数。正常<100；>300→P2P连接建立；>1000→端口扫描攻击特征，需立即关注")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("NewConnRate", "本分钟新建连接数。正常<100；>300→P2P连接建立；>1000→端口扫描攻击特征，需立即关注", "")]
    public Int32 NewConnRate { get => _NewConnRate; set { if (OnPropertyChanging("NewConnRate", value)) { _NewConnRate = value; OnPropertyChanged("NewConnRate"); } } }

    private Int32 _DnsQueries;
    /// <summary>DNS查询次数。来自dnsmasq日志。正常50-200/分钟；>500→域名扫描或DNS隧道</summary>
    [DisplayName("DNS查询次数")]
    [Description("DNS查询次数。来自dnsmasq日志。正常50-200/分钟；>500→域名扫描或DNS隧道")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("DnsQueries", "DNS查询次数。来自dnsmasq日志。正常50-200/分钟；>500→域名扫描或DNS隧道", "")]
    public Int32 DnsQueries { get => _DnsQueries; set { if (OnPropertyChanging("DnsQueries", value)) { _DnsQueries = value; OnPropertyChanged("DnsQueries"); } } }

    private Int32 _BlockedCount;
    /// <summary>防火墙拦截数。安全策略命中量。持续增长→该设备正在访问黑名单域名/IP，安全风险</summary>
    [DisplayName("防火墙拦截数")]
    [Description("防火墙拦截数。安全策略命中量。持续增长→该设备正在访问黑名单域名/IP，安全风险")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("BlockedCount", "防火墙拦截数。安全策略命中量。持续增长→该设备正在访问黑名单域名/IP，安全风险", "")]
    public Int32 BlockedCount { get => _BlockedCount; set { if (OnPropertyChanging("BlockedCount", value)) { _BlockedCount = value; OnPropertyChanged("BlockedCount"); } } }

    private Int32 _TcpRetrans;
    /// <summary>TCP重传次数。来自conntrack统计。重传率>5%→该设备WiFi信号弱或网线质量差，用户体验严重下降</summary>
    [DisplayName("TCP重传次数")]
    [Description("TCP重传次数。来自conntrack统计。重传率>5%→该设备WiFi信号弱或网线质量差，用户体验严重下降")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TcpRetrans", "TCP重传次数。来自conntrack统计。重传率>5%→该设备WiFi信号弱或网线质量差，用户体验严重下降", "")]
    public Int32 TcpRetrans { get => _TcpRetrans; set { if (OnPropertyChanging("TcpRetrans", value)) { _TcpRetrans = value; OnPropertyChanged("TcpRetrans"); } } }

    private Int32 _AvgRtt;
    /// <summary>平均往返时延。毫秒，通过ping/tcping统计。<10ms极佳；>100ms明显延迟；>500ms基本不可用。用于定位WiFi干扰或运营商问题</summary>
    [DisplayName("平均往返时延")]
    [Description("平均往返时延。毫秒，通过ping/tcping统计。<10ms极佳；>100ms明显延迟；>500ms基本不可用。用于定位WiFi干扰或运营商问题")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("AvgRtt", "平均往返时延。毫秒，通过ping/tcping统计。<10ms极佳；>100ms明显延迟；>500ms基本不可用。用于定位WiFi干扰或运营商问题", "")]
    public Int32 AvgRtt { get => _AvgRtt; set { if (OnPropertyChanging("AvgRtt", value)) { _AvgRtt = value; OnPropertyChanged("AvgRtt"); } } }

    private DateTime _StatTime;
    /// <summary>统计时间。精确到分钟</summary>
    [DisplayName("统计时间")]
    [Description("统计时间。精确到分钟")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("StatTime", "统计时间。精确到分钟", "")]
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
            "DeviceId" => _DeviceId,
            "MemberId" => _MemberId,
            "GroupId" => _GroupId,
            "IP" => _IP,
            "RxBytes" => _RxBytes,
            "TxBytes" => _TxBytes,
            "RxPackets" => _RxPackets,
            "TxPackets" => _TxPackets,
            "ConnCount" => _ConnCount,
            "NewConnRate" => _NewConnRate,
            "DnsQueries" => _DnsQueries,
            "BlockedCount" => _BlockedCount,
            "TcpRetrans" => _TcpRetrans,
            "AvgRtt" => _AvgRtt,
            "StatTime" => _StatTime,
            "CreateTime" => _CreateTime,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToLong(); break;
                case "DeviceId": _DeviceId = value.ToInt(); break;
                case "MemberId": _MemberId = value.ToInt(); break;
                case "GroupId": _GroupId = value.ToInt(); break;
                case "IP": _IP = Convert.ToString(value); break;
                case "RxBytes": _RxBytes = value.ToLong(); break;
                case "TxBytes": _TxBytes = value.ToLong(); break;
                case "RxPackets": _RxPackets = value.ToLong(); break;
                case "TxPackets": _TxPackets = value.ToLong(); break;
                case "ConnCount": _ConnCount = value.ToInt(); break;
                case "NewConnRate": _NewConnRate = value.ToInt(); break;
                case "DnsQueries": _DnsQueries = value.ToInt(); break;
                case "BlockedCount": _BlockedCount = value.ToInt(); break;
                case "TcpRetrans": _TcpRetrans = value.ToInt(); break;
                case "AvgRtt": _AvgRtt = value.ToInt(); break;
                case "StatTime": _StatTime = value.ToDateTime(); break;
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
    public static DeviceStat? FindById(Int64 id)
    {
        if (id < 0) return null;

        return Find(_.Id == id);
    }

    /// <summary>根据关联设备查找</summary>
    /// <param name="deviceId">关联设备</param>
    /// <returns>实体列表</returns>
    public static IList<DeviceStat> FindAllByDeviceId(Int32 deviceId)
    {
        if (deviceId < 0) return [];

        return FindAll(_.DeviceId == deviceId);
    }

    /// <summary>根据采集时的IP查找</summary>
    /// <param name="ip">采集时的IP</param>
    /// <returns>实体列表</returns>
    public static IList<DeviceStat> FindAllByIP(String? ip)
    {
        if (ip == null) return [];

        return FindAll(_.IP == ip);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="deviceId">关联设备。映射优先级：1.MAC精确匹配 2.DeviceOnline.IP查DeviceOnline.DeviceId 3.Device.FindByIp取最近</param>
    /// <param name="ip">采集时的IP。冗余存储，事后若发现映射错误可按IP+时间修正。次要映射键</param>
    /// <param name="statTime">统计时间。精确到分钟</param>
    /// <param name="start">编号开始</param>
    /// <param name="end">编号结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<DeviceStat> Search(Int32 deviceId, String? ip, DateTime statTime, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (deviceId >= 0) exp &= _.DeviceId == deviceId;
        if (!ip.IsNullOrEmpty()) exp &= _.IP == ip;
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
    /// <summary>取得设备分钟统计字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号。雪花ID，按天分表</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>关联设备。映射优先级：1.MAC精确匹配 2.DeviceOnline.IP查DeviceOnline.DeviceId 3.Device.FindByIp取最近</summary>
        public static readonly Field DeviceId = FindByName("DeviceId");

        /// <summary>冗余所属用户。便于按用户筛选统计，避免联表查询</summary>
        public static readonly Field MemberId = FindByName("MemberId");

        /// <summary>冗余所属分组。便于按分组筛选统计</summary>
        public static readonly Field GroupId = FindByName("GroupId");

        /// <summary>采集时的IP。冗余存储，事后若发现映射错误可按IP+时间修正。次要映射键</summary>
        public static readonly Field IP = FindByName("IP");

        /// <summary>本分钟接收字节。每分钟差值=该设备下行速率。峰值时刻与视频播放/大文件下载时段重合</summary>
        public static readonly Field RxBytes = FindByName("RxBytes");

        /// <summary>本分钟发送字节。上行/下行比例反转→P2P上传或直播推流</summary>
        public static readonly Field TxBytes = FindByName("TxBytes");

        /// <summary>本分钟接收包数。小包率=RxPackets*512<RxBytes→大包下载正常；反之为小包应用(DNS/游戏/聊天)</summary>
        public static readonly Field RxPackets = FindByName("RxPackets");

        /// <summary>本分钟发送包数</summary>
        public static readonly Field TxPackets = FindByName("TxPackets");

        /// <summary>当前活跃连接数。来自Linux nf_conntrack，每分钟采集。设备列表页面的连接数即为此字段每分钟同步到DeviceOnline的ConnCount。手机正常50-150；>500→P2P/BT下载；>2000→疑似DDoS僵尸或挖矿木马</summary>
        public static readonly Field ConnCount = FindByName("ConnCount");

        /// <summary>本分钟新建连接数。正常<100；>300→P2P连接建立；>1000→端口扫描攻击特征，需立即关注</summary>
        public static readonly Field NewConnRate = FindByName("NewConnRate");

        /// <summary>DNS查询次数。来自dnsmasq日志。正常50-200/分钟；>500→域名扫描或DNS隧道</summary>
        public static readonly Field DnsQueries = FindByName("DnsQueries");

        /// <summary>防火墙拦截数。安全策略命中量。持续增长→该设备正在访问黑名单域名/IP，安全风险</summary>
        public static readonly Field BlockedCount = FindByName("BlockedCount");

        /// <summary>TCP重传次数。来自conntrack统计。重传率>5%→该设备WiFi信号弱或网线质量差，用户体验严重下降</summary>
        public static readonly Field TcpRetrans = FindByName("TcpRetrans");

        /// <summary>平均往返时延。毫秒，通过ping/tcping统计。<10ms极佳；>100ms明显延迟；>500ms基本不可用。用于定位WiFi干扰或运营商问题</summary>
        public static readonly Field AvgRtt = FindByName("AvgRtt");

        /// <summary>统计时间。精确到分钟</summary>
        public static readonly Field StatTime = FindByName("StatTime");

        /// <summary>创建时间</summary>
        public static readonly Field CreateTime = FindByName("CreateTime");

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }

    /// <summary>取得设备分钟统计字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号。雪花ID，按天分表</summary>
        public const String Id = "Id";

        /// <summary>关联设备。映射优先级：1.MAC精确匹配 2.DeviceOnline.IP查DeviceOnline.DeviceId 3.Device.FindByIp取最近</summary>
        public const String DeviceId = "DeviceId";

        /// <summary>冗余所属用户。便于按用户筛选统计，避免联表查询</summary>
        public const String MemberId = "MemberId";

        /// <summary>冗余所属分组。便于按分组筛选统计</summary>
        public const String GroupId = "GroupId";

        /// <summary>采集时的IP。冗余存储，事后若发现映射错误可按IP+时间修正。次要映射键</summary>
        public const String IP = "IP";

        /// <summary>本分钟接收字节。每分钟差值=该设备下行速率。峰值时刻与视频播放/大文件下载时段重合</summary>
        public const String RxBytes = "RxBytes";

        /// <summary>本分钟发送字节。上行/下行比例反转→P2P上传或直播推流</summary>
        public const String TxBytes = "TxBytes";

        /// <summary>本分钟接收包数。小包率=RxPackets*512<RxBytes→大包下载正常；反之为小包应用(DNS/游戏/聊天)</summary>
        public const String RxPackets = "RxPackets";

        /// <summary>本分钟发送包数</summary>
        public const String TxPackets = "TxPackets";

        /// <summary>当前活跃连接数。来自Linux nf_conntrack，每分钟采集。设备列表页面的连接数即为此字段每分钟同步到DeviceOnline的ConnCount。手机正常50-150；>500→P2P/BT下载；>2000→疑似DDoS僵尸或挖矿木马</summary>
        public const String ConnCount = "ConnCount";

        /// <summary>本分钟新建连接数。正常<100；>300→P2P连接建立；>1000→端口扫描攻击特征，需立即关注</summary>
        public const String NewConnRate = "NewConnRate";

        /// <summary>DNS查询次数。来自dnsmasq日志。正常50-200/分钟；>500→域名扫描或DNS隧道</summary>
        public const String DnsQueries = "DnsQueries";

        /// <summary>防火墙拦截数。安全策略命中量。持续增长→该设备正在访问黑名单域名/IP，安全风险</summary>
        public const String BlockedCount = "BlockedCount";

        /// <summary>TCP重传次数。来自conntrack统计。重传率>5%→该设备WiFi信号弱或网线质量差，用户体验严重下降</summary>
        public const String TcpRetrans = "TcpRetrans";

        /// <summary>平均往返时延。毫秒，通过ping/tcping统计。<10ms极佳；>100ms明显延迟；>500ms基本不可用。用于定位WiFi干扰或运营商问题</summary>
        public const String AvgRtt = "AvgRtt";

        /// <summary>统计时间。精确到分钟</summary>
        public const String StatTime = "StatTime";

        /// <summary>创建时间</summary>
        public const String CreateTime = "CreateTime";
    }
    #endregion
}
