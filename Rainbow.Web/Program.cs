using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using NewLife;
using NewLife.Cube;
using NewLife.Log;
using NewLife.Serialization;
using Rainbow;
using Rainbow.Entity;
using Rainbow.Services;
using Rainbow.Web;
using Scalar.AspNetCore;

namespace Rainbow.Web;

/// <summary>Rainbow Web 应用程序入口。提供 CreateApp 工厂方法供 E2E 测试使用</summary>
public partial class Program
{
    /// <summary>创建并配置 WebApplication。提取为静态方法供 E2E 测试使用</summary>
    /// <param name="args">命令行参数</param>
    /// <returns>已配置但未启动的 WebApplication 实例</returns>
    public static WebApplication CreateApp(String[] args)
    {
        XTrace.UseConsole();

        var builder = WebApplication.CreateBuilder(args);
        var services = builder.Services;

        // 配置星尘（StarAgent 守护）
        var star = services.AddStardust(null);

        // 注册 Rainbow 服务层
        services.AddSingleton<ShellAuditLogger>();
        // Sudo 白名单：软路由所需系统命令（此前为空串，导致所有 needSudo 命令被拒绝）
        services.AddSingleton<SudoWhitelist>(_ => new SudoWhitelist(
            "iptables,ip6tables,iptables-save,iptables-restore,ip,tc,nft,dnsmasq,systemctl,pon,poff,wg,wg-quick,sysctl,route,arp,arping"));
        services.AddSingleton<ShellExecutor>();
        services.AddSingleton<IShellExecutor>(sp => sp.GetRequiredService<ShellExecutor>());
        services.AddSingleton<ConfigBackup>();

        // 跨平台适配器
        var osAdapter = AdapterFactory.Create();
        services.AddSingleton<IOSAdapter>(osAdapter);

        // OUI 厂商识别服务
        services.AddSingleton<OuiLookupService>();

        // 网络管理接口（按平台注册具体实现）
        services.AddSingleton<INetworkInterfaceManager>(sp =>
        {
            if (OperatingSystem.IsWindows())
                return new WindowsNetworkInterfaceManager();
            if (OperatingSystem.IsLinux())
                return new LinuxNetworkInterfaceManager();
            return new StubNetworkInterfaceManager();
        });
        services.AddSingleton<INetworkRouteManager>(sp =>
        {
            if (OperatingSystem.IsWindows())
                return new WindowsRouteManager();
            if (OperatingSystem.IsLinux())
                return new LinuxRouteManager();
            return new StubNetworkRouteManager();
        });

        // 网口流量统计提供者（按平台注册）
        services.AddSingleton<INetworkStatProvider>(sp =>
        {
            if (OperatingSystem.IsWindows())
                return new WindowsNetworkStatProvider();
            if (OperatingSystem.IsLinux())
                return new LinuxNetworkStatProvider();
            return new StubNetworkStatProvider();
        });

        // 防火墙适配器（按平台注册）
        services.AddSingleton<IFirewallAdapter>(sp =>
        {
            if (OperatingSystem.IsWindows())
                return new WindowsFirewallAdapter();
            // Linux 上根据发行版选择 iptables/nftables
            var shell = sp.GetRequiredService<ShellExecutor>();
            return new IptablesAdapter(shell);
        });

        // DHCP/DNS 适配器（按平台注册）
        services.AddSingleton<IDhcpDnsAdapter>(sp =>
        {
            if (OperatingSystem.IsLinux())
            {
                var shell = sp.GetRequiredService<ShellExecutor>();
                return new DnsmasqAdapter(shell);
            }
            if (OperatingSystem.IsWindows())
                return new WindowsDhcpDnsAdapter();
            return new DnsmasqAdapter(sp.GetRequiredService<ShellExecutor>());
        });

        // 服务注册（含平台感知的注入）
        services.AddSingleton<MonitorCollector>();
        services.AddSingleton<WanManager>(sp =>
        {
            var shell = sp.GetRequiredService<ShellExecutor>();
            var routeManager = sp.GetService<INetworkRouteManager>();
            var tracer = sp.GetService<ITracer>();
            return new WanManager(shell, routeManager, tracer);
        });
        services.AddSingleton<NetworkOverviewService>();
        services.AddSingleton<PppManager>();
        services.AddSingleton<FirewallManager>();
        services.AddSingleton<DnsmasqManager>();
        services.AddSingleton<DnsLogParser>();
        services.AddSingleton<StatCollector>();
        services.AddSingleton<StatAggregator>();
        services.AddSingleton<DeviceHistoryTracker>();
        services.AddSingleton<MemberQuotaService>();
        services.AddSingleton<UpgradeService>();
        services.AddSingleton<QosManager>();
        services.AddSingleton<HostnameEnricherService>();
        services.AddSingleton<DeviceRefreshService>();
        services.AddSingleton<DeviceBlockService>();
        services.AddSingleton<FamilyScheduleService>();

        // DNS-over-HTTPS 转发器（当上游配置 DOH 时启用）
        services.AddSingleton<DnsOverHttpsForwarder>();

        // 拦截提示页服务（端口 9080）
        services.AddHostedService<BlockPageService>();

        // 启用响应压缩
        services.AddResponseCompression();

        // 配置 JSON 序列化 + MVC（Cube 需要 AddControllersWithViews）
        services.AddControllersWithViews()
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

        // 引入魔方（提供 /admin 后台管理：用户/角色/日志/配置，StarChat 模式）
        services.AddCube();

        // OpenAPI 支持（Scalar 交互式 API 文档）
        services.AddOpenApi();

        // 注册 Rainbow 扩展（预留服务注册点）
        services.AddRainbow();

        var app = builder.Build();

        // 确保 Linux conntrack 字节/包计数模块已加载（影响连接收发统计和设备速率显示）
        if (OperatingSystem.IsLinux())
            ConntrackModuleLoader.EnsureConntrackAcctEnabled();

        // 启动统计采集与汇总（星尘监控模式）
        app.Services.GetRequiredService<StatCollector>().Start();
        app.Services.GetRequiredService<StatAggregator>().Start();
        app.Services.GetRequiredService<DeviceHistoryTracker>().Start();
        app.Services.GetRequiredService<MemberQuotaService>().Start();
        app.Services.GetRequiredService<DnsLogParser>().Start();

        app.UseCors("DevCors");

        if (app.Environment.IsDevelopment())
            app.UseDeveloperExceptionPage();

        if (Environment.GetEnvironmentVariable("__ASPNETCORE_BROWSER_TOOLS") is null)
            app.UseResponseCompression();

        // 路由与授权中间件必须在 UseCube 之前显式注册：
        // UseCube 内部的 UseRouter 检测到 EndpointRouteBuilder 已存在时会跳过 UseRouting/UseEndpoints，
        // 从而保证 UseAuthorization 落在 UseRouting 与 UseEndpoints 之间；
        // 否则授权中间件位于 UseEndpoints 之后，EndpointMiddleware 抛 InvalidOperationException 或授权失效。
        app.UseRouting();
        app.UseAuthorization();

        // 使用魔方（菜单/权限中间件 + 区域路由）
        app.UseCube(app.Environment);

        // 默认约定路由（支持 SsoController 等非属性路由的控制器，如 Sso/Login）
        app.MapDefaultControllerRoute();

        // API 控制器路由（含 Cube 属性路由的区域控制器）
        app.MapControllers();

        // Scalar 交互式 API 文档（开发环境）
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference(options =>
            {
                options.WithTitle("Rainbow API")
                       .WithTheme(ScalarTheme.Purple)
                       .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
            });
        }

        // 静态文件（嵌入资源 + SPA 回退，Cube → API 路由之后，不被静态文件中间件拦截）
        app.UseRainbow();

        // 注册到星尘注册中心
        app.RegisterService(star.AppId, null, app.Environment.EnvironmentName);

        return app;
    }

    /// <summary>应用程序入口点</summary>
    private static void Main(String[] args)
    {
        var app = CreateApp(args);
        app.Run();
    }
}
