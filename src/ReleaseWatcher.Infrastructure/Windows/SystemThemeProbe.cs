using Microsoft.Win32;
using ReleaseWatcher.Application.Abstractions;

namespace ReleaseWatcher.Infrastructure.Windows;

/// <summary>
/// 读取 HKCU 个性化设置判断系统深浅色。
/// AppsUseLightTheme = 0 表示深色；键或值缺失时按浅色处理。
/// </summary>
public sealed class SystemThemeProbe : ISystemTheme
{
    private const string PersonalizeKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
    private const string ValueName = "AppsUseLightTheme";

    public bool IsDarkModeEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(PersonalizeKeyPath);

        return key?.GetValue(ValueName) is int appsUseLightTheme && appsUseLightTheme == 0;
    }
}
