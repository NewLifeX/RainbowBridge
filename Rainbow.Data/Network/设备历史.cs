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

/// <summary>设备历史。记录设备上下线和IP/MAC变更等生命周期事件，是AI分析设备行为模式的核心数据源</summary>
[Serializable]
[DataObject]
[Description("设备历史。记录设备上下线和IP/MAC变更等生命周期事件，是AI分析设备行为模式的核心数据源")]
[BindIndex("IX_DeviceHistory_DeviceId_Time", false, "DeviceId,Time")]
[BindIndex("IX_DeviceHistory_Action_Time", false, "Action,Time")]
[BindIndex("IX_DeviceHistory_IP_Time", false, "IP,Time")]
[BindIndex("IX_DeviceHistory_Mac_Time", false, "Mac,Time")]
[BindTable("DeviceHistory", Description = "设备历史。记录设备上下线和IP/MAC变更等生命周期事件，是AI分析设备行为模式的核心数据源", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class DeviceHistory
{
    #region 属性
    private Int64 _Id;
    /// <summary>编号。雪花ID，事件自带时间信息</summary>
    [DisplayName("编号")]
    [Description("编号。雪花ID，事件自带时间信息")]
    [DataObjectField(true, false, false, 0)]
    [BindColumn("Id", "编号。雪花ID，事件自带时间信息", "", DataScale = "time")]
    public Int64 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private Int32 _DeviceId;
    /// <summary>关联设备。事件所属设备</summary>
    [DisplayName("关联设备")]
    [Description("关联设备。事件所属设备")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("DeviceId", "关联设备。事件所属设备", "")]
    public Int32 DeviceId { get => _DeviceId; set { if (OnPropertyChanging("DeviceId", value)) { _DeviceId = value; OnPropertyChanged("DeviceId"); } } }

    private String? _Mac;
    /// <summary>MAC地址。冗余存储，方便设备无关查询</summary>
    [DisplayName("MAC地址")]
    [Description("MAC地址。冗余存储，方便设备无关查询")]
    [DataObjectField(false, false, true, 17)]
    [BindColumn("Mac", "MAC地址。冗余存储，方便设备无关查询", "")]
    public String? Mac { get => _Mac; set { if (OnPropertyChanging("Mac", value)) { _Mac = value; OnPropertyChanged("Mac"); } } }

    private String? _IP;
    /// <summary>IP地址。事件发生时的IP，事后审计可据此关联统计表</summary>
    [DisplayName("IP地址")]
    [Description("IP地址。事件发生时的IP，事后审计可据此关联统计表")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("IP", "IP地址。事件发生时的IP，事后审计可据此关联统计表", "")]
    public String? IP { get => _IP; set { if (OnPropertyChanging("IP", value)) { _IP = value; OnPropertyChanged("IP"); } } }

    private String? _Action;
    /// <summary>事件类型。Online=上线/Offline=下线/IpChanged=IP变更/Reconnect=重连/NewDevice=新设备发现。Online事件发生后设备开始产生流量，Offline后停止</summary>
    [DisplayName("事件类型")]
    [Description("事件类型。Online=上线/Offline=下线/IpChanged=IP变更/Reconnect=重连/NewDevice=新设备发现。Online事件发生后设备开始产生流量，Offline后停止")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("Action", "事件类型。Online=上线/Offline=下线/IpChanged=IP变更/Reconnect=重连/NewDevice=新设备发现。Online事件发生后设备开始产生流量，Offline后停止", "")]
    public String? Action { get => _Action; set { if (OnPropertyChanging("Action", value)) { _Action = value; OnPropertyChanged("Action"); } } }

    private String? _OldIP;
    /// <summary>旧IP。IpChanged事件时记录变更前的IP，用于追踪设备IP变化轨迹</summary>
    [DisplayName("旧IP")]
    [Description("旧IP。IpChanged事件时记录变更前的IP，用于追踪设备IP变化轨迹")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("OldIP", "旧IP。IpChanged事件时记录变更前的IP，用于追踪设备IP变化轨迹", "")]
    public String? OldIP { get => _OldIP; set { if (OnPropertyChanging("OldIP", value)) { _OldIP = value; OnPropertyChanged("OldIP"); } } }

    private String? _HostName;
    /// <summary>主机名。事件时的DHCP/mDNS主机名</summary>
    [DisplayName("主机名")]
    [Description("主机名。事件时的DHCP/mDNS主机名")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("HostName", "主机名。事件时的DHCP/mDNS主机名", "")]
    public String? HostName { get => _HostName; set { if (OnPropertyChanging("HostName", value)) { _HostName = value; OnPropertyChanged("HostName"); } } }

    private String? _Interface;
    /// <summary>所在网口。定位设备连接的物理位置（客厅AP/书房交换机等）</summary>
    [DisplayName("所在网口")]
    [Description("所在网口。定位设备连接的物理位置（客厅AP/书房交换机等）")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("Interface", "所在网口。定位设备连接的物理位置（客厅AP/书房交换机等）", "")]
    public String? Interface { get => _Interface; set { if (OnPropertyChanging("Interface", value)) { _Interface = value; OnPropertyChanged("Interface"); } } }

    private Int32 _Duration;
    /// <summary>在线时长。秒。Offline事件时=本次在线总时长，用于计算日均在线时长</summary>
    [DisplayName("在线时长")]
    [Description("在线时长。秒。Offline事件时=本次在线总时长，用于计算日均在线时长")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Duration", "在线时长。秒。Offline事件时=本次在线总时长，用于计算日均在线时长", "", ItemType = "TimeSpan")]
    public Int32 Duration { get => _Duration; set { if (OnPropertyChanging("Duration", value)) { _Duration = value; OnPropertyChanged("Duration"); } } }

    private DateTime _LeaseExpire;
    /// <summary>租约过期。DHCP租约到期时间，离线事件记录最后一次租约</summary>
    [DisplayName("租约过期")]
    [Description("租约过期。DHCP租约到期时间，离线事件记录最后一次租约")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("LeaseExpire", "租约过期。DHCP租约到期时间，离线事件记录最后一次租约", "")]
    public DateTime LeaseExpire { get => _LeaseExpire; set { if (OnPropertyChanging("LeaseExpire", value)) { _LeaseExpire = value; OnPropertyChanged("LeaseExpire"); } } }

    private DateTime _Time;
    /// <summary>事件时间。精确的事件发生时刻，是时序分析的基础时间轴</summary>
    [DisplayName("事件时间")]
    [Description("事件时间。精确的事件发生时刻，是时序分析的基础时间轴")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("Time", "事件时间。精确的事件发生时刻，是时序分析的基础时间轴", "")]
    public DateTime Time { get => _Time; set { if (OnPropertyChanging("Time", value)) { _Time = value; OnPropertyChanged("Time"); } } }

    private String? _Remark;
    /// <summary>备注。如'租约到期自然下线'、'手动标记离线'、'WiFi信号弱导致断线'</summary>
    [DisplayName("备注")]
    [Description("备注。如'租约到期自然下线'、'手动标记离线'、'WiFi信号弱导致断线'")]
    [DataObjectField(false, false, true, 500)]
    [BindColumn("Remark", "备注。如'租约到期自然下线'、'手动标记离线'、'WiFi信号弱导致断线'", "")]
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
            "DeviceId" => _DeviceId,
            "Mac" => _Mac,
            "IP" => _IP,
            "Action" => _Action,
            "OldIP" => _OldIP,
            "HostName" => _HostName,
            "Interface" => _Interface,
            "Duration" => _Duration,
            "LeaseExpire" => _LeaseExpire,
            "Time" => _Time,
            "Remark" => _Remark,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToLong(); break;
                case "DeviceId": _DeviceId = value.ToInt(); break;
                case "Mac": _Mac = Convert.ToString(value); break;
                case "IP": _IP = Convert.ToString(value); break;
                case "Action": _Action = Convert.ToString(value); break;
                case "OldIP": _OldIP = Convert.ToString(value); break;
                case "HostName": _HostName = Convert.ToString(value); break;
                case "Interface": _Interface = Convert.ToString(value); break;
                case "Duration": _Duration = value.ToInt(); break;
                case "LeaseExpire": _LeaseExpire = value.ToDateTime(); break;
                case "Time": _Time = value.ToDateTime(); break;
                case "Remark": _Remark = Convert.ToString(value); break;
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
    public static DeviceHistory? FindById(Int64 id)
    {
        if (id < 0) return null;

        return Find(_.Id == id);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="deviceId">关联设备。事件所属设备</param>
    /// <param name="mac">MAC地址。冗余存储，方便设备无关查询</param>
    /// <param name="ip">IP地址。事件发生时的IP，事后审计可据此关联统计表</param>
    /// <param name="action">事件类型。Online=上线/Offline=下线/IpChanged=IP变更/Reconnect=重连/NewDevice=新设备发现。Online事件发生后设备开始产生流量，Offline后停止</param>
    /// <param name="time">事件时间。精确的事件发生时刻，是时序分析的基础时间轴</param>
    /// <param name="start">编号开始</param>
    /// <param name="end">编号结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<DeviceHistory> Search(Int32 deviceId, String? mac, String? ip, String? action, DateTime time, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (deviceId >= 0) exp &= _.DeviceId == deviceId;
        if (!mac.IsNullOrEmpty()) exp &= _.Mac == mac;
        if (!ip.IsNullOrEmpty()) exp &= _.IP == ip;
        if (!action.IsNullOrEmpty()) exp &= _.Action == action;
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
    /// <summary>取得设备历史字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号。雪花ID，事件自带时间信息</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>关联设备。事件所属设备</summary>
        public static readonly Field DeviceId = FindByName("DeviceId");

        /// <summary>MAC地址。冗余存储，方便设备无关查询</summary>
        public static readonly Field Mac = FindByName("Mac");

        /// <summary>IP地址。事件发生时的IP，事后审计可据此关联统计表</summary>
        public static readonly Field IP = FindByName("IP");

        /// <summary>事件类型。Online=上线/Offline=下线/IpChanged=IP变更/Reconnect=重连/NewDevice=新设备发现。Online事件发生后设备开始产生流量，Offline后停止</summary>
        public static readonly Field Action = FindByName("Action");

        /// <summary>旧IP。IpChanged事件时记录变更前的IP，用于追踪设备IP变化轨迹</summary>
        public static readonly Field OldIP = FindByName("OldIP");

        /// <summary>主机名。事件时的DHCP/mDNS主机名</summary>
        public static readonly Field HostName = FindByName("HostName");

        /// <summary>所在网口。定位设备连接的物理位置（客厅AP/书房交换机等）</summary>
        public static readonly Field Interface = FindByName("Interface");

        /// <summary>在线时长。秒。Offline事件时=本次在线总时长，用于计算日均在线时长</summary>
        public static readonly Field Duration = FindByName("Duration");

        /// <summary>租约过期。DHCP租约到期时间，离线事件记录最后一次租约</summary>
        public static readonly Field LeaseExpire = FindByName("LeaseExpire");

        /// <summary>事件时间。精确的事件发生时刻，是时序分析的基础时间轴</summary>
        public static readonly Field Time = FindByName("Time");

        /// <summary>备注。如'租约到期自然下线'、'手动标记离线'、'WiFi信号弱导致断线'</summary>
        public static readonly Field Remark = FindByName("Remark");

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }

    /// <summary>取得设备历史字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号。雪花ID，事件自带时间信息</summary>
        public const String Id = "Id";

        /// <summary>关联设备。事件所属设备</summary>
        public const String DeviceId = "DeviceId";

        /// <summary>MAC地址。冗余存储，方便设备无关查询</summary>
        public const String Mac = "Mac";

        /// <summary>IP地址。事件发生时的IP，事后审计可据此关联统计表</summary>
        public const String IP = "IP";

        /// <summary>事件类型。Online=上线/Offline=下线/IpChanged=IP变更/Reconnect=重连/NewDevice=新设备发现。Online事件发生后设备开始产生流量，Offline后停止</summary>
        public const String Action = "Action";

        /// <summary>旧IP。IpChanged事件时记录变更前的IP，用于追踪设备IP变化轨迹</summary>
        public const String OldIP = "OldIP";

        /// <summary>主机名。事件时的DHCP/mDNS主机名</summary>
        public const String HostName = "HostName";

        /// <summary>所在网口。定位设备连接的物理位置（客厅AP/书房交换机等）</summary>
        public const String Interface = "Interface";

        /// <summary>在线时长。秒。Offline事件时=本次在线总时长，用于计算日均在线时长</summary>
        public const String Duration = "Duration";

        /// <summary>租约过期。DHCP租约到期时间，离线事件记录最后一次租约</summary>
        public const String LeaseExpire = "LeaseExpire";

        /// <summary>事件时间。精确的事件发生时刻，是时序分析的基础时间轴</summary>
        public const String Time = "Time";

        /// <summary>备注。如'租约到期自然下线'、'手动标记离线'、'WiFi信号弱导致断线'</summary>
        public const String Remark = "Remark";
    }
    #endregion
}
