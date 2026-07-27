using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>静态路由管理 API。通过 ip route 管理系统路由表</summary>
[ApiController]
[Route("api/routes")]
public class StaticRouteController : ControllerBase
{
    private readonly ShellExecutor _shell;

    public StaticRouteController(ShellExecutor shell) => _shell = shell;

    /// <summary>获取路由表</summary>
    [HttpGet]
    public async Task<ActionResult> GetRoutes()
    {
        var result = await _shell.ExecuteAsync("ip", "route show table all");
        if (!result.Success) return Ok(new List<Object>());

        var routes = new List<Object>();
        var lines = result.Stdout?.Split('\n') ?? [];
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (trimmed.IsNullOrEmpty()) continue;
            routes.Add(new { raw = trimmed });
        }
        return this.OkData(routes);
    }

    /// <summary>添加静态路由</summary>
    [HttpPost]
    public async Task<ActionResult> AddRoute([FromBody] RouteDto dto)
    {
        if (dto.Destination.IsNullOrEmpty())
            return BadRequest(new { error = "目标网络为必填" });

        var args = $"route add {dto.Destination}";
        if (!dto.Gateway.IsNullOrEmpty()) args += $" via {dto.Gateway}";
        if (!dto.Interface.IsNullOrEmpty()) args += $" dev {dto.Interface}";
        if (!dto.Table.IsNullOrEmpty()) args += $" table {dto.Table}";
        if (dto.Metric > 0) args += $" metric {dto.Metric}";

        var result = await _shell.ExecuteAsync("ip", args);
        if (!result.Success)
            return BadRequest(new { error = result.Stderr ?? "添加路由失败" });

        return Ok(new { success = true, destination = dto.Destination });
    }

    /// <summary>删除静态路由</summary>
    [HttpDelete]
    public async Task<ActionResult> DeleteRoute([FromQuery] String destination, [FromQuery] String? gateway = null, [FromQuery] String? table = null)
    {
        if (destination.IsNullOrEmpty()) return BadRequest(new { error = "目标网络为必填" });

        var args = $"route del {destination}";
        if (!gateway.IsNullOrEmpty()) args += $" via {gateway}";
        if (!table.IsNullOrEmpty()) args += $" table {table}";

        var result = await _shell.ExecuteAsync("ip", args);
        if (!result.Success)
            return BadRequest(new { error = result.Stderr ?? "删除路由失败" });

        return Ok(new { success = true });
    }

    /// <summary>获取路由表列表</summary>
    [HttpGet("tables")]
    public async Task<ActionResult> GetTables()
    {
        var result = await _shell.ExecuteAsync("cat", "/etc/iproute2/rt_tables");
        var tables = new List<Object>();
        if (result.Success && !result.Stdout.IsNullOrEmpty())
        {
            foreach (var line in result.Stdout.Split('\n'))
            {
                var trimmed = line.Trim();
                if (trimmed.IsNullOrEmpty() || trimmed.StartsWith("#")) continue;
                tables.Add(new { raw = trimmed });
            }
        }
        return this.OkData(tables);
    }
}

/// <summary>路由 DTO</summary>
public class RouteDto
{
    public String Destination { get; set; } = "";
    public String? Gateway { get; set; }
    public String? Interface { get; set; }
    public String? Table { get; set; }
    public Int32 Metric { get; set; }
}
