namespace ReleaseWatcher.Application.Configuration;

/// <summary>
/// config.json 的结构。字段与 docs/context/source/development-plan-ui.md 第三十九节一致。
/// </summary>
public sealed class AppConfig
{
    public AppearanceConfig Appearance { get; set; } = new();

    public LanguageConfig Language { get; set; } = new();

    public MonitoringConfig Monitoring { get; set; } = new();

    public DownloadConfig Download { get; set; } = new();

    public Aria2Config Aria2 { get; set; } = new();

    public NetworkConfig Network { get; set; } = new();
}

public sealed class AppearanceConfig
{
    /// <summary>System / Light / Dark。</summary>
    public string Theme { get; set; } = "System";
}

public sealed class LanguageConfig
{
    /// <summary>跟随系统时为 System，否则为具体 culture，如 zh-CN。</summary>
    public string Culture { get; set; } = "System";
}

public sealed class MonitoringConfig
{
    public int DefaultIntervalMinutes { get; set; } = 30;

    public int MaxConcurrency { get; set; } = 4;
}

public sealed class DownloadConfig
{
    /// <summary>用户指定的下载目录；为空表示使用 IAppPaths.DownloadDirectory。</summary>
    public string? Directory { get; set; }
}

public sealed class Aria2Config
{
    /// <summary>true 表示 Managed（程序代下），false 表示 External（用户指定路径）。</summary>
    public bool Managed { get; set; } = true;

    public string? ExecutablePath { get; set; }
}

public sealed class NetworkConfig
{
    public bool UseSystemProxy { get; set; } = true;

    /// <summary>独立于 <see cref="UseSystemProxy"/>，两者不得合并。</summary>
    public bool ApplyProxyToAria2 { get; set; } = true;
}
