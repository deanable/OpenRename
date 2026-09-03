using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using OpenRename.App.Views;
using Xunit;

namespace OpenRename.Core.Tests;

public class MenuBarTests
{
    [Fact]
    public void MainWindow_ShouldContain_MenuBar()
    {
        // Initialize Avalonia Application (required for loading XAML)
        var app = AppBuilder.Configure<OpenRename.App.App>()
            .UsePlatformDetect()
            .LogToTrace()
            .SetupWithoutStarting();

        // Load MainWindow
        var window = new MainWindow();
        window.ApplyTemplate();
        window.Measure(Size.Infinity);
        window.Arrange(new Rect(window.DesiredSize));

        // Find MenuBar in visual tree
        var menuBar = window.GetVisualDescendants()
            .OfType<MenuBar>()
            .FirstOrDefault();

        Assert.NotNull(menuBar);
    }
}
