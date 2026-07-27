using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using NewLife;
using NewLife.Web;

namespace Rainbow.Web;

/// <summary>统一 API 响应。遵循 Cube WebAPI 接口规范</summary>
/// <remarks>
/// 所有列表接口统一返回格式：
/// <code>
/// {
///   "code": 0,
///   "message": "查询成功",
///   "data": [...],
///   "page": { "pageIndex": 1, "pageSize": 20, "totalCount": 100, "pageCount": 5, "sort": "Id", "desc": false },
///   "stat": { "total": 100, "online": 80, "offline": 20 }
/// }
/// </code>
/// </remarks>
public class ApiResponse
{
    /// <summary>状态码，0 表示成功，非 0 表示错误</summary>
    [JsonPropertyName("code")]
    public Int32 Code { get; set; }

    /// <summary>提示消息</summary>
    [JsonPropertyName("message")]
    public String? Message { get; set; }

    /// <summary>返回数据</summary>
    [JsonPropertyName("data")]
    public Object? Data { get; set; }

    /// <summary>分页信息（列表接口）</summary>
    [JsonPropertyName("page")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PageInfo Pagination { get; set; }

    /// <summary>统计信息（可选）</summary>
    [JsonPropertyName("stat")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Object? Stat { get; set; }

    /// <summary>创建成功响应</summary>
    /// <param name="data">返回数据</param>
    /// <param name="page">分页信息</param>
    /// <param name="stat">统计信息</param>
    /// <returns>API 响应</returns>
    public static ApiResponse Success(Object? data = null, PageInfo? page = null, Object? stat = null) => new()
    {
        Code = 0,
        Message = "操作成功",
        Data = data,
        Pagination = page,
        Stat = stat,
    };

    /// <summary>创建分页列表响应</summary>
    /// <param name="data">列表数据</param>
    /// <param name="page">分页信息</param>
    /// <param name="stat">统计信息</param>
    /// <returns>API 响应</returns>
    public static ApiResponse Page(Object data, PageInfo page, Object? stat = null) => new()
    {
        Code = 0,
        Message = "查询成功",
        Data = data,
        Pagination = page,
        Stat = stat,
    };

    /// <summary>创建错误响应</summary>
    /// <param name="code">错误码</param>
    /// <param name="message">错误消息</param>
    /// <returns>API 响应</returns>
    public static ApiResponse Error(Int32 code, String message) => new()
    {
        Code = code,
        Message = message,
    };

    /// <summary>创建参数错误响应</summary>
    /// <param name="message">错误消息</param>
    /// <returns>API 响应</returns>
    public static ApiResponse BadRequest(String message) => new()
    {
        Code = 400,
        Message = message,
    };
}

/// <summary>分页信息。遵循 Cube WebAPI 接口规范</summary>
public class PageInfo
{
    /// <summary>页码，从 1 开始</summary>
    [JsonPropertyName("pageIndex")]
    public Int32 PageIndex { get; set; }

    /// <summary>每页大小</summary>
    [JsonPropertyName("pageSize")]
    public Int32 PageSize { get; set; }

    /// <summary>总记录数</summary>
    [JsonPropertyName("totalCount")]
    public Int64 TotalCount { get; set; }

    /// <summary>总页数</summary>
    [JsonPropertyName("pageCount")]
    public Int32 PageCount => (Int32)Math.Ceiling((Double)TotalCount / PageSize);

    /// <summary>排序字段</summary>
    [JsonPropertyName("sort")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public String? Sort { get; set; }

    /// <summary>是否降序</summary>
    [JsonPropertyName("desc")]
    public Boolean Desc { get; set; }

    /// <summary>从 Pager 创建 PageInfo</summary>
    /// <param name="pager">魔方分页器</param>
    /// <returns>分页信息</returns>
    public static PageInfo FromPager(Pager pager) => new()
    {
        PageIndex = pager.PageIndex,
        PageSize = pager.PageSize,
        TotalCount = pager.TotalCount,
        Sort = pager.Sort,
        Desc = pager.Desc,
    };
}

/// <summary>控制器扩展方法。方便返回统一格式的 API 响应</summary>
public static class ApiResponseExtensions
{
    /// <summary>返回成功响应</summary>
    /// <param name="controller">控制器</param>
    /// <param name="data">返回数据</param>
    /// <returns>JSON 结果</returns>
    public static JsonResult OkData(this ControllerBase controller, Object? data = null)
        => new JsonResult(ApiResponse.Success(data));

    /// <summary>返回分页列表响应</summary>
    /// <param name="controller">控制器</param>
    /// <param name="data">列表数据</param>
    /// <param name="pager">魔方分页器</param>
    /// <param name="stat">统计信息</param>
    /// <returns>JSON 结果</returns>
    public static JsonResult OkPage(this ControllerBase controller, Object data, Pager pager, Object? stat = null)
        => new JsonResult(ApiResponse.Page(data, PageInfo.FromPager(pager), stat));

    /// <summary>返回错误响应</summary>
    /// <param name="controller">控制器</param>
    /// <param name="code">错误码</param>
    /// <param name="message">错误消息</param>
    /// <returns>JSON 结果</returns>
    public static JsonResult Error(this ControllerBase controller, Int32 code, String message)
        => new JsonResult(ApiResponse.Error(code, message));

    /// <summary>返回参数错误响应</summary>
    /// <param name="controller">控制器</param>
    /// <param name="message">错误消息</param>
    /// <returns>JSON 结果</returns>
    public static JsonResult BadRequest(this ControllerBase controller, String message)
        => new JsonResult(ApiResponse.BadRequest(message));
}
