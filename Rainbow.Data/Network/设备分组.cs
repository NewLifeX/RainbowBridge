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

/// <summary>设备分组。树形分组，支持家人/孩子/IoT等场景</summary>
[Serializable]
[DataObject]
[Description("设备分组。树形分组，支持家人/孩子/IoT等场景")]
[BindIndex("IU_DeviceGroup_Name", true, "Name")]
[BindIndex("IX_DeviceGroup_ParentId_Sort", false, "ParentId,Sort")]
[BindIndex("IX_DeviceGroup_UpdateTime", false, "UpdateTime")]
[BindTable("DeviceGroup", Description = "设备分组。树形分组，支持家人/孩子/IoT等场景", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class DeviceGroup
{
    #region 属性
    private Int32 _Id;
    /// <summary>编号</summary>
    [DisplayName("编号")]
    [Description("编号")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("Id", "编号", "")]
    public Int32 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String? _Name;
    /// <summary>名称</summary>
    [DisplayName("名称")]
    [Description("名称")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("Name", "名称", "", Master = true)]
    public String? Name { get => _Name; set { if (OnPropertyChanging("Name", value)) { _Name = value; OnPropertyChanged("Name"); } } }

    private String? _Description;
    /// <summary>描述</summary>
    [DisplayName("描述")]
    [Description("描述")]
    [DataObjectField(false, false, true, 200)]
    [BindColumn("Description", "描述", "")]
    public String? Description { get => _Description; set { if (OnPropertyChanging("Description", value)) { _Description = value; OnPropertyChanged("Description"); } } }

    private String? _Icon;
    /// <summary>图标</summary>
    [DisplayName("图标")]
    [Description("图标")]
    [DataObjectField(false, false, true, 200)]
    [BindColumn("Icon", "图标", "")]
    public String? Icon { get => _Icon; set { if (OnPropertyChanging("Icon", value)) { _Icon = value; OnPropertyChanged("Icon"); } } }

    private Int32 _ParentId;
    /// <summary>父级。0=顶级</summary>
    [DisplayName("父级")]
    [Description("父级。0=顶级")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("ParentId", "父级。0=顶级", "")]
    public Int32 ParentId { get => _ParentId; set { if (OnPropertyChanging("ParentId", value)) { _ParentId = value; OnPropertyChanged("ParentId"); } } }

    private Int32 _Sort;
    /// <summary>排序。同级内排序</summary>
    [DisplayName("排序")]
    [Description("排序。同级内排序")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Sort", "排序。同级内排序", "")]
    public Int32 Sort { get => _Sort; set { if (OnPropertyChanging("Sort", value)) { _Sort = value; OnPropertyChanged("Sort"); } } }

    private Int32 _ProfileId;
    /// <summary>DHCP模板。关联DhcpOptionProfile</summary>
    [DisplayName("DHCP模板")]
    [Description("DHCP模板。关联DhcpOptionProfile")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("ProfileId", "DHCP模板。关联DhcpOptionProfile", "")]
    public Int32 ProfileId { get => _ProfileId; set { if (OnPropertyChanging("ProfileId", value)) { _ProfileId = value; OnPropertyChanged("ProfileId"); } } }

    private Boolean _Enable;
    /// <summary>启用</summary>
    [DisplayName("启用")]
    [Description("启用")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("Enable", "启用", "")]
    public Boolean Enable { get => _Enable; set { if (OnPropertyChanging("Enable", value)) { _Enable = value; OnPropertyChanged("Enable"); } } }

    private Int32 _CreateUserId;
    /// <summary>创建用户</summary>
    [Category("扩展")]
    [DisplayName("创建用户")]
    [Description("创建用户")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("CreateUserId", "创建用户", "")]
    public Int32 CreateUserId { get => _CreateUserId; set { if (OnPropertyChanging("CreateUserId", value)) { _CreateUserId = value; OnPropertyChanged("CreateUserId"); } } }

    private String? _CreateIp;
    /// <summary>创建地址</summary>
    [Category("扩展")]
    [DisplayName("创建地址")]
    [Description("创建地址")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("CreateIp", "创建地址", "")]
    public String? CreateIp { get => _CreateIp; set { if (OnPropertyChanging("CreateIp", value)) { _CreateIp = value; OnPropertyChanged("CreateIp"); } } }

    private DateTime _CreateTime;
    /// <summary>创建时间</summary>
    [Category("扩展")]
    [DisplayName("创建时间")]
    [Description("创建时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("CreateTime", "创建时间", "")]
    public DateTime CreateTime { get => _CreateTime; set { if (OnPropertyChanging("CreateTime", value)) { _CreateTime = value; OnPropertyChanged("CreateTime"); } } }

    private Int32 _UpdateUserId;
    /// <summary>更新用户</summary>
    [Category("扩展")]
    [DisplayName("更新用户")]
    [Description("更新用户")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("UpdateUserId", "更新用户", "")]
    public Int32 UpdateUserId { get => _UpdateUserId; set { if (OnPropertyChanging("UpdateUserId", value)) { _UpdateUserId = value; OnPropertyChanged("UpdateUserId"); } } }

    private String? _UpdateIp;
    /// <summary>更新地址</summary>
    [Category("扩展")]
    [DisplayName("更新地址")]
    [Description("更新地址")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("UpdateIp", "更新地址", "")]
    public String? UpdateIp { get => _UpdateIp; set { if (OnPropertyChanging("UpdateIp", value)) { _UpdateIp = value; OnPropertyChanged("UpdateIp"); } } }

    private DateTime _UpdateTime;
    /// <summary>更新时间</summary>
    [Category("扩展")]
    [DisplayName("更新时间")]
    [Description("更新时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("UpdateTime", "更新时间", "")]
    public DateTime UpdateTime { get => _UpdateTime; set { if (OnPropertyChanging("UpdateTime", value)) { _UpdateTime = value; OnPropertyChanged("UpdateTime"); } } }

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
            "Name" => _Name,
            "Description" => _Description,
            "Icon" => _Icon,
            "ParentId" => _ParentId,
            "Sort" => _Sort,
            "ProfileId" => _ProfileId,
            "Enable" => _Enable,
            "CreateUserId" => _CreateUserId,
            "CreateIp" => _CreateIp,
            "CreateTime" => _CreateTime,
            "UpdateUserId" => _UpdateUserId,
            "UpdateIp" => _UpdateIp,
            "UpdateTime" => _UpdateTime,
            "Remark" => _Remark,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToInt(); break;
                case "Name": _Name = Convert.ToString(value); break;
                case "Description": _Description = Convert.ToString(value); break;
                case "Icon": _Icon = Convert.ToString(value); break;
                case "ParentId": _ParentId = value.ToInt(); break;
                case "Sort": _Sort = value.ToInt(); break;
                case "ProfileId": _ProfileId = value.ToInt(); break;
                case "Enable": _Enable = value.ToBoolean(); break;
                case "CreateUserId": _CreateUserId = value.ToInt(); break;
                case "CreateIp": _CreateIp = Convert.ToString(value); break;
                case "CreateTime": _CreateTime = value.ToDateTime(); break;
                case "UpdateUserId": _UpdateUserId = value.ToInt(); break;
                case "UpdateIp": _UpdateIp = Convert.ToString(value); break;
                case "UpdateTime": _UpdateTime = value.ToDateTime(); break;
                case "Remark": _Remark = Convert.ToString(value); break;
                default: base[name] = value; break;
            }
        }
    }
    #endregion

    #region 关联映射
    /// <summary>DHCP模板</summary>
    [XmlIgnore, IgnoreDataMember, ScriptIgnore]
    public DhcpOptionProfile? Profile => Extends.Get(nameof(Profile), k => DhcpOptionProfile.FindById(ProfileId));

    /// <summary>DHCP模板</summary>
    [Map(nameof(ProfileId), typeof(DhcpOptionProfile), "Id")]
    public String? ProfileName => Profile?.Name;

    #endregion

    #region 扩展查询
    /// <summary>根据编号查找</summary>
    /// <param name="id">编号</param>
    /// <returns>实体对象</returns>
    public static DeviceGroup? FindById(Int32 id)
    {
        if (id < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Id == id);

        // 单对象缓存
        return Meta.SingleCache[id];

        //return Find(_.Id == id);
    }

    /// <summary>根据名称查找</summary>
    /// <param name="name">名称</param>
    /// <returns>实体对象</returns>
    public static DeviceGroup? FindByName(String? name)
    {
        if (name == null) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Name.EqualIgnoreCase(name));

        // 单对象缓存
        return Meta.SingleCache.GetItemWithSlaveKey(name) as DeviceGroup;

        //return Find(_.Name == name);
    }

    /// <summary>根据父级、排序查找</summary>
    /// <param name="parentId">父级</param>
    /// <param name="sort">排序</param>
    /// <returns>实体列表</returns>
    public static IList<DeviceGroup> FindAllByParentIdAndSort(Int32 parentId, Int32 sort)
    {
        if (parentId < 0) return [];
        if (sort < 0) return [];

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.FindAll(e => e.ParentId == parentId && e.Sort == sort);

        return FindAll(_.ParentId == parentId & _.Sort == sort);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="parentId">父级。0=顶级</param>
    /// <param name="sort">排序。同级内排序</param>
    /// <param name="profileId">DHCP模板。关联DhcpOptionProfile</param>
    /// <param name="enable">启用</param>
    /// <param name="start">更新时间开始</param>
    /// <param name="end">更新时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<DeviceGroup> Search(Int32 parentId, Int32 sort, Int32 profileId, Boolean? enable, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (parentId >= 0) exp &= _.ParentId == parentId;
        if (sort >= 0) exp &= _.Sort == sort;
        if (profileId >= 0) exp &= _.ProfileId == profileId;
        if (enable != null) exp &= _.Enable == enable;
        exp &= _.UpdateTime.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得设备分组字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>名称</summary>
        public static readonly Field Name = FindByName("Name");

        /// <summary>描述</summary>
        public static readonly Field Description = FindByName("Description");

        /// <summary>图标</summary>
        public static readonly Field Icon = FindByName("Icon");

        /// <summary>父级。0=顶级</summary>
        public static readonly Field ParentId = FindByName("ParentId");

        /// <summary>排序。同级内排序</summary>
        public static readonly Field Sort = FindByName("Sort");

        /// <summary>DHCP模板。关联DhcpOptionProfile</summary>
        public static readonly Field ProfileId = FindByName("ProfileId");

        /// <summary>启用</summary>
        public static readonly Field Enable = FindByName("Enable");

        /// <summary>创建用户</summary>
        public static readonly Field CreateUserId = FindByName("CreateUserId");

        /// <summary>创建地址</summary>
        public static readonly Field CreateIp = FindByName("CreateIp");

        /// <summary>创建时间</summary>
        public static readonly Field CreateTime = FindByName("CreateTime");

        /// <summary>更新用户</summary>
        public static readonly Field UpdateUserId = FindByName("UpdateUserId");

        /// <summary>更新地址</summary>
        public static readonly Field UpdateIp = FindByName("UpdateIp");

        /// <summary>更新时间</summary>
        public static readonly Field UpdateTime = FindByName("UpdateTime");

        /// <summary>备注</summary>
        public static readonly Field Remark = FindByName("Remark");

        static Field FindByName(String name) => Meta.Table.FindByName(name)!;
    }

    /// <summary>取得设备分组字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>名称</summary>
        public const String Name = "Name";

        /// <summary>描述</summary>
        public const String Description = "Description";

        /// <summary>图标</summary>
        public const String Icon = "Icon";

        /// <summary>父级。0=顶级</summary>
        public const String ParentId = "ParentId";

        /// <summary>排序。同级内排序</summary>
        public const String Sort = "Sort";

        /// <summary>DHCP模板。关联DhcpOptionProfile</summary>
        public const String ProfileId = "ProfileId";

        /// <summary>启用</summary>
        public const String Enable = "Enable";

        /// <summary>创建用户</summary>
        public const String CreateUserId = "CreateUserId";

        /// <summary>创建地址</summary>
        public const String CreateIp = "CreateIp";

        /// <summary>创建时间</summary>
        public const String CreateTime = "CreateTime";

        /// <summary>更新用户</summary>
        public const String UpdateUserId = "UpdateUserId";

        /// <summary>更新地址</summary>
        public const String UpdateIp = "UpdateIp";

        /// <summary>更新时间</summary>
        public const String UpdateTime = "UpdateTime";

        /// <summary>备注</summary>
        public const String Remark = "Remark";
    }
    #endregion
}
