namespace Rainbow.Entity.Models;

/// <summary>WAN 接入类型枚举</summary>
public enum WanKinds
{
    /// <summary>DHCP</summary>
    DHCP = 0,

    /// <summary>PPPoE</summary>
    PPPoE = 1,

    /// <summary>静态IP</summary>
    Static = 2,
}
