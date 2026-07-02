using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;

namespace Rainbow.Web.Controllers;

[ApiController]
[Route("api/dhcp")]
public class DhcpController : ControllerBase
{
    [HttpGet("pool")] public ActionResult<IList<DhcpPool>> GetPools() => Ok(DhcpPool.FindAllWithCache());

    [HttpPost("pool")]
    public ActionResult SavePool([FromBody] DhcpPool pool)
    {
        var existing = DhcpPool.Find(DhcpPool._.Name == pool.Name);
        if (existing != null) { existing.Netmask = pool.Netmask; existing.RangeStart = pool.RangeStart; existing.RangeEnd = pool.RangeEnd; existing.Gateway = pool.Gateway; existing.LeaseTime = pool.LeaseTime; existing.DnsServers = pool.DnsServers; existing.Enable = pool.Enable; existing.Update(); }
        else pool.Insert();
        return Ok(new { success = true });
    }
}
