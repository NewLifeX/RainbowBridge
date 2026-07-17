using System.Text;
using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>DHCP 静态绑定管理 API。管理 MAC→IP 绑定、设备授权状态、批量导入</summary>
[ApiController]
[Route("api/dhcp-bindings")]
public class DhcpBindingController : ControllerBase
{
    private readonly DnsmasqManager _dnsmasqManager;

    /// <summary>构造 DHCP 静态绑定控制器</summary>
    /// <param name="dnsmasqManager">Dnsmasq 配置管理器</param>
    public DhcpBindingController(DnsmasqManager dnsmasqManager) => _dnsmasqManager = dnsmasqManager;

    /// <summary>获取所有静态绑定</summary>
    /// <returns>绑定列表</returns>
    [HttpGet] public ActionResult<IList<DhcpBinding>> GetBindings() => Ok(DhcpBinding.FindAllWithCache());

    /// <summary>新增静态绑定</summary>
    /// <param name="binding">绑定信息</param>
    /// <returns>操作结果</returns>
    [HttpPost]
    public ActionResult Add([FromBody] DhcpBinding binding)
    {
        binding.Insert();
        TryApplyDnsmasq();
        return Ok(new { success = true });
    }

    /// <summary>批量导入静态绑定</summary>
    /// <param name="bindings">绑定列表</param>
    /// <returns>导入结果（含新增/跳过数）</returns>
    [HttpPost("bulk")]
    public ActionResult BulkImport([FromBody] List<DhcpBinding> bindings)
    {
        if (bindings == null || bindings.Count == 0)
            return BadRequest(new { error = ApiMessages.BulkImportEmpty(HttpContext) });

        var added = 0;
        var skipped = 0;
        foreach (var b in bindings)
        {
            // 跳过已存在的 MAC
            var existing = DhcpBinding.FindByMac(b.Mac);
            if (existing != null) { skipped++; continue; }
            b.Enable = true;
            b.Insert();
            added++;
        }
        TryApplyDnsmasq();
        return Ok(new { success = true, added, skipped, total = bindings.Count, message = ApiMessages.ImportSuccess(HttpContext, added, skipped) });
    }

    /// <summary>更新静态绑定（含授权状态）</summary>
    /// <param name="id">绑定编号</param>
    /// <param name="binding">更新信息</param>
    /// <returns>操作结果</returns>
    [HttpPut("{id}")]
    public ActionResult Update(Int32 id, [FromBody] DhcpBinding binding)
    {
        var entity = DhcpBinding.FindById(id);
        if (entity == null) return NotFound(new { error = "绑定不存在" });
        if (binding.Mac != null && binding.Mac.Length > 0) entity.Mac = binding.Mac;
        if (binding.IP != null && binding.IP.Length > 0) entity.IP = binding.IP;
        if (binding.HostName != null) entity.HostName = binding.HostName;
        if (binding.AuthStatus != entity.AuthStatus) entity.AuthStatus = binding.AuthStatus;
        entity.Enable = binding.Enable;
        entity.Update();
        TryApplyDnsmasq();
        return Ok(new { success = true });
    }

    /// <summary>删除静态绑定</summary>
    /// <param name="id">绑定编号</param>
    /// <returns>操作结果</returns>
    [HttpDelete("{id}")]
    public ActionResult Delete(Int32 id)
    {
        var e = DhcpBinding.FindById(id);
        if (e == null) return NotFound();
        e.Delete();
        TryApplyDnsmasq();
        return Ok(new { success = true });
    }

    /// <summary>尝试应用 dnsmasq 配置（最佳努力）</summary>
    private void TryApplyDnsmasq()
    {
        _ = Task.Run(async () =>
        {
            try
            {
                await _dnsmasqManager.ApplyAsync();
            }
            catch { }
        });
    }

    /// <summary>导出绑定列表为 CSV</summary>
    /// <returns>CSV 文件</returns>
    [HttpGet("export")]
    public IActionResult Export()
    {
        var list = DhcpBinding.FindAllWithCache();
        var sb = new StringBuilder();
        sb.AppendLine("Mac,IP,HostName,AuthStatus,DeviceId,Enable");
        foreach (var item in list)
        {
            sb.AppendLine($"\"{item.Mac}\",\"{item.IP}\",\"{item.HostName}\",{item.AuthStatus},{item.DeviceId},{item.Enable}");
        }
        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", $"dhcp-bindings-{DateTime.Now:yyyyMMdd}.csv");
    }
}
