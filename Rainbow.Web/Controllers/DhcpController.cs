using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Entity;
using Rainbow.Services;
using XCode;

namespace Rainbow.Web.Controllers;

/// <summary>DHCP 服务管理 API</summary>
[ApiController]
[Route("api/dhcp")]
public class DhcpController : ControllerBase
{
    private readonly DnsmasqManager _dnsmasqManager;

    /// <summary>构造 DHCP 控制器</summary>
    /// <param name="dnsmasqManager">Dnsmasq 配置管理器</param>
    public DhcpController(DnsmasqManager dnsmasqManager) => _dnsmasqManager = dnsmasqManager;

    /// <summary>获取 DHCP 概览，返回所有启用地址池列表。供前端 getDhcpPools() 调用</summary>
    /// <returns>地址池列表（字段已映射为前端友好名）</returns>
    [HttpGet]
    public ActionResult GetPoolList()
    {
        var pools = DhcpPool.FindAll();
        var result = pools.Select(p => new
        {
            id = p.Id,
            interfaceName = p.Interface,
            startIp = p.RangeStart,
            endIp = p.RangeEnd,
            netmask = p.Netmask,
            gateway = p.Gateway,
            dns = p.DnsServers,
            enable = p.Enable
        });
        return this.OkData(result);
    }

    /// <summary>获取所有地址池，可按接口筛选</summary>
    /// <param name="iface">接口名（可选）</param>
    /// <returns>地址池列表</returns>
    [HttpGet("pool")]
    public ActionResult<IList<DhcpPool>> GetPools([FromQuery] String? iface = null)
    {
        if (!iface.IsNullOrEmpty())
        {
            return this.OkData(DhcpPool.FindAll(
                DhcpPool._.Interface == iface & DhcpPool._.Enable == true));
        }
        return this.OkData(DhcpPool.FindAll());
    }

    /// <summary>保存地址池（新增或更新），变更后同步至 dnsmasq</summary>
    /// <param name="pool">地址池配置</param>
    /// <returns>操作结果</returns>
    [HttpPost("pool")]
    public ActionResult SavePool([FromBody] DhcpPool pool)
    {
        var existing = DhcpPool.Find(DhcpPool._.Name == pool.Name);
        if (existing != null)
        {
            existing.Netmask = pool.Netmask;
            existing.RangeStart = pool.RangeStart;
            existing.RangeEnd = pool.RangeEnd;
            existing.Gateway = pool.Gateway;
            existing.LeaseTime = pool.LeaseTime;
            existing.DnsServers = pool.DnsServers;
            existing.Interface = pool.Interface;
            existing.Enable = pool.Enable;
            existing.Update();
        }
        else
        {
            pool.Insert();
        }
        return Ok(new { success = true });
    }

    /// <summary>批量应用 DHCP 配置到系统。将当前 DB 中的地址池和静态绑定写入 dnsmasq 配置并重载服务</summary>
    /// <param name="dto">可选 ID 列表（poolIds=地址池ID, bindingIds=绑定ID），不传则全量应用</param>
    /// <returns>操作结果</returns>
    [HttpPost("apply")]
    public async Task<ActionResult> ApplyDhcp([FromBody] DhcpApplyDto? dto)
    {
        try
        {
            var ok = await _dnsmasqManager.ApplyAsync();
            if (ok)
            {
                var now = DateTime.Now;
                // 批量更新地址池 LastWriteTime
                var poolIds = dto?.PoolIds;
                var pools = poolIds != null && poolIds.Length > 0
                    ? DhcpPool.FindAll().Where(p => poolIds.Contains(p.Id))
                    : DhcpPool.FindAll();
                foreach (var pool in pools)
                {
                    pool.LastWriteTime = now;
                    pool.Update();
                }
                // 批量更新静态绑定 LastWriteTime
                var bindingIds = dto?.BindingIds;
                var bindings = bindingIds != null && bindingIds.Length > 0
                    ? DhcpBinding.FindAll().Where(b => bindingIds.Contains(b.Id))
                    : DhcpBinding.FindAll();
                foreach (var binding in bindings)
                {
                    binding.LastWriteTime = now;
                    binding.Update();
                }
                return Ok(new { success = true });
            }
            return BadRequest(new { error = "应用配置失败" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>扫描系统 dnsmasq 配置并导入数据库。从系统读取当前 dnsmasq 配置文件，解析 DHCP 配置后智能合并到数据表</summary>
    /// <returns>扫描结果</returns>
    [HttpPost("scan")]
    public async Task<ActionResult> ScanDnsmasq()
    {
        var result = await _dnsmasqManager.ScanAndSyncAsync();
        return Ok(new
        {
            success = true,
            poolsAdded = result.PoolsAdded,
            poolsUpdated = result.PoolsUpdated,
            bindingsAdded = result.BindingsAdded,
            bindingsUpdated = result.BindingsUpdated,
        });
    }

    /// <summary>为指定接口创建默认 DHCP 地址池，自动推断网段</summary>
    /// <param name="dto">接口和网关信息</param>
    /// <returns>操作结果</returns>
    [HttpPost("pool/for-interface")]
    public ActionResult CreatePoolForInterface([FromBody] InterfacePoolDto dto)
    {
        if (dto.Interface.IsNullOrEmpty())
            return BadRequest(new { error = "接口名不能为空" });

        // 检查是否已存在
        var existing = DhcpPool.Find(DhcpPool._.Interface == dto.Interface);
        if (existing != null)
            return Ok(new { success = true, message = "已存在", pool = existing });

        // 根据接口 IP 推断网段
        var gateway = dto.Gateway.IsNullOrEmpty() ? "192.168.100.1" : dto.Gateway;
        var parts = gateway.Split('.');
        if (parts.Length == 4)
            parts[3] = "100";
        var rangeStart = dto.RangeStart.IsNullOrEmpty() ? String.Join(".", parts) : dto.RangeStart;
        parts[3] = "200";
        var rangeEnd = dto.RangeEnd.IsNullOrEmpty() ? String.Join(".", parts) : dto.RangeEnd;

        var pool = new DhcpPool
        {
            Name = $"dhcp_{dto.Interface}",
            Interface = dto.Interface,
            Netmask = dto.Netmask.IsNullOrEmpty() ? "255.255.255.0" : dto.Netmask,
            RangeStart = rangeStart,
            RangeEnd = rangeEnd,
            Gateway = gateway,
            LeaseTime = dto.LeaseTime > 0 ? dto.LeaseTime : 86400,
            DnsServers = dto.DnsServers.IsNullOrEmpty() ? gateway : dto.DnsServers,
            Enable = true
        };
        pool.Insert();

        return Ok(new { success = true, pool });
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
}

/// <summary>接口 DHCP 池请求</summary>
public class InterfacePoolDto
{
    public String? Interface { get; set; }
    public String? Gateway { get; set; }
    public String? Netmask { get; set; }
    public String? RangeStart { get; set; }
    public String? RangeEnd { get; set; }
    public Int32 LeaseTime { get; set; }
    public String? DnsServers { get; set; }
}

/// <summary>DHCP 批量应用 DTO。poolIds/bindingIds 不传则全量应用</summary>
public class DhcpApplyDto
{
    /// <summary>要应用的地址池 ID 列表</summary>
    public Int32[]? PoolIds { get; set; }
    /// <summary>要应用的静态绑定 ID 列表</summary>
    public Int32[]? BindingIds { get; set; }
}
