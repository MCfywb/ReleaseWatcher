namespace ReleaseWatcher.App;

/// <summary>
/// 平台基线的运行时守卫：Windows 11 24H2（10.0.26100）及以上。
/// 构建期约束来自 Directory.Build.props；这里保证在低版本系统上给出可读失败，
/// 而不是启动一半后抛 API 缺失异常。
/// 决策见 docs/context/DECISIONS.md D-52。
/// </summary>
internal static class PlatformRequirements
{
    /// <summary>Windows 11 24H2 的 build 号。</summary>
    public const int MinimumBuild = 26100;

    public const string MinimumVersionText = "10.0.26100";

    /// <summary>唯一的用户可读失败信息（D-44：一行错误，无解释段）。</summary>
    public const string RequirementText = "需要 Windows 11 24H2（10.0.26100）或更高版本。";

    public static bool IsSupported() => OperatingSystem.IsWindowsVersionAtLeast(10, 0, MinimumBuild);

    public static Version CurrentVersion => Environment.OSVersion.Version;
}
