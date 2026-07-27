using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>PPPoE 拨号管理 API。管理拨号连接/断开、账号配置、状态查询</summary>
[ApiController]
[Route("api/pppoe")]
public class PppoeController : ControllerBase
{
    private readonly PppManager _pppManager;

    /// <summary>构造 PPPoE 控制器</summary>
    /// <param name="pppManager">PPP 拨号管理器</param>
    public PppoeController(PppManager pppManager) { _pppManager = pppManager; }

    /// <summary>获取拨号状态</summary>
    /// <returns>拨号状态信息</returns>
    [HttpGet("status")] public async Task<ActionResult> GetStatus() { var s = await _pppManager.GetStatusAsync(); return Ok(s); }

    /// <summary>发起拨号连接</summary>
    /// <returns>操作结果</returns>
    [HttpPost("connect")] public async Task<ActionResult> Connect() { var r = await _pppManager.ConnectAsync(); return Ok(new { success = r.Success }); }

    /// <summary>断开拨号连接</summary>
    /// <returns>操作结果</returns>
    [HttpPost("disconnect")] public async Task<ActionResult> Disconnect() { var r = await _pppManager.DisconnectAsync(); return Ok(new { success = r.Success }); }

    /// <summary>获取所有拨号账号配置。同时后台触发系统配置扫描，下回访问即是最新数据</summary>
    /// <returns>账号列表</returns>
    [HttpGet("account")]
    public ActionResult<IList<PppoeAccount>> GetAccounts()
    {
        // 后台静默扫描系统 PPPoE 配置，不阻塞当前请求
        _ = Task.Run(async () =>
        {
            try { await _pppManager.ScanAndSyncAsync(); }
            catch { /* 静默，扫描失败不影响已有数据 */ }
        });
        return Ok(PppoeAccount.FindAllWithCache());
    }

    /// <summary>保存拨号账号（新增或更新）</summary>
    /// <param name="account">拨号账号信息</param>
    /// <returns>操作结果</returns>
    [HttpPost("account")]
    public ActionResult SaveAccount([FromBody] PppoeAccount account)
    {
        var existing = PppoeAccount.Find(PppoeAccount._.Interface == account.Interface);
        if (existing != null) { existing.Name = account.Name; existing.Password = account.Password; existing.Interface = account.Interface; existing.Enable = account.Enable; existing.Update(); }
        else account.Insert();
        return Ok(new { success = true });
    }

    /// <summary>删除拨号账号</summary>
    /// <param name="id">账号编号</param>
    /// <returns>操作结果</returns>
    [HttpDelete("account/{id}")]
    public ActionResult DeleteAccount(Int32 id) { var e = PppoeAccount.FindById(id); if (e == null) return NotFound(); e.Delete(); return Ok(new { success = true }); }

    /// <summary>扫描系统 PPPoE 配置并同步到数据库。读取 /etc/ppp/ 下的配置，自动发现拨号账号</summary>
    /// <returns>扫描结果，含同步后的账号数量</returns>
    [HttpPost("scan")]
    public async Task<ActionResult> Scan()
    {
        var list = await _pppManager.ScanAndSyncAsync();
        return Ok(new { success = true, count = list.Count });
    }
}
