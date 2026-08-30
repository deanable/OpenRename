using CommunityToolkit.Mvvm.Input;
using OpenRename.App.ViewModels;
using OpenRename.Core.Models;
using Xunit;

namespace OpenRename.App.Tests;

public class MainViewModelTests
{
    [Fact]
    public void MainViewModel_ShouldHave_AllMenuCommands()
    {
        // Arrange
        var viewModel = new MainViewModel();

        // Act & Assert - File Menu Commands
        Assert.NotNull(viewModel.NewCommand);
        Assert.NotNull(viewModel.OpenCommand);
        Assert.NotNull(viewModel.SaveCommand);
        Assert.NotNull(viewModel.ExitCommand);

        // Edit Menu Commands
        Assert.NotNull(viewModel.UndoCommand);
        Assert.NotNull(viewModel.RedoCommand);
        Assert.NotNull(viewModel.CutCommand);
        Assert.NotNull(viewModel.CopyCommand);
        Assert.NotNull(viewModel.PasteCommand);
        Assert.NotNull(viewModel.SelectAllCommand);

        // View Menu Commands
        Assert.NotNull(viewModel.ShowToolbarCommand);
        Assert.NotNull(viewModel.ShowStatusBarCommand);
        Assert.NotNull(viewModel.IsFullScreenCommand);

        // Action Menu Commands
        Assert.NotNull(viewModel.ApplyRulesCommand);
        Assert.NotNull(viewModel.PreviewChangesCommand);
        Assert.NotNull(viewModel.ResetPreviewCommand);

        // Tools Menu Commands
        Assert.NotNull(viewModel.OptionsCommand);
        Assert.NotNull(viewModel.PreferencesCommand);
        Assert.NotNull(viewModel.ExtensionsCommand);

        // Help Menu Commands
        Assert.NotNull(viewModel.DocumentationCommand);
        Assert.NotNull(viewModel.AboutCommand);

        // Dry Run Command
        Assert.NotNull(viewModel.DryRunCommand);
    }

    [Fact]
    public void MainViewModel_Commands_Should_Be_Invocable_Without_Exceptions()
    {
        // Arrange
        var viewModel = new MainViewModel();

        // Act & Assert - Test that commands can be invoked without throwing
        Assert.NotThrows(() => viewModel.NewCommand.Execute(null));
        Assert.NotThrows(() => viewModel.OpenCommand.Execute(null));
        Assert.NotThrows(() => viewModel.SaveCommand.Execute(null));
        Assert.NotThrows(() => viewModel.ExitCommand.Execute(null));

        Assert.NotThrows(() => viewModel.UndoCommand.Execute(null));
        Assert.NotThrows(() => viewModel.RedoCommand.Execute(null));
        Assert.NotThrows(() => viewModel.CutCommand.Execute(null));
        Assert.NotThrows(() => viewModel.CopyCommand.Execute(null));
        Assert.NotThrows(() => viewModel.PasteCommand.Execute(null));
        Assert.NotThrows(() => viewModel.SelectAllCommand.Execute(null));

        Assert.NotThrows(() => viewModel.ShowToolbarCommand.Execute(null));
        Assert.NotThrows(() => viewModel.ShowStatusBarCommand.Execute(null));
        Assert.NotThrows(() => viewModel.IsFullScreenCommand.Execute(null));

        Assert.NotThrows(() => viewModel.ApplyRulesCommand.Execute(null));
        Assert.NotThrows(() => viewModel.PreviewChangesCommand.Execute(null));
        Assert.NotThrows(() => viewModel.ResetPreviewCommand.Execute(null));

        Assert.NotThrows(() => viewModel.OptionsCommand.Execute(null));
        Assert.NotThrows(() => viewModel.PreferencesCommand.Execute(null));
        Assert.NotThrows(() => viewModel.ExtensionsCommand.Execute(null));

        Assert.NotThrows(() => viewModel.DocumentationCommand.Execute(null));
        Assert.NotThrows(() => viewModel.AboutCommand.Execute(null));

        Assert.NotThrows(() => viewModel.DryRunCommand.Execute(null));
    }

    [Fact]
    public void MainViewModel_DryRunCommand_Toggles_IsDryRunProperty()
    {
        // Arrange
        var viewModel = new MainViewModel();
        Assert.False(viewModel.IsDryRun);

        // Act
        viewModel.DryRunCommand.Execute(null);

        // Assert
        Assert.True(viewModel.IsDryRun);

        // Act again
        viewModel.DryRunCommand.Execute(null);

        // Assert
        Assert.False(viewModel.IsDryRun);
    }

    [Fact]
    public void MainViewModel_DryRunCommand_Updates_StatusText()
    {
        // Arrange
        var viewModel = new MainViewModel();

        // Act
        viewModel.DryRunCommand.Execute(null);

        // Assert
        Assert.Contains("Dry run mode enabled", viewModel.StatusText);

        // Act again
        viewModel.DryRunCommand.Execute(null);

        // Assert
        Assert.Contains("Dry run mode disabled", viewModel.StatusText);
    }
}