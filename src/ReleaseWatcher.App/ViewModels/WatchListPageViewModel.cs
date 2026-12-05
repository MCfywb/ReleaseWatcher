using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ReleaseWatcher.Application.Abstractions;
using ReleaseWatcher.Application.Models;

namespace ReleaseWatcher.App.ViewModels;

/// <summary>
/// 检测列表：仓库 → Release → 详情 三栏。选中单一来源，选中变化即重算下一栏。
/// </summary>
public sealed partial class WatchListPageViewModel : PageViewModel
{
    private readonly IWatchListSource _source;

    [ObservableProperty]
    private RepositorySummary? _selectedRepository;

    [ObservableProperty]
    private ReleaseSummary? _selectedRelease;

    [ObservableProperty]
    private ReleaseDetail? _detail;

    public WatchListPageViewModel(IWatchListSource source)
    {
        _source = source;
        Repositories = new ObservableCollection<RepositorySummary>(source.GetRepositories());
        SelectedRepository = Repositories.FirstOrDefault();
    }

    public override string Title => "检测列表";

    public override string Glyph => "\uE8FD";

    public ObservableCollection<RepositorySummary> Repositories { get; }

    public ObservableCollection<ReleaseSummary> Releases { get; } = new();

    partial void OnSelectedRepositoryChanged(RepositorySummary? value)
    {
        Releases.Clear();

        if (value is null)
        {
            SelectedRelease = null;
            return;
        }

        foreach (var release in _source.GetReleases(value.Id))
        {
            Releases.Add(release);
        }

        SelectedRelease = Releases.FirstOrDefault();
    }

    partial void OnSelectedReleaseChanged(ReleaseSummary? value) =>
        Detail = value is null ? null : _source.GetDetail(value.Id);
}
