using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc;
using NewLife;
using NewLife.Log;
using NewLife.Web;
using Rainbow.Entity;
using Rainbow.Entity.Models;
using Rainbow.Services;
using XCode;

namespace Rainbow.Web.Controllers;

/// <summary>设备管理 API。管理终端设备识别、详情、搜索、拉黑/解封等操作</summary>
[ApiController]
[Route("api/devices")]
public class DeviceController : ControllerBase
{
    private readonly DeviceBlockService _blockService;
    private readonly OuiLookupService _ouiLookup;
    private readonly DeviceRefreshService _refreshService;
    private readonly INetworkInterfaceManager _interfaceManager;

    /// <summary>构造设备管理控制器</summary>
    /// <param name="blockService">设备阻断服务（防火墙联动 + 状态同步）</param>
    /// <param name="ouiLookup">OUI 厂商识别服务</param>
    /// <param name="refreshService">设备刷新服务（本机注册 + ARP 采集）</param>
    /// <param name="interfaceManager">网口管理接口</param>
    public DeviceController(DeviceBlockService blockService, OuiLookupService ouiLookup, DeviceRefreshService refreshService, INetworkInterfaceManager interfaceManager)
    {
        _blockService = blockService;
        _ouiLookup = ouiLookup;
        _refreshService = refreshService;
        _interfaceManager = interfaceManager;
    }

    /// <summary>获取设备分页列表（合并 DeviceOnline 实时快照）。所有筛选/排序/分页均在服务端执行。遵循 Cube WebAPI 统一响应格式</summary>
    /// <param name="pager">分页与排序参数（pageIndex/pageSize/sort/desc 自动绑定）</param>
    /// <param name="groupId">分组筛选，0=未分组，null=全部</param>
    /// <param name="online">在线状态筛选</param>
    /// <param name="search">模糊搜索（MAC/IP/主机名/别名）</param>
    /// <returns>统一格式的 API 响应 { code, data, page, stat }</returns>
    [HttpGet]
    public ActionResult GetDevices(
        [FromQuery] Pager pager,
        [FromQuery] Int32? groupId = null,
        [FromQuery] Boolean? online = null,
        [FromQuery] String search = null)
    {
        if (pager.PageIndex < 1) pager.PageIndex = 1;
        if (pager.PageSize < 1) pager.PageSize = 20;
        if (pager.PageSize > 200) pager.PageSize = 200;
        pager.RetrieveTotalCount = true;

        // 构建筛选条件
        var exp = BuildDeviceFilter(groupId, online, search);

        // 触发后台异步扫描（受 60 秒冷却限制，不阻塞响应）
        // DeviceRefreshService 为 Singleton，Task.Run 捕获的闭包安全
        _ = Task.Run(async () =>
        {
            try { await _refreshService.TryRefreshAsync(TimeSpan.FromSeconds(60)); }
            catch (Exception ex) { XTrace.WriteLine("DeviceController.GetDevices 后台扫描异常: {0}", ex); }
        });

        // IP排序用IP2Int主排+IP字符串辅排，实现正确数字序
        if (pager.Sort.EqualIgnoreCase("IP"))
            pager.Sort = "IP2Int,IP";
        var list = Device.FindAll(exp, pager);

        // 懒填充厂商信息
        foreach (var device in list)
        {
            if (device.Vendor.IsNullOrEmpty() && !device.Mac.IsNullOrEmpty())
                _ouiLookup.TrySetVendor(device.Mac, device);
        }

        var merged = MergeDeviceOnline(list);

        // 统计信息（反映当前筛选范围）
        var stat = BuildDeviceStat(exp);

        return this.OkPage(merged, pager, stat);
    }

    /// <summary>获取指定设备详情</summary>
    /// <param name="id">设备编号</param>
    /// <returns>设备信息</returns>
    [HttpGet("{id}")]
    public ActionResult<Device> GetDevice(Int32 id)
    {
        var device = Device.FindById(id);
        if (device == null) return NotFound(new { error = "设备不存在" });
        // 懒填充厂商信息
        if (device.Vendor.IsNullOrEmpty() && !device.Mac.IsNullOrEmpty())
            _ouiLookup.TrySetVendor(device.Mac, device);
        return Ok(device);
    }

