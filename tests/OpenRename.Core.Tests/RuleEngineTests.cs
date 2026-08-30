using OpenRename.Core.Engine;
using OpenRename.Core.Models;
using OpenRename.Core.Rules;
using Xunit;

namespace OpenRename.Core.Tests;

public class RuleEngineTests
{
    [Fact]
    public void FindAndReplaceRule_ReplacesText()
    {
        var rule = new FindAndReplaceRule
        {
            FindText = "old",
            ReplaceText = "new"
        };

        var file = new FileEntry("test.txt");
        var result = rule.Apply("old_file.txt", file);

        Assert.Equal("new_file.txt", result);
    }

    [Fact]
    public void CaseTransformationRule_ConvertsToUpperCase()
    {
        var rule = new CaseTransformationRule
        {
            TransformationType = CaseType.UpperCase
        };

        var file = new FileEntry("test.txt");
        var result = rule.Apply("hello_world.txt", file);

        Assert.Equal("HELLO_WORLD.txt", result);
    }

    [Fact]
    public void CaseTransformationRule_ConvertsToLowerCase()
    {
        var rule = new CaseTransformationRule
        {
            TransformationType = CaseType.LowerCase
        };

        var file = new FileEntry("test.txt");
        var result = rule.Apply("HELLO_WORLD.TXT", file);

        Assert.Equal("hello_world.txt", result);
    }

    [Fact]
    public void CaseTransformationRule_ConvertsToTitleCase()
    {
        var rule = new CaseTransformationRule
        {
            TransformationType = CaseType.TitleCase
        };

        var file = new FileEntry("test.txt");
        var result = rule.Apply("hello world.txt", file);

        Assert.Equal("Hello World.txt", result);
    }

    [Fact]
    public void EnumerationRule_AddsPrefix()
    {
        var rule = new EnumerationRule
        {
            StartIndex = 1,
            Padding = 2,
            Separator = "_",
            Position = EnumerationPosition.Prefix
        };

        var file = new FileEntry("test.txt");
        var result1 = rule.Apply("file1.txt", file);
        var result2 = rule.Apply("file2.txt", file);

        Assert.Equal("01_file1.txt", result1);
        Assert.Equal("02_file2.txt", result2);
    }

    [Fact]
    public void EnumerationRule_AddsSuffix()
    {
        var rule = new EnumerationRule
        {
            StartIndex = 1,
            Padding = 3,
            Separator = "_",
            Position = EnumerationPosition.Suffix
        };

        var file = new FileEntry("test.txt");
        var result = rule.Apply("file.txt", file);

        Assert.Equal("file_001.txt", result);
    }

    [Fact]
    public void RegexRule_ReplacesPattern()
    {
        var rule = new RegexRule
        {
            Pattern = @"^(\d+)_(.+)$",
            Replacement = "$2_$1"
        };

        var file = new FileEntry("test.txt");
        var result = rule.Apply("01_hello", file);

        Assert.Equal("hello_01", result);
    }

    [Fact]
    public void RuleEngine_AppliesMultipleRules()
    {
        var engine = new RuleEngine();
        engine.AddRule(new FindAndReplaceRule { FindText = " ", ReplaceText = "_" });
        engine.AddRule(new CaseTransformationRule { TransformationType = CaseType.LowerCase });

        var file = new FileEntry("test.txt");
        var result = engine.ApplyRules("Hello World.txt", file);

        Assert.Equal("hello_world.txt", result);
    }

    [Fact]
    public void RuleEngine_SkipsDisabledRules()
    {
        var engine = new RuleEngine();
        var rule = new FindAndReplaceRule
        {
            FindText = "old",
            ReplaceText = "new",
            IsEnabled = false
        };
        engine.AddRule(rule);

        var file = new FileEntry("test.txt");
        var result = engine.ApplyRules("old_file.txt", file);

        Assert.Equal("old_file.txt", result);
    }

    [Fact]
    public void CollisionDetector_DetectsDuplicates()
    {
        var detector = new CollisionDetector();
        var files = new List<FileEntry>
        {
            new FileEntry("file.txt") { ProposedName = "duplicate.txt" },
            new FileEntry("other.txt") { ProposedName = "duplicate.txt" }
        };

        var results = detector.DetectCollisions(files);

        Assert.Contains(results, r => r.Status == RenameStatus.Warning);
    }
}
