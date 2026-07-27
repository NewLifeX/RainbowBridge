using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>VLAN 管理 API。通过 ip link 管理 VLAN 接口</summary>
[ApiController]
[Route("api/vlan")]
public class VlanController : ControllerBase
{
    private readonly ShellExecutor _shell;

    /// <summary>实例化</summary>
    public VlanController(ShellExecutor shell) => _shell = shell;

    /// <summary>获取 VLAN 接口列表。解析 ip link 输出为结构化数据，匹配前端 VlanInfo 类型</summary>
    /// <returns>VLAN 接口列表 { id, vlanId, parentInterface, ip, netmask, enable }</returns>
    [HttpGet]
    public async Task<ActionResult> GetVlans()
    {
        var result = await _shell.ExecuteAsync("ip", "-d link show type vlan");
        var vlans = new List<Object>();
        if (result.Success && !result.Stdout.IsNullOrEmpty())
        {
            var lines = result.Stdout.Split('\n');
            var seq = 0;
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (!line.Contains("vlan")) continue;

                seq++;

                // 解析接口名
                var idx = line.IndexOf(':');
                var ifName = idx > 0 ? line.Substring(0, idx).Trim() : "";

                // 解析 VLAN ID
                var vlanId = 0;
                var vlanIdx = line.IndexOf("id ");
                if (vlanIdx > 0)
                {
                    var idStr = line.Substring(vlanIdx + 3).Split(' ')[0].Trim();
                    Int32.TryParse(idStr, out vlanId);
                }

                // 解析父接口（从接口名推断：eth0.100 → 父接口 eth0）
                var parentInterface = "";
                var dotIdx = ifName.LastIndexOf('.');
                if (dotIdx > 0)
                    parentInterface = ifName.Substring(0, dotIdx);

                // 获取 IP 地址和状态
                var ip = "";
                var netmask = "";
                var enable = false;
                var addrResult = await _shell.ExecuteAsync("ip", $"-4 addr show dev {ifName}");
                if (addrResult.Success && !addrResult.Stdout.IsNullOrEmpty())
                {
                    foreach (var addrLine in addrResult.Stdout.Split('\n'))
                    {
                        var at = addrLine.Trim();
                        if (at.StartsWith("inet "))
                        {
                            var parts = at.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            if (parts.Length >= 2)
                            {
                                var cidr = parts[1];
                                var slashIdx = cidr.IndexOf('/');
                                if (slashIdx > 0)
                                {
                                    ip = cidr.Substring(0, slashIdx);
                                    var prefix = cidr.Substring(slashIdx + 1);
                                    if (Int32.TryParse(prefix, out var bits))
                                        netmask = PrefixToNetmask(bits);
                                }
                                else
                                {
                                    ip = cidr;
                                }
                            }
                        }
                        if (at.Contains("UP") || at.Contains("LOWER_UP"))
                            enable = true;
                    }
                }

                vlans.Add(new
                {
                    id = seq,
                    vlanId,
                    parentInterface,
                    ip,
                    netmask,
                    enable,
                });
            }
        }
        return this.OkData(vlans);
    }

    /// <summary>创建 VLAN 接口</summary>
    [HttpPost]
    public async Task<ActionResult> CreateVlan([FromBody] VlanDto dto)
    {
        if (dto.ParentInterface.IsNullOrEmpty() || dto.VlanId <= 0)
            return BadRequest(new { error = "父接口和 VLAN ID 为必填" });

        var ifName = $"{dto.ParentInterface}.{dto.VlanId}";
        var args = $"link add link {dto.ParentInterface} name {ifName} type vlan id {dto.VlanId}";
        var result = await _shell.ExecuteAsync("ip", args);

        if (!result.Success)
            return BadRequest(new { error = result.Stderr ?? "创建 VLAN 失败" });

        if (!dto.IpAddress.IsNullOrEmpty())
            await _shell.ExecuteAsync("ip", $"addr add {dto.IpAddress} dev {ifName}");

        await _shell.ExecuteAsync("ip", $"link set {ifName} up");

        return Ok(new { success = true, name = ifName, vlanId = dto.VlanId });
    }

    /// <summary>删除 VLAN 接口。根据列表序号查找接口名并执行 ip link delete</summary>
    /// <param name="id">VLAN 序号（从 GET 返回列表中的 id 字段）</param>
    /// <returns>操作结果</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteVlan(Int32 id)
    {
        // 重新查询 VLAN 列表，按序号查找接口名
        var result = await _shell.ExecuteAsync("ip", "-d link show type vlan");
        if (!result.Success || result.Stdout.IsNullOrEmpty())
            return BadRequest(new { error = "无法获取 VLAN 列表" });

        var lines = result.Stdout.Split('\n');
        var seq = 0;
        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (!line.Contains("vlan")) continue;

            seq++;
            if (seq != id) continue;

            // 找到目标 VLAN
            var idx = line.IndexOf(':');
            var ifName = idx > 0 ? line.Substring(0, idx).Trim() : "";

            if (ifName.IsNullOrEmpty())
                return BadRequest(new { error = "无法解析 VLAN 接口名" });

            await _shell.ExecuteAsync("ip", $"link set {ifName} down");
            var delResult = await _shell.ExecuteAsync("ip", $"link delete {ifName}");

            if (!delResult.Success)
                return BadRequest(new { error = delResult.Stderr ?? $"删除 VLAN {ifName} 失败" });

            return Ok(new { success = true, interfaceName = ifName });
        }

        return NotFound(new { error = $"VLAN 序号 {id} 不存在" });
    }

    private static String PrefixToNetmask(Int32 bits)
    {
        var mask = UInt32.MaxValue << (32 - bits);
        return String.Join(".", (mask >> 24) & 0xFF, (mask >> 16) & 0xFF, (mask >> 8) & 0xFF, mask & 0xFF);
    }
}

/// <summary>VLAN 创建 DTO</summary>
public class VlanDto
{
    public String ParentInterface { get; set; } = "";
    public Int32 VlanId { get; set; }
    public String? IpAddress { get; set; }
}
