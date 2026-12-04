using Microsoft.UI.Xaml;

namespace MovieHouse.App;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.SetIcon(null);
        AppWindow.Resize(new Windows.Graphics.SizeInt32(1280, 800));
    }
}
