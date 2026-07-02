namespace Rainbow.Entity.Models;

/// <summary>防火墙规则类型枚举</summary>
public enum FirewallKinds
{
    /// <summary>DNAT 端口映射</summary>
    DNAT = 0,

    /// <summary>SNAT 源地址转换</summary>
    SNAT = 1,

    /// <summary>Filter 过滤规则</summary>
    Filter = 2,
}
