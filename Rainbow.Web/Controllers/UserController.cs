using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Rainbow.Web.Controllers;

/// <summary>用户信息 API</summary>
[ApiController]
[Authorize]
[Route("api/user")]
public class UserController : ControllerBase
{
    /// <summary>获取当前登录用户信息</summary>
    [HttpGet("profile")]
    public IActionResult GetProfile()
    {
        var user = HttpContext.User;
        if (user.Identity?.IsAuthenticated != true)
            return Unauthorized();

        var name = user.Identity.Name;
        var roles = user.Claims
            .Where(c => c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role")
            .Select(c => new { name = c.Value, isSystem = String.Equals(c.Value, "admin", StringComparison.OrdinalIgnoreCase) || String.Equals(c.Value, "系统管理员", StringComparison.OrdinalIgnoreCase) })
            .ToList();

        return Ok(new
        {
            account = name ?? "",
            nickname = name ?? "",
            avatar = (String?)null,
            role = roles.FirstOrDefault()?.name ?? "",
            roles,
            department = "",
            email = "",
            mobile = ""
        });
    }
}
