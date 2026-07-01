using System.ComponentModel;
using NewLife;
using NewLife.Configuration;

namespace Rainbow;

/// <summary>应用全局配置</summary>
[Config("App")]
public class AppConfig : Config<AppConfig>
{
    #region 属性
    /// <summary>调试。默认启用</summary>
    [Description("调试。默认启用")]
    public Boolean Debug { get; set; } = true;

    /// <summary>Web 管理端口。默认8080</summary>
    [Description("Web 管理端口。默认8080")]
    public Int32 WebPort { get; set; } = 8080;

    /// <summary>监控数据采集间隔（秒）。默认5</summary>
    [Description("监控数据采集间隔（秒）。默认5")]
    public Int32 MonitorInterval { get; set; } = 5;

    /// <summary>Shell 命令执行超时（秒）。默认30</summary>
    [Description("Shell 命令执行超时（秒）。默认30")]
    public Int32 ShellTimeout { get; set; } = 30;

    /// <summary>Sudo 提权白名单（逗号分隔的命令路径）</summary>
    [Description("Sudo 提权白名单（逗号分隔的命令路径）")]
    public String SudoWhitelist { get; set; } = "";
    #endregion
}
