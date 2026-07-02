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

/// <summary>网口分钟统计。每分钟从/proc/net/dev采集，按天分表。记录网口级流量和硬件错误，是网络健康诊断的基础数据</summary>
[Serializable]
[DataObject]
[Description("网口分钟统计。每分钟从/proc/net/dev采集，按天分表。记录网口级流量和硬件错误，是网络健康诊断的基础数据")]
[BindIndex("IX_InterfaceStat_InterfaceName_Id", false, "InterfaceName,Id")]
[BindIndex("IX_InterfaceStat_StatTime", false, "StatTime")]
[BindTable("InterfaceStat", Description = "网口分钟统计。每分钟从/proc/net/dev采集，按天分表。记录网口级流量和硬件错误，是网络健康诊断的基础数据", ConnName = "RainbowStat", DbType = DatabaseType.None)]
public partial class InterfaceStat
{
    #region 属性
    private Int64 _Id;
    /// <summary>编号。雪花ID=分钟级时间戳，按天分表自动清理旧数据</summary>
    [DisplayName("编号")]
    [Description("编号。雪花ID=分钟级时间戳，按天分表自动清理旧数据")]
    [DataObjectField(true, false, false, 0)]
    [BindColumn("Id", "编号。雪花ID=分钟级时间戳，按天分表自动清理旧数据", "", DataScale = "time")]
    public Int64 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _InterfaceName;
    /// <summary>网口名。如eth0/ppp0/br-lan。关联WanInterface.Name进行多线路分析</summary>
    [DisplayName("网口名")]
    [Description("网口名。如eth0/ppp0/br-lan。关联WanInterface.Name进行多线路分析")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("InterfaceName", "网口名。如eth0/ppp0/br-lan。关联WanInterface.Name进行多线路分析", "")]
    public String? InterfaceName { get => _InterfaceName; set { if (OnPropertyChanging("InterfaceName", value)) { _InterfaceName = value; OnPropertyChanged("InterfaceName"); } } }

