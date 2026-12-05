using ReleaseWatcher.Application.Abstractions;

namespace ReleaseWatcher.App.ViewModels;

/// <summary>
/// 设置：静态布局，控件值在 Phase 1-d 接线。下载目录展示真实路径，不写死。
/// </summary>
public sealed class SettingsPageViewModel(IAppPaths paths) : PageViewModel
{
    public override string Title => "设置";

    public override string Glyph => "\uE713";

    public string DownloadDirectory => paths.DownloadDirectory;
}
