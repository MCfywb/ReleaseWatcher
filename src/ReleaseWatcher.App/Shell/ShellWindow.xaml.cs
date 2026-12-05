using System.Windows;
using ReleaseWatcher.App.ViewModels;

namespace ReleaseWatcher.App.Shell;

/// <summary>
/// 应用外壳：侧栏 + 内容区。数据上下文由组合根注入。
/// </summary>
public partial class ShellWindow : Window
{
    public ShellWindow(ShellViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
