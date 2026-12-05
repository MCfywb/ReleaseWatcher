namespace ReleaseWatcher.Application.Abstractions;

/// <summary>
/// 应用的物理路径布局。所有组件必须从这里取路径，不得自行拼接。
/// 布局规则见 docs/context/MAP.md 第三节。
/// </summary>
public interface IAppPaths
{
    /// <summary>程序所在目录（EXE 目录）。</summary>
    string AppDirectory { get; }

    /// <summary>用户数据根目录。安装版为 %LocalAppData%\ReleaseWatcher，Portable 为程序目录。</summary>
    string DataDirectory { get; }

    /// <summary>配置文件完整路径。</summary>
    string ConfigFile { get; }

    /// <summary>SQLite 数据库完整路径。</summary>
    string DatabaseFile { get; }

    string LogDirectory { get; }

    string CacheDirectory { get; }

    /// <summary>运行时资源目录（Managed aria2 落在其下的 aria2\ 子目录）。</summary>
    string RuntimeDirectory { get; }

    /// <summary>语言文件目录，位于程序目录，只读。</summary>
    string LanguageDirectory { get; }

    /// <summary>默认下载目录，取 Windows Downloads Known Folder。</summary>
    string DownloadDirectory { get; }

    /// <summary>是否以 Portable 形态运行。</summary>
    bool IsPortable { get; }
}
