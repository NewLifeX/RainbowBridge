using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using NewLife;
using NewLife.Log;
using NewLife.Serialization;
using Rainbow;
using Rainbow.Entity;
using Rainbow.Services;

// 启用控制台日志
XTrace.UseConsole();

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

// 配置星尘（StarAgent 守护）
var star = services.AddStardust(null);

// 注册 Rainbow 服务层
services.AddSingleton<ShellAuditLogger>();
services.AddSingleton<SudoWhitelist>(_ => new SudoWhitelist(""));
services.AddSingleton<ShellExecutor>();
services.AddSingleton<ConfigBackup>();
services.AddSingleton<MonitorCollector>();
services.AddSingleton<WanManager>();
services.AddSingleton<PppManager>();
services.AddSingleton<DnsmasqManager>();
services.AddSingleton<FirewallManager>();

// 启用响应压缩
services.AddResponseCompression();

// 配置 JSON 序列化
services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        SystemJson.Apply(options.JsonSerializerOptions, true);
    });

// CORS（开发环境允许前端跨域）
services.AddCors(options =>
{
    options.AddPolicy("DevCors", builder =>
    {
        builder.WithOrigins("http://localhost:5173", "http://localhost:3000")
               .AllowAnyHeader()
               .AllowAnyMethod()
               .AllowCredentials();
    });
});

var app = builder.Build();

app.UseCors("DevCors");

if (app.Environment.IsDevelopment())
    app.UseDeveloperExceptionPage();

if (Environment.GetEnvironmentVariable("__ASPNETCORE_BROWSER_TOOLS") is null)
    app.UseResponseCompression();

app.UseAuthorization();

// API 路由（属性路由，[Route("api/xxx")]）
app.MapControllers();

// 静态文件（前端构建产物）
app.UseDefaultFiles();
app.UseStaticFiles();

// SPA 回退：所有非 API 请求返回 index.html
app.MapFallbackToFile("index.html");

// 注册到星尘注册中心
app.RegisterService(star.AppId, null, app.Environment.EnvironmentName);

app.Run();