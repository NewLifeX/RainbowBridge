using Microsoft.AspNetCore.Http;
using Rainbow.Web;
using Xunit;

namespace XUnitTest.Rainbow;

/// <summary>ApiMessages 多语言错误消息单元测试</summary>
public class ApiMessagesTests
{
    /// <summary>创建模拟 HTTP 上下文（默认 Accept-Language 为 zh）</summary>
    private static DefaultHttpContext CreateContext(String? acceptLanguage = null)
    {
        var ctx = new DefaultHttpContext();
        if (acceptLanguage != null)
            ctx.Request.Headers.AcceptLanguage = acceptLanguage;
        return ctx;
    }

    // ── GetLanguage ──

    [Fact]
    [DisplayName("ApiMessages_GetLanguage_空上下文返回zh")]
    public void GetLanguage_NullContext_ReturnsZh()
    {
        var lang = ApiMessages.GetLanguage(null);
        Assert.Equal("zh", lang);
    }

    [Fact]
    [DisplayName("ApiMessages_GetLanguage_无AcceptLanguage返回zh")]
    public void GetLanguage_NoHeader_ReturnsZh()
    {
        var ctx = CreateContext();
        var lang = ApiMessages.GetLanguage(ctx);
        Assert.Equal("zh", lang);
    }

    [Fact]
    [DisplayName("ApiMessages_GetLanguage_en返回en")]
    public void GetLanguage_En_ReturnsEn()
    {
        var ctx = CreateContext("en-US,en;q=0.9");
        var lang = ApiMessages.GetLanguage(ctx);
        Assert.Equal("en", lang);
    }

    [Fact]
    [DisplayName("ApiMessages_GetLanguage_zh返回zh")]
    public void GetLanguage_Zh_ReturnsZh()
    {
        var ctx = CreateContext("zh-CN,zh;q=0.9");
        var lang = ApiMessages.GetLanguage(ctx);
        Assert.Equal("zh", lang);
    }

    [Fact]
    [DisplayName("ApiMessages_GetLanguage_ja返回zh(仅支持中英文)")]
    public void GetLanguage_Ja_FallsBackToZh()
    {
        var ctx = CreateContext("ja-JP,ja;q=0.9");
        var lang = ApiMessages.GetLanguage(ctx);
        Assert.Equal("zh", lang);
    }

    // ── Get ──

