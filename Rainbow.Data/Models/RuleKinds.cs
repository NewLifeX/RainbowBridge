namespace Rainbow.Entity.Models;

/// <summary>DNS 规则类型枚举</summary>
public enum RuleKinds
{
    /// <summary>上游DNS</summary>
    上游 = 0,

    /// <summary>域名劫持</summary>
    劫持 = 1,

    /// <summary>域名屏蔽</summary>
    屏蔽 = 2,

    /// <summary>白名单（儿童模式允许的域名）</summary>
    白名单 = 3,
}
