namespace ReleaseWatcher.Application.Abstractions;

/// <summary>
/// 系统外观偏好。用于"跟随系统"主题。
/// </summary>
public interface ISystemTheme
{
    /// <summary>系统应用主题是否为深色。</summary>
    bool IsDarkModeEnabled();
}
