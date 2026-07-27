using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>流量整形 QoS 管理 API。管理 tc 队列规则和带宽控制</summary>
[ApiController]
[Route("api/qos")]
public class QosController : ControllerBase
{
    private readonly QosManager _qos;

    /// <summary>构造 QoS 控制器</summary>
    /// <param name="qos">QoS 管理器</param>
    public QosController(QosManager qos) => _qos = qos;

    /// <summary>获取所有 QoS 规则列表</summary>
    /// <returns>规则列表</returns>
    [HttpGet("rules")]
    public ActionResult<IList<QosRule>> GetRules()
    {
        var list = QosRule.FindAll().OrderBy(r => r.Priority);
        return this.OkData(list);
    }

    /// <summary>获取指定 QoS 规则</summary>
    /// <param name="id">规则编号</param>
    /// <returns>规则信息</returns>
    [HttpGet("rules/{id}")]
    public ActionResult<QosRule> GetRule(Int32 id)
    {
        var rule = QosRule.FindById(id);
        if (rule == null) return NotFound(new { error = "规则不存在" });
        return Ok(rule);
    }

    /// <summary>新增 QoS 规则</summary>
    /// <param name="rule">规则信息</param>
    /// <returns>操作结果</returns>
    [HttpPost("rules")]
    public ActionResult AddRule([FromBody] QosRule rule)
    {
        rule.Insert();
        _ = TryApply();
        return Ok(new { success = true, id = rule.Id });
    }

    /// <summary>更新 QoS 规则</summary>
    /// <param name="id">规则编号</param>
    /// <param name="rule">规则信息</param>
    /// <returns>操作结果</returns>
    [HttpPut("rules/{id}")]
    public ActionResult UpdateRule(Int32 id, [FromBody] QosRule rule)
    {
        var entity = QosRule.FindById(id);
        if (entity == null) return NotFound(new { error = "规则不存在" });

        entity.Name = rule.Name;
        entity.Interface = rule.Interface;
        entity.Direction = rule.Direction;
        entity.SrcIP = rule.SrcIP;
        entity.DstIP = rule.DstIP;
        entity.Protocol = rule.Protocol;
        entity.SrcPort = rule.SrcPort;
        entity.DstPort = rule.DstPort;
        entity.BandwidthUp = rule.BandwidthUp;
        entity.BandwidthDown = rule.BandwidthDown;
        entity.CeilUp = rule.CeilUp;
        entity.CeilDown = rule.CeilDown;
        entity.QueueType = rule.QueueType;
        entity.Priority = rule.Priority;
        entity.Enable = rule.Enable;
        entity.Remark = rule.Remark;
        entity.Update();

        _ = TryApply();
        return Ok(new { success = true });
    }

    /// <summary>删除 QoS 规则</summary>
    /// <param name="id">规则编号</param>
    /// <returns>操作结果</returns>
    [HttpDelete("rules/{id}")]
    public ActionResult DeleteRule(Int32 id)
    {
        var rule = QosRule.FindById(id);
        if (rule == null) return NotFound(new { error = "规则不存在" });
        rule.Delete();
        _ = TryApply();
        return Ok(new { success = true });
    }

    /// <summary>应用所有 QoS 规则到系统</summary>
    /// <returns>操作结果</returns>
    [HttpPost("apply")]
    public async Task<ActionResult> ApplyRules()
    {
        var success = await _qos.ApplyAllAsync();
        return Ok(new { success });
    }

    /// <summary>清除所有 QoS 规则</summary>
    /// <returns>操作结果</returns>
    [HttpPost("clear")]
    public async Task<ActionResult> ClearRules()
    {
        var success = await _qos.ClearAsync();
        return Ok(new { success });
    }

    /// <summary>获取指定网口的 QoS 状态</summary>
    /// <param name="iface">网口名，可选</param>
    /// <returns>状态信息</returns>
    [HttpGet("status")]
    public async Task<ActionResult> GetStatus([FromQuery] String? iface = null)
    {
        var status = await _qos.GetStatusAsync(iface);
        return Ok(new { status });
    }

    private async Task TryApply()
    {
        try { await _qos.ApplyAllAsync(); }
        catch { /* 最佳努力，失败不影响 API 返回 */ }
    }
}