    [Fact]
    [DisplayName("ApiMessages_Get_中文环境返回中文")]
    public void Get_ZhContext_ReturnsZh()
    {
        var ctx = CreateContext("zh-CN");
        var msg = ApiMessages.Get(ctx, "你好", "Hello");
        Assert.Equal("你好", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_Get_英文环境返回英文")]
    public void Get_EnContext_ReturnsEn()
    {
        var ctx = CreateContext("en-US");
        var msg = ApiMessages.Get(ctx, "你好", "Hello");
        Assert.Equal("Hello", msg);
    }

    // ── 通用错误消息 ──

    [Fact]
    [DisplayName("ApiMessages_NotFound_中文返回中文")]
    public void NotFound_Zh_ReturnsZh()
    {
        var ctx = CreateContext("zh-CN");
        var msg = ApiMessages.NotFound(ctx, "设备");
        Assert.Equal("设备不存在", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_NotFound_英文返回英文")]
    public void NotFound_En_ReturnsEn()
    {
        var ctx = CreateContext("en-US");
        var msg = ApiMessages.NotFound(ctx, "Device");
        Assert.Equal("Device not found", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_BadRequest_中文返回中文")]
    public void BadRequest_Zh_ReturnsZh()
    {
        var ctx = CreateContext("zh-CN");
        var msg = ApiMessages.BadRequest(ctx, "缺少名称");
        Assert.Contains("请求参数错误", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_Unauthorized_中文返回中文")]
    public void Unauthorized_Zh_ReturnsZh()
    {
        var ctx = CreateContext("zh-CN");
        var msg = ApiMessages.Unauthorized(ctx);
        Assert.Contains("未登录", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_Forbidden_中文返回中文")]
    public void Forbidden_Zh_ReturnsZh()
    {
        var ctx = CreateContext("zh-CN");
        var msg = ApiMessages.Forbidden(ctx);
        Assert.Contains("无权限", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_ServerError_中文返回中文")]
    public void ServerError_Zh_ReturnsZh()
    {
        var ctx = CreateContext("zh-CN");
        var msg = ApiMessages.ServerError(ctx);
        Assert.Contains("服务器内部错误", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_NetworkError_中文返回中文")]
    public void NetworkError_Zh_ReturnsZh()
    {
        var ctx = CreateContext("zh-CN");
        var msg = ApiMessages.NetworkError(ctx);
        Assert.Contains("无法连接到服务器", msg);
    }

    // ── 业务错误消息 ──

    [Fact]
    [DisplayName("ApiMessages_DeviceNotFound_中文返回中文")]
    public void DeviceNotFound_Zh_ReturnsZh()
    {
        var ctx = CreateContext("zh-CN");
        var msg = ApiMessages.DeviceNotFound(ctx);
        Assert.Equal("设备不存在", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_MemberNotFound_中文返回中文")]
    public void MemberNotFound_Zh_ReturnsZh()
    {
        var ctx = CreateContext("zh-CN");
        var msg = ApiMessages.MemberNotFound(ctx);
        Assert.Equal("成员不存在", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_GroupNotFound_中文返回中文")]
    public void GroupNotFound_Zh_ReturnsZh()
    {
        var ctx = CreateContext("zh-CN");
        var msg = ApiMessages.GroupNotFound(ctx);
        Assert.Equal("分组不存在", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_MacInUse_中文返回中文")]
    public void MacInUse_Zh_ReturnsZh()
    {
        var ctx = CreateContext("zh-CN");
        var msg = ApiMessages.MacInUse(ctx);
        Assert.Contains("MAC", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_IpInUse_中文返回中文")]
    public void IpInUse_Zh_ReturnsZh()
    {
        var ctx = CreateContext("zh-CN");
        var msg = ApiMessages.IpInUse(ctx);
        Assert.Contains("IP", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_NameRequired_中文返回中文")]
    public void NameRequired_Zh_ReturnsZh()
    {
        var ctx = CreateContext("zh-CN");
        var msg = ApiMessages.NameRequired(ctx);
        Assert.Equal("名称为必填项", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_OperationSuccess_英文返回英文")]
    public void OperationSuccess_En_ReturnsEn()
    {
        var ctx = CreateContext("en-US");
        var msg = ApiMessages.OperationSuccess(ctx);
        Assert.Equal("Operation succeeded", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_OperationFailed_英文返回英文")]
    public void OperationFailed_En_ReturnsEn()
    {
        var ctx = CreateContext("en-US");
        var msg = ApiMessages.OperationFailed(ctx);
        Assert.Equal("Operation failed", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_ConfigBackupSuccess_英文返回英文")]
    public void ConfigBackupSuccess_En_ReturnsEn()
    {
        var ctx = CreateContext("en-US");
        var msg = ApiMessages.ConfigBackupSuccess(ctx);
        Assert.Equal("Configuration backed up", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_ConfigRollbackSuccess_中文返回中文")]
    public void ConfigRollbackSuccess_Zh_ReturnsZh()
    {
        var ctx = CreateContext("zh-CN");
        var msg = ApiMessages.ConfigRollbackSuccess(ctx);
        Assert.Equal("配置已回滚", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_ImportSuccess_中文含数字格式化")]
    public void ImportSuccess_Zh_FormatsNumbers()
    {
        var ctx = CreateContext("zh-CN");
        var msg = ApiMessages.ImportSuccess(ctx, 5, 2);
        Assert.Contains("5", msg);
        Assert.Contains("2", msg);
        Assert.Contains("新增", msg);
    }

    [Fact]
    [DisplayName("ApiMessages_BulkImportEmpty_英文返回英文")]
    public void BulkImportEmpty_En_ReturnsEn()
    {
        var ctx = CreateContext("en-US");
        var msg = ApiMessages.BulkImportEmpty(ctx);
        Assert.Equal("Import data cannot be empty", msg);
    }

    // ── 边界场景 ──

    [Fact]
    [DisplayName("ApiMessages_空AcceptLanguage回退中文")]
    public void AllMessages_EmptyAcceptLanguage_FallsBackToZh()
    {
        var ctx = CreateContext("");
        Assert.Equal("zh", ApiMessages.GetLanguage(ctx));
        Assert.Equal("设备不存在", ApiMessages.DeviceNotFound(ctx));
        Assert.Equal("操作成功", ApiMessages.OperationSuccess(ctx));
    }

    [Fact]
    [DisplayName("ApiMessages_复合AcceptLanguage取第一个")]
    public void GetLanguage_MultipleLanguages_UsesFirst()
    {
        var ctx = CreateContext("en-US,en;q=0.9,zh-CN;q=0.8");
        Assert.Equal("en", ApiMessages.GetLanguage(ctx));
    }
}
