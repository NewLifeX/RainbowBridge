using NewLife;
using NewLife.Cube;
using NewLife.Log;
using Rainbow;
using Rainbow.Services;
using Rainbow.Web;
using Rainbow.Web.Areas.Admin;
using Rainbow.Web.Areas.Network;

// 启用控制台日志，拦截所有异常
XTrace.UseConsole();

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

// 初始化配置文件（Config<T> 自动从 JSON 加载）
InitConfig();

// 从 Rainbow WebSetting 映射到 Cube 内置安全配置
var set = WebSetting.Current;
var cubeSet = NewLife.Cube.CubeSetting.Current;

// 登录安全：连续失败锁定
cubeSet.MaxLoginError = set.LoginFailedLockCount;
cubeSet.LoginForbiddenTime = set.LoginLockMinutes;

// 会话超时
cubeSet.SessionTimeout = set.SessionTimeoutMinutes;

// SSO 配置：当 WebSetting 中配置了 SSOServer 时，Cube 将通过 OAuthClient 启用 OIDC 登录
// Cube 的 SSO 在 CubeSetting 中通过 StarWeb 和内置 OAuthClient 基础设施支持
if (!set.SSOServer.IsNullOrEmpty())
{
    XTrace.WriteLine("Rainbow SSO 已配置（需在 Cube 中注册对应的 OAuthClient）: {0}", set.SSOServer);
}

// 配置星尘。StarAgent 通过星尘注册中心管理进程的启动、停止和健康检查
// 配置读取 config/star.config，或通过环境变量 StarServer 指定注册中心地址
var star = services.AddStardust(null);

// 注入应用配置
services.AddSingleton(set);

// 注册 Rainbow 服务层（Shell 执行器 + 网络管理服务）
services.AddSingleton<ShellAuditLogger>();
services.AddSingleton<SudoWhitelist>(_ => new SudoWhitelist(AppConfig.Current.SudoWhitelist));
services.AddSingleton<ShellExecutor>();
services.AddSingleton<ConfigBackup>();
services.AddSingleton<MonitorCollector>();
services.AddSingleton<WanManager>();
services.AddSingleton<PppManager>();
services.AddSingleton<DnsmasqManager>();
services.AddSingleton<FirewallManager>();
services.AddSingleton<LeaseTracker>();

// 启用接口响应压缩
services.AddResponseCompression();

services.AddControllersWithViews();

// 配置 Cookie 认证策略（登录失败限制、会话超时）
services.ConfigureApplicationCookie(options =>
{
    // 会话超时（来自 WebSetting）
    options.ExpireTimeSpan = TimeSpan.FromMinutes(set.SessionTimeoutMinutes);
    options.SlidingExpiration = true;

    // 登录路径
    options.LoginPath = "/Admin/Index/Login";
    options.AccessDeniedPath = "/Admin/Index/AccessDenied";

    // Cookie 安全策略
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    // 生产环境启用 Secure（需要 HTTPS）
    // options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

// 引入魔方（内置登录/SSO/RBAC/菜单/CRUD/审计等全部功能）
services.AddCube();

var app = builder.Build();

// 使用Cube前添加自己的管道
if (app.Environment.IsDevelopment())
    app.UseDeveloperExceptionPage();
else
    app.UseExceptionHandler("/CubeHome/Error");

if (Environment.GetEnvironmentVariable("__ASPNETCORE_BROWSER_TOOLS") is null)
    app.UseResponseCompression();

// 使用魔方（认证/授权/SSO/菜单/权限中间件全部在此注入）
app.UseCube(app.Environment);

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=CubeHome}/{action=Index}/{id?}"
);

// StarAgent 健康检查端点，返回 200 表示进程健康存活
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.Now, Uptime = Environment.TickCount64 }));

// 注册到星尘注册中心，StarAgent 可感知本进程存活状态并进行健康检查
app.RegisterService(star.AppId, null, app.Environment.EnvironmentName);

app.Run();

static void InitConfig()
{
    // Config<T> 由 NewLife.Core 自动管理，从 appsettings.json 或 {ConfigName}.config 加载
    var set = WebSetting.Current;
    if (set.Debug)
        XTrace.WriteLine("Rainbow 启动中... 管理端口: {0}", set.Port);
}
