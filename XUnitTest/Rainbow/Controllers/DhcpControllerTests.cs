using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Services;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class DhcpControllerTests
{
    private static DhcpController CreateController()
    {
        var shell = new ShellExecutor();
        var adapter = new DnsmasqAdapter(shell);
        var manager = new DnsmasqManager(shell, adapter);
        return new DhcpController(manager);
    }

    [Fact(DisplayName = "Dhcp_GetPoolList_返回字段映射后的地址池列表")]
    public void GetPoolList_ReturnsMappedPools()
    {
        var controller = CreateController();
        var result = controller.GetPoolList() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);

        // 验证结果是匿名类型的枚举（反射取属性名）
        var list = result.Value as IEnumerable<Object>;
        Assert.NotNull(list);
        foreach (var item in list)
        {
            Assert.NotNull(item);
            var props = item.GetType().GetProperties();
            var names = props.Select(p => p.Name).ToArray();

            // 验证字段映射存在且符合前端期望
            Assert.Contains("id", names);
            Assert.Contains("interfaceName", names);
            Assert.Contains("startIp", names);
            Assert.Contains("endIp", names);
            Assert.Contains("netmask", names);
            Assert.Contains("gateway", names);
            Assert.Contains("dns", names);
            Assert.Contains("enable", names);
            // 确保旧的实体字段名不存在
            Assert.DoesNotContain("rangeStart", names);
            Assert.DoesNotContain("rangeEnd", names);
            Assert.DoesNotContain("dnsServers", names);
            Assert.DoesNotContain("Interface", names);
        }
    }

    [Fact(DisplayName = "Dhcp_GetPools_返回地址池列表")]
    public void GetPools_ReturnsList()
    {
        var controller = CreateController();
        var result = controller.GetPools().Result as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.IsAssignableFrom<IList<DhcpPool>>(result.Value);
    }

    [Fact(DisplayName = "Dhcp_SavePool_新增成功返回success")]
    public void SavePool_NewInsertsSuccessfully()
    {
        var controller = CreateController();
        var pool = new DhcpPool
        {
            Name = "pool" + DateTime.Now.Millisecond,
            Netmask = "255.255.255.0",
            RangeStart = "192.168.1.100",
            RangeEnd = "192.168.1.200",
            Gateway = "192.168.1.1",
            LeaseTime = 86400,
            Enable = true
        };
        var result = controller.SavePool(pool) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }
}
