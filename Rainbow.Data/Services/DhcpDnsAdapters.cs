using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rainbow.Services;

/// <summary>DHCP/DNS 服务适配器接口。支持 dnsmasq/systemd-networkd/bind9</summary>
public interface IDhcpDnsAdapter
{
    /// <summary>适配器名称</summary>
    String Name { get; }

    /// <summary>重启服务</summary>
    Task<Boolean> RestartAsync();

    /// <summary>获取服务状态</summary>
    Task<String> GetStatusAsync();

    /// <summary>获取配置文件路径</summary>
    String ConfigPath { get; }

    /// <summary>读取配置</summary>
    Task<String> ReadConfigAsync();
}

/// <summary>dnsmasq 适配器（Debian 默认）</summary>
public class DnsmasqAdapter : IDhcpDnsAdapter
{
    private readonly ShellExecutor _shell;

    public DnsmasqAdapter(ShellExecutor shell) => _shell = shell;

    public String Name => "dnsmasq";
    public String ConfigPath => "/etc/dnsmasq.conf";

    public async Task<Boolean> RestartAsync()
    {
        var result = await _shell.ExecuteAsync("systemctl", "restart dnsmasq", true);
        return result.Success;
    }

    public async Task<String> GetStatusAsync()
    {
        var result = await _shell.ExecuteAsync("systemctl", "status dnsmasq");
        return result.Stdout ?? "";
    }

    public async Task<String> ReadConfigAsync()
    {
        var result = await _shell.ExecuteAsync("cat", ConfigPath);
        return result.Stdout ?? "";
    }
}

/// <summary>systemd-networkd 适配器</summary>
public class SystemdNetworkdAdapter : IDhcpDnsAdapter
{
    private readonly ShellExecutor _shell;

    public SystemdNetworkdAdapter(ShellExecutor shell) => _shell = shell;

    public String Name => "systemd-networkd";
    public String ConfigPath => "/etc/systemd/network/";

    public async Task<Boolean> RestartAsync()
    {
        var result = await _shell.ExecuteAsync("systemctl", "restart systemd-networkd", true);
        return result.Success;
    }

    public async Task<String> GetStatusAsync()
    {
        var result = await _shell.ExecuteAsync("systemctl", "status systemd-networkd");
        return result.Stdout ?? "";
    }

    public async Task<String> ReadConfigAsync()
    {
        var result = await _shell.ExecuteAsync("ls", ConfigPath);
        return result.Stdout ?? "";
    }
}

/// <summary>bind9 适配器（企业级 DNS）</summary>
public class Bind9Adapter : IDhcpDnsAdapter
{
    private readonly ShellExecutor _shell;

    public Bind9Adapter(ShellExecutor shell) => _shell = shell;

    public String Name => "bind9";
    public String ConfigPath => "/etc/bind/named.conf";

    public async Task<Boolean> RestartAsync()
    {
        var result = await _shell.ExecuteAsync("systemctl", "restart bind9", true);
        return result.Success;
    }

    public async Task<String> GetStatusAsync()
    {
        var result = await _shell.ExecuteAsync("systemctl", "status bind9");
        return result.Stdout ?? "";
    }

    public async Task<String> ReadConfigAsync()
    {
        var result = await _shell.ExecuteAsync("cat", ConfigPath);
        return result.Stdout ?? "";
    }
}
