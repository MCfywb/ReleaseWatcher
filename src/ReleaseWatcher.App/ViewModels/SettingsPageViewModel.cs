using CommunityToolkit.Mvvm.ComponentModel;
using ReleaseWatcher.App.Themes;
using ReleaseWatcher.Application.Abstractions;
using ReleaseWatcher.Application.Configuration;

namespace ReleaseWatcher.App.ViewModels;

/// <summary>
/// 设置：主题切换立即生效并写入 config.json；其余控件仍为静态。
/// </summary>
public sealed partial class SettingsPageViewModel : PageViewModel
{
    private readonly IConfigStore _configStore;
    private readonly ThemeManager _themeManager;
    private readonly AppConfig _config;

    [ObservableProperty]
    private bool _isSystemTheme;

    [ObservableProperty]
    private bool _isLightTheme;

    [ObservableProperty]
    private bool _isDarkTheme;

    public SettingsPageViewModel(IAppPaths paths, IConfigStore configStore, ThemeManager themeManager)
    {
        DownloadDirectory = paths.DownloadDirectory;

        _configStore = configStore;
        _themeManager = themeManager;
        _config = configStore.Load();

        // 直接写字段，避免初始化时触发保存
        var theme = _config.Appearance.Theme;
        _isLightTheme = IsTheme(theme, "Light");
        _isDarkTheme = IsTheme(theme, "Dark");
        _isSystemTheme = !_isLightTheme && !_isDarkTheme;
    }

    public override string Title => "设置";

    public override string Glyph => "\uE713";

    public string DownloadDirectory { get; }

    partial void OnIsSystemThemeChanged(bool value)
    {
        if (value)
        {
            ApplyTheme("System");
        }
    }

    partial void OnIsLightThemeChanged(bool value)
    {
        if (value)
        {
            ApplyTheme("Light");
        }
    }

    partial void OnIsDarkThemeChanged(bool value)
    {
        if (value)
        {
            ApplyTheme("Dark");
        }
    }

    private void ApplyTheme(string theme)
    {
        _themeManager.Apply(theme);
        _config.Appearance.Theme = theme;
        _configStore.Save(_config);
    }

    private static bool IsTheme(string current, string expected) =>
        string.Equals(current, expected, StringComparison.OrdinalIgnoreCase);
}
