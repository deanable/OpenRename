using System;
using System.IO;
using OpenRename.App.ViewModels;
using OpenRename.Core.Engine;
using OpenRename.Core.Models;
using OpenRename.Core.Rules;
using Xunit;

namespace OpenRename.Core.Tests;

public class RuleLiveUpdateTests : IDisposable
{
    private readonly string _tempDir;

    public RuleLiveUpdateTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "OpenRenameRuleTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    [Fact]
    public void EditingRule_UpdatesPreviewLive()
    {
        var vm = new MainViewModel();
        File.WriteAllText(Path.Combine(_tempDir, "hello.txt"), "x");
        vm.LoadDirectory(_tempDir);

        vm.AddRuleCommand.Execute(null);
        var rule = vm.Rules[0];

        rule.FindText = "hello";
        rule.ReplaceText = "world";

        Assert.Equal("world.txt", vm.FileEntries[0].ProposedName);
    }

    [Fact]
    public void TogglingRuleEnabled_UpdatesPreviewLive()
    {
        var vm = new MainViewModel();
        File.WriteAllText(Path.Combine(_tempDir, "hello.txt"), "x");
        vm.LoadDirectory(_tempDir);

        vm.AddRuleCommand.Execute(null);
        var rule = vm.Rules[0];
        rule.FindText = "hello";
        rule.ReplaceText = "world";
        Assert.Equal("world.txt", vm.FileEntries[0].ProposedName);

        rule.IsEnabled = false;

        Assert.Equal("hello.txt", vm.FileEntries[0].ProposedName);
    }

    [Fact]
    public void ChangingRegexPattern_UpdatesPreviewLive()
    {
        var vm = new MainViewModel();
        File.WriteAllText(Path.Combine(_tempDir, "episode_01.mov"), "x");
        vm.LoadDirectory(_tempDir);

        vm.AddRuleCommand.Execute(null);
        var rule = vm.Rules[0];
        rule.UseRegex = true;
        rule.FindText = @"\d+";
        rule.ReplaceText = "00";
        Assert.Equal("episode_00.mov", vm.FileEntries[0].ProposedName);

        // The compiled regex cache must be invalidated when the pattern changes.
        rule.FindText = @"episode";
        rule.ReplaceText = "Episode";
        Assert.Equal("Episode_01.mov", vm.FileEntries[0].ProposedName);
    }

    [Fact]
    public void RuleEngine_ResetRuleState_ResetsEnumerationCounter()
    {
        var engine = new RuleEngine();
        var rule = new EnumerationRule { Position = EnumerationPosition.Prefix, Padding = 2, Separator = "_" };
        engine.AddRule(rule);
        var context = new FileEntry("x.txt");

        Assert.Equal("01_x.txt", engine.ApplyRules("x.txt", context));
        Assert.Equal("02_y.txt", engine.ApplyRules("y.txt", context));

        engine.ResetRuleState();

        Assert.Equal("01_z.txt", engine.ApplyRules("z.txt", context));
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