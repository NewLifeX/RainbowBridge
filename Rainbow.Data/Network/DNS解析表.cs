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

/// <summary>DNS解析表。域名到IP的正向解析映射，供连接页面IP反查域名。每次dnsmasq成功解析后更新</summary>
[Serializable]
[DataObject]
[Description("DNS解析表。域名到IP的正向解析映射，供连接页面IP反查域名。每次dnsmasq成功解析后更新")]
[BindIndex("IU_DnsResolution_Domain_IP_QueryType", true, "Domain,IP,QueryType")]
[BindIndex("IX_DnsResolution_IP", false, "IP")]
[BindIndex("IX_DnsResolution_LastSeen", false, "LastSeen")]
[BindTable("DnsResolution", Description = "DNS解析表。域名到IP的正向解析映射，供连接页面IP反查域名。每次dnsmasq成功解析后更新", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class DnsResolution
{
    #region 属性
    private Int32 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("Id", "编号", "")]
    public Int32 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _Domain;
    /// <summary>域名。如www.baidu.com</summary>
    [DisplayName("域名")]
    [Description("域名。如www.baidu.com")]
    [DataObjectField(false, false, true, 255)]
    [BindColumn("Domain", "域名。如www.baidu.com", "")]
    public String? Domain { get => _Domain; set { if (OnPropertyChanging("Domain", value)) { _Domain = value; OnPropertyChanged("Domain"); } } }

    private String? _IP;
    /// <summary>解析IP。DNS查询返回的IP地址</summary>
    [DisplayName("解析IP")]
    [Description("解析IP。DNS查询返回的IP地址")]
    [DataObjectField(false, false, true, 45)]
    [BindColumn("IP", "解析IP。DNS查询返回的IP地址", "")]
    public String? IP { get => _IP; set { if (OnPropertyChanging("IP", value)) { _IP = value; OnPropertyChanged("IP"); } } }

    private String? _QueryType;
    /// <summary>记录类型。A/AAAA</summary>
    [DisplayName("记录类型")]
    [Description("记录类型。A/AAAA")]
    [DataObjectField(false, false, true, 10)]
    [BindColumn("QueryType", "记录类型。A/AAAA", "")]
    public String? QueryType { get => _QueryType; set { if (OnPropertyChanging("QueryType", value)) { _QueryType = value; OnPropertyChanged("QueryType"); } } }

    private DateTime _LastSeen;
    /// <summary>最后观测时间。最近一次DNS解析到该(域名,IP)的时间</summary>
    [DisplayName("最后观测时间")]
    [Description("最后观测时间。最近一次DNS解析到该(域名,IP)的时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("LastSeen", "最后观测时间。最近一次DNS解析到该(域名,IP)的时间", "")]
    public DateTime LastSeen { get => _LastSeen; set { if (OnPropertyChanging("LastSeen", value)) { _LastSeen = value; OnPropertyChanged("LastSeen"); } } }

    private Int32 _HitCount;
    /// <summary>命中次数。该域名解析到此IP的累计次数</summary>
    [DisplayName("命中次数")]
    [Description("命中次数。该域名解析到此IP的累计次数")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("HitCount", "命中次数。该域名解析到此IP的累计次数", "")]
    public Int32 HitCount { get => _HitCount; set { if (OnPropertyChanging("HitCount", value)) { _HitCount = value; OnPropertyChanged("HitCount"); } } }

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
            "Domain" => _Domain,
            "IP" => _IP,
            "QueryType" => _QueryType,
            "LastSeen" => _LastSeen,
            "HitCount" => _HitCount,
            "CreateTime" => _CreateTime,
            "UpdateTime" => _UpdateTime,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToInt(); break;
                case "Domain": _Domain = Convert.ToString(value); break;
                case "IP": _IP = Convert.ToString(value); break;
                case "QueryType": _QueryType = Convert.ToString(value); break;
                case "LastSeen": _LastSeen = value.ToDateTime(); break;
                case "HitCount": _HitCount = value.ToInt(); break;
                case "CreateTime": _CreateTime = value.ToDateTime(); break;
                case "UpdateTime": _UpdateTime = value.ToDateTime(); break;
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
    public static DnsResolution? FindById(Int32 id)
    {
        if (id < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.Id == id);

        // 单对象缓存
        return Meta.SingleCache[id];

        //return Find(_.Id == id);
    }

    /// <summary>根据域名、解析IP、记录类型查找</summary>
    /// <param name="domain">域名</param>
    /// <param name="ip">解析IP</param>
    /// <param name="queryType">记录类型</param>
    /// <returns>实体对象</returns>
    public static DnsResolution? FindByDomainAndIPAndQueryType(String? domain, String? ip, String? queryType)
    {
        if (domain == null) return null;
        if (ip == null) return null;
        if (queryType == null) return null;

        // 实体缓存
        if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.Domain.EqualIgnoreCase(domain) && e.IP.EqualIgnoreCase(ip) && e.QueryType.EqualIgnoreCase(queryType));

        return Find(_.Domain == domain & _.IP == ip & _.QueryType == queryType);
    }

    /// <summary>根据域名查找</summary>
    /// <param name="domain">域名</param>
    /// <returns>实体列表</returns>
    public static IList<DnsResolution> FindAllByDomain(String? domain)
    {
        if (domain == null) return [];

        // 实体缓存
        if (Meta.Session.Count < 1000) return Meta.Cache.FindAll(e => e.Domain.EqualIgnoreCase(domain));

        return FindAll(_.Domain == domain);
    }

    /// <summary>根据域名、解析IP查找</summary>
    /// <param name="domain">域名</param>
    /// <param name="ip">解析IP</param>
    /// <returns>实体列表</returns>
    public static IList<DnsResolution> FindAllByDomainAndIP(String? domain, String? ip)
    {
        if (domain == null) return [];
        if (ip == null) return [];

        // 实体缓存
        if (Meta.Session.Count < 1000) return Meta.Cache.FindAll(e => e.Domain.EqualIgnoreCase(domain) && e.IP.EqualIgnoreCase(ip));

        return FindAll(_.Domain == domain & _.IP == ip);
    }

    /// <summary>根据解析IP查找</summary>
    /// <param name="ip">解析IP</param>
    /// <returns>实体列表</returns>
    public static IList<DnsResolution> FindAllByIP(String? ip)
    {
        if (ip == null) return [];

        // 实体缓存
        if (Meta.Session.Count < 1000) return Meta.Cache.FindAll(e => e.IP.EqualIgnoreCase(ip));

        return FindAll(_.IP == ip);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="domain">域名。如www.baidu.com</param>
    /// <param name="ip">解析IP。DNS查询返回的IP地址</param>
    /// <param name="queryType">记录类型。A/AAAA</param>
    /// <param name="start">最后观测时间开始</param>
    /// <param name="end">最后观测时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<DnsResolution> Search(String? domain, String? ip, String? queryType, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (!domain.IsNullOrEmpty()) exp &= _.Domain == domain;
        if (!ip.IsNullOrEmpty()) exp &= _.IP == ip;
        if (!queryType.IsNullOrEmpty()) exp &= _.QueryType == queryType;
        exp &= _.LastSeen.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得DNS解析表字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>域名。如www.baidu.com</summary>
        public static readonly Field Domain = FindByName("Domain");

        /// <summary>解析IP。DNS查询返回的IP地址</summary>
        public static readonly Field IP = FindByName("IP");

        /// <summary>记录类型。A/AAAA</summary>
        public static readonly Field QueryType = FindByName("QueryType");

        /// <summary>最后观测时间。最近一次DNS解析到该(域名,IP)的时间</summary>
        public static readonly Field LastSeen = FindByName("LastSeen");

        /// <summary>命中次数。该域名解析到此IP的累计次数</summary>
        public static readonly Field HitCount = FindByName("HitCount");

        /// <summary>创建时间</summary>
        public static readonly Field CreateTime = FindByName("CreateTime");

        /// <summary>更新时间</summary>
        public static readonly Field UpdateTime = FindByName("UpdateTime");

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }

    /// <summary>取得DNS解析表字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>域名。如www.baidu.com</summary>
        public const String Domain = "Domain";

        /// <summary>解析IP。DNS查询返回的IP地址</summary>
        public const String IP = "IP";

        /// <summary>记录类型。A/AAAA</summary>
        public const String QueryType = "QueryType";

        /// <summary>最后观测时间。最近一次DNS解析到该(域名,IP)的时间</summary>
        public const String LastSeen = "LastSeen";

        /// <summary>命中次数。该域名解析到此IP的累计次数</summary>
        public const String HitCount = "HitCount";

        /// <summary>创建时间</summary>
        public const String CreateTime = "CreateTime";

        /// <summary>更新时间</summary>
        public const String UpdateTime = "UpdateTime";

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }
    #endregion
}
