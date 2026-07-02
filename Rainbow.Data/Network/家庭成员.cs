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

/// <summary>家庭成员。家庭网络成员档案，关联设备归属和统计</summary>
[Serializable]
[DataObject]
[Description("家庭成员。家庭网络成员档案，关联设备归属和统计")]
[BindIndex("IU_Member_Name", true, "Name")]
[BindIndex("IX_Member_Role_Enable", false, "Role,Enable")]
[BindIndex("IX_Member_UpdateTime", false, "UpdateTime")]
[BindTable("Member", Description = "家庭成员。家庭网络成员档案，关联设备归属和统计", ConnName = "Rainbow", DbType = DatabaseType.None)]
public partial class Member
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
    /// <summary>成员姓名。如'张三'，用于设备归属匹配</summary>
    [DisplayName("成员姓名")]
    [Description("成员姓名。如'张三'，用于设备归属匹配")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("Name", "成员姓名。如'张三'，用于设备归属匹配", "", Master = true)]
    public String? Name { get => _Name; set { if (OnPropertyChanging("Name", value)) { _Name = value; OnPropertyChanged("Name"); } } }

    private String? _DisplayName;
    /// <summary>显示名。页面展示用昵称，如'爸爸'</summary>
    [DisplayName("显示名")]
    [Description("显示名。页面展示用昵称，如'爸爸'")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("DisplayName", "显示名。页面展示用昵称，如'爸爸'", "")]
    public String? DisplayName { get => _DisplayName; set { if (OnPropertyChanging("DisplayName", value)) { _DisplayName = value; OnPropertyChanged("DisplayName"); } } }

    private String? _Mobile;
    /// <summary>手机号。可用于推送告警通知</summary>
    [DisplayName("手机号")]
    [Description("手机号。可用于推送告警通知")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("Mobile", "手机号。可用于推送告警通知", "")]
    public String? Mobile { get => _Mobile; set { if (OnPropertyChanging("Mobile", value)) { _Mobile = value; OnPropertyChanged("Mobile"); } } }

    private String? _Email;
    /// <summary>邮箱。用于发送周报/月报</summary>
    [DisplayName("邮箱")]
    [Description("邮箱。用于发送周报/月报")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("Email", "邮箱。用于发送周报/月报", "")]
    public String? Email { get => _Email; set { if (OnPropertyChanging("Email", value)) { _Email = value; OnPropertyChanged("Email"); } } }

    private String? _Avatar;
    /// <summary>头像URL。前端展示用</summary>
    [DisplayName("头像URL")]
    [Description("头像URL。前端展示用")]
    [DataObjectField(false, false, true, 200)]
    [BindColumn("Avatar", "头像URL。前端展示用", "")]
    public String? Avatar { get => _Avatar; set { if (OnPropertyChanging("Avatar", value)) { _Avatar = value; OnPropertyChanged("Avatar"); } } }

    private String? _Role;
    /// <summary>角色。Parent=家长(可管理)/Child=孩子(受限)/Guest=访客(限时)</summary>
    [DisplayName("角色")]
    [Description("角色。Parent=家长(可管理)/Child=孩子(受限)/Guest=访客(限时)")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("Role", "角色。Parent=家长(可管理)/Child=孩子(受限)/Guest=访客(限时)", "")]
    public String? Role { get => _Role; set { if (OnPropertyChanging("Role", value)) { _Role = value; OnPropertyChanged("Role"); } } }

    private Int64 _MonthlyQuota;
    /// <summary>月度流量配额。字节，0=不限。超出后触发告警并可限速</summary>
    [DisplayName("月度流量配额")]
    [Description("月度流量配额。字节，0=不限。超出后触发告警并可限速")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("MonthlyQuota", "月度流量配额。字节，0=不限。超出后触发告警并可限速", "")]
    public Int64 MonthlyQuota { get => _MonthlyQuota; set { if (OnPropertyChanging("MonthlyQuota", value)) { _MonthlyQuota = value; OnPropertyChanged("MonthlyQuota"); } } }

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
            "DisplayName" => _DisplayName,
            "Mobile" => _Mobile,
            "Email" => _Email,
            "Avatar" => _Avatar,
            "Role" => _Role,
            "MonthlyQuota" => _MonthlyQuota,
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
                case "DisplayName": _DisplayName = Convert.ToString(value); break;
                case "Mobile": _Mobile = Convert.ToString(value); break;
                case "Email": _Email = Convert.ToString(value); break;
                case "Avatar": _Avatar = Convert.ToString(value); break;
                case "Role": _Role = Convert.ToString(value); break;
                case "MonthlyQuota": _MonthlyQuota = value.ToLong(); break;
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
    #endregion

    #region 扩展查询
    /// <summary>根据编号查找</summary>
    /// <param name="id">编号</param>
    /// <returns>实体对象</returns>
    public static Member? FindById(Int32 id)
    {
        if (id < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Id == id);

        // 单对象缓存
        return Meta.SingleCache[id];

        //return Find(_.Id == id);
    }

    /// <summary>根据成员姓名查找</summary>
    /// <param name="name">成员姓名</param>
    /// <returns>实体对象</returns>
    public static Member? FindByName(String? name)
    {
        if (name == null) return null;

        // 实体缓存
        if (Meta.Session.Count < MaxCacheCount) return Meta.Cache.Find(e => e.Name.EqualIgnoreCase(name));

        // 单对象缓存
        return Meta.SingleCache.GetItemWithSlaveKey(name) as Member;

        //return Find(_.Name == name);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="role">角色。Parent=家长(可管理)/Child=孩子(受限)/Guest=访客(限时)</param>
    /// <param name="enable">启用</param>
    /// <param name="start">更新时间开始</param>
    /// <param name="end">更新时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<Member> Search(String? role, Boolean? enable, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (!role.IsNullOrEmpty()) exp &= _.Role == role;
        if (enable != null) exp &= _.Enable == enable;
        exp &= _.UpdateTime.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得家庭成员字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>编号</summary>
        public static readonly Field Id = FindByName("Id");

        /// <summary>成员姓名。如'张三'，用于设备归属匹配</summary>
        public static readonly Field Name = FindByName("Name");

        /// <summary>显示名。页面展示用昵称，如'爸爸'</summary>
        public static readonly Field DisplayName = FindByName("DisplayName");

        /// <summary>手机号。可用于推送告警通知</summary>
        public static readonly Field Mobile = FindByName("Mobile");

        /// <summary>邮箱。用于发送周报/月报</summary>
        public static readonly Field Email = FindByName("Email");

        /// <summary>头像URL。前端展示用</summary>
        public static readonly Field Avatar = FindByName("Avatar");

        /// <summary>角色。Parent=家长(可管理)/Child=孩子(受限)/Guest=访客(限时)</summary>
        public static readonly Field Role = FindByName("Role");

        /// <summary>月度流量配额。字节，0=不限。超出后触发告警并可限速</summary>
        public static readonly Field MonthlyQuota = FindByName("MonthlyQuota");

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

    /// <summary>取得家庭成员字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>编号</summary>
        public const String Id = "Id";

        /// <summary>成员姓名。如'张三'，用于设备归属匹配</summary>
        public const String Name = "Name";

        /// <summary>显示名。页面展示用昵称，如'爸爸'</summary>
        public const String DisplayName = "DisplayName";

        /// <summary>手机号。可用于推送告警通知</summary>
        public const String Mobile = "Mobile";

        /// <summary>邮箱。用于发送周报/月报</summary>
        public const String Email = "Email";

        /// <summary>头像URL。前端展示用</summary>
        public const String Avatar = "Avatar";

        /// <summary>角色。Parent=家长(可管理)/Child=孩子(受限)/Guest=访客(限时)</summary>
        public const String Role = "Role";

        /// <summary>月度流量配额。字节，0=不限。超出后触发告警并可限速</summary>
        public const String MonthlyQuota = "MonthlyQuota";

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
