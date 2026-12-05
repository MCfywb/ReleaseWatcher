using System.Windows;
using Microsoft.Extensions.Logging;

namespace ReleaseWatcher.App.Themes;

/// <summary>
/// 在浅色与深色画刷字典之间切换。
/// 控件必须用 DynamicResource 引用画刷，切换才会即时生效。
/// WPF 不支持 ThemeDictionaries，因此采用双字典替换方案。
/// </summary>
public sealed class ThemeManager(ILogger<ThemeManager> logger)
{
    private const string LightSource = "Themes/Theme.Light.xaml";
    private const string DarkSource = "Themes/Theme.Dark.xaml";

    /// <summary>
    /// theme 取值：Light / Dark / System。
    /// System 暂按浅色处理，系统主题探测在 Phase 1 接入。
    /// </summary>
    public void Apply(string theme)
    {
        var useDark = string.Equals(theme, "Dark", StringComparison.OrdinalIgnoreCase);

        if (!useDark && !string.Equals(theme, "Light", StringComparison.OrdinalIgnoreCase))
        {
            logger.LogInformation("外观设置为 {Theme}，系统主题跟随尚未实现，本次使用浅色。", theme);
        }

        Swap(useDark ? DarkSource : LightSource);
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
