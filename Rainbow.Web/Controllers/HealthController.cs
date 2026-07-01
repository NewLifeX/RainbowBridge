using Microsoft.AspNetCore.Mvc;
using NewLife;
using NewLife.Log;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>健康检查</summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    /// <summary>健康检查接口</summary>
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        name = "Rainbow",
        status = "ok",
        time = DateTime.Now,
        uptime = Environment.TickCount64 / 1000
    });
}
