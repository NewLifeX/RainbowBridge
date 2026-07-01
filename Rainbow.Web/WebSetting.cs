using System.ComponentModel;
using NewLife.Configuration;

namespace Rainbow.Web;

/// <summary>Web 设置</summary>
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

    /// <summary>日志路径。默认 /var/log/Rainbow</summary>
    [Description("日志路径")]
    public String LogPath { get; set; } = "/var/log/Rainbow";
    #endregion
}
