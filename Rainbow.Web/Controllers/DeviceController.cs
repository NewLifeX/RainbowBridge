using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc;
using NewLife;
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

    /// <summary>构造设备管理控制器</summary>
    /// <param name="blockService">设备阻断服务（防火墙联动 + 状态同步）</param>
    /// <param name="ouiLookup">OUI 厂商识别服务</param>
    public DeviceController(DeviceBlockService blockService, OuiLookupService ouiLookup)
    {
        _blockService = blockService;
        _ouiLookup = ouiLookup;
    }

    /// <summary>获取所有设备列表</summary>
    /// <returns>设备列表</returns>
    [HttpGet]
    public ActionResult<IList<Device>> GetDevices()
    {
        var list = Device.FindAllWithCache();
        // 懒填充厂商信息
        foreach (var device in list)
        {
            if (device.Vendor.IsNullOrEmpty() && !device.Mac.IsNullOrEmpty())
                _ouiLookup.TrySetVendor(device.Mac, device);
        }
        return Ok(list);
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
        return Ok(list);
    }

    /// <summary>按所属人查询设备</summary>
    /// <param name="owner">所属人标识</param>
    /// <returns>设备列表</returns>
    [HttpGet("by-owner")]
    public ActionResult<IList<Device>> GetByOwner([FromQuery] String owner)
    {
        if (owner.IsNullOrEmpty()) return BadRequest(new { error = "owner 不能为空" });
        var list = Device.FindAll(Device._.MemberId == owner);
        return Ok(list);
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
        if (dto.MemberId.HasValue) device.MemberId = dto.MemberId.Value;
        if (dto.Kind.HasValue) device.Kind = (DeviceKinds)dto.Kind.Value;
        if (!dto.Icon.IsNullOrEmpty()) device.Icon = dto.Icon;
        if (dto.GroupId.HasValue) device.GroupId = dto.GroupId.Value;
        if (dto.StaticIP.HasValue) device.StaticIP = dto.StaticIP.Value;
        if (!dto.Remark.IsNullOrEmpty()) device.Remark = dto.Remark;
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

        var all = Device.FindAllWithCache();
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
}

public class NameDto { public String Name { get; set; } = ""; }

public class DeviceDetailDto
{
    public Int32? MemberId { get; set; }
    public Int32? Kind { get; set; }
    public String Icon { get; set; }
    public Int32? GroupId { get; set; }
    public Boolean? StaticIP { get; set; }
    public String Remark { get; set; }
}
