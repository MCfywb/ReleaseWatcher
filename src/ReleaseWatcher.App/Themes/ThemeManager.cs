using System.Windows;
using Microsoft.Extensions.Logging;
using ReleaseWatcher.Application.Abstractions;

namespace ReleaseWatcher.App.Themes;

/// <summary>
/// 在浅色与深色画刷字典之间切换。
/// 控件必须用 DynamicResource 引用画刷，切换才会即时生效。
/// WPF 不支持 ThemeDictionaries，因此采用双字典替换方案。
/// </summary>
public sealed class ThemeManager(ISystemTheme systemTheme, ILogger<ThemeManager> logger)
{
    private const string LightSource = "Themes/Theme.Light.xaml";
    private const string DarkSource = "Themes/Theme.Dark.xaml";

    /// <summary>
    /// theme 取值：Light / Dark / System。未知值按 System 处理并记录。
    /// </summary>
    public void Apply(string theme)
    {
        bool useDark;

        if (string.Equals(theme, "Dark", StringComparison.OrdinalIgnoreCase))
        {
            useDark = true;
        }
        else if (string.Equals(theme, "Light", StringComparison.OrdinalIgnoreCase))
        {
            useDark = false;
        }
        else
        {
            if (!string.Equals(theme, "System", StringComparison.OrdinalIgnoreCase))
            {
                logger.LogWarning("未知外观设置 {Theme}，按跟随系统处理。", theme);
            }

            useDark = systemTheme.IsDarkModeEnabled();
        }

        Swap(useDark ? DarkSource : LightSource);
        logger.LogInformation("外观已应用：{Theme}（深色={UseDark}）。", theme, useDark);
    }

    private static void Swap(string source)
    {
        var dictionaries = System.Windows.Application.Current.Resources.MergedDictionaries;

        var existing = dictionaries.FirstOrDefault(d =>
            d.Source?.OriginalString.EndsWith("Theme.Light.xaml", StringComparison.OrdinalIgnoreCase) == true ||
            d.Source?.OriginalString.EndsWith("Theme.Dark.xaml", StringComparison.OrdinalIgnoreCase) == true);

        var next = new ResourceDictionary { Source = new Uri(source, UriKind.Relative) };

        if (existing is null)
        {
            dictionaries.Add(next);
            return;
        }

        dictionaries[dictionaries.IndexOf(existing)] = next;
    }
}
