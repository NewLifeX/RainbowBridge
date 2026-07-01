using Microsoft.AspNetCore.Mvc;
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

    /// <summary>获取在线设备</summary>
    [HttpGet("online")]
    public ActionResult<IList<Device>> GetOnlineDevices()
    {
        var list = Device.FindAll(Device._.IsOnline == true);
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
}

/// <summary>别名 DTO</summary>
public class AliasDto
{
    /// <summary>别名</summary>
    public String Alias { get; set; } = "";
}
