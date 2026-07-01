using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;

namespace Rainbow.Web.Controllers;

/// <summary>DHCP 配置 API</summary>
[ApiController]
[Route("api/dhcp")]
public class DhcpController : ControllerBase
{
    /// <summary>获取 DHCP 地址池</summary>
    [HttpGet("pool")]
    public ActionResult<IList<DhcpPool>> GetPools()
    {
        var list = DhcpPool.FindAllWithCache();
        return Ok(list);
    }

    /// <summary>保存 DHCP 地址池</summary>
    [HttpPost("pool")]
    public ActionResult SavePool([FromBody] DhcpPool pool)
    {
        var existing = DhcpPool.Find(DhcpPool._.Subnet == pool.Subnet);
        if (existing != null)
        {
            existing.Netmask = pool.Netmask;
            existing.RangeStart = pool.RangeStart;
            existing.RangeEnd = pool.RangeEnd;
            existing.Gateway = pool.Gateway;
            existing.LeaseTime = pool.LeaseTime;
            existing.DnsServers = pool.DnsServers;
            existing.IsEnabled = pool.IsEnabled;
            existing.Update();
        }
        else
        {
            pool.Insert();
        }

        return Ok(new { success = true });
    }
}
