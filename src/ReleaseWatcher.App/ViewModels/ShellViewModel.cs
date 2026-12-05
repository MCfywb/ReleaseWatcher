using CommunityToolkit.Mvvm.ComponentModel;

namespace ReleaseWatcher.App.ViewModels;

/// <summary>
/// 外壳状态：当前页面。侧栏与内容区共享这一个状态。
/// </summary>
public sealed partial class ShellViewModel : ObservableObject
{
    [ObservableProperty]
    private PageViewModel _currentPage = null!;

    public ShellViewModel(
        OverviewPageViewModel overview,
        WatchListPageViewModel watchList,
        DownloadsPageViewModel downloads,
        SettingsPageViewModel settings)
    {
        Pages = [overview, watchList, downloads, settings];
        CurrentPage = overview;
    }

    public IReadOnlyList<PageViewModel> Pages { get; }
}
