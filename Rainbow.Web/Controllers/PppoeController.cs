using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>PPPoE 拨号 API</summary>
[ApiController]
[Route("api/pppoe")]
public class PppoeController : ControllerBase
{
    private readonly PppManager _pppManager;

    /// <summary>实例化</summary>
    public PppoeController(PppManager pppManager)
    {
        _pppManager = pppManager;
    }

    /// <summary>获取 PPPoE 状态</summary>
    [HttpGet("status")]
    public async Task<ActionResult> GetStatus()
    {
        var status = await _pppManager.GetStatusAsync();
        return Ok(status);
    }

    /// <summary>PPPoE 拨号</summary>
    [HttpPost("connect")]
    public async Task<ActionResult> Connect()
    {
        var result = await _pppManager.ConnectAsync();
        return Ok(new { success = result.Success, message = result.Success ? "拨号成功" : result.Stderr });
    }

    /// <summary>PPPoE 断线</summary>
    [HttpPost("disconnect")]
    public async Task<ActionResult> Disconnect()
    {
        var result = await _pppManager.DisconnectAsync();
        return Ok(new { success = result.Success, message = result.Success ? "已断线" : result.Stderr });
    }

    /// <summary>获取 PPPoE 账号</summary>
    [HttpGet("account")]
    public ActionResult<IList<PppoeAccount>> GetAccounts()
    {
        var list = PppoeAccount.FindAllWithCache();
        return Ok(list);
    }

    /// <summary>保存 PPPoE 账号</summary>
    [HttpPost("account")]
    public ActionResult SaveAccount([FromBody] PppoeAccount account)
    {
        var existing = PppoeAccount.Find(PppoeAccount._.InterfaceName == account.InterfaceName);
        if (existing != null)
        {
            existing.UserName = account.UserName;
            existing.Password = account.Password;
            existing.AutoReconnect = account.AutoReconnect;
            existing.ReconnectDelay = account.ReconnectDelay;
            existing.Update();
        }
        else
        {
            account.Insert();
        }

        return Ok(new { success = true });
    }
}
