using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Entity;
using Rainbow.Entity.Models;
using XCode;

namespace Rainbow.Web.Controllers;

/// <summary>设备管理 API</summary>
[ApiController]
[Route("api/devices")]
public class DeviceController : ControllerBase
{
    [HttpGet]
    public ActionResult<IList<Device>> GetDevices()
    {
        var list = Device.FindAllWithCache();
        return Ok(list);
    }

    [HttpGet("{id}")]
    public ActionResult<Device> GetDevice(Int32 id)
    {
        var device = Device.FindById(id);
        if (device == null) return NotFound(new { error = "设备不存在" });
        return Ok(device);
    }

    [HttpGet("online")]
    public ActionResult<IList<Device>> GetOnlineDevices()
    {
        var list = Device.FindAll(Device._.Online == true);
        return Ok(list);
    }

    [HttpGet("by-owner")]
    public ActionResult<IList<Device>> GetByOwner([FromQuery] String owner)
    {
        if (owner.IsNullOrEmpty()) return BadRequest(new { error = "owner 不能为空" });
        var list = Device.FindAll(Device._.MemberId == owner);
        return Ok(list);
    }

    [HttpPut("{mac}/name")]
    public ActionResult UpdateName(String mac, [FromBody] NameDto dto)
    {
        var device = Device.FindByMac(mac);
        if (device == null) return NotFound(new { error = "设备不存在" });
        device.Name = dto.Name;
        device.Update();
        return Ok(new { success = true });
    }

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

    [HttpPost("{mac}/block")]
    public ActionResult BlockDevice(String mac)
    {
        var device = Device.FindByMac(mac);
        if (device == null) return NotFound(new { error = "设备不存在" });
        device.Enable = false;
        device.Update();
        return Ok(new { success = true, message = "设备已拉黑" });
    }

    [HttpPost("{mac}/unblock")]
    public ActionResult UnblockDevice(String mac)
    {
        var device = Device.FindByMac(mac);
        if (device == null) return NotFound(new { error = "设备不存在" });
        device.Enable = true;
        device.Update();
        return Ok(new { success = true, message = "设备已解封" });
    }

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

    [HttpPost("group-block/{groupId}")]
    public ActionResult BlockGroup(Int32 groupId)
    {
        var devices = Device.FindAll(Device._.GroupId == groupId & Device._.Enable == true);
        var count = 0;
        foreach (var d in devices) { d.Enable = false; d.Update(); count++; }
        return Ok(new { success = true, blockedCount = count });
    }

    [HttpPost("group-unblock/{groupId}")]
    public ActionResult UnblockGroup(Int32 groupId)
    {
        var devices = Device.FindAll(Device._.GroupId == groupId & Device._.Enable == false);
        var count = 0;
        foreach (var d in devices) { d.Enable = true; d.Update(); count++; }
        return Ok(new { success = true, unblockedCount = count });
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
