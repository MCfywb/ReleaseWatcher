using ReleaseWatcher.Application.Models;

namespace ReleaseWatcher.Application.Abstractions;

/// <summary>
/// 检测列表的读取入口。Phase 1 由内存假数据实现，Phase 2 换成 SQLite 实现，
/// 替换点只在 App.xaml.cs 的 DI 注册（不得在 View/ViewModel 内直接构造实现）。
/// </summary>
public interface IWatchListSource
{
    IReadOnlyList<RepositorySummary> GetRepositories();

    IReadOnlyList<ReleaseSummary> GetReleases(Guid repositoryId);

    ReleaseDetail? GetDetail(Guid releaseId);

    /// <summary>跨仓库的最近发布，供概览使用。</summary>
    IReadOnlyList<RecentRelease> GetRecentReleases(int count);

    /// <summary>概览页计数。</summary>
    OverviewStats GetStats();
}

public sealed record RecentRelease(
    Guid ReleaseId,
    string Owner,
    string Name,
    string Tag,
    string PublishedText,
    bool IsNew);
