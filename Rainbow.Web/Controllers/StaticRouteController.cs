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

    /// <summary>获取路由表。解析 ip route show 输出为结构化数据，匹配前端 StaticRoute 类型</summary>
    /// <returns>路由条目列表 { id, network, gateway, interface, metric, enable }</returns>
    [HttpGet]
    public async Task<ActionResult> GetRoutes()
    {
        var result = await _shell.ExecuteAsync("ip", "route show table all");
        if (!result.Success || result.Stdout.IsNullOrEmpty())
            return this.OkData(new List<Object>());

        var routes = new List<Object>();
        var lines = result.Stdout.Split('\n');
        var seq = 0;
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (trimmed.IsNullOrEmpty()) continue;

            seq++;

            // 解析 ip route 输出格式
            var network = "";
            var gateway = "";
            var interfaceName = "";
            var metric = 0;
            var table = "";

            var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // 跳过 table 前缀行
            var startIdx = 0;
            if (parts.Length > 0 && parts[0] == "table")
            {
                table = parts.Length > 1 ? parts[1].TrimEnd(':') : "";
                startIdx = 2;
            }

            for (var i = startIdx; i < parts.Length; i++)
            {
                if (parts[i] == "via" && i + 1 < parts.Length)
                    gateway = parts[++i];
                else if (parts[i] == "dev" && i + 1 < parts.Length)
                    interfaceName = parts[++i];
                else if (parts[i] == "metric" && i + 1 < parts.Length)
                    Int32.TryParse(parts[++i], out metric);
                else if (parts[i] == "proto" || parts[i] == "src" || parts[i] == "scope")
                {
                    if (i + 1 < parts.Length && !parts[i + 1].StartsWith("table") && parts[i + 1] != "link")
                        i++;
                }
                else if (network.IsNullOrEmpty() && !parts[i].StartsWith("table"))
                {
                    var candidate = parts[i];
                    if (candidate.Contains('/') || candidate.Contains('.') || candidate == "default")
                        network = candidate;
                }
            }

            routes.Add(new
            {
                id = seq,
                network,
                gateway,
                @interface = interfaceName,
                metric,
                enable = true,
                table,
                raw = trimmed,
            });
        }

        return this.OkData(routes);
    }

    /// <summary>添加静态路由。兼容前端字段名 network（映射到 destination）</summary>
    [HttpPost]
    public async Task<ActionResult> AddRoute([FromBody] RouteDto dto)
    {
        var destination = dto.Network;
        if (destination.IsNullOrEmpty())
            destination = dto.Destination;
        if (destination.IsNullOrEmpty())
            return BadRequest(new { error = "目标网络为必填" });

        var iface = dto.InterfaceName;
        if (iface.IsNullOrEmpty())
            iface = dto.Interface;

        var args = $"route add {destination}";
        if (!dto.Gateway.IsNullOrEmpty()) args += $" via {dto.Gateway}";
        if (!iface.IsNullOrEmpty()) args += $" dev {iface}";
        if (!dto.Table.IsNullOrEmpty()) args += $" table {dto.Table}";
        if (dto.Metric > 0) args += $" metric {dto.Metric}";

        var result = await _shell.ExecuteAsync("ip", args);
        if (!result.Success)
            return BadRequest(new { error = result.Stderr ?? "添加路由失败" });

        return Ok(new { success = true, destination });
    }

    /// <summary>删除静态路由。按列表序号查找路由并执行 ip route del</summary>
    /// <param name="id">路由序号（从 GET 返回列表中的 id 字段）</param>
    /// <returns>操作结果</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteRoute(Int32 id)
    {
        // 重新查询路由表，按序号查找
        var listResult = await _shell.ExecuteAsync("ip", "route show table all");
        if (!listResult.Success || listResult.Stdout.IsNullOrEmpty())
            return BadRequest(new { error = "无法获取路由表" });

        var lines = listResult.Stdout.Split('\n');
        var seq = 0;
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (trimmed.IsNullOrEmpty()) continue;
            seq++;
            if (seq != id) continue;

            // 找到目标路由，构造删除命令
            var routeSpec = trimmed;

            // 处理带 table 前缀的情况
            if (trimmed.StartsWith("table "))
            {
                var sp = trimmed.IndexOf(' ');
                if (sp > 0)
                {
                    var rest = trimmed[(sp + 1)..].Trim();
                    var sp2 = rest.IndexOf(' ');
                    var tableName = sp2 > 0 ? rest[..sp2] : rest;
                    var routePart = sp2 > 0 ? rest[(sp2 + 1)..] : "";
                    routeSpec = $"{routePart} table {tableName}";
                }
            }

            var args = $"route del {routeSpec}";
            var result = await _shell.ExecuteAsync("ip", args);
            if (!result.Success)
                return BadRequest(new { error = result.Stderr ?? "删除路由失败" });

            return Ok(new { success = true, destination = trimmed });
        }

        return NotFound(new { error = $"路由序号 {id} 不存在" });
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

/// <summary>路由 DTO。兼容前端 network 字段名和后端 destination 字段名</summary>
public class RouteDto
{
    /// <summary>目标网络（前端字段名 network）</summary>
    public String? Network { get; set; }
    /// <summary>目标网络（后端字段名 destination）</summary>
    public String? Destination { get; set; }
    /// <summary>网关</summary>
    public String? Gateway { get; set; }
    /// <summary>出口接口</summary>
    public String? InterfaceName { get; set; }
    /// <summary>出口接口（前端字段名 interface）</summary>
    public String? Interface { get; set; }
    /// <summary>路由表</summary>
    public String? Table { get; set; }
    /// <summary>Metric</summary>
    public Int32 Metric { get; set; }
}
