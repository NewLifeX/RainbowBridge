using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc;
using NewLife;
using NewLife.Log;
using Rainbow.Entity;
using XCode;

namespace Rainbow.Web.Controllers;

/// <summary>网络连接管理 API。实时读取 /proc/net/nf_conntrack 获取当前活跃连接，支持后端分页排序</summary>
[ApiController]
[Route("api/connections")]
public class ConnectionsController : ControllerBase
{
    /// <summary>连接数据 DTO</summary>
    public class ConnectionDTO
    {
        /// <summary>编号（行序号，非持久化）</summary>
        public Int32 Id { get; set; }
        /// <summary>来源IP。发起连接的内网IP</summary>
        public String SourceIP { get; set; } = "";
        /// <summary>来源端口</summary>
        public Int32 SourcePort { get; set; }
        /// <summary>目的IP。外部目标IP</summary>
        public String DestIP { get; set; } = "";
        /// <summary>目的端口</summary>
        public Int32 DestPort { get; set; }
        /// <summary>协议。tcp/udp/icmp</summary>
        public String Protocol { get; set; } = "";
        /// <summary>连接状态。ESTABLISHED/TIME_WAIT/CLOSE_WAIT等</summary>
        public String Status { get; set; } = "";
        /// <summary>接收字节数。外部→内部方向</summary>
        public Int64 RxBytes { get; set; }
        /// <summary>发送字节数。内部→外部方向</summary>
        public Int64 TxBytes { get; set; }
        /// <summary>接收包数</summary>
        public Int64 RxPackets { get; set; }
        /// <summary>发送包数</summary>
        public Int64 TxPackets { get; set; }
        /// <summary>来源设备编号</summary>
        public Int32 SourceDeviceId { get; set; }
        /// <summary>来源设备名称。从 Device 表冗余获取</summary>
        public String? SourceDeviceName { get; set; }
        /// <summary>目的设备编号</summary>
        public Int32 DestDeviceId { get; set; }
        /// <summary>目的设备名称。从 Device 表冗余获取</summary>
        public String? DestDeviceName { get; set; }
        /// <summary>目的域名。通过 DNS 解析表反向查询得到的域名，仅对公网 IP 有效</summary>
        public String? DestDomain { get; set; }
    }

    private static String _conntrackPath = "/proc/net/nf_conntrack";

