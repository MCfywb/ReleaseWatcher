using ReleaseWatcher.Application.Abstractions;
using ReleaseWatcher.Infrastructure.Windows;

namespace ReleaseWatcher.Infrastructure.Paths;

/// <summary>
/// 路径布局实现。
/// Portable 判定：程序目录下存在 <see cref="PortableMarkerFileName"/> 标记文件。
/// 该判据源文档未定义，属本项目自定，见 docs/context/DECISIONS.md。
/// </summary>
public sealed class AppPathProvider : IAppPaths
{
    public const string PortableMarkerFileName = "ReleaseWatcher.portable";

    private const string AppName = "ReleaseWatcher";

    public AppPathProvider(string appDirectory)
    {
        AppDirectory = appDirectory;
        IsPortable = File.Exists(Path.Combine(appDirectory, PortableMarkerFileName));

        DataDirectory = IsPortable
            ? appDirectory
            : Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                AppName);

        ConfigFile = Path.Combine(DataDirectory, "config.json");
        DatabaseFile = Path.Combine(DataDirectory, "app.db");
        LogDirectory = Path.Combine(DataDirectory, "logs");
        CacheDirectory = Path.Combine(DataDirectory, "cache");
        RuntimeDirectory = Path.Combine(DataDirectory, "runtime");
        LanguageDirectory = Path.Combine(appDirectory, "Languages");
        DownloadDirectory = KnownFolders.GetDownloadsPath();
    }

    public string AppDirectory { get; }

    public string DataDirectory { get; }

    public string ConfigFile { get; }

    public string DatabaseFile { get; }

    public string LogDirectory { get; }

    public string CacheDirectory { get; }

    public string RuntimeDirectory { get; }

    public string LanguageDirectory { get; }

    public string DownloadDirectory { get; }

    public bool IsPortable { get; }

    /// <summary>
    /// 创建运行期需要的可写目录。失败时抛出可读异常，不做静默回退。
    /// </summary>
    public void EnsureDirectories()
    {
        CreateWritable(DataDirectory);
        CreateWritable(LogDirectory);
        CreateWritable(CacheDirectory);
        CreateWritable(RuntimeDirectory);
    }

    private static void CreateWritable(string directory)
    {
        try
        {
            Directory.CreateDirectory(directory);
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            throw new InvalidOperationException(
                $"无法创建数据目录：{directory}。" +
                $"请确认该位置可写；若为 Portable 版本，请将其移到可写目录，或删除 {PortableMarkerFileName} 改为安装版数据路径。",
                ex);
        }
    }
}
