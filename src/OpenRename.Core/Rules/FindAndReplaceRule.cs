using System;
using System.Text.RegularExpressions;
using OpenRename.Core.Models;

namespace OpenRename.Core.Rules;

public class FindAndReplaceRule : IRule
{
    public string Name => "Find and Replace";
    public string Description => "Find text and replace with new text";
    public RuleType Type => RuleType.FindAndReplace;
    public bool IsEnabled { get; set; } = true;
    public int Order { get; set; }

    public string FindText { get; set; } = string.Empty;
    public string ReplaceText { get; set; } = string.Empty;
    public bool CaseSensitive { get; set; } = false;
    public bool WholeWord { get; set; } = false;
    public bool UseRegex { get; set; } = false;
    public bool FirstOccurrenceOnly { get; set; } = false;

    public string Apply(string input, FileEntry context)
    {
        if (string.IsNullOrEmpty(FindText) || !IsEnabled)
            return input;

        var options = RegexOptions.None;
        if (!CaseSensitive)
            options |= RegexOptions.IgnoreCase;

        string pattern = UseRegex ? FindText : Regex.Escape(FindText);
        if (WholeWord)
            pattern = $@"\b{pattern}\b";

        string replacement = ReplaceText;
        if (FirstOccurrenceOnly)
        {
            return Regex.Replace(input, pattern, replacement, options);
        }

        return Regex.Replace(input, pattern, replacement, options);
    }

    public RuleConfig ToConfig() => new()
    {
        RuleType = nameof(FindAndReplaceRule),
        IsEnabled = IsEnabled,
        Order = Order,
        Parameters = new()
        {
            ["FindText"] = FindText,
            ["ReplaceText"] = ReplaceText,
            ["CaseSensitive"] = CaseSensitive.ToString(),
            ["WholeWord"] = WholeWord.ToString(),
            ["UseRegex"] = UseRegex.ToString(),
            ["FirstOccurrenceOnly"] = FirstOccurrenceOnly.ToString()
        }
    };

    public void LoadFromConfig(RuleConfig config)
    {
        if (config.Parameters.TryGetValue("FindText", out var find))
            FindText = find;
        if (config.Parameters.TryGetValue("ReplaceText", out var replace))
            ReplaceText = replace;
        if (config.Parameters.TryGetValue("CaseSensitive", out var cs))
            CaseSensitive = bool.Parse(cs);
        if (config.Parameters.TryGetValue("WholeWord", out var ww))
            WholeWord = bool.Parse(ww);
        if (config.Parameters.TryGetValue("UseRegex", out var regex))
            UseRegex = bool.Parse(regex);
        if (config.Parameters.TryGetValue("FirstOccurrenceOnly", out var first))
            FirstOccurrenceOnly = bool.Parse(first);
        IsEnabled = config.IsEnabled;
        Order = config.Order;
    }
}
