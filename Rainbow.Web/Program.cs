using NewLife.Cube;
using NewLife.Log;
using Rainbow.Web;
using Rainbow.Web.Areas.Admin;
using Rainbow.Web.Areas.Network;

// 启用控制台日志，拦截所有异常
XTrace.UseConsole();

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

// 初始化配置文件（Config<T> 自动从 JSON 加载）
InitConfig();

// 注入应用配置
var set = WebSetting.Current;
services.AddSingleton(set);

// 启用接口响应压缩
services.AddResponseCompression();

services.AddControllersWithViews();

// 引入魔方
services.AddCube();

var app = builder.Build();

// 使用Cube前添加自己的管道
if (app.Environment.IsDevelopment())
    app.UseDeveloperExceptionPage();
else
    app.UseExceptionHandler("/CubeHome/Error");

if (Environment.GetEnvironmentVariable("__ASPNETCORE_BROWSER_TOOLS") is null)
    app.UseResponseCompression();

// 使用魔方
app.UseCube(app.Environment);

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=CubeHome}/{action=Index}/{id?}"
);

app.Run();

static void InitConfig()
{
    // Config<T> 由 NewLife.Core 自动管理，从 appsettings.json 或 {ConfigName}.config 加载
    // 可在此处设置配置文件搜索路径
    var set = WebSetting.Current;
    if (set.Debug)
        XTrace.WriteLine("Rainbow 启动中... 管理端口: {0}", set.Port);
}