    /// <summary>
    /// 获取当前活跃网络连接列表。实时读取 /proc/net/nf_conntrack，支持分页、排序、筛选。
    /// 遵循 Cube WebAPI 统一响应格式。
    /// 在 Windows/macOS 等无 conntrack 的环境返回空列表。
    /// </summary>
    /// <param name="pageIndex">页码，从 1 开始。默认 1</param>
    /// <param name="pageSize">每页条数。默认 50，最大 200</param>
    /// <param name="sort">排序字段。支持 sourceIP/destIP/protocol/status/rxBytes/txBytes/rxPackets/txPackets/sourcePort/destPort</param>
    /// <param name="desc">是否降序。默认 false</param>
    /// <param name="sourceIp">筛选来源IP（模糊匹配）</param>
    /// <param name="destIp">筛选目的IP（模糊匹配）</param>
    /// <param name="protocol">筛选协议 tcp/udp/icmp</param>
    /// <param name="status">筛选状态 ESTABLISHED/TIME_WAIT 等</param>
    /// <param name="deviceId">按设备筛选（匹配来源或目的设备）</param>
    /// <returns>统一格式的 API 响应 { code, data, page }</returns>
    [HttpGet]
    public ActionResult GetConnections(
        [FromQuery] Int32 pageIndex = 1,
        [FromQuery] Int32 pageSize = 50,
        [FromQuery] String sort = null,
        [FromQuery] Boolean desc = false,
        [FromQuery] String sourceIp = null,
        [FromQuery] String destIp = null,
        [FromQuery] String protocol = null,
        [FromQuery] String status = null,
        [FromQuery] Int32 deviceId = 0)
    {
        // 限制参数范围
        if (pageIndex < 1) pageIndex = 1;
        if (pageSize < 1) pageSize = 50;
        if (pageSize > 200) pageSize = 200;

        // 1. 读取并解析 conntrack
        var list = ParseConntrack();

        // 2. 筛选
        if (!sourceIp.IsNullOrEmpty())
            list = list.Where(e => e.SourceIP.Contains(sourceIp, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!destIp.IsNullOrEmpty())
            list = list.Where(e => e.DestIP.Contains(destIp, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!protocol.IsNullOrEmpty())
            list = list.Where(e => e.Protocol.EqualIgnoreCase(protocol)).ToList();
        if (!status.IsNullOrEmpty())
            list = list.Where(e => e.Status.EqualIgnoreCase(status)).ToList();
        if (deviceId > 0)
            list = list.Where(e => e.SourceDeviceId == deviceId || e.DestDeviceId == deviceId).ToList();

        // 3. 排序
        if (!sort.IsNullOrEmpty())
        {
            var key = sort.ToLower();
            list = (key, desc) switch
            {
                ("sourceip", false) => list.OrderBy(e => e.SourceIP).ThenBy(e => e.SourcePort).ToList(),
                ("sourceip", true) => list.OrderByDescending(e => e.SourceIP).ThenByDescending(e => e.SourcePort).ToList(),
                ("destip", false) => list.OrderBy(e => e.DestIP).ThenBy(e => e.DestPort).ToList(),
                ("destip", true) => list.OrderByDescending(e => e.DestIP).ThenByDescending(e => e.DestPort).ToList(),
                ("sourceport", false) => list.OrderBy(e => e.SourcePort).ThenBy(e => e.SourceIP).ToList(),
                ("sourceport", true) => list.OrderByDescending(e => e.SourcePort).ThenByDescending(e => e.SourceIP).ToList(),
                ("destport", false) => list.OrderBy(e => e.DestPort).ThenBy(e => e.DestIP).ToList(),
                ("destport", true) => list.OrderByDescending(e => e.DestPort).ThenByDescending(e => e.DestIP).ToList(),
                ("protocol", false) => list.OrderBy(e => e.Protocol).ThenBy(e => e.SourceIP).ToList(),
                ("protocol", true) => list.OrderByDescending(e => e.Protocol).ThenByDescending(e => e.SourceIP).ToList(),
                ("status", false) => list.OrderBy(e => e.Status).ThenBy(e => e.SourceIP).ToList(),
                ("status", true) => list.OrderByDescending(e => e.Status).ThenByDescending(e => e.SourceIP).ToList(),
                ("rxbytes", false) => list.OrderBy(e => e.RxBytes).ToList(),
                ("rxbytes", true) => list.OrderByDescending(e => e.RxBytes).ToList(),
                ("txbytes", false) => list.OrderBy(e => e.TxBytes).ToList(),
                ("txbytes", true) => list.OrderByDescending(e => e.TxBytes).ToList(),
                ("rxpackets", false) => list.OrderBy(e => e.RxPackets).ToList(),
                ("rxpackets", true) => list.OrderByDescending(e => e.RxPackets).ToList(),
                ("txpackets", false) => list.OrderBy(e => e.TxPackets).ToList(),
                ("txpackets", true) => list.OrderByDescending(e => e.TxPackets).ToList(),
                _ => list.OrderBy(e => e.SourceIP).ThenBy(e => e.SourcePort).ToList(),
            };
        }
        else
        {
            list = list.OrderBy(e => e.SourceIP).ThenBy(e => e.SourcePort).ToList();
        }

        // 3.5 批量查询外部 IP 的域名（排除内网 IP 段）
        EnrichWithDomainNames(list);

        // 4. 分页
        var total = list.Count;
        var paged = list.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

        // 5. 重新编号（从 (pageIndex-1)*pageSize+1 开始）
        var idx = (pageIndex - 1) * pageSize + 1;
        foreach (var item in paged)
        {
            item.Id = idx++;
        }

        // 6. 构建统一分页响应
        var pageInfo = new PageInfo
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            TotalCount = total,
            Sort = sort,
            Desc = desc,
        };
        return new JsonResult(ApiResponse.Page(paged, pageInfo));
    }

    /// <summary>解析 /proc/net/nf_conntrack 为连接记录列表</summary>
    private static List<ConnectionDTO> ParseConntrack()
    {
        var result = new List<ConnectionDTO>();

        try
        {
            if (!System.IO.File.Exists(_conntrackPath))
                return result;

            // 构建设备 IP→(DeviceId, DeviceName) 映射，一次性缓存
            var ipMap = BuildDeviceIpMap();

            foreach (var line in System.IO.File.ReadLines(_conntrackPath))
            {
                var dto = ParseConntrackLine(line, ipMap);
                if (dto != null)
                    result.Add(dto);
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("读取 conntrack 失败: {0}", ex.Message);
        }

        return result;
    }

    /// <summary>构建 IP→设备信息的映射字典</summary>
    private static Dictionary<String, (Int32 deviceId, String? name)> BuildDeviceIpMap()
    {
        var map = new Dictionary<String, (Int32, String?)>(StringComparer.OrdinalIgnoreCase);

        try
        {
            // 从 DeviceOnline 获取在线设备的 IP→DeviceId 映射
            var onlines = DeviceOnline.FindAll(DeviceOnline._.IsOnline == true);
            foreach (var o in onlines)
            {
                if (o.DeviceId > 0 && !o.IP.IsNullOrEmpty() && !map.ContainsKey(o.IP))
                {
                    var name = "";
                    try
                    {
                        var dev = Device.FindByKey(o.DeviceId);
                        if (dev != null) name = dev.Name ?? "";
                    }
                    catch
                    {
                        // 设备可能已被删除
                    }
                    map[o.IP] = (o.DeviceId, name);
                }
            }

            // 补充 Device 表中不在线的设备（如静态IP设备）
            var devices = Device.FindAll(Device._.Enable == true);
            foreach (var d in devices)
            {
                if (!d.IP.IsNullOrEmpty() && !map.ContainsKey(d.IP))
                {
                    map[d.IP] = (d.Id, d.Name);
                }
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("构建设备IP映射失败: {0}", ex.Message);
        }

        return map;
    }

    /// <summary>协议号→名称映射</summary>
    private static readonly Dictionary<String, String> _protocolNames = new()
    {
        ["6"] = "tcp",
        ["17"] = "udp",
        ["1"] = "icmp",
        ["2"] = "igmp",
        ["47"] = "gre",
        ["50"] = "esp",
        ["51"] = "ah",
        ["112"] = "vrrp",
    };

    /// <summary>解析单行 conntrack 记录</summary>
    /// <remarks>
    /// Linux 内核 /proc/net/nf_conntrack 使用 %-8s 固定宽度格式化（如 "ipv4     2 tcp      6 299 ESTABLISHED src=…"），
    /// 协议名填充空格至 8 字节。必须用 RemoveEmptyEntries 分割，否则 padding 空串会导致字段错位。
    /// UDP/ICMP 等无状态协议在标头中无 state 字段，需动态检测。
    /// 收发字节/包数依赖内核 nf_conntrack_acct 模块，未加载时始终为 0。
    /// </remarks>
    /// <param name="line">conntrack 行文本</param>
    /// <param name="ipMap">IP→设备映射字典</param>
    /// <returns>连接 DTO，解析失败返回 null</returns>
    private static ConnectionDTO? ParseConntrackLine(String line, Dictionary<String, (Int32 deviceId, String? name)> ipMap)
    {
        // conntrack 行格式示例（%-8s 固定宽度）：
        // ipv4     2 tcp      6 299 ESTABLISHED src=10.0.0.100 dst=142.250.80.14 sport=52060 dport=443 packets=7 bytes=1024 [UNREPLIED] src=142.250.80.14 dst=10.0.0.100 sport=443 dport=52060 packets=9 bytes=4521 [ASSURED] mark=0 use=1
        //
        // 分割后（RemoveEmptyEntries）：
        // [0] l3proto_name (ipv4)
        // [1] l3proto_num  (2 = AF_INET)
        // [2] l4proto_name (tcp/udp/icmp)
        // [3] l4proto_num  (6/17/1)
        // [4] timeout
        // [5] state        (仅 TCP 有此字段；UDP/ICMP 无)
        // [6..] key=value 对 + [flags]
        //
        // 注意：不可使用固定位置提取协议和状态，必须先找到 key=value 起始位置。

        // 必须使用 RemoveEmptyEntries 剔除 %-8s 固定宽度的 padding 空格
        var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        // 找到 key=value 对起始位置（第一个 src= 或 dst= 等带 = 的 token）
        var kvStart = -1;
        for (var i = 0; i < parts.Length; i++)
        {
            if (parts[i].Contains('='))
            {
                kvStart = i;
                break;
            }
            // 方向标记 [UNREPLIED] [ASSURED] 出现在 key=value 之后
            if (parts[i].StartsWith("["))
            {
                kvStart = i;
                break;
            }
        }
        if (kvStart < 4) return null;
        if (kvStart > 7) return null; // 最多 7 个标头字段

        // --- 提取传输层协议 ---
        var protocol = parts[2];
        if (String.IsNullOrEmpty(protocol))
        {
            // 协议名为空时从编号映射
            var l4num = parts.Length > 3 ? parts[3] : "";
            _protocolNames.TryGetValue(l4num, out protocol);
            if (String.IsNullOrEmpty(protocol)) protocol = l4num;
        }

        // --- 提取连接状态 ---
        // 标头字段数 = kvStart。TCP 有 6 个标头字段（含 state），UDP/ICMP 只有 5 个。
        // 如果 kvStart == 6，则 parts[5] 为 state；否则 state 不存在。
        var status = "";
        if (kvStart == 6)
            status = parts[5];
        else if (kvStart == 5)
            status = ""; // UDP/ICMP 无状态

        // 遍历所有 token 提取 src/dst/sport/dport/packets/bytes
        // 第一个出现的 src/dst/sport/dport/packets/bytes 为原始方向（internal→external）
        // 第二个出现的为回复方向（external→internal）
        // 使用 per-key 首次/二次出现区分方向，而非依赖 [flags] 切换 phase，
        // 因为 [ASSURED]/[UNREPLIED] 在不同内核版本中的位置不一致。
        String? src1 = null, dst1 = null, src2 = null, dst2 = null;
        Int32 sport1 = 0, dport1 = 0, sport2 = 0, dport2 = 0;
        Int64 packets1 = 0, bytes1 = 0, packets2 = 0, bytes2 = 0;
        Boolean gotSrc = false, gotDst = false;
        Boolean gotSport = false, gotDport = false;
        Boolean gotPackets = false, gotBytes = false;

        foreach (var token in parts)
        {
            if (token.StartsWith("src="))
            {
                var val = token[4..];
                if (!gotSrc) { src1 = val; gotSrc = true; }
                else src2 = val;
            }
            else if (token.StartsWith("dst="))
            {
                var val = token[4..];
                if (!gotDst) { dst1 = val; gotDst = true; }
                else dst2 = val;
            }
            else if (token.StartsWith("sport="))
            {
                if (Int32.TryParse(token[6..], out var port))
                {
                    if (!gotSport) { sport1 = port; gotSport = true; }
                    else sport2 = port;
                }
            }
            else if (token.StartsWith("dport="))
            {
                if (Int32.TryParse(token[6..], out var port))
                {
                    if (!gotDport) { dport1 = port; gotDport = true; }
                    else dport2 = port;
                }
            }
            else if (token.StartsWith("packets="))
            {
                if (Int64.TryParse(token[8..], out var val))
                {
                    if (!gotPackets) { packets1 = val; gotPackets = true; }
                    else packets2 = val;
                }
            }
            else if (token.StartsWith("bytes="))
            {
                if (Int64.TryParse(token[6..], out var val))
                {
                    if (!gotBytes) { bytes1 = val; gotBytes = true; }
                    else bytes2 = val;
                }
            }
            // 忽略 mark/use/zone/[flags] 等标记字段
        }

        if (src1.IsNullOrEmpty() || dst1.IsNullOrEmpty())
            return null;

        // 原始方向 = 内部→外部（发送 Tx）
        // 回复方向 = 外部→内部（接收 Rx）
        // 对于对称连接（如 UDP），两个方向可能都有数据
        var dto = new ConnectionDTO
        {
            SourceIP = src1!,
            SourcePort = sport1,
            DestIP = dst1!,
            DestPort = dport1,
            Protocol = protocol,
            Status = status,
            TxBytes = bytes1,
            TxPackets = packets1,
            RxBytes = bytes2,
            RxPackets = packets2,
        };

        // 回填设备信息
        if (ipMap.TryGetValue(dto.SourceIP, out var srcDev))
        {
            dto.SourceDeviceId = srcDev.deviceId;
            dto.SourceDeviceName = srcDev.name;
        }
        if (ipMap.TryGetValue(dto.DestIP, out var dstDev))
        {
            dto.DestDeviceId = dstDev.deviceId;
            dto.DestDeviceName = dstDev.name;
        }

        return dto;
    }

    /// <summary>批量查询外部 IP 的域名并填充到 DTO</summary>
    private static void EnrichWithDomainNames(List<ConnectionDTO> list)
    {
        try
        {
            // 收集所有唯一的公网 IP（排除内网段）
            var publicIps = new HashSet<String>(StringComparer.OrdinalIgnoreCase);
            foreach (var dto in list)
            {
                if (!dto.DestIP.IsNullOrEmpty() && IsPublicIP(dto.DestIP))
                    publicIps.Add(dto.DestIP);
            }
            if (publicIps.Count == 0) return;

            // 批量查询 DnsResolution（取最新一条域名）
            var ipDomainMap = new Dictionary<String, String>(StringComparer.OrdinalIgnoreCase);
            foreach (var ip in publicIps)
            {
                var resolution = DnsResolution.FindLatestByIp(ip);
                if (resolution != null && !resolution.Domain.IsNullOrEmpty())
                    ipDomainMap[ip] = resolution.Domain;
            }

            if (ipDomainMap.Count == 0) return;

            // 回填到每个 DTO
            foreach (var dto in list)
            {
                if (!dto.DestIP.IsNullOrEmpty() && ipDomainMap.TryGetValue(dto.DestIP, out var domain))
                    dto.DestDomain = domain;
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("批量查询域名失败: {0}", ex.Message);
        }
    }

    /// <summary>判断 IP 是否为公网 IP（排除内网/回环/保留段）</summary>
    private static Boolean IsPublicIP(String ip)
    {
        if (ip.IsNullOrEmpty()) return false;
        // 排除回环
        if (ip.StartsWith("127.")) return false;
        // 排除 0.x (保留)
        if (ip.StartsWith("0.")) return false;
        // 排除 A 类内网
        if (ip.StartsWith("10.")) return false;
        // 排除 B 类内网
        if (ip.StartsWith("172."))
        {
            var parts = ip.Split('.');
            if (parts.Length >= 2 && Int32.TryParse(parts[1], out var second))
                if (second >= 16 && second <= 31) return false;
        }
        // 排除 C 类内网
        if (ip.StartsWith("192.168.")) return false;
        // 排除链路本地
        if (ip.StartsWith("169.254.")) return false;
        // 排除组播
        if (ip.StartsWith("224.") || ip.StartsWith("239.")) return false;
        return true;
    }
}