    /// <summary>获取当前在线设备列表</summary>
    /// <returns>在线设备列表</returns>
    [HttpGet("online")]
    public ActionResult<IList<Device>> GetOnlineDevices()
    {
        var list = Device.FindAll(Device._.Online == true);
        return this.OkData(list);
    }

    /// <summary>按所属人查询设备</summary>
    /// <param name="owner">所属人标识</param>
    /// <returns>设备列表</returns>
    [HttpGet("by-owner")]
    public ActionResult<IList<Device>> GetByOwner([FromQuery] String owner)
    {
        if (owner.IsNullOrEmpty()) return BadRequest(new { error = "owner 不能为空" });
        var list = Device.FindAll(Device._.MemberId == owner);
        return this.OkData(list);
    }

    /// <summary>更新设备名称（别名）</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <param name="dto">新名称</param>
    /// <returns>操作结果</returns>
    [HttpPut("{mac}/name")]
    public ActionResult UpdateName(String mac, [FromBody] NameDto dto)
    {
        var device = Device.FindByMac(mac);
        if (device == null) return NotFound(new { error = "设备不存在" });
        device.Name = dto.Name;
        device.Update();
        return Ok(new { success = true });
    }

    /// <summary>更新设备详细信息（所属人/种类/图标/分组/静态IP/备注）</summary>
    /// <param name="id">设备编号</param>
    /// <param name="dto">设备详情</param>
    /// <returns>操作结果</returns>
    [HttpPut("{id}/detail")]
    public ActionResult UpdateDetail(Int32 id, [FromBody] DeviceDetailDto dto)
    {
        var device = Device.FindById(id);
        if (device == null) return NotFound(new { error = "设备不存在" });
        if (dto.Name != null) device.Name = dto.Name;
        if (dto.MemberId.HasValue) device.MemberId = dto.MemberId.Value;
        if (dto.Kind.HasValue) device.Kind = (DeviceKinds)dto.Kind.Value;
        if (dto.Icon != null) device.Icon = dto.Icon;
        if (dto.GroupId.HasValue) device.GroupId = dto.GroupId.Value;
        if (dto.IP != null) device.IP = dto.IP;
        if (dto.StaticIP.HasValue) device.StaticIP = dto.StaticIP.Value;
        if (dto.DailyQuotaMinutes.HasValue) device.DailyQuotaMinutes = dto.DailyQuotaMinutes.Value;
        if (dto.Remark != null) device.Remark = dto.Remark;
        device.Update();
        return Ok(new { success = true });
    }

    /// <summary>拉黑设备（禁止上网）。联动防火墙 MAC 级 DROP 并更新设备状态</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>操作结果</returns>
    [HttpPost("{mac}/block")]
    public async Task<ActionResult> BlockDevice(String mac)
    {
        if (!DeviceBlockService.IsValidMac(mac)) return BadRequest(new { error = "非法 MAC 地址" });
        var device = Device.FindByMac(mac);
        if (device == null) return NotFound(new { error = "设备不存在" });

        var ok = await _blockService.BlockAsync(mac);
        return Ok(new { success = true, firewallApplied = ok, message = ok ? "设备已拉黑并阻断网络" : "设备已标记，防火墙阻断未生效（非 Linux 或权限不足）" });
    }

    /// <summary>解封设备（恢复上网）。联动防火墙移除 DROP 并更新设备状态</summary>
    /// <param name="mac">设备 MAC 地址</param>
    /// <returns>操作结果</returns>
    [HttpPost("{mac}/unblock")]
    public async Task<ActionResult> UnblockDevice(String mac)
    {
        if (!DeviceBlockService.IsValidMac(mac)) return BadRequest(new { error = "非法 MAC 地址" });
        var device = Device.FindByMac(mac);
        if (device == null) return NotFound(new { error = "设备不存在" });

        var ok = await _blockService.UnblockAsync(mac);
        return Ok(new { success = true, firewallApplied = ok, message = ok ? "设备已解封并恢复网络" : "设备已标记，防火墙恢复未生效（非 Linux 或权限不足）" });
    }

