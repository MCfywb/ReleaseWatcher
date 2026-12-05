using System.Runtime.InteropServices;

namespace ReleaseWatcher.Infrastructure.Windows;

/// <summary>
/// 通过 SHGetKnownFolderPath 获取 Windows Known Folder，避免硬编码用户目录。
/// </summary>
internal static class KnownFolders
{
    private static readonly Guid FolderIdDownloads = new("374DE290-123F-4565-9164-39C4925E467B");

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHGetKnownFolderPath(
        ref Guid rfid,
        uint dwFlags,
        IntPtr hToken,
        out IntPtr ppszPath);

    public static string GetDownloadsPath()
    {
        var folderId = FolderIdDownloads;
        var hr = SHGetKnownFolderPath(ref folderId, 0, IntPtr.Zero, out var buffer);

        if (hr != 0 || buffer == IntPtr.Zero)
        {
            throw new InvalidOperationException(
                $"无法获取 Windows Downloads 目录（SHGetKnownFolderPath 返回 0x{hr:X8}）。");
        }

        try
        {
            return Marshal.PtrToStringUni(buffer)
                ?? throw new InvalidOperationException("Windows Downloads 目录路径为空。");
        }
        finally
        {
            Marshal.FreeCoTaskMem(buffer);
        }
    }
}
