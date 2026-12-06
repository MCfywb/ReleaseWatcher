using ReleaseWatcher.Application.Abstractions;
using ReleaseWatcher.Application.Models;

namespace ReleaseWatcher.App.Data;

/// <summary>
/// Phase 1 的假数据源。Phase 2 接 SQLite 后整体替换，且只改 DI 注册。
/// </summary>
public sealed class InMemoryWatchListSource : IWatchListSource
{
    private static readonly Guid Vscode = Guid.Parse("6f1f3c1e-0001-4b1a-9a01-000000000001");
    private static readonly Guid SevenZip = Guid.Parse("6f1f3c1e-0002-4b1a-9a01-000000000002");
    private static readonly Guid Aria2 = Guid.Parse("6f1f3c1e-0003-4b1a-9a01-000000000003");
    private static readonly Guid PowerToys = Guid.Parse("6f1f3c1e-0004-4b1a-9a01-000000000004");
    private static readonly Guid GitForWindows = Guid.Parse("6f1f3c1e-0005-4b1a-9a01-000000000005");
    private static readonly Guid Neovim = Guid.Parse("6f1f3c1e-0006-4b1a-9a01-000000000006");

    private static readonly Guid VscodeRelease = Guid.Parse("9a2b7d10-0001-4c3d-8e01-000000000001");
    private static readonly Guid VscodePrevRelease = Guid.Parse("9a2b7d10-0001-4c3d-8e01-000000000002");
    private static readonly Guid SevenZipRelease = Guid.Parse("9a2b7d10-0002-4c3d-8e01-000000000003");
    private static readonly Guid Aria2Release = Guid.Parse("9a2b7d10-0003-4c3d-8e01-000000000004");
    private static readonly Guid PowerToysRelease = Guid.Parse("9a2b7d10-0004-4c3d-8e01-000000000005");
    private static readonly Guid GitRelease = Guid.Parse("9a2b7d10-0005-4c3d-8e01-000000000006");
    private static readonly Guid NeovimRelease = Guid.Parse("9a2b7d10-0006-4c3d-8e01-000000000007");

    private readonly IReadOnlyList<RepositorySummary> _repositories;
    private readonly Dictionary<Guid, IReadOnlyList<ReleaseSummary>> _releases;
    private readonly Dictionary<Guid, ReleaseDetail> _details;
    private readonly IReadOnlyList<RecentRelease> _recent;