    /// <summary>获取设备关联策略（所属人关联设备/分组/在线状态）</summary>
    /// <param name="id">设备编号</param>
    /// <returns>策略列表</returns>
    [HttpGet("{id}/policies")]
    public ActionResult GetPolicies(Int32 id)
    {
        var device = Device.FindById(id);
        if (device == null) return NotFound(new { error = "设备不存在" });
        var policies = new List<Object>();
        if (device.MemberId > 0)
        {
            var ownerDevices = Device.FindAll(Device._.MemberId == device.MemberId);
            policies.Add(new { type = "member", memberId = device.MemberId, count = ownerDevices.Count, online = ownerDevices.Count(d => d.Online) });
        }
        policies.Add(new { type = "device", enable = device.Enable, online = device.Online, group = device.Group?.Name, memberId = device.MemberId });
        return Ok(policies);
    }

    /// <summary>批量拉黑分组内所有设备</summary>
    /// <param name="groupId">分组编号</param>
    /// <returns>拉黑数量</returns>
    [HttpPost("group-block/{groupId}")]
    public ActionResult BlockGroup(Int32 groupId)
    {
        var devices = Device.FindAll(Device._.GroupId == groupId & Device._.Enable == true);
        var count = 0;
        foreach (var d in devices) { d.Enable = false; d.Update(); count++; }
        return Ok(new { success = true, blockedCount = count });
    }

    /// <summary>批量解封分组内所有设备</summary>
    /// <param name="groupId">分组编号</param>
    /// <returns>解封数量</returns>
    [HttpPost("group-unblock/{groupId}")]
    public ActionResult UnblockGroup(Int32 groupId)
    {
        var devices = Device.FindAll(Device._.GroupId == groupId & Device._.Enable == false);
        var count = 0;
        foreach (var d in devices) { d.Enable = true; d.Update(); count++; }
        return Ok(new { success = true, unblockedCount = count });
    }

    /// <summary>获取各分组的设备统计明细（在线/离线/拉黑），含未分组和全局汇总</summary>
    /// <remarks>
    /// 返回每分组的在线/离线/拉黑设备数，供前端 GroupPanel 展示"孩子 5/8"格式。
    /// 校验关系：Σ groups.total + ungrouped.total = global.total
    /// </remarks>
    /// <returns>分组统计 { groups, ungrouped, global }</returns>
    [HttpGet("group-stats")]
    public ActionResult GetGroupStats()
    {
        var allGroups = DeviceGroup.FindAll();
        var groups = new List<Object>(allGroups.Count);

        foreach (var gp in allGroups)
        {
            var groupExp = Device._.GroupId == gp.Id;
            var online = Device.FindCount(groupExp & Device._.Online == true & Device._.Enable == true);
            var offline = Device.FindCount(groupExp & Device._.Online == false & Device._.Enable == true);
            var blocked = Device.FindCount(groupExp & Device._.Enable == false);
            groups.Add(new
            {
                groupId = gp.Id,
                name = gp.Name,
                online,
                offline,
                blocked,
                total = online + offline + blocked,
            });
        }

        // 未分组设备：GroupId IS NULL 或 GroupId == 0
        var ungroupedExp = Device._.GroupId.IsNull() | Device._.GroupId == 0;
        var ungroupedOnline = Device.FindCount(ungroupedExp & Device._.Online == true & Device._.Enable == true);
        var ungroupedOffline = Device.FindCount(ungroupedExp & Device._.Online == false & Device._.Enable == true);
        var ungroupedBlocked = Device.FindCount(ungroupedExp & Device._.Enable == false);
        var ungrouped = new
        {
            online = ungroupedOnline,
            offline = ungroupedOffline,
            blocked = ungroupedBlocked,
            total = ungroupedOnline + ungroupedOffline + ungroupedBlocked,
        };

        // 全局汇总
        var globalOnline = Device.FindCount(Device._.Online == true & Device._.Enable == true);
        var globalOffline = Device.FindCount(Device._.Online == false & Device._.Enable == true);
        var globalBlocked = Device.FindCount(Device._.Enable == false);
        var global = new
        {
            online = globalOnline,
            offline = globalOffline,
            blocked = globalBlocked,
            total = globalOnline + globalOffline + globalBlocked,
        };

        return Ok(new { groups, ungrouped, global });
    }