    private Int64 _RxBytes;
    /// <summary>接收字节数。每秒变化率=下行带宽占用。持续满载→运营商带宽不足或大流量下载，需升级套餐</summary>
    [DisplayName("接收字节数")]
    [Description("接收字节数。每秒变化率=下行带宽占用。持续满载→运营商带宽不足或大流量下载，需升级套餐")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxBytes", "接收字节数。每秒变化率=下行带宽占用。持续满载→运营商带宽不足或大流量下载，需升级套餐", "")]
    public Int64 RxBytes { get => _RxBytes; set { if (OnPropertyChanging("RxBytes", value)) { _RxBytes = value; OnPropertyChanged("RxBytes"); } } }

    private Int64 _RxPackets;
    /// <summary>接收包数。配合RxBytes得平均包大小=RxBytes/RxPackets。均值<200字节且包量巨大→疑似DDoS小包攻击或DNS放大</summary>
    [DisplayName("接收包数")]
    [Description("接收包数。配合RxBytes得平均包大小=RxBytes/RxPackets。均值<200字节且包量巨大→疑似DDoS小包攻击或DNS放大")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxPackets", "接收包数。配合RxBytes得平均包大小=RxBytes/RxPackets。均值<200字节且包量巨大→疑似DDoS小包攻击或DNS放大", "")]
    public Int64 RxPackets { get => _RxPackets; set { if (OnPropertyChanging("RxPackets", value)) { _RxPackets = value; OnPropertyChanged("RxPackets"); } } }

    private Int64 _RxErrors;
    /// <summary>接收硬件错误。CRC校验失败。正常恒为0；持续增长→网线老化/光模块故障/网卡硬件问题，需物理排查</summary>
    [DisplayName("接收硬件错误")]
    [Description("接收硬件错误。CRC校验失败。正常恒为0；持续增长→网线老化/光模块故障/网卡硬件问题，需物理排查")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxErrors", "接收硬件错误。CRC校验失败。正常恒为0；持续增长→网线老化/光模块故障/网卡硬件问题，需物理排查", "")]
    public Int64 RxErrors { get => _RxErrors; set { if (OnPropertyChanging("RxErrors", value)) { _RxErrors = value; OnPropertyChanged("RxErrors"); } } }

    private Int64 _RxDropped;
    /// <summary>接收丢包。内核缓冲区溢出丢弃。持续增长→CPU来不及处理，需调大ring buffer或升级CPU。用户感知为卡顿/断流</summary>
    [DisplayName("接收丢包")]
    [Description("接收丢包。内核缓冲区溢出丢弃。持续增长→CPU来不及处理，需调大ring buffer或升级CPU。用户感知为卡顿/断流")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxDropped", "接收丢包。内核缓冲区溢出丢弃。持续增长→CPU来不及处理，需调大ring buffer或升级CPU。用户感知为卡顿/断流", "")]
    public Int64 RxDropped { get => _RxDropped; set { if (OnPropertyChanging("RxDropped", value)) { _RxDropped = value; OnPropertyChanged("RxDropped"); } } }

    private Int64 _RxFifo;
    /// <summary>接收FIFO溢出。网卡硬件缓冲区溢出，比RxDropped更底层。增长→PCIe带宽不足或中断合并配置不当</summary>
    [DisplayName("接收FIFO溢出")]
    [Description("接收FIFO溢出。网卡硬件缓冲区溢出，比RxDropped更底层。增长→PCIe带宽不足或中断合并配置不当")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxFifo", "接收FIFO溢出。网卡硬件缓冲区溢出，比RxDropped更底层。增长→PCIe带宽不足或中断合并配置不当", "")]
    public Int64 RxFifo { get => _RxFifo; set { if (OnPropertyChanging("RxFifo", value)) { _RxFifo = value; OnPropertyChanged("RxFifo"); } } }

    private Int64 _RxFrame;
    /// <summary>帧对齐错误。主因=双工模式不匹配(一端全双工一端半双工)。增长→检查网口协商速率和双工模式</summary>
    [DisplayName("帧对齐错误")]
    [Description("帧对齐错误。主因=双工模式不匹配(一端全双工一端半双工)。增长→检查网口协商速率和双工模式")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxFrame", "帧对齐错误。主因=双工模式不匹配(一端全双工一端半双工)。增长→检查网口协商速率和双工模式", "")]
    public Int64 RxFrame { get => _RxFrame; set { if (OnPropertyChanging("RxFrame", value)) { _RxFrame = value; OnPropertyChanged("RxFrame"); } } }

    private Int64 _RxMulticast;
    /// <summary>接收组播包。家庭场景=IPTV/局域网设备发现(mDNS/SSDP)。异常暴增→组播风暴，需检查IGMP Snooping</summary>
    [DisplayName("接收组播包")]
    [Description("接收组播包。家庭场景=IPTV/局域网设备发现(mDNS/SSDP)。异常暴增→组播风暴，需检查IGMP Snooping")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("RxMulticast", "接收组播包。家庭场景=IPTV/局域网设备发现(mDNS/SSDP)。异常暴增→组播风暴，需检查IGMP Snooping", "")]
    public Int64 RxMulticast { get => _RxMulticast; set { if (OnPropertyChanging("RxMulticast", value)) { _RxMulticast = value; OnPropertyChanged("RxMulticast"); } } }

    private Int64 _TxBytes;
    /// <summary>发送字节数。上行带宽占用。P2P上传或视频推流会显著推高</summary>
    [DisplayName("发送字节数")]
    [Description("发送字节数。上行带宽占用。P2P上传或视频推流会显著推高")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxBytes", "发送字节数。上行带宽占用。P2P上传或视频推流会显著推高", "")]
    public Int64 TxBytes { get => _TxBytes; set { if (OnPropertyChanging("TxBytes", value)) { _TxBytes = value; OnPropertyChanged("TxBytes"); } } }

    private Int64 _TxPackets;
    /// <summary>发送包数。小包率偏高→可能是syn flood或扫描行为</summary>
    [DisplayName("发送包数")]
    [Description("发送包数。小包率偏高→可能是syn flood或扫描行为")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxPackets", "发送包数。小包率偏高→可能是syn flood或扫描行为", "")]
    public Int64 TxPackets { get => _TxPackets; set { if (OnPropertyChanging("TxPackets", value)) { _TxPackets = value; OnPropertyChanged("TxPackets"); } } }

    private Int64 _TxErrors;
    /// <summary>发送硬件错误。正常恒为0；增长→网卡驱动bug或DMA故障</summary>
    [DisplayName("发送硬件错误")]
    [Description("发送硬件错误。正常恒为0；增长→网卡驱动bug或DMA故障")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxErrors", "发送硬件错误。正常恒为0；增长→网卡驱动bug或DMA故障", "")]
    public Int64 TxErrors { get => _TxErrors; set { if (OnPropertyChanging("TxErrors", value)) { _TxErrors = value; OnPropertyChanged("TxErrors"); } } }

    private Int64 _TxDropped;
    /// <summary>发送丢包。发送队列满丢弃=出口拥塞最直接证据。持续增长→带宽不足或QoS队列太小，需限速或升级</summary>
    [DisplayName("发送丢包")]
    [Description("发送丢包。发送队列满丢弃=出口拥塞最直接证据。持续增长→带宽不足或QoS队列太小，需限速或升级")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxDropped", "发送丢包。发送队列满丢弃=出口拥塞最直接证据。持续增长→带宽不足或QoS队列太小，需限速或升级", "")]
    public Int64 TxDropped { get => _TxDropped; set { if (OnPropertyChanging("TxDropped", value)) { _TxDropped = value; OnPropertyChanged("TxDropped"); } } }

    private Int64 _TxFifo;
    /// <summary>发送FIFO溢出。发送方向硬件缓冲区溢出</summary>
    [DisplayName("发送FIFO溢出")]
    [Description("发送FIFO溢出。发送方向硬件缓冲区溢出")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxFifo", "发送FIFO溢出。发送方向硬件缓冲区溢出", "")]
    public Int64 TxFifo { get => _TxFifo; set { if (OnPropertyChanging("TxFifo", value)) { _TxFifo = value; OnPropertyChanged("TxFifo"); } } }

    private Int64 _TxCarrier;
    /// <summary>载波丢失计数。网线物理断开/松动的直接证据。相邻两次差值>0→此刻发生链路断开，是断网告警最快触发条件</summary>
    [DisplayName("载波丢失计数")]
    [Description("载波丢失计数。网线物理断开/松动的直接证据。相邻两次差值>0→此刻发生链路断开，是断网告警最快触发条件")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxCarrier", "载波丢失计数。网线物理断开/松动的直接证据。相邻两次差值>0→此刻发生链路断开，是断网告警最快触发条件", "")]
    public Int64 TxCarrier { get => _TxCarrier; set { if (OnPropertyChanging("TxCarrier", value)) { _TxCarrier = value; OnPropertyChanged("TxCarrier"); } } }

    private Int64 _TxColls;
    /// <summary>发送碰撞次数。全双工交换机环境恒为0。增长→网口半双工或接入集线器</summary>
    [DisplayName("发送碰撞次数")]
    [Description("发送碰撞次数。全双工交换机环境恒为0。增长→网口半双工或接入集线器")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("TxColls", "发送碰撞次数。全双工交换机环境恒为0。增长→网口半双工或接入集线器", "")]
    public Int64 TxColls { get => _TxColls; set { if (OnPropertyChanging("TxColls", value)) { _TxColls = value; OnPropertyChanged("TxColls"); } } }

    private DateTime _StatTime;
    /// <summary>统计时间。精确到分钟，如2026-07-02 14:30:00</summary>
    [DisplayName("统计时间")]
    [Description("统计时间。精确到分钟，如2026-07-02 14:30:00")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("StatTime", "统计时间。精确到分钟，如2026-07-02 14:30:00", "")]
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
            "InterfaceName" => _InterfaceName,
            "RxBytes" => _RxBytes,
            "RxPackets" => _RxPackets,
            "RxErrors" => _RxErrors,
            "RxDropped" => _RxDropped,
            "RxFifo" => _RxFifo,
            "RxFrame" => _RxFrame,
            "RxMulticast" => _RxMulticast,
            "TxBytes" => _TxBytes,
            "TxPackets" => _TxPackets,
            "TxErrors" => _TxErrors,
            "TxDropped" => _TxDropped,
            "TxFifo" => _TxFifo,
            "TxCarrier" => _TxCarrier,
            "TxColls" => _TxColls,
            "StatTime" => _StatTime,
            "CreateTime" => _CreateTime,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToLong(); break;
                case "InterfaceName": _InterfaceName = Convert.ToString(value); break;
                case "RxBytes": _RxBytes = value.ToLong(); break;
                case "RxPackets": _RxPackets = value.ToLong(); break;
                case "RxErrors": _RxErrors = value.ToLong(); break;
                case "RxDropped": _RxDropped = value.ToLong(); break;
                case "RxFifo": _RxFifo = value.ToLong(); break;
                case "RxFrame": _RxFrame = value.ToLong(); break;
                case "RxMulticast": _RxMulticast = value.ToLong(); break;
                case "TxBytes": _TxBytes = value.ToLong(); break;
                case "TxPackets": _TxPackets = value.ToLong(); break;
                case "TxErrors": _TxErrors = value.ToLong(); break;
                case "TxDropped": _TxDropped = value.ToLong(); break;
                case "TxFifo": _TxFifo = value.ToLong(); break;
                case "TxCarrier": _TxCarrier = value.ToLong(); break;
                case "TxColls": _TxColls = value.ToLong(); break;
                case "StatTime": _StatTime = value.ToDateTime(); break;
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
    public static InterfaceStat? FindById(Int64 id)
    {
        if (id < 0) return null;

        return Find(_.Id == id);
    }

    /// <summary>根据网口名查找</summary>
    /// <param name="interfaceName">网口名</param>
    /// <returns>实体列表</returns>
    public static IList<InterfaceStat> FindAllByInterfaceName(String? interfaceName)
    {
        if (interfaceName == null) return [];

        return FindAll(_.InterfaceName == interfaceName);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="interfaceName">网口名。如eth0/ppp0/br-lan。关联WanInterface.Name进行多线路分析</param>
    /// <param name="statTime">统计时间。精确到分钟，如2026-07-02 14:30:00</param>
    /// <param name="start">编号开始</param>
    /// <param name="end">编号结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<InterfaceStat> Search(String? interfaceName, DateTime statTime, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (!interfaceName.IsNullOrEmpty()) exp &= _.InterfaceName == interfaceName;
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
    /// <summary>取得网口分钟统计字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号。雪花ID=分钟级时间戳，按天分表自动清理旧数据</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>网口名。如eth0/ppp0/br-lan。关联WanInterface.Name进行多线路分析</summary>
        public static readonly Field InterfaceName = FindByName("InterfaceName");

        /// <summary>接收字节数。每秒变化率=下行带宽占用。持续满载→运营商带宽不足或大流量下载，需升级套餐</summary>
        public static readonly Field RxBytes = FindByName("RxBytes");

        /// <summary>接收包数。配合RxBytes得平均包大小=RxBytes/RxPackets。均值<200字节且包量巨大→疑似DDoS小包攻击或DNS放大</summary>
        public static readonly Field RxPackets = FindByName("RxPackets");

        /// <summary>接收硬件错误。CRC校验失败。正常恒为0；持续增长→网线老化/光模块故障/网卡硬件问题，需物理排查</summary>
        public static readonly Field RxErrors = FindByName("RxErrors");

        /// <summary>接收丢包。内核缓冲区溢出丢弃。持续增长→CPU来不及处理，需调大ring buffer或升级CPU。用户感知为卡顿/断流</summary>
        public static readonly Field RxDropped = FindByName("RxDropped");

        /// <summary>接收FIFO溢出。网卡硬件缓冲区溢出，比RxDropped更底层。增长→PCIe带宽不足或中断合并配置不当</summary>
        public static readonly Field RxFifo = FindByName("RxFifo");

        /// <summary>帧对齐错误。主因=双工模式不匹配(一端全双工一端半双工)。增长→检查网口协商速率和双工模式</summary>
        public static readonly Field RxFrame = FindByName("RxFrame");

        /// <summary>接收组播包。家庭场景=IPTV/局域网设备发现(mDNS/SSDP)。异常暴增→组播风暴，需检查IGMP Snooping</summary>
        public static readonly Field RxMulticast = FindByName("RxMulticast");

        /// <summary>发送字节数。上行带宽占用。P2P上传或视频推流会显著推高</summary>
        public static readonly Field TxBytes = FindByName("TxBytes");

        /// <summary>发送包数。小包率偏高→可能是syn flood或扫描行为</summary>
        public static readonly Field TxPackets = FindByName("TxPackets");

        /// <summary>发送硬件错误。正常恒为0；增长→网卡驱动bug或DMA故障</summary>
        public static readonly Field TxErrors = FindByName("TxErrors");

        /// <summary>发送丢包。发送队列满丢弃=出口拥塞最直接证据。持续增长→带宽不足或QoS队列太小，需限速或升级</summary>
        public static readonly Field TxDropped = FindByName("TxDropped");

        /// <summary>发送FIFO溢出。发送方向硬件缓冲区溢出</summary>
        public static readonly Field TxFifo = FindByName("TxFifo");

        /// <summary>载波丢失计数。网线物理断开/松动的直接证据。相邻两次差值>0→此刻发生链路断开，是断网告警最快触发条件</summary>
        public static readonly Field TxCarrier = FindByName("TxCarrier");

        /// <summary>发送碰撞次数。全双工交换机环境恒为0。增长→网口半双工或接入集线器</summary>
        public static readonly Field TxColls = FindByName("TxColls");

        /// <summary>统计时间。精确到分钟，如2026-07-02 14:30:00</summary>
        public static readonly Field StatTime = FindByName("StatTime");

        /// <summary>创建时间</summary>
        public static readonly Field CreateTime = FindByName("CreateTime");

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }

    /// <summary>取得网口分钟统计字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号。雪花ID=分钟级时间戳，按天分表自动清理旧数据</summary>
        public const String Id = "Id";

        /// <summary>网口名。如eth0/ppp0/br-lan。关联WanInterface.Name进行多线路分析</summary>
        public const String InterfaceName = "InterfaceName";

        /// <summary>接收字节数。每秒变化率=下行带宽占用。持续满载→运营商带宽不足或大流量下载，需升级套餐</summary>
        public const String RxBytes = "RxBytes";

        /// <summary>接收包数。配合RxBytes得平均包大小=RxBytes/RxPackets。均值<200字节且包量巨大→疑似DDoS小包攻击或DNS放大</summary>
        public const String RxPackets = "RxPackets";

        /// <summary>接收硬件错误。CRC校验失败。正常恒为0；持续增长→网线老化/光模块故障/网卡硬件问题，需物理排查</summary>
        public const String RxErrors = "RxErrors";

        /// <summary>接收丢包。内核缓冲区溢出丢弃。持续增长→CPU来不及处理，需调大ring buffer或升级CPU。用户感知为卡顿/断流</summary>
        public const String RxDropped = "RxDropped";

        /// <summary>接收FIFO溢出。网卡硬件缓冲区溢出，比RxDropped更底层。增长→PCIe带宽不足或中断合并配置不当</summary>
        public const String RxFifo = "RxFifo";

        /// <summary>帧对齐错误。主因=双工模式不匹配(一端全双工一端半双工)。增长→检查网口协商速率和双工模式</summary>
        public const String RxFrame = "RxFrame";

        /// <summary>接收组播包。家庭场景=IPTV/局域网设备发现(mDNS/SSDP)。异常暴增→组播风暴，需检查IGMP Snooping</summary>
        public const String RxMulticast = "RxMulticast";

        /// <summary>发送字节数。上行带宽占用。P2P上传或视频推流会显著推高</summary>
        public const String TxBytes = "TxBytes";

        /// <summary>发送包数。小包率偏高→可能是syn flood或扫描行为</summary>
        public const String TxPackets = "TxPackets";

        /// <summary>发送硬件错误。正常恒为0；增长→网卡驱动bug或DMA故障</summary>
        public const String TxErrors = "TxErrors";

        /// <summary>发送丢包。发送队列满丢弃=出口拥塞最直接证据。持续增长→带宽不足或QoS队列太小，需限速或升级</summary>
        public const String TxDropped = "TxDropped";

        /// <summary>发送FIFO溢出。发送方向硬件缓冲区溢出</summary>
        public const String TxFifo = "TxFifo";

        /// <summary>载波丢失计数。网线物理断开/松动的直接证据。相邻两次差值>0→此刻发生链路断开，是断网告警最快触发条件</summary>
        public const String TxCarrier = "TxCarrier";

        /// <summary>发送碰撞次数。全双工交换机环境恒为0。增长→网口半双工或接入集线器</summary>
        public const String TxColls = "TxColls";

        /// <summary>统计时间。精确到分钟，如2026-07-02 14:30:00</summary>
        public const String StatTime = "StatTime";

        /// <summary>创建时间</summary>
        public const String CreateTime = "CreateTime";
    }
    #endregion
}
