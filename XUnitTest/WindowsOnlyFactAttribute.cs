using Xunit;

namespace XUnitTest;

/// <summary>仅在 Windows 平台执行的测试特性。非 Windows 平台自动跳过（真正 Skip 而非假通过），
/// 避免 Linux/CI 上因平台差异（P/Invoke、netsh、route.exe 等）误报失败。</summary>
public sealed class WindowsOnlyFactAttribute : FactAttribute
{
    /// <summary>构造。非 Windows 平台设置 Skip 原因，使测试被标记为跳过</summary>
    public WindowsOnlyFactAttribute()
    {
        if (!OperatingSystem.IsWindows())
            Skip = "仅在 Windows 平台运行（当前非 Windows，自动跳过）";
    }
}
