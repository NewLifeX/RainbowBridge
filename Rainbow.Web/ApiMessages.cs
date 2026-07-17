using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace Rainbow.Web;

/// <summary>API 错误消息多语言支持。根据 Accept-Language 请求头自动选择中文/英文。</summary>
public static class ApiMessages
{
    /// <summary>当前请求的语言（zh 或 en）</summary>
    /// <param name="context">HTTP 上下文，为 null 时返回默认中文</param>
    /// <returns>语言代码：zh 或 en</returns>
    public static String GetLanguage(HttpContext? context)
    {
        if (context == null) return "zh";

        var acceptLang = context.Request.Headers.AcceptLanguage;
        if (acceptLang.Count == 0) return "zh";

        // 解析第一个语言标签
        var firstLang = acceptLang[0]?.Split(',')[0]?.Trim();
        if (String.IsNullOrEmpty(firstLang)) return "zh";

        return firstLang.StartsWith("en") ? "en" : "zh";
    }

    /// <summary>获取本地化消息</summary>
    /// <param name="context">HTTP 上下文，用于提取 Accept-Language</param>
    /// <param name="zh">中文消息</param>
    /// <param name="en">英文消息</param>
    /// <returns>根据语言选择的本地化消息</returns>
    public static String Get(HttpContext? context, String zh, String en)
    {
        return GetLanguage(context) == "en" ? en : zh;
    }

    // ── 通用错误消息 ──

    /// <summary>实体不存在错误</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <param name="entity">实体名称</param>
    /// <returns>本地化错误消息</returns>
    public static String NotFound(HttpContext? ctx, String entity) =>
        Get(ctx, $"{entity}不存在", $"{entity} not found");

    /// <summary>请求参数错误</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <param name="detail">错误详情</param>
    /// <returns>本地化错误消息</returns>
    public static String BadRequest(HttpContext? ctx, String detail) =>
        Get(ctx, $"请求参数错误：{detail}", $"Invalid request: {detail}");

    /// <summary>未登录或登录已过期</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化错误消息</returns>
    public static String Unauthorized(HttpContext? ctx) =>
        Get(ctx, "未登录或登录已过期", "Not authenticated or session expired");

    /// <summary>无权限访问该资源</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化错误消息</returns>
    public static String Forbidden(HttpContext? ctx) =>
        Get(ctx, "无权限访问该资源", "Access denied");

    /// <summary>服务器内部错误</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化错误消息</returns>
    public static String ServerError(HttpContext? ctx) =>
        Get(ctx, "服务器内部错误，请稍后重试", "Internal server error, please try again later");

    /// <summary>无法连接到服务器</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化错误消息</returns>
    public static String NetworkError(HttpContext? ctx) =>
        Get(ctx, "无法连接到服务器", "Cannot connect to server");

    // ── 业务错误消息 ──

    /// <summary>设备不存在</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化错误消息</returns>
    public static String DeviceNotFound(HttpContext? ctx) =>
        Get(ctx, "设备不存在", "Device not found");

    /// <summary>成员不存在</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化错误消息</returns>
    public static String MemberNotFound(HttpContext? ctx) =>
        Get(ctx, "成员不存在", "Member not found");

    /// <summary>分组不存在</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化错误消息</returns>
    public static String GroupNotFound(HttpContext? ctx) =>
        Get(ctx, "分组不存在", "Group not found");

    /// <summary>MAC 地址已被占用</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化错误消息</returns>
    public static String MacInUse(HttpContext? ctx) =>
        Get(ctx, "MAC 地址已被其他绑定使用", "MAC address is already in use");

    /// <summary>IP 地址已被占用</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化错误消息</returns>
    public static String IpInUse(HttpContext? ctx) =>
        Get(ctx, "IP 地址已被其他绑定使用", "IP address is already in use");

    /// <summary>名称为必填项</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化错误消息</returns>
    public static String NameRequired(HttpContext? ctx) =>
        Get(ctx, "名称为必填项", "Name is required");

    /// <summary>操作成功</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化成功消息</returns>
    public static String OperationSuccess(HttpContext? ctx) =>
        Get(ctx, "操作成功", "Operation succeeded");

    /// <summary>操作失败</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化错误消息</returns>
    public static String OperationFailed(HttpContext? ctx) =>
        Get(ctx, "操作失败", "Operation failed");

    /// <summary>配置备份成功</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化成功消息</returns>
    public static String ConfigBackupSuccess(HttpContext? ctx) =>
        Get(ctx, "配置已备份", "Configuration backed up");

    /// <summary>配置备份失败</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化错误消息</returns>
    public static String ConfigBackupFailed(HttpContext? ctx) =>
        Get(ctx, "备份失败", "Backup failed");

    /// <summary>配置回滚成功</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化成功消息</returns>
    public static String ConfigRollbackSuccess(HttpContext? ctx) =>
        Get(ctx, "配置已回滚", "Configuration rolled back");

    /// <summary>导入成功</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <param name="added">新增条数</param>
    /// <param name="skipped">跳过条数</param>
    /// <returns>本地化导入结果消息</returns>
    public static String ImportSuccess(HttpContext? ctx, Int32 added, Int32 skipped) =>
        Get(ctx, $"导入完成：新增 {added} 条，跳过 {skipped} 条（已存在）", $"Import complete: {added} added, {skipped} skipped (duplicates)");

    /// <summary>导入失败</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化错误消息</returns>
    public static String ImportFailed(HttpContext? ctx) =>
        Get(ctx, "导入失败，请检查数据格式", "Import failed, please check data format");

    /// <summary>导入数据为空</summary>
    /// <param name="ctx">HTTP 上下文</param>
    /// <returns>本地化错误消息</returns>
    public static String BulkImportEmpty(HttpContext? ctx) =>
        Get(ctx, "导入数据不能为空", "Import data cannot be empty");
}
