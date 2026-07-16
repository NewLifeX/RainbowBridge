using Microsoft.AspNetCore.Mvc;
using Rainbow.Entity;
using Rainbow.Services;
using Rainbow.Web.Controllers;
using Xunit;

namespace XUnitTest.Rainbow.Controllers;

public class DhcpBindingControllerTests
{
    private static DhcpBindingController CreateController()
    {
        var shell = new ShellExecutor();
        var adapter = new DnsmasqAdapter(shell);
        var manager = new DnsmasqManager(shell, adapter);
        return new DhcpBindingController(manager);
    }

    [Fact(DisplayName = "DhcpBinding_GetBindings_返回绑定列表")]
    public void GetBindings_ReturnsList()
    {
        var controller = CreateController();
        var result = controller.GetBindings().Result as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.IsAssignableFrom<IList<DhcpBinding>>(result.Value);
    }

    [Fact(DisplayName = "DhcpBinding_Add_插入成功")]
    public void Add_InsertsSuccessfully()
    {
        var controller = CreateController();
        var binding = new DhcpBinding
        {
            Mac = "CC:DD:" + DateTime.Now.Millisecond.ToString("X4"),
            IP = "192.168.1." + (DateTime.Now.Millisecond % 200 + 50),
            HostName = "test-host",
            Enable = true
        };
        var result = controller.Add(binding) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "DhcpBinding_Delete_不存在返回NotFound")]
    public void Delete_NotFound()
    {
        var controller = CreateController();
        var result = controller.Delete(99999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact(DisplayName = "DhcpBinding_BulkImport_空列表返回BadRequest")]
    public void BulkImport_EmptyList_ReturnsBadRequest()
    {
        var controller = CreateController();
        var result = controller.BulkImport([]) as BadRequestObjectResult;

        Assert.NotNull(result);
        Assert.Equal(400, result.StatusCode);
    }

    [Fact(DisplayName = "DhcpBinding_BulkImport_有效数据返回成功")]
    public void BulkImport_ValidData_ReturnsSuccess()
    {
        var controller = CreateController();
        var bindings = new List<DhcpBinding>
        {
            new() { Mac = "AA:BB:" + DateTime.Now.Millisecond.ToString("X4"), IP = "192.168.100." + (DateTime.Now.Millisecond % 200 + 10), HostName = "dev1", Enable = true },
            new() { Mac = "AA:BB:" + (DateTime.Now.Millisecond + 1).ToString("X4"), IP = "192.168.100." + (DateTime.Now.Millisecond % 200 + 11), HostName = "dev2", Enable = true },
        };
        var result = controller.BulkImport(bindings) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact(DisplayName = "DhcpBinding_Export_返回CSV文件")]
    public void Export_ReturnsCsvFile()
    {
        var controller = CreateController();
        var result = controller.Export() as FileResult;

        Assert.NotNull(result);
        Assert.Equal("text/csv", result.ContentType);
    }
}
