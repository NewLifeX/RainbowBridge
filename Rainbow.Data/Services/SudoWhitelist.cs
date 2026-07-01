using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NewLife;

namespace Rainbow.Services;

/// <summary>Sudo 白名单校验器。基于正则表达式校验命令路径是否允许通过 sudo 执行</summary>
/// <remarks>
/// 从 AppConfig.SudoWhitelist 加载白名单，执行前正则校验。
/// 支持通配符路径（如 /usr/sbin/iptables *）
/// </remarks>
public class SudoWhitelist
{
    #region 属性
    private readonly HashSet<String> _exactPaths = new();
    private readonly List<Regex> _patterns = new();
    #endregion

    #region 构造
    /// <summary>从配置字符串初始化白名单</summary>
    /// <param name="whitelistConfig">逗号分隔的命令路径列表，支持末尾 * 通配</param>
    public SudoWhitelist(String whitelistConfig)
    {
        if (whitelistConfig.IsNullOrEmpty()) return;

        var items = whitelistConfig.Split(',');
        foreach (var item in items)
        {
            var path = item.Trim();
            if (path.IsNullOrEmpty()) continue;

            if (path.EndsWith("*"))
            {
                // 通配模式：/usr/sbin/iptables * → 匹配 /usr/sbin/iptables 或 /usr/sbin/iptables xxx
                // 但排除 /usr/sbin/iptables-restore（不同命令名）
                var prefix = Regex.Escape(path.TrimEnd('*').TrimEnd());
                _patterns.Add(new Regex("^" + prefix + "( .*)?$", RegexOptions.IgnoreCase));
            }
            else
            {
                _exactPaths.Add(path);
            }
        }
    }
    #endregion

    #region 方法
    /// <summary>检查命令路径是否在白名单中</summary>
    /// <param name="command">命令完整路径</param>
    /// <returns>是否允许执行</returns>
    public Boolean IsAllowed(String command)
    {
        if (command.IsNullOrEmpty()) return false;

        // 精确匹配
        if (_exactPaths.Contains(command)) return true;

        // 正则匹配
        foreach (var pattern in _patterns)
        {
            if (pattern.IsMatch(command)) return true;
        }

        return false;
    }

    /// <summary>获取白名单项数量</summary>
    public Int32 Count => _exactPaths.Count + _patterns.Count;
    #endregion
}
