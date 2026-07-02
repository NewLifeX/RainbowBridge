namespace Rainbow.Entity.Models;

/// <summary>域名匹配方式枚举</summary>
public enum MatchKinds
{
    /// <summary>精确匹配</summary>
    精确 = 0,

    /// <summary>通配匹配</summary>
    通配 = 1,

    /// <summary>正则匹配</summary>
    正则 = 2,

    /// <summary>关键词匹配</summary>
    关键词 = 3,
}
