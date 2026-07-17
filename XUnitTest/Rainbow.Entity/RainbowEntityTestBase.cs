using XCode;
using XCode.DataAccessLayer;
using Xunit;

namespace XUnitTest.Rainbow.Entity;

/// <summary>实体测试基类。为每个测试类创建独立的临时 SQLite 数据库，测试结束后自动清理。</summary>
/// <remarks>
/// 使用方式：让测试类继承此类，所有实体操作将自动指向临时库，无需担心污染开发数据库。
///
/// 原理：
/// 1. 构造时创建临时 SQLite 文件
/// 2. 通过 DAL.AddConnStr 覆盖 "Rainbow" 连接串指向临时文件
/// 3. 首次实体查询时 XCode 自动建表（Migration.On 模式）
/// 4. Dispose 时删除临时文件并重置 DAL 实例
/// </remarks>
public abstract class RainbowEntityTestBase : IDisposable
{
    private readonly String _tempDb;

    /// <summary>临时数据库文件路径</summary>
    protected String TempDbPath => _tempDb;

    protected RainbowEntityTestBase()
    {
        // 创建临时 SQLite 文件（每个测试类独立）
        _tempDb = Path.GetTempFileName();

        // 覆盖 "Rainbow" 连接串指向临时文件，自动建表
        DAL.AddConnStr("Rainbow",
            $"Data Source={_tempDb};Provider=SQLite;Migration=On",
            null, "SQLite");
    }

    public void Dispose()
    {
        try
        {
            // 重置 DAL 实例（释放连接和表缓存）
            var dal = DAL.Create("Rainbow");
            dal.Reset();

            // 删除临时文件
            if (File.Exists(_tempDb))
                File.Delete(_tempDb);
        }
        catch
        {
            // 忽略清理错误
        }
    }
}
