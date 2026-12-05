using ReleaseWatcher.Application.Abstractions;

namespace ReleaseWatcher.App.ViewModels;

/// <summary>
/// 概览：跨仓库的最近发布。不显示统计卡，新版本以圆点标记。
/// </summary>
public sealed class OverviewPageViewModel(IWatchListSource source) : PageViewModel
{
    public override string Title => "概览";

    public override string Glyph => "\uE80F";

    public IReadOnlyList<RecentRelease> Recent { get; } = source.GetRecentReleases(20);
}