    /// <summary>获取/刷新本机 Rainbow 服务器设备信息</summary>
    /// <remarks>
    /// 触发 DeviceRefreshService.RefreshLocalAsync() 采集本机网口信息，
    /// 注册到 Device 表后返回本机 Device 记录。
    /// 终端管理页面加载时调用此接口可确保本机出现在设备列表中。
    /// </remarks>
    /// <returns>本机 Device 记录</returns>
    [HttpGet("self")]
    public async Task<ActionResult<Device>> GetSelfDevice()
    {
        await _refreshService.RefreshLocalAsync();
        var device = _refreshService.GetSelfDevice();
        if (device == null)
            return Ok(new { message = "本机信息已采集，但尚未注册为设备（可能无有效网口）" });
        return Ok(device);
    }

    /// <summary>触发全量终端刷新（ARP 表采集 + 本机信息注册），返回设备分页列表（合并 DeviceOnline）</summary>
    /// <param name="pager">分页与排序参数（pageIndex/pageSize/sort/desc 自动绑定）</param>
    /// <param name="groupId">分组筛选，0=未分组，null=全部</param>
    /// <param name="online">在线状态筛选</param>
    /// <param name="search">模糊搜索（MAC/IP/主机名/别名）</param>
    /// <remarks>
    /// 前端页面加载时调用此接口，触发 ARP 表采集写入 DeviceOnline 表，
    /// DeviceHistoryTracker 随后自动创建/更新 Device 记录。
    /// 建议配合 ~1000ms 异步等待以改善用户体验。
    /// </remarks>
    /// <returns>统一格式的 API 响应 { code, data, page, stat }</returns>
    [HttpPost("refresh")]
    public async Task<ActionResult> RefreshDevices(
        [FromQuery] Pager pager,
        [FromQuery] Int32? groupId = null,
        [FromQuery] Boolean? online = null,
        [FromQuery] String search = null)
    {
        if (pager.PageIndex < 1) pager.PageIndex = 1;
        if (pager.PageSize < 1) pager.PageSize = 20;
        if (pager.PageSize > 200) pager.PageSize = 200;
        pager.RetrieveTotalCount = true;

        // 先触发 ARP 采集写入 DeviceOnline
        await _refreshService.RefreshArpAsync();

        // 再触发本机信息注册
        await _refreshService.RefreshLocalAsync();

        // DeviceHistoryTracker 异步处理 DeviceOnline→Device 关联（每 30 秒定时运行），不阻塞等待

        // 构建筛选条件
        var exp = BuildDeviceFilter(groupId, online, search);

        // IP排序用IP2Int主排+IP字符串辅排，实现正确数字序
        if (pager.Sort.EqualIgnoreCase("IP"))
            pager.Sort = "IP2Int,IP";
        var list = Device.FindAll(exp, pager);

        // 懒填充厂商信息
        foreach (var device in list)
        {
            if (device.Vendor.IsNullOrEmpty() && !device.Mac.IsNullOrEmpty())
                _ouiLookup.TrySetVendor(device.Mac, device);
        }

        // 加载 DeviceOnline 实时快照并合并
        var merged = MergeDeviceOnline(list);

        // 统计信息（反映当前筛选范围）
        var stat = BuildDeviceStat(exp);

        return this.OkPage(merged, pager, stat);
    }

