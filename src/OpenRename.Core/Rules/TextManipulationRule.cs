using System;
using OpenRename.Core.Models;

namespace OpenRename.Core.Rules;

public class TextManipulationRule : IRule
{
    public string Name => "Text Manipulation";
    public string Description => "Insert, remove, trim, or truncate text";
    public RuleType Type => RuleType.TextManipulation;
    public bool IsEnabled { get; set; } = true;
    public int Order { get; set; }

    public TextManipulationType ManipulationType { get; set; } = TextManipulationType.Insert;
    public string Text { get; set; } = string.Empty;
    public int Position { get; set; } = 0;
    public int Length { get; set; } = 0;
    public string TrimChars { get; set; } = string.Empty;

    public string Apply(string input, FileEntry context)
    {
        if (!IsEnabled)
            return input;

        return ManipulationType switch
        {
            TextManipulationType.Insert => InsertText(input),
            TextManipulationType.Remove => RemoveText(input),
            TextManipulationType.TrimStart => TrimStart(input),
            TextManipulationType.TrimEnd => TrimEnd(input),
            TextManipulationType.TrimBoth => TrimBoth(input),
            TextManipulationType.Truncate => Truncate(input),
            _ => input
        };
    }

    private string InsertText(string input)
    {
        if (Position < 0 || Position > input.Length)
            return input;
        return input.Insert(Position, Text);
    }

    private string RemoveText(string input)
    {
        if (Position < 0 || Position >= input.Length)
            return input;
        var count = Math.Min(Length, input.Length - Position);
        return input.Remove(Position, count);
    }

    private string TrimStart(string input)
    {
        if (string.IsNullOrEmpty(TrimChars))
            return input.TrimStart();
        return input.TrimStart(TrimChars.ToCharArray());
    }

    private string TrimEnd(string input)
    {
        if (string.IsNullOrEmpty(TrimChars))
            return input.TrimEnd();
        return input.TrimEnd(TrimChars.ToCharArray());
    }

    private string TrimBoth(string input)
    {
        if (string.IsNullOrEmpty(TrimChars))
            return input.Trim();
        return input.Trim(TrimChars.ToCharArray());
    }

    private string Truncate(string input)
    {
        if (Length <= 0 || Length >= input.Length)
            return input;
        return input[..Length];
    }

    public RuleConfig ToConfig() => new()
    {
        RuleType = nameof(TextManipulationRule),
        IsEnabled = IsEnabled,
        Order = Order,
        Parameters = new()
        {
            ["ManipulationType"] = ManipulationType.ToString(),
            ["Text"] = Text,
            ["Position"] = Position.ToString(),
            ["Length"] = Length.ToString(),
            ["TrimChars"] = TrimChars
        }
    };

    public void LoadFromConfig(RuleConfig config)
    {
        if (config.Parameters.TryGetValue("ManipulationType", out var type))
            ManipulationType = Enum.Parse<TextManipulationType>(type);
        if (config.Parameters.TryGetValue("Text", out var text))
            Text = text;
        if (config.Parameters.TryGetValue("Position", out var pos))
            Position = int.Parse(pos);
        if (config.Parameters.TryGetValue("Length", out var len))
            Length = int.Parse(len);
        if (config.Parameters.TryGetValue("TrimChars", out var trim))
            TrimChars = trim;
        IsEnabled = config.IsEnabled;
        Order = config.Order;
    }
}

public enum TextManipulationType
{
    Insert,
    Remove,
    TrimStart,
    TrimEnd,
    TrimBoth,
    Truncate
}