    public InMemoryWatchListSource()
    {
        _repositories =
        [
            new(Vscode, "Microsoft", "vscode", "v1.106.0", RepositoryState.NewRelease, 1, "2 小时前"),
            new(SevenZip, "ip7z", "7zip", "v25.01", RepositoryState.UpToDate, 0, "3 小时前"),
            new(Aria2, "aria2", "aria2", "v1.37.0", RepositoryState.NewRelease, 1, "昨天"),
            new(PowerToys, "microsoft", "PowerToys", "v0.95.0", RepositoryState.Checking, 0, "正在检查"),
            new(GitForWindows, "git-for-windows", "git", "v2.47.1", RepositoryState.Error, 0, "检查失败"),
            new(Neovim, "neovim", "neovim", "v0.10.2", RepositoryState.UpToDate, 0, "前天"),
        ];

        _releases = new Dictionary<Guid, IReadOnlyList<ReleaseSummary>>
        {
            [Vscode] =
            [
                new(VscodeRelease, "v1.106.0", true, "2 小时前"),
                new(VscodePrevRelease, "v1.105.2", false, "3 周前"),
            ],
            [SevenZip] = [new(SevenZipRelease, "v25.01", false, "昨天")],
            [Aria2] = [new(Aria2Release, "v1.37.0", true, "昨天")],
            [PowerToys] = [new(PowerToysRelease, "v0.95.0", false, "3 天前")],
            [GitForWindows] = [new(GitRelease, "v2.47.1", false, "5 天前")],
            [Neovim] = [new(NeovimRelease, "v0.10.2", false, "1 周前")],
        };

        _details = new Dictionary<Guid, ReleaseDetail>
        {
            [VscodeRelease] = new(
                VscodeRelease,
                "v1.106.0",
                "Microsoft",
                "vscode",
                "2 小时前",
                "更新了设置同步的冲突处理。\n修复终端在 Windows 上偶发的输入延迟。\n改进了调试器的变量视图性能。",
                [
                    new("VSCodeUserSetup-x64-1.106.0.exe", "120 MB", true),
                    new("VSCode-x64-1.106.0.zip", "128 MB", false),
                    new("VSCode-arm64-1.106.0.exe", "118 MB", false),
                ],
                4),
            [VscodePrevRelease] = new(
                VscodePrevRelease,
                "v1.105.2",
                "Microsoft",
                "vscode",
                "3 周前",
                "修复扩展宿主崩溃。",
                [
                    new("VSCodeUserSetup-x64-1.105.2.exe", "119 MB", true),
                    new("VSCode-x64-1.105.2.zip", "127 MB", false),
                ],
                3),
            [SevenZipRelease] = new(
                SevenZipRelease,
                "v25.01",
                "ip7z",
                "7zip",
                "昨天",
                "支持新的压缩格式变体。\n修复解压大文件时的内存占用。",
                [
                    new("7z2501-x64.exe", "12.4 MB", true),
                    new("7z2501.exe", "1.6 MB", false),
                ],
                2),
            [Aria2Release] = new(
                Aria2Release,
                "v1.37.0",
                "aria2",
                "aria2",
                "昨天",
                "修复 RPC 会话超时后的重连。",
                [
                    new("aria2-1.37.0-win-64bit.zip", "5.8 MB", true),
                    new("aria2-1.37.0-win-32bit.zip", "5.4 MB", false),
                ],
                3),
            [PowerToysRelease] = new(
                PowerToysRelease,
                "v0.95.0",
                "microsoft",
                "PowerToys",
                "3 天前",
                "新增快捷键冲突检测。",
                [
                    new("PowerToysUserSetup-0.95.0-x64.exe", "268 MB", true),
                    new("PowerToysSetup-0.95.0-x64.exe", "271 MB", false),
                ],
                5),
            [GitRelease] = new(
                GitRelease,
                "v2.47.1",
                "git-for-windows",
                "git",
                "5 天前",
                "更新 OpenSSL 到 3.3。",
                [
                    new("Git-2.47.1-64-bit.exe", "62 MB", true),
                    new("PortableGit-2.47.1-64-bit.7z.exe", "58 MB", false),
                ],
                6),
            [NeovimRelease] = new(
                NeovimRelease,
                "v0.10.2",
                "neovim",
                "neovim",
                "1 周前",
                "修复 Windows 下的路径处理。",
                [
                    new("nvim-win64.zip", "11 MB", true),
                    new("nvim-win64.msi", "12 MB", false),
                ],
                4),
        };

        _recent =
        [
            new(VscodeRelease, "Microsoft", "vscode", "v1.106.0", "2 小时前", true),
            new(Aria2Release, "aria2", "aria2", "v1.37.0", "昨天", true),
            new(SevenZipRelease, "ip7z", "7zip", "v25.01", "昨天", false),
            new(PowerToysRelease, "microsoft", "PowerToys", "v0.95.0", "3 天前", false),
            new(GitRelease, "git-for-windows", "git", "v2.47.1", "5 天前", false),
        ];
    }

    public IReadOnlyList<RepositorySummary> GetRepositories() => _repositories;

    public IReadOnlyList<ReleaseSummary> GetReleases(Guid repositoryId) =>
        _releases.TryGetValue(repositoryId, out var releases) ? releases : [];

    public ReleaseDetail? GetDetail(Guid releaseId) =>
        _details.TryGetValue(releaseId, out var detail) ? detail : null;

    public IReadOnlyList<RecentRelease> GetRecentReleases(int count) =>
        _recent.Take(count).ToList();

    public OverviewStats GetStats() =>
        new(
            Repositories: _repositories.Count,
            NewReleases: _repositories.Count(r => r.State == RepositoryState.NewRelease),
            ActiveDownloads: 1);
}
