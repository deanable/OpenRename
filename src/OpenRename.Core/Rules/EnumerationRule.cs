using System;
using System.IO;
using OpenRename.Core.Models;

namespace OpenRename.Core.Rules;

public class EnumerationRule : IRule
{
    public string Name => "Enumeration";
    public string Description => "Add sequence numbers to filenames";
    public RuleType Type => RuleType.Enumeration;
    public bool IsEnabled { get; set; } = true;
    public int Order { get; set; }

    private int _startIndex = 1;
    public int StartIndex
    {
        get => _startIndex;
        set { _startIndex = value; _currentIndex = value; }
    }

    public int Step { get; set; } = 1;
    public int Padding { get; set; } = 3;
    public string Separator { get; set; } = "_";
    public EnumerationPosition Position { get; set; } = EnumerationPosition.Suffix;

    private int _currentIndex = 1;

    public void ResetCounter() => _currentIndex = StartIndex;

    public string Apply(string input, FileEntry context)
    {
        if (!IsEnabled)
            return input;

        var number = _currentIndex.ToString().PadLeft(Padding, '0');
        _currentIndex += Step;

        // Separate filename and extension for prefix/suffix modes
        var nameWithoutExt = Path.GetFileNameWithoutExtension(input);
        var ext = Path.GetExtension(input);

        return Position switch
        {
            EnumerationPosition.Prefix => $"{number}{Separator}{nameWithoutExt}{ext}",
            EnumerationPosition.Suffix => $"{nameWithoutExt}{Separator}{number}{ext}",
            EnumerationPosition.Replace => number,
            _ => input
        };
    }

    public RuleConfig ToConfig() => new()
    {
        RuleType = nameof(EnumerationRule),
        IsEnabled = IsEnabled,
        Order = Order,
        Parameters = new()
        {
            ["StartIndex"] = StartIndex.ToString(),
            ["Step"] = Step.ToString(),
            ["Padding"] = Padding.ToString(),
            ["Separator"] = Separator,
            ["Position"] = Position.ToString()
        }
    };

    public void LoadFromConfig(RuleConfig config)
    {
        if (config.Parameters.TryGetValue("StartIndex", out var start))
            StartIndex = int.Parse(start);
        if (config.Parameters.TryGetValue("Step", out var step))
            Step = int.Parse(step);
        if (config.Parameters.TryGetValue("Padding", out var padding))
            Padding = int.Parse(padding);
        if (config.Parameters.TryGetValue("Separator", out var separator))
            Separator = separator;
        if (config.Parameters.TryGetValue("Position", out var pos))
            Position = Enum.Parse<EnumerationPosition>(pos);
        IsEnabled = config.IsEnabled;
        Order = config.Order;
    }
}

public enum EnumerationPosition
{
    Prefix,
    Suffix,
    Replace
}
