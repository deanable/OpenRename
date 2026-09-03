using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using OpenRename.App.ViewModels;
using OpenRename.Core.Rules;
using Xunit;

namespace OpenRename.Core.Tests;

public class MainViewModelSessionTests : IDisposable
{
    private readonly string _tempDir;

    public MainViewModelSessionTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "OpenRenameSessionTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    [Fact]
    public async Task SaveThenLoadSession_RoundTripsFilesAndRules()
    {
        // Arrange: load a directory and build a rule chain.
        var vm = new MainViewModel();
        File.WriteAllText(Path.Combine(_tempDir, "episode_01_raw.mov"), "x");
        File.WriteAllText(Path.Combine(_tempDir, "episode_02_raw.mov"), "x");
        vm.LoadDirectory(_tempDir);
        Assert.Equal(2, vm.FileEntries.Count);

        vm.AddRuleCommand.Execute(null);
        vm.Rules[0].FindText = "raw";
        vm.Rules[0].ReplaceText = "final";

        // Act: save the session to disk.
        var sessionPath = Path.Combine(_tempDir, "session.json");
        await vm.SaveSessionToFileAsync(sessionPath);
        Assert.True(File.Exists(sessionPath));

        // Act: load it into a fresh ViewModel.
        var restored = new MainViewModel();
        var loaded = await restored.LoadSessionFromFileAsync(sessionPath);

        // Assert: files, proposed names, and rules all round-trip.
        Assert.True(loaded);
        Assert.Equal(2, restored.FileEntries.Count);

        var expectedNames = vm.FileEntries.OrderBy(f => f.OriginalName).Select(f => f.ProposedName).ToArray();
        var actualNames = restored.FileEntries.OrderBy(f => f.OriginalName).Select(f => f.ProposedName).ToArray();
        Assert.Equal(expectedNames, actualNames);
        Assert.All(actualNames, name => Assert.Contains("final", name));

        var rule = Assert.Single(restored.Rules);
        var findReplace = Assert.IsType<FindAndReplaceRule>(rule.Rule);
        Assert.Equal("raw", findReplace.FindText);
        Assert.Equal("final", findReplace.ReplaceText);
    }

    [Fact]
    public async Task SaveThenLoadSession_RoundTripsSelectedStateAndPaths()
    {
        var vm = new MainViewModel();
        File.WriteAllText(Path.Combine(_tempDir, "a.txt"), "x");
        File.WriteAllText(Path.Combine(_tempDir, "b.txt"), "x");
        vm.LoadDirectory(_tempDir);
        vm.FileEntries[1].IsSelected = false;

        var sessionPath = Path.Combine(_tempDir, "session2.json");
        await vm.SaveSessionToFileAsync(sessionPath);

        var restored = new MainViewModel();
        Assert.True(await restored.LoadSessionFromFileAsync(sessionPath));

        var a = restored.FileEntries.Single(f => f.OriginalName == "a.txt");
        var b = restored.FileEntries.Single(f => f.OriginalName == "b.txt");
        Assert.True(a.IsSelected);
        Assert.False(b.IsSelected);
        Assert.True(a.FileEntry.Size > 0);
        Assert.Equal(vm.FileEntries[0].FileEntry.LastModified, a.FileEntry.LastModified);
    }

    [Fact]
    public async Task LoadSession_WithMissingFile_ReturnsFalse()
    {
        var vm = new MainViewModel();
        var loaded = await vm.LoadSessionFromFileAsync(Path.Combine(_tempDir, "missing.json"));
        Assert.False(loaded);
        Assert.Empty(vm.FileEntries);
    }

    [Fact]
    public async Task SaveThenLoadSession_RoundTripsRulesOfMultipleTypes()
    {
        var vm = new MainViewModel();
        File.WriteAllText(Path.Combine(_tempDir, "my_video.mov"), "x");
        vm.LoadDirectory(_tempDir);

        // Case transformation + enumeration rules.
        vm.AddRule(new CaseTransformationRule { TransformationType = CaseType.SnakeCase });
        vm.AddRule(new EnumerationRule { Position = EnumerationPosition.Prefix, Padding = 2, Separator = "_" });

        var sessionPath = Path.Combine(_tempDir, "session3.json");
        await vm.SaveSessionToFileAsync(sessionPath);

        var restored = new MainViewModel();
        Assert.True(await restored.LoadSessionFromFileAsync(sessionPath));

        Assert.Equal(2, restored.Rules.Count);
        Assert.IsType<CaseTransformationRule>(restored.Rules[0].Rule);
        Assert.IsType<EnumerationRule>(restored.Rules[1].Rule);

        var restoredEnum = (EnumerationRule)restored.Rules[1].Rule;
        Assert.Equal(EnumerationPosition.Prefix, restoredEnum.Position);
        Assert.Equal(2, restoredEnum.Padding);
        Assert.Equal("_", restoredEnum.Separator);
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(_tempDir, true);
        }
        catch
        {
            // Ignore cleanup failures.
        }
    }
}