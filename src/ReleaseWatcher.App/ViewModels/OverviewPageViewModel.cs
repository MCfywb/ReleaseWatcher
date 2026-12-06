using ReleaseWatcher.Application.Abstractions;
using ReleaseWatcher.Application.Models;

namespace ReleaseWatcher.App.ViewModels;

/// <summary>
/// 概览：三项计数 + 跨仓库的最近发布。计数只呈现数字与名词，不用卡片与图标。
/// </summary>
public sealed class OverviewPageViewModel(IWatchListSource source) : PageViewModel
{
    public override string Title => "概览";

    public override string Glyph => "\uE80F";

    public OverviewStats Stats { get; } = source.GetStats();

    public IReadOnlyList<RecentRelease> Recent { get; } = source.GetRecentReleases(20);
}
