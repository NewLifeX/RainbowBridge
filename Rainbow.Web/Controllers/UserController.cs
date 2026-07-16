using Microsoft.AspNetCore.Mvc;
using XCode.Membership;

namespace Rainbow.Web.Controllers;

/// <summary>用户信息 API</summary>
/// <remarks>
/// 通过 Cube 的 ManageProvider 检查当前登录用户（而非 ASP.NET Core [Authorize]），
/// 因为 Cube 使用自定义 .Cube.Session cookie 做认证，标准 UseAuthentication 不识别。
/// 未登录时返回 guest 信息，供前端判断是否已登录。
/// </remarks>
[ApiController]
[Route("api/user")]
public class UserController : ControllerBase
{
    /// <summary>获取当前登录用户信息</summary>
    [HttpGet("profile")]
    public IActionResult GetProfile()
    {
        // 通过 Cube 的 ManageProvider 获取当前登录用户
        var user = ManageProvider.User as IUser;
        if (user == null || user.ID <= 0)
            return Ok(new
            {
                account = "",
                nickname = "",
                avatar = (String?)null,
                role = "",
                roles = Array.Empty<object>(),
                isGuest = true,
            });

        var roleName = user.RoleName ?? "";
        var roles = user.Roles?
            .Select(r => new { name = r.Name, isSystem = r.IsSystem })
            .ToList() ?? new();

        return Ok(new
        {
            account = user.Name ?? "",
            nickname = user.DisplayName ?? user.Name ?? "",
            avatar = (String?)null,
            role = roleName,
            roles,
            department = "",
            email = "",
            mobile = "",
            isGuest = false,
        });
    }
}
