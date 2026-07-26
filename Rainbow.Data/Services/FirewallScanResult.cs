using System;

namespace Rainbow.Services;

/// <summary>防火墙扫描结果。描述一次系统→DB 扫描操作的结果</summary>
public class FirewallScanResult
{
    /// <summary>扫描是否成功</summary>
    public Boolean Success { get; set; }

    /// <summary>扫描时间（UTC）</summary>
    public DateTime ScanTime { get; set; }

    /// <summary>从系统发现的规则总数</summary>
    public Int32 TotalFound { get; set; }

    /// <summary>新增入库的规则数</summary>
    public Int32 Inserted { get; set; }

    /// <summary>更新（覆盖）的规则数</summary>
    public Int32 Updated { get; set; }

    /// <summary>入库后数据库中的规则总数</summary>
    public Int32 DbTotal { get; set; }

    /// <summary>错误消息（Success=false 时填充）</summary>
    public String? ErrorMessage { get; set; }

    /// <summary>友好的结果描述</summary>
    public String? Summary { get; set; }

    /// <summary>创建一个成功的扫描结果</summary>
    /// <param name="totalFound">系统发现数</param>
    /// <param name="inserted">新增数</param>
    /// <param name="updated">更新数</param>
    /// <param name="dbTotal">数据库总数</param>
    /// <returns>扫描结果</returns>
    public static FirewallScanResult Ok(Int32 totalFound, Int32 inserted, Int32 updated, Int32 dbTotal)
    {
        var result = new FirewallScanResult
        {
            Success = true,
            ScanTime = DateTime.UtcNow,
            TotalFound = totalFound,
            Inserted = inserted,
            Updated = updated,
            DbTotal = dbTotal,
        };
        result.Summary = $"发现 {totalFound} 条规则，新增 {inserted} 条，更新 {updated} 条，共 {dbTotal} 条";
        return result;
    }

    /// <summary>创建一个失败的扫描结果</summary>
    /// <param name="error">错误消息</param>
    /// <returns>扫描结果</returns>
    public static FirewallScanResult Fail(String error)
    {
        return new FirewallScanResult
        {
            Success = false,
            ScanTime = DateTime.UtcNow,
            ErrorMessage = error,
            Summary = $"扫描失败：{error}",
        };
    }
}
