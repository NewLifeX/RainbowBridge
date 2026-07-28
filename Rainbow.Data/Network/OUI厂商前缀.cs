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

/// <summary>OUI厂商前缀。MAC地址前6位对应的设备制造商，支持IEEE在线更新</summary>
[Serializable]
[DataObject]
[Description("OUI厂商前缀。MAC地址前6位对应的设备制造商，支持IEEE在线更新")]
[BindIndex("IU_OuiPrefix_Oui", true, "Oui")]
[BindIndex("IX_OuiPrefix_Source", false, "Source")]
[BindTable("OuiPrefix", Description = "OUI厂商前缀。MAC地址前6位对应的设备制造商，支持IEEE在线更新", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class OuiPrefix
{
    #region 属性
    private Int32 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("Id", "编号", "")]
    public Int32 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _Oui;
    /// <summary>OUI前缀。MAC地址前6位，大写无分隔符，如000A27</summary>
    [DisplayName("OUI前缀")]
    [Description("OUI前缀。MAC地址前6位，大写无分隔符，如000A27")]
    [DataObjectField(false, false, true, 6)]
    [BindColumn("Oui", "OUI前缀。MAC地址前6位，大写无分隔符，如000A27", "", Master = true)]
    public String? Oui { get => _Oui; set { if (OnPropertyChanging("Oui", value)) { _Oui = value; OnPropertyChanged("Oui"); } } }

    private String? _Vendor;
    /// <summary>厂商名。如 Apple Inc.</summary>
    [DisplayName("厂商名")]
    [Description("厂商名。如 Apple Inc.")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("Vendor", "厂商名。如 Apple Inc.", "")]
    public String? Vendor { get => _Vendor; set { if (OnPropertyChanging("Vendor", value)) { _Vendor = value; OnPropertyChanged("Vendor"); } } }

    private Int32 _Source;
    /// <summary>数据来源。0内嵌默认/1IEEE在线更新/2NewLife在线更新</summary>
    [DisplayName("数据来源")]
    [Description("数据来源。0内嵌默认/1IEEE在线更新/2NewLife在线更新")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Source", "数据来源。0内嵌默认/1IEEE在线更新/2NewLife在线更新", "", DefaultValue = "0")]
    public Int32 Source { get => _Source; set { if (OnPropertyChanging("Source", value)) { _Source = value; OnPropertyChanged("Source"); } } }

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
            "Oui" => _Oui,
            "Vendor" => _Vendor,
            "Source" => _Source,
            "CreateTime" => _CreateTime,
            "UpdateTime" => _UpdateTime,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToInt(); break;
                case "Oui": _Oui = Convert.ToString(value); break;
                case "Vendor": _Vendor = Convert.ToString(value); break;
                case "Source": _Source = value.ToInt(); break;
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
    public static OuiPrefix? FindById(Int32 id)
    {
        if (id < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Id == id);

        // 单对象缓存
        return Meta.SingleCache[id];

        //return Find(_.Id == id);
    }

    /// <summary>根据OUI前缀查找</summary>
    /// <param name="oui">OUI前缀</param>
    /// <returns>实体对象</returns>
    public static OuiPrefix? FindByOui(String? oui)
    {
        if (oui == null) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Oui.EqualIgnoreCase(oui));

        // 单对象缓存
        return Meta.SingleCache.GetItemWithSlaveKey(oui) as OuiPrefix;

        //return Find(_.Oui == oui);
    }

    /// <summary>根据数据来源查找</summary>
    /// <param name="source">数据来源</param>
    /// <returns>实体列表</returns>
    public static IList<OuiPrefix> FindAllBySource(Int32 source)
    {
        if (source < 0) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.Source == source);

        return FindAll(_.Source == source);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="source">数据来源。0内嵌默认/1IEEE在线更新/2NewLife在线更新</param>
    /// <param name="start">更新时间开始</param>
    /// <param name="end">更新时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<OuiPrefix> Search(Int32 source, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (source >= 0) exp &= _.Source == source;
        exp &= _.UpdateTime.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得OUI厂商前缀字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>OUI前缀。MAC地址前6位，大写无分隔符，如000A27</summary>
        public static readonly Field Oui = FindByName("Oui");

        /// <summary>厂商名。如 Apple Inc.</summary>
        public static readonly Field Vendor = FindByName("Vendor");

        /// <summary>数据来源。0内嵌默认/1IEEE在线更新/2NewLife在线更新</summary>
        public static readonly Field Source = FindByName("Source");

        /// <summary>创建时间</summary>
        public static readonly Field CreateTime = FindByName("CreateTime");

        /// <summary>更新时间</summary>
        public static readonly Field UpdateTime = FindByName("UpdateTime");

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }

    /// <summary>取得OUI厂商前缀字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>OUI前缀。MAC地址前6位，大写无分隔符，如000A27</summary>
        public const String Oui = "Oui";

        /// <summary>厂商名。如 Apple Inc.</summary>
        public const String Vendor = "Vendor";

        /// <summary>数据来源。0内嵌默认/1IEEE在线更新/2NewLife在线更新</summary>
        public const String Source = "Source";

        /// <summary>创建时间</summary>
        public const String CreateTime = "CreateTime";

        /// <summary>更新时间</summary>
        public const String UpdateTime = "UpdateTime";
    }
    #endregion
}
