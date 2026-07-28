using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Web.Script.Serialization;
using System.Xml.Serialization;
using NewLife;
using NewLife.Data;
using NewLife.Log;
using XCode;
using XCode.Cache;
using XCode.Configuration;
using XCode.DataAccessLayer;

namespace Rainbow.Entity;

/// <summary>DNS查询日志。从dnsmasq日志解析，记录每笔DNS查询的客户端/域名/结果，按月分表保留30天</summary>
[Serializable]
[DataObject]
[Description("DNS查询日志。从dnsmasq日志解析，记录每笔DNS查询的客户端/域名/结果，按月分表保留30天")]
[BindIndex("IX_DnsQueryLog_ClientIP_QueryTime", false, "ClientIP,QueryTime")]
[BindIndex("IX_DnsQueryLog_Domain_QueryTime", false, "Domain,QueryTime")]
[BindIndex("IX_DnsQueryLog_QueryTime", false, "QueryTime")]
[BindTable("DnsQueryLog", Description = "DNS查询日志。从dnsmasq日志解析，记录每笔DNS查询的客户端/域名/结果，按月分表保留30天", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class DnsQueryLog
{
    #region 属性
    private Int64 _Id;
    /// <summary>编号。雪花ID，按月分表自动清理</summary>
    [DisplayName("编号")]
    [Description("编号。雪花ID，按月分表自动清理")]
    [DataObjectField(true, false, false, 0)]
    [BindColumn("Id", "编号。雪花ID，按月分表自动清理", "", DataScale = "timeShard:yyyyMMdd")]
    public Int64 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private DateTime _QueryTime;
    /// <summary>查询时间。dnsmasq日志行时间戳</summary>
    [DisplayName("查询时间")]
    [Description("查询时间。dnsmasq日志行时间戳")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("QueryTime", "查询时间。dnsmasq日志行时间戳", "")]
    public DateTime QueryTime { get => _QueryTime; set { if (OnPropertyChanging("QueryTime", value)) { _QueryTime = value; OnPropertyChanged("QueryTime"); } } }

    private String? _ClientIP;
    /// <summary>客户端IP。发起DNS查询的内网IP</summary>
    [DisplayName("客户端IP")]
    [Description("客户端IP。发起DNS查询的内网IP")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("ClientIP", "客户端IP。发起DNS查询的内网IP", "")]
    public String? ClientIP { get => _ClientIP; set { if (OnPropertyChanging("ClientIP", value)) { _ClientIP = value; OnPropertyChanged("ClientIP"); } } }

    private String? _Domain;
    /// <summary>请求域名。如www.baidu.com</summary>
    [DisplayName("请求域名")]
    [Description("请求域名。如www.baidu.com")]
    [DataObjectField(false, false, true, 255)]
    [BindColumn("Domain", "请求域名。如www.baidu.com", "", Master = true)]
    public String? Domain { get => _Domain; set { if (OnPropertyChanging("Domain", value)) { _Domain = value; OnPropertyChanged("Domain"); } } }

    private String? _QueryType;
    /// <summary>查询类型。A/AAAA/MX/TXT/CNAME/NS/SOA/SRV/PTR</summary>
    [DisplayName("查询类型")]
    [Description("查询类型。A/AAAA/MX/TXT/CNAME/NS/SOA/SRV/PTR")]
    [DataObjectField(false, false, true, 10)]
    [BindColumn("QueryType", "查询类型。A/AAAA/MX/TXT/CNAME/NS/SOA/SRV/PTR", "")]
    public String? QueryType { get => _QueryType; set { if (OnPropertyChanging("QueryType", value)) { _QueryType = value; OnPropertyChanged("QueryType"); } } }

    private String? _ReplyIP;
    /// <summary>回复IP。DNS解析结果IP，NXDOMAIN或转发失败时为空</summary>
    [DisplayName("回复IP")]
    [Description("回复IP。DNS解析结果IP，NXDOMAIN或转发失败时为空")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("ReplyIP", "回复IP。DNS解析结果IP，NXDOMAIN或转发失败时为空", "")]
    public String? ReplyIP { get => _ReplyIP; set { if (OnPropertyChanging("ReplyIP", value)) { _ReplyIP = value; OnPropertyChanged("ReplyIP"); } } }

    private String? _ReplyCode;
    /// <summary>回复状态。resolved=已解析/forwarded=已转发/cached=缓存命中/nxdomain=域名不存在/error=错误</summary>
    [DisplayName("回复状态")]
    [Description("回复状态。resolved=已解析/forwarded=已转发/cached=缓存命中/nxdomain=域名不存在/error=错误")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("ReplyCode", "回复状态。resolved=已解析/forwarded=已转发/cached=缓存命中/nxdomain=域名不存在/error=错误", "")]
    public String? ReplyCode { get => _ReplyCode; set { if (OnPropertyChanging("ReplyCode", value)) { _ReplyCode = value; OnPropertyChanged("ReplyCode"); } } }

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
            "QueryTime" => _QueryTime,
            "ClientIP" => _ClientIP,
            "Domain" => _Domain,
            "QueryType" => _QueryType,
            "ReplyIP" => _ReplyIP,
            "ReplyCode" => _ReplyCode,
            "CreateTime" => _CreateTime,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToLong(); break;
                case "QueryTime": _QueryTime = value.ToDateTime(); break;
                case "ClientIP": _ClientIP = Convert.ToString(value); break;
                case "Domain": _Domain = Convert.ToString(value); break;
                case "QueryType": _QueryType = Convert.ToString(value); break;
                case "ReplyIP": _ReplyIP = Convert.ToString(value); break;
                case "ReplyCode": _ReplyCode = Convert.ToString(value); break;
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
    public static DnsQueryLog? FindById(Int64 id)
    {
        if (id < 0) return null;

        return Find(_.Id == id);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="queryTime">查询时间。dnsmasq日志行时间戳</param>
    /// <param name="clientIP">客户端IP。发起DNS查询的内网IP</param>
    /// <param name="start">编号开始</param>
    /// <param name="end">编号结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<DnsQueryLog> Search(DateTime queryTime, String? clientIP, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (!clientIP.IsNullOrEmpty()) exp &= _.ClientIP == clientIP;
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

    /// <summary>删除指定时间段内的数据表</summary>
    /// <param name="start">开始时间</param>
    /// <param name="end">结束时间</param>
    /// <returns>清理行数</returns>
    public static Int32 DropWith(DateTime start, DateTime end)
    {
        return Meta.AutoShard(start, end, session =>
        {
            try
            {
                return session.Execute($"Drop Table {session.FormatedTableName}");
            }
            catch (Exception ex)
            {
                XTrace.WriteException(ex);
                return 0;
            }
        }
        ).Sum();
    }
    #endregion

    #region 字段名
    /// <summary>取得DNS查询日志字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号。雪花ID，按月分表自动清理</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>查询时间。dnsmasq日志行时间戳</summary>
        public static readonly Field QueryTime = FindByName("QueryTime");

        /// <summary>客户端IP。发起DNS查询的内网IP</summary>
        public static readonly Field ClientIP = FindByName("ClientIP");

        /// <summary>请求域名。如www.baidu.com</summary>
        public static readonly Field Domain = FindByName("Domain");

        /// <summary>查询类型。A/AAAA/MX/TXT/CNAME/NS/SOA/SRV/PTR</summary>
        public static readonly Field QueryType = FindByName("QueryType");

        /// <summary>回复IP。DNS解析结果IP，NXDOMAIN或转发失败时为空</summary>
        public static readonly Field ReplyIP = FindByName("ReplyIP");

        /// <summary>回复状态。resolved=已解析/forwarded=已转发/cached=缓存命中/nxdomain=域名不存在/error=错误</summary>
        public static readonly Field ReplyCode = FindByName("ReplyCode");

        /// <summary>创建时间</summary>
        public static readonly Field CreateTime = FindByName("CreateTime");

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }

    /// <summary>取得DNS查询日志字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号。雪花ID，按月分表自动清理</summary>
        public const String Id = "Id";

        /// <summary>查询时间。dnsmasq日志行时间戳</summary>
        public const String QueryTime = "QueryTime";

        /// <summary>客户端IP。发起DNS查询的内网IP</summary>
        public const String ClientIP = "ClientIP";

        /// <summary>请求域名。如www.baidu.com</summary>
        public const String Domain = "Domain";

        /// <summary>查询类型。A/AAAA/MX/TXT/CNAME/NS/SOA/SRV/PTR</summary>
        public const String QueryType = "QueryType";

        /// <summary>回复IP。DNS解析结果IP，NXDOMAIN或转发失败时为空</summary>
        public const String ReplyIP = "ReplyIP";

        /// <summary>回复状态。resolved=已解析/forwarded=已转发/cached=缓存命中/nxdomain=域名不存在/error=错误</summary>
        public const String ReplyCode = "ReplyCode";

        /// <summary>创建时间</summary>
        public const String CreateTime = "CreateTime";

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }
    #endregion
}
