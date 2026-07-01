using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Entity;
using XCode;

namespace Rainbow.Web.Controllers;

/// <summary>设备管理 API</summary>
[ApiController]
[Route("api/devices")]
public class DeviceController : ControllerBase
{
    /// <summary>获取所有设备列表</summary>
    [HttpGet]
    public ActionResult<IList<Device>> GetDevices()
    {
        var list = Device.FindAllWithCache();
        return Ok(list);
    }

    /// <summary>获取设备详情</summary>
    [HttpGet("{id}")]
    public ActionResult<Device> GetDevice(Int64 id)
    {
        var device = Device.FindById(id);
        if (device == null) return NotFound(new { error = "设备不存在" });

        // 返回关联的分组信息
        return Ok(new
        {
            device.Id,
            device.MacAddress,
            device.IpAddress,
            device.HostName,
            device.Alias,
            device.OwnerName,
            device.DeviceType,
            device.Icon,
            device.Vendor,
            device.GroupId,
            device.GroupName,
            device.FirstSeen,
            device.LastSeen,
            device.IsOnline,
            device.IsBlocked,
            device.DailyOnlineSeconds,
            device.DailyTrafficBytes,
            device.Remark
        });
    }

    /// <summary>获取在线设备</summary>
    [HttpGet("online")]
    public ActionResult<IList<Device>> GetOnlineDevices()
    {
        var list = Device.FindAll(Device._.IsOnline == true);
        return Ok(list);
    }

    /// <summary>按所属人查询设备列表</summary>
    [HttpGet("by-owner")]
    public ActionResult<IList<Device>> GetByOwner([FromQuery] String ownerName)
    {
        if (ownerName.IsNullOrEmpty()) return BadRequest(new { error = "ownerName 不能为空" });

        var list = Device.FindAll(Device._.OwnerName == ownerName);
        return Ok(list);
    }

    /// <summary>更新设备别名</summary>
    [HttpPut("{mac}/alias")]
    public ActionResult UpdateAlias(String mac, [FromBody] AliasDto dto)
    {
        var device = Device.FindByMacAddress(mac);
        if (device == null) return NotFound(new { error = "设备不存在" });

        device.Alias = dto.Alias;
        device.Update();

        return Ok(new { success = true });
    }

    /// <summary>更新设备详情（所属人/种类/图标/备注）</summary>
    [HttpPut("{id}/detail")]
    public ActionResult UpdateDetail(Int64 id, [FromBody] DeviceDetailDto dto)
    {
        var device = Device.FindById(id);
        if (device == null) return NotFound(new { error = "设备不存在" });

        if (!dto.OwnerName.IsNullOrEmpty()) device.OwnerName = dto.OwnerName;
        if (!dto.DeviceType.IsNullOrEmpty()) device.DeviceType = dto.DeviceType;
        if (!dto.Icon.IsNullOrEmpty()) device.Icon = dto.Icon;
        if (!dto.GroupName.IsNullOrEmpty()) device.GroupName = dto.GroupName;
        if (dto.GroupId.HasValue) device.GroupId = dto.GroupId.Value;
        if (!dto.Remark.IsNullOrEmpty()) device.Remark = dto.Remark;

        device.Update();

        return Ok(new { success = true });
    }

    /// <summary>拉黑设备</summary>
    [HttpPost("{mac}/block")]
    public ActionResult BlockDevice(String mac)
    {
        var device = Device.FindByMacAddress(mac);
        if (device == null) return NotFound(new { error = "设备不存在" });

        device.IsBlocked = true;
        device.Update();

        return Ok(new { success = true, message = "设备已拉黑" });
    }

    /// <summary>解封设备</summary>
    [HttpPost("{mac}/unblock")]
    public ActionResult UnblockDevice(String mac)
    {
        var device = Device.FindByMacAddress(mac);
        if (device == null) return NotFound(new { error = "设备不存在" });

        device.IsBlocked = false;
        device.Update();

        return Ok(new { success = true, message = "设备已解封" });
    }

    /// <summary>获取设备关联的策略（所属分组和个人的防火墙/DNS规则）</summary>
    [HttpGet("{id}/policies")]
    public ActionResult GetPolicies(Int64 id)
    {
        var device = Device.FindById(id);
        if (device == null) return NotFound(new { error = "设备不存在" });

        // 获取该设备所属分组的防火墙规则和 DNS 规则
        var policies = new List<Object>();

        // 分组级防火墙规则（按设备 GroupName 匹配）
        if (!device.GroupName.IsNullOrEmpty())
        {
            // 简化实现：返回该分组下设备的拉黑状态作为策略摘要
            var groupDevices = Device.FindAll(Device._.GroupName == device.GroupName);
            var blockedCount = groupDevices.Count(d => d.IsBlocked);

            policies.Add(new
            {
                type = "group_summary",
                groupName = device.GroupName,
                deviceCount = groupDevices.Count,
                blockedCount,
                onlineCount = groupDevices.Count(d => d.IsOnline)
            });
        }

        // 个人级策略
        if (!device.OwnerName.IsNullOrEmpty())
        {
            var ownerDevices = Device.FindAll(Device._.OwnerName == device.OwnerName);
            policies.Add(new
            {
                type = "owner_summary",
                ownerName = device.OwnerName,
                deviceCount = ownerDevices.Count,
                blockedCount = ownerDevices.Count(d => d.IsBlocked),
                onlineCount = ownerDevices.Count(d => d.IsOnline)
            });
        }

        // 设备自身策略
        policies.Add(new
        {
            type = "device",
            isBlocked = device.IsBlocked,
            isOnline = device.IsOnline,
            groupName = device.GroupName ?? "",
            ownerName = device.OwnerName ?? ""
        });

        return Ok(policies);
    }

    /// <summary>按分组批量拉黑设备</summary>
    [HttpPost("group-block/{groupId}")]
    public ActionResult BlockGroup(Int32 groupId)
    {
        var devices = Device.FindAll(Device._.GroupId == groupId & Device._.IsBlocked == false);
        var count = 0;
        foreach (var d in devices)
        {
            d.IsBlocked = true;
            d.Update();
            count++;
        }

        return Ok(new { success = true, message = $"已拉黑 {count} 台设备", blockedCount = count });
    }

    /// <summary>按分组批量解封设备</summary>
    [HttpPost("group-unblock/{groupId}")]
    public ActionResult UnblockGroup(Int32 groupId)
    {
        var devices = Device.FindAll(Device._.GroupId == groupId & Device._.IsBlocked == true);
        var count = 0;
        foreach (var d in devices)
        {
            d.IsBlocked = false;
            d.Update();
            count++;
        }

        return Ok(new { success = true, message = $"已解封 {count} 台设备", unblockedCount = count });
    }
}

/// <summary>别名 DTO</summary>
public class AliasDto
{
    /// <summary>别名</summary>
    public String Alias { get; set; } = "";
}

/// <summary>设备详情更新 DTO</summary>
public class DeviceDetailDto
{
    /// <summary>所属人</summary>
    public String OwnerName { get; set; }

    /// <summary>设备种类</summary>
    public String DeviceType { get; set; }

    /// <summary>图标</summary>
    public String Icon { get; set; }

    /// <summary>分组名</summary>
    public String GroupName { get; set; }

    /// <summary>分组 ID</summary>
    public Int32? GroupId { get; set; }

    /// <summary>备注</summary>
    public String Remark { get; set; }
}
