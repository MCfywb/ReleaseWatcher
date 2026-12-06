using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using ReleaseWatcher.App.ViewModels;

namespace ReleaseWatcher.App.Shell;

/// <summary>
/// 应用外壳：自绘标题栏 + 侧栏 + 内容区。数据上下文由组合根注入。
/// 圆角交给 DWM（平台基线 Windows 11 24H2，必然支持）。
/// </summary>
public partial class ShellWindow : Window
{
    private const int DwmWindowCornerPreference = 33;
    private const int DwmWindowCornerRound = 2;

    public ShellWindow(ShellViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);

        var handle = new WindowInteropHelper(this).Handle;
        var preference = DwmWindowCornerRound;

        // 失败时保持直角，不影响其余功能。
        _ = DwmSetWindowAttribute(handle, DwmWindowCornerPreference, ref preference, sizeof(int));
    }

    private void OnMinimizeClick(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void OnMaximizeRestoreClick(object sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}