    /// <summary>构建设备筛选条件（分组/在线状态/模糊搜索）</summary>
    /// <param name="groupId">分组筛选，0=未分组，null=全部</param>
    /// <param name="online">在线状态筛选</param>
    /// <param name="search">模糊搜索关键词</param>
    /// <returns>XCode 查询表达式，无筛选条件时返回 null</returns>
    private static Expression BuildDeviceFilter(Int32? groupId, Boolean? online, String search)
    {
        var exp = new WhereExpression();

        if (groupId.HasValue)
        {
            if (groupId.Value == 0)
                exp &= Device._.GroupId.IsNull() | Device._.GroupId == 0;
            else
                exp &= Device._.GroupId == groupId.Value;
        }

        if (online.HasValue)
        {
            if (online.Value)
                exp &= Device._.Online == true;
            else
                exp &= Device._.Online == false;
        }

        if (!search.IsNullOrEmpty())
            exp &= Device._.Mac.Contains(search) | Device._.IP.Contains(search) | Device._.HostName.Contains(search) | Device._.Name.Contains(search) | Device._.Vendor.Contains(search);

        return exp;
    }

    /// <summary>构建设备统计信息（反映当前筛选范围）</summary>
    /// <param name="exp">筛选条件表达式</param>
    /// <returns>匿名统计对象 { total, online, offline, blocked }</returns>
    private static Object BuildDeviceStat(Expression exp)
    {
        var total = Device.FindCount(exp);
        var online = Device.FindCount(exp & Device._.Online == true & Device._.Enable == true);
        var offline = Device.FindCount(exp & Device._.Online == false & Device._.Enable == true);
        var blocked = Device.FindCount(exp & Device._.Enable == false);

        return new { total, online, offline, blocked };
    }

    /// <summary>合并 DeviceOnline 实时快照到设备列表</summary>
    private static Object MergeDeviceOnline(IList<Device> list)
    {
        var onlines = DeviceOnline.FindAll()
            .Where(e => e.DeviceId > 0)
            .GroupBy(e => e.DeviceId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(e => e.UpdateTime).First());

        return list.Select(d =>
        {
            DeviceOnline o = null;
            onlines?.TryGetValue(d.Id, out o);
            return new
            {
                d.Id,
                d.Name,
                d.Mac,
                d.IP,
                d.IP2Int,
                d.HostName,
                d.Kind,
                d.Vendor,
                d.Icon,
                d.MemberId,
                d.GroupId,
                d.Online,
                d.LastOnline,
                d.OnlineTime,
                d.Traffic,
                d.Logins,
                d.Enable,
                d.StaticIP,
                d.Remark,
                d.CreateTime,
                d.UpdateTime,
                MemberName = d.MemberName,
                GroupName = d.GroupName,
                connections = o?.ConnCount ?? 0,
                rxBytes = o?.RxBytes ?? 0L,
                txBytes = o?.TxBytes ?? 0L,
                interfaceName = o?.Interface ?? "",
                onlineRxBytes = o?.RxBytes ?? 0L,
                onlineTxBytes = o?.TxBytes ?? 0L,
            };
        }).ToList();
    }

    /// <summary>获取所有在线设备的实时累计流量。按 MAC 返回 rxBytes/txBytes/connCount</summary>
    /// <remarks>
    /// 实时解析 /proc/net/nf_conntrack，按 IP 聚合累计收发字节。
    /// 前端每 N 秒轮询，自行计算差值得到速率。
    /// 仅 Linux 有效，非 Linux 返回空字典。
    /// </remarks>
    /// <returns>MAC→流量快照字典</returns>
    [HttpGet("traffic")]
    public ActionResult GetDeviceTraffic()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            return Ok(new Dictionary<String, Object>());

        var trafficByIp = StatCollector.CollectDeviceTrafficFromConntrack();
        var connCounts = CollectConnCounts();

