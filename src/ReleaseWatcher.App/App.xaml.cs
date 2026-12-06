using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ReleaseWatcher.App.Data;
using ReleaseWatcher.App.Shell;
using ReleaseWatcher.App.Themes;
using ReleaseWatcher.App.ViewModels;
using ReleaseWatcher.Application.Abstractions;
using ReleaseWatcher.Infrastructure.Configuration;
using ReleaseWatcher.Infrastructure.Paths;
using ReleaseWatcher.Infrastructure.Windows;

namespace ReleaseWatcher.App;

/// <summary>
/// 组合根：建 Host、注册服务、解析外壳窗口。
/// 具体实现的替换点只在这里出现（如 IWatchListSource）。
/// 基类必须写全限定名：命名空间成员 ReleaseWatcher.Application 优先于任何 using 别名。
/// </summary>
public partial class App : System.Windows.Application
{
    private IHost? _host;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 平台守卫必须最先执行：低于 Windows 11 24H2 时不做任何初始化。
        if (!PlatformRequirements.IsSupported())
        {
            MessageBox.Show(
                PlatformRequirements.RequirementText,
                "ReleaseWatcher",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        var paths = new AppPathProvider(AppContext.BaseDirectory);
        paths.EnsureDirectories();

        var builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddJsonFile(paths.ConfigFile, optional: true, reloadOnChange: true);

        builder.Services.AddSingleton<IAppPaths>(paths);
        builder.Services.AddSingleton<IConfigStore, JsonConfigStore>();
        builder.Services.AddSingleton<ISystemTheme, SystemThemeProbe>();
        builder.Services.AddSingleton<ThemeManager>();

        // Phase 1：内存假数据。Phase 2 换 SQLite 实现，只改这一行。
        builder.Services.AddSingleton<IWatchListSource, InMemoryWatchListSource>();

        builder.Services.AddSingleton<OverviewPageViewModel>();
        builder.Services.AddSingleton<WatchListPageViewModel>();
        builder.Services.AddSingleton<DownloadsPageViewModel>();
        builder.Services.AddSingleton<SettingsPageViewModel>();
        builder.Services.AddSingleton<ShellViewModel>();
        builder.Services.AddSingleton<ShellWindow>();

        _host = builder.Build();

        var config = _host.Services.GetRequiredService<IConfigStore>().Load();
        _host.Services.GetRequiredService<ThemeManager>().Apply(config.Appearance.Theme);

        var logger = _host.Services.GetRequiredService<ILoggerFactory>().CreateLogger<App>();
        logger.LogInformation(
            "平台基线 需要>={Minimum} 当前={Current} 满足={Supported}",
            PlatformRequirements.MinimumVersionText,
            PlatformRequirements.CurrentVersion,
            PlatformRequirements.IsSupported());
        logger.LogInformation(
            "启动完成 IsPortable={IsPortable} DataDirectory={DataDirectory} DownloadDirectory={DownloadDirectory}",
            paths.IsPortable,
            paths.DataDirectory,
            paths.DownloadDirectory);

        LogFontResolution(logger);

        MainWindow = _host.Services.GetRequiredService<ShellWindow>();
        MainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();
        base.OnExit(e);
    }

    /// <summary>
    /// 记录实际使用的字体文件地址。内嵌字体若未加载，WPF 会静默回退，
    /// 这里用 GlyphTypeface.FontUri 作为唯一可信证据。
    /// </summary>
    private static void LogFontResolution(ILogger logger)
    {
        if (Current.Resources["Font.Family"] is not System.Windows.Media.FontFamily family)
        {
            logger.LogWarning("Font.Family 资源不是 FontFamily，界面将使用默认字体。");
            return;
        }

        foreach (var typeface in family.GetTypefaces())
        {
            if (typeface.TryGetGlyphTypeface(out var glyphTypeface))
            {
                logger.LogInformation("字体解析 {Family} -> {FontUri}", family.Source, glyphTypeface.FontUri);
                return;
            }
        }

        logger.LogWarning("字体 {Family} 未能解析 GlyphTypeface，可能已回退到系统字体。", family.Source);
    }
}
