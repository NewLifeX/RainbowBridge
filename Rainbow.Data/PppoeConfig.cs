using System.ComponentModel;
using NewLife.Configuration;

namespace Rainbow;

/// <summary>PPPoE 拨号配置</summary>
[Config("PPPoE")]
public class PppoeConfig : Config<PppoeConfig>
{
    #region 属性
    /// <summary>宽带账号</summary>
    [Description("宽带账号")]
    public String UserName { get; set; } = "";

    /// <summary>宽带密码</summary>
    [Description("宽带密码")]
    public String Password { get; set; } = "";

    /// <summary>物理网口名称。默认eth0</summary>
    [Description("物理网口名称。默认eth0")]
    public String InterfaceName { get; set; } = "eth0";

    /// <summary>自动重拨。断线后自动重连，默认true</summary>
    [Description("自动重拨。断线后自动重连，默认true")]
    public Boolean AutoReconnect { get; set; } = true;

    /// <summary>重拨间隔（秒）。默认30</summary>
    [Description("重拨间隔（秒）。默认30")]
    public Int32 ReconnectDelay { get; set; } = 30;
    #endregion
}
