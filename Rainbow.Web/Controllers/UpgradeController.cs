using Microsoft.AspNetCore.Mvc;
using NewLife;
using Rainbow.Services;

namespace Rainbow.Web.Controllers;

/// <summary>在线升级 API</summary>
/// <remarks>
/// 提供升级检查、下载安装接口。
/// 升级源为 GitHub Releases 或自定义 HTTP 服务器。
/// 安装完成后进程退出，由 StarAgent 守护自动重启。
/// </remarks>
[ApiController]
[Route("api/upgrade")]
public class UpgradeController : ControllerBase
{
    private readonly UpgradeService _upgrade;

    /// <summary>实例化</summary>
    public UpgradeController(UpgradeService upgrade)
    {
        _upgrade = upgrade;
    }

    /// <summary>获取当前版本与升级状态</summary>
    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            currentVersion = _upgrade.CurrentVersion,
            latestVersion = _upgrade.LatestVersion,
            server = _upgrade.Server,
            channel = _upgrade.Channel,
            lastCheck = _upgrade.LastCheck,
            status = _upgrade.Status.ToString()
        });
    }

    /// <summary>检查是否有新版本</summary>
    /// <returns>检测结果，含版本号、文件大小、下载地址等</returns>
    [HttpPost("check")]
    public async Task<IActionResult> Check()
    {
        try
        {
            var result = await _upgrade.CheckAsync();

            return Ok(new
            {
                hasUpdate = result.HasUpdate,
                currentVersion = result.CurrentVersion,
                latestVersion = result.LatestVersion,
                updateTime = result.UpdateTime,
                fileName = result.FileName,
                fileSize = result.FileSize,
                fileUrl = result.FileUrl
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"检查更新失败: {ex.Message}" });
        }
    }

    /// <summary>下载并安装更新</summary>
    /// <remarks>安装完成后服务将自动重启（StarAgent 守护自动拉起）</remarks>
    [HttpPost("install")]
    public async Task<IActionResult> Install()
    {
        try
        {
            var result = await _upgrade.InstallAsync();

            if (result.Success)
                return Ok(new { success = true, message = result.Message, needRestart = result.NeedRestart });

            return StatusCode(500, new { success = false, message = result.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"安装更新失败: {ex.Message}" });
        }
    }
}
