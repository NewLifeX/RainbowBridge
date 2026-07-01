using System.ComponentModel;
using NewLife.Configuration;

namespace Rainbow.Web;

/// <summary>Web 设置。包含端口、调试、SSO 等配置</summary>
[Config("Web")]
public class WebSetting : Config<WebSetting>
{
    #region 属性
    /// <summary>调试。默认启用</summary>
    [Description("调试。默认启用")]
    public Boolean Debug { get; set; } = true;

    /// <summary>端口。默认8080</summary>
    [Description("端口。默认8080")]
    public Int32 Port { get; set; } = 8080;

    /// <summary>显示名称</summary>
    [Description("显示名称")]
    public String DisplayName { get; set; } = "彩虹桥";

    /// <summary>日志路径。默认 /var/log/rainbow</summary>
    [Description("日志路径")]
    public String LogPath { get; set; } = "/var/log/rainbow";

    /// <summary>SSO 认证中心地址。如 https://auth.home.local，留空使用本地登录</summary>
    [Description("SSO 认证中心地址。如 https://auth.home.local，留空使用本地登录")]
    public String SSOServer { get; set; } = "";

    /// <summary>SSO 应用标识</summary>
    [Description("SSO 应用标识")]
    public String AppId { get; set; } = "Rainbow";

    /// <summary>SSO 应用密钥</summary>
    [Description("SSO 应用密钥")]
    public String Secret { get; set; } = "";

    /// <summary>SSO 显示名称。如 "统一认证登录"</summary>
    [Description("SSO 显示名称")]
    public String SSODisplayName { get; set; } = "统一认证登录";

    /// <summary>登录失败锁定次数。连续失败超过此次数锁定账号，默认5</summary>
    [Description("登录失败锁定次数。连续失败超过此次数锁定账号，默认5")]
    public Int32 LoginFailedLockCount { get; set; } = 5;

    /// <summary>登录锁定时间（分钟）。默认30</summary>
    [Description("登录锁定时间（分钟）。默认30")]
    public Int32 LoginLockMinutes { get; set; } = 30;

    /// <summary>会话超时（分钟）。无操作超时自动登出，默认120</summary>
    [Description("会话超时（分钟）。无操作超时自动登出，默认120")]
    public Int32 SessionTimeoutMinutes { get; set; } = 120;

    /// <summary>启用操作审计日志。记录关键操作到 SQLite，默认true</summary>
    [Description("启用操作审计日志。记录关键操作到 SQLite，默认true")]
    public Boolean EnableAuditLog { get; set; } = true;
    #endregion
}
