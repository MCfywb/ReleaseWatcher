using CommunityToolkit.Mvvm.ComponentModel;

namespace ReleaseWatcher.App.ViewModels;

/// <summary>
/// 一级页面基类。侧栏只依赖 Title 与 Glyph，不依赖具体页面实现。
/// </summary>
public abstract class PageViewModel : ObservableObject
{
    public abstract string Title { get; }

    public abstract string Glyph { get; }
}