        var all = Device.FindAll();
        var result = new Dictionary<String, Object>(all.Count);
        foreach (var device in all)
        {
            if (device.Mac.IsNullOrEmpty()) continue;

            var ip = device.IP ?? "";
            (Int64 rxBytes, Int64 txBytes) = (0, 0);
            if (!ip.IsNullOrEmpty() && trafficByIp.TryGetValue(ip, out var tv))
                (rxBytes, txBytes) = tv;

            var conns = !ip.IsNullOrEmpty() && connCounts.TryGetValue(ip, out var cc) ? cc : 0;

            result[device.Mac] = new { rxBytes, txBytes, connCount = conns, ip };
        }
        return Ok(result);
    }

    /// <summary>从 conntrack 采集每 IP 连接数（轻量版，避免重复读文件）</summary>
    /// <returns>IP→连接数</returns>
    private static Dictionary<String, Int32> CollectConnCounts()
    {
        var result = new Dictionary<String, Int32>(StringComparer.OrdinalIgnoreCase);
        try
        {
            var path = "/proc/net/nf_conntrack";
            if (!System.IO.File.Exists(path)) return result;
            var lines = System.IO.File.ReadAllLines(path);
            foreach (var line in lines)
            {
                var idx = line.IndexOf("src=", StringComparison.Ordinal);
                if (idx < 0) continue;
                var part = line[(idx + 4)..];
                var sp = part.IndexOf(' ');
                var ip = sp > 0 ? part[..sp] : part;
                if (!ip.IsNullOrEmpty())
                {
                    result.TryGetValue(ip, out var c);
                    result[ip] = c + 1;
                }
            }
        }
        catch { }
        return result;
    }

    #region OUI 厂商库更新

    /// <summary>触发 OUI 厂商数据库在线更新。从 IEEE 官方 oui.txt 下载并解析后写入本地库</summary>
    /// <remarks>
    /// 更新过程：
    /// 1. 从 https://standards-oui.ieee.org/oui.txt 下载 OUI 数据库
    /// 2. 解析 (base 16) 格式的 MAC 前缀 → 厂商名映射
    /// 3. 清空旧的在线来源数据（Source=1），批量写入新数据
    /// 4. 重载内存表，不影响离线回退
    /// 
    /// 同步操作，等待下载 + 解析 + 入库完成后返回。网络超时默认 10 秒。
    /// </remarks>
    /// <returns>更新结果 { success, count, message }</returns>
    [HttpPost("oui/update")]
    public async Task<ActionResult> UpdateOui()
    {
        var result = await _ouiLookup.UpdateFromIeeeAsync();
        if (result.Success)
            return Ok(new { success = true, count = result.Count, message = result.Message });
        else
            return StatusCode(500, new { success = false, message = result.Message });
    }

    /// <summary>获取 OUI 厂商库统计信息</summary>
    /// <returns>统计信息 { totalCount, embeddedCount, dbCount, lastUpdateTime, lastUpdateMessage }</returns>
    [HttpGet("oui/stats")]
    public ActionResult GetOuiStats()
    {
        var stats = _ouiLookup.GetStats();
        return Ok(new
        {
            totalCount = stats.TotalCount,
            embeddedCount = stats.EmbeddedCount,
            dbCount = stats.DbCount,
            lastUpdateTime = stats.LastUpdateTime,
            lastUpdateMessage = stats.LastUpdateMessage,
        });
    }

    /// <summary>从 NewLife 官方源更新 OUI 厂商数据库。下载 oui.zip 并解压解析后写入本地库</summary>
    /// <remarks>
    /// 数据源：https://x.newlifex.com/oui.zip
    /// 使用 WebClientX.DownloadLink 下载（参考 NewLife.IP 的下载机制），
    /// 解压后得到 IEEE 格式 oui.txt，解析后写入 OuiPrefix 表（Source=2）。
    /// </remarks>
    /// <returns>更新结果 { success, count, message }</returns>
    [HttpPost("oui/update-newlife")]
    public async Task<ActionResult> UpdateOuiFromNewLife()
    {
        var result = await _ouiLookup.UpdateFromNewLifeZipAsync();
        if (result.Success)
            return Ok(new { success = true, count = result.Count, message = result.Message });
        else
            return StatusCode(500, new { success = false, message = result.Message });
    }

    #endregion
}

public class NameDto { public String Name { get; set; } = ""; }

public class DeviceDetailDto
{
    public String? Name { get; set; }
    public String? IP { get; set; }
    public Int32? MemberId { get; set; }
    public Int32? Kind { get; set; }
    public String? Icon { get; set; }
    public Int32? GroupId { get; set; }
    public Boolean? StaticIP { get; set; }
    public Int32? DailyQuotaMinutes { get; set; }
    public String? Remark { get; set; }
}
