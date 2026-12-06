namespace ReleaseWatcher.Application.Models;

/// <summary>
/// 检测列表的行数据。Phase 1 由假数据源提供，Phase 2 起由 SQLite 查询填充。
/// 文案型字段（如时间显示）在 Phase 1 直接由数据源给出，避免提前实现格式化逻辑。
/// </summary>
public sealed record RepositorySummary(
    Guid Id,
    string Owner,
    string Name,
    string CurrentTag,
    RepositoryState State,
    int NewReleaseCount,
    string LastCheckedText);

public enum RepositoryState
{
    UpToDate,
    NewRelease,
    Checking,
    Error,
}

public sealed record ReleaseSummary(
    Guid Id,
    string Tag,
    bool IsNew,
    string PublishedText);

public sealed record AssetSummary(
    string Name,
    string SizeText,
    bool IsRecommended);

public sealed record ReleaseDetail(
    Guid Id,
    string Tag,
    string Owner,
    string Name,
    string PublishedText,
    string Notes,
    IReadOnlyList<AssetSummary> Assets,
    int HiddenAssetCount);

/// <summary>概览页的三项计数。只放数字，标签由界面固定为名词。</summary>
public sealed record OverviewStats(
    int Repositories,
    int NewReleases,
    int ActiveDownloads);
