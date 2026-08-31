using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace OpenRename.App.Views;

public partial class MenuBar : UserControl
{
    public MenuBar()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}