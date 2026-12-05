using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ReleaseWatcher.App.Shell;
using ReleaseWatcher.App.Themes;
using ReleaseWatcher.Application.Abstractions;
using ReleaseWatcher.Infrastructure.Configuration;
using ReleaseWatcher.Infrastructure.Paths;

namespace ReleaseWatcher.App;

/// <summary>
/// 组合根：建 Host、注册服务、解析外壳窗口。
/// 具体实现只在注册处出现一次，View/ViewModel 一律构造注入。
/// 基类必须写全限定名：命名空间成员 ReleaseWatcher.Application 优先于任何 using 别名。
/// </summary>
public partial class App : System.Windows.Application
{
    private IHost? _host;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var paths = new AppPathProvider(AppContext.BaseDirectory);
        paths.EnsureDirectories();

        var builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddJsonFile(paths.ConfigFile, optional: true, reloadOnChange: true);

        builder.Services.AddSingleton<IAppPaths>(paths);
        builder.Services.AddSingleton<IConfigStore, JsonConfigStore>();
        builder.Services.AddSingleton<ThemeManager>();
        builder.Services.AddSingleton<ShellWindow>();

        _host = builder.Build();

        var config = _host.Services.GetRequiredService<IConfigStore>().Load();
        _host.Services.GetRequiredService<ThemeManager>().Apply(config.Appearance.Theme);

        var logger = _host.Services.GetRequiredService<ILoggerFactory>().CreateLogger<App>();
        logger.LogInformation(
            "启动完成 IsPortable={IsPortable} DataDirectory={DataDirectory} DownloadDirectory={DownloadDirectory}",
            paths.IsPortable,
            paths.DataDirectory,
            paths.DownloadDirectory);

        MainWindow = _host.Services.GetRequiredService<ShellWindow>();
        MainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();
        base.OnExit(e);
    }
}
