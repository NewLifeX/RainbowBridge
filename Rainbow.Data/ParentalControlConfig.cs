using System.ComponentModel;
using NewLife.Configuration;

namespace Rainbow;

/// <summary>防沉迷管控配置</summary>
[Config("ParentalControl")]
public class ParentalControlConfig : Config<ParentalControlConfig>
{
    #region 属性
    /// <summary>设备分组列表（JSON数组：[{GroupName, MacAddresses[], AllowedTimeRanges[], DnsMode}]）</summary>
    [Description("设备分组列表")]
    public String DeviceGroups { get; set; } = "[]";

    /// <summary>学习模式启用。默认false</summary>
    [Description("学习模式启用。默认false")]
    public Boolean StudyModeEnabled { get; set; } = false;

    /// <summary>临时奖励时长（分钟）</summary>
    [Description("临时奖励时长（分钟）")]
    public Int32 RewardMinutes { get; set; } = 0;
    #endregion
}
