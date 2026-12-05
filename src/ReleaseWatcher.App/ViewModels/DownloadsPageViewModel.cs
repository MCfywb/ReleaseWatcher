namespace ReleaseWatcher.App.ViewModels;

/// <summary>
/// 下载：只呈现进行中与已完成两类行，不暴露内部状态名。
/// </summary>
public sealed class DownloadsPageViewModel : PageViewModel
{
    public override string Title => "下载";

    public override string Glyph => "\uE896";

    public IReadOnlyList<DownloadRow> Rows { get; } =
    [
        new("VSCode v1.106.0", "VSCodeUserSetup-x64-1.106.0.exe", 0.76, "91.2 MB / 120 MB", "5.8 MB/s", false),
        new("7-Zip v25.01", "7z2501-x64.exe", 1, "12.4 MB", null, true),
    ];
}

public sealed record DownloadRow(
    string Title,
    string AssetName,
    double Progress,
    string ProgressText,
    string? SpeedText,
    bool IsCompleted);
