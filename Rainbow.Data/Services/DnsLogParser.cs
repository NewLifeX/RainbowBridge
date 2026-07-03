using System.Text.RegularExpressions;
using NewLife;
using NewLife.Log;
using NewLife.Threading;
using Rainbow.Entity;
using XCode;

namespace Rainbow.Services;

/// <summary>DNS 查询日志解析器。定时解析 dnsmasq 查询日志，匹配黑名单域名并更新命中统计</summary>
public class DnsLogParser
{
    private TimerX? _timer;
    private Int64 _lastPosition;
    private List<BlacklistMatcher> _matchers = [];

    /// <summary>启动定时解析。首次延迟 10 秒，之后每分钟执行一次</summary>
    public void Start()
    {
        if (_timer != null) return;

        _lastPosition = GetCurrentLogSize();

        _timer = new TimerX(ParseLog, null, 10_000, 60_000) { Async = true };

        XTrace.WriteLine("[DnsLogParser] DNS 日志解析已启动");
    }

    /// <summary>停止定时解析</summary>
    public void Stop()
    {
        _timer?.Dispose();
        _timer = null;
    }

    private static Int64 GetCurrentLogSize()
    {
        try
        {
            if (File.Exists(LogPath))
                return new FileInfo(LogPath).Length;
        }
        catch { }
        return 0;
    }

    private const String LogPath = "/var/log/dnsmasq.log";

    /// <summary>定时执行：解析新增日志，更新黑名单命中统计</summary>
    private void ParseLog(Object? state)
    {
        try
        {
            var now = DateTime.Now;

            var newLines = ReadNewLogLines();
            if (newLines.Count == 0) return;

            var queriedDomains = ExtractQueriedDomains(newLines);
            if (queriedDomains.Count == 0) return;

            LoadMatchers();
            if (_matchers.Count == 0) return;

            // 匹配黑名单，收集需要更新的实体（直接持有引用）
            var toUpdate = new Dictionary<Int32, DnsBlacklist>();
            foreach (var domain in queriedDomains)
            {
                foreach (var matcher in _matchers)
                {
                    if (matcher.MatchFunc(domain))
                    {
                        if (!toUpdate.ContainsKey(matcher.Entity.Id))
                            toUpdate[matcher.Entity.Id] = matcher.Entity;
                    }
                }
            }

            if (toUpdate.Count == 0) return;

            // 批量更新命中次数和最后命中时间
            foreach (var kv in toUpdate)
            {
                var entity = kv.Value;
                entity.Hits++;
                entity.LastHit = now;
                entity.Update();
            }

            XTrace.WriteLine("[DnsLogParser] 本次解析 {0} 条日志，{1} 个查询域名，匹配 {2} 条黑名单记录",
                newLines.Count, queriedDomains.Count, toUpdate.Count);
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }
    }

    private List<String> ReadNewLogLines()
    {
        var result = new List<String>();
        try
        {
            if (!File.Exists(LogPath)) return result;

            var fileInfo = new FileInfo(LogPath);

            // 日志轮转检测：文件变小说明被轮转，从头开始
            if (fileInfo.Length < _lastPosition)
                _lastPosition = 0;

            if (fileInfo.Length <= _lastPosition) return result;

            using var stream = File.OpenRead(LogPath);
            stream.Seek(_lastPosition, SeekOrigin.Begin);
            using var reader = new StreamReader(stream);

            String? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (!String.IsNullOrEmpty(line))
                    result.Add(line);
            }
            _lastPosition = stream.Position;
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("[DnsLogParser] 读取日志文件失败: {0}", ex.Message);
        }
        return result;
    }

    /// <summary>dnsmasq 查询格式：query[A] domain.com from IP</summary>
    private static readonly Regex s_queryRegex = new(
        @"query\[(?:A|AAAA|MX|TXT|CNAME|NS|SOA|SRV|PTR)\] (\S+) from",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static List<String> ExtractQueriedDomains(List<String> lines)
    {
        var domains = new List<String>(lines.Count);
        foreach (var line in lines)
        {
            var match = s_queryRegex.Match(line);
            if (match.Success)
            {
                var domain = match.Groups[1].Value;
                if (!String.IsNullOrEmpty(domain))
                    domains.Add(domain);
            }
        }
        return domains;
    }

    private void LoadMatchers()
    {
        try
        {
            var list = DnsBlacklist.FindAll(DnsBlacklist._.Enable == true);
            var matchers = new List<BlacklistMatcher>(list.Count);

            foreach (var item in list)
            {
                if (String.IsNullOrEmpty(item.Domain)) continue;

                var domain = item.Domain.Trim().ToLowerInvariant();

                switch (item.Kind)
                {
                    case Entity.Models.MatchKinds.精确:
                        matchers.Add(new BlacklistMatcher
                        {
                            MatchFunc = d => String.Equals(d, domain, StringComparison.OrdinalIgnoreCase),
                            Entity = item,
                        });
                        break;

                    case Entity.Models.MatchKinds.通配:
                        matchers.Add(new BlacklistMatcher
                        {
                            MatchFunc = d =>
                            {
                                if (String.IsNullOrEmpty(d)) return false;
                                return IsWildcardMatch(domain, d);
                            },
                            Entity = item,
                        });
                        break;

                    case Entity.Models.MatchKinds.正则:
                        try
                        {
                            var regex = new Regex(domain, RegexOptions.Compiled | RegexOptions.IgnoreCase);
                            matchers.Add(new BlacklistMatcher
                            {
                                MatchFunc = d => regex.IsMatch(d),
                                Entity = item,
                            });
                        }
                        catch (Exception ex)
                        {
                            XTrace.WriteLine("[DnsLogParser] 正则表达式无效 '{0}': {1}", domain, ex.Message);
                        }
                        break;

                    case Entity.Models.MatchKinds.关键词:
                        matchers.Add(new BlacklistMatcher
                        {
                            MatchFunc = d => d.Contains(domain, StringComparison.OrdinalIgnoreCase),
                            Entity = item,
                        });
                        break;
                }
            }

            _matchers = matchers;
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }
    }

    /// <summary>通配匹配。支持 *.example.com / .example.com / example.com 三种格式</summary>
    private static Boolean IsWildcardMatch(String pattern, String domain)
    {
        if (String.IsNullOrEmpty(pattern) || String.IsNullOrEmpty(domain)) return false;

        var d = domain.ToLowerInvariant();

        if (pattern.StartsWith("*."))
        {
            var suffix = pattern[2..];
            return d.EndsWith(suffix) || d == suffix;
        }
        if (pattern.StartsWith('.'))
            return d.EndsWith(pattern);

        return d == pattern || d.EndsWith("." + pattern);
    }

    private class BlacklistMatcher
    {
        public Func<String, Boolean> MatchFunc { get; set; } = _ => false;
        public DnsBlacklist Entity { get; set; } = null!;
    }
}
