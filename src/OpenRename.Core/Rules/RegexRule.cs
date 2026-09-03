using System;
using System.Text.RegularExpressions;
using OpenRename.Core.Models;

namespace OpenRename.Core.Rules;

public class RegexRule : IRule
{
    public string Name => "Regular Expression";
    public string Description => "Apply regex pattern to transform filenames";
    public RuleType Type => RuleType.RegularExpression;
    public bool IsEnabled { get; set; } = true;
    public int Order { get; set; }

    private string _pattern = string.Empty;
    private bool _ignoreCase;

    public string Pattern
    {
        get => _pattern;
        set
        {
            _pattern = value;
            InvalidateCache();
        }
    }

    public string Replacement { get; set; } = string.Empty;

    public bool IgnoreCase
    {
        get => _ignoreCase;
        set
        {
            _ignoreCase = value;
            InvalidateCache();
        }
    }

    private Regex? _compiledRegex;

    public string Apply(string input, FileEntry context)
    {
        if (!IsEnabled || string.IsNullOrEmpty(Pattern))
            return input;

        try
        {
            _compiledRegex ??= new Regex(
                Pattern,
                RegexOptions.Compiled | (IgnoreCase ? RegexOptions.IgnoreCase : RegexOptions.None));

            return _compiledRegex.Replace(input, Replacement);
        }
        catch
        {
            return input;
        }
    }

    public void InvalidateCache() => _compiledRegex = null;

    public RuleConfig ToConfig() => new()
    {
        RuleType = nameof(RegexRule),
        IsEnabled = IsEnabled,
        Order = Order,
        Parameters = new()
        {
            ["Pattern"] = Pattern,
            ["Replacement"] = Replacement,
            ["IgnoreCase"] = IgnoreCase.ToString()
        }
    };

    public void LoadFromConfig(RuleConfig config)
    {
        if (config.Parameters.TryGetValue("Pattern", out var pattern))
            Pattern = pattern;
        if (config.Parameters.TryGetValue("Replacement", out var replacement))
            Replacement = replacement;
        if (config.Parameters.TryGetValue("IgnoreCase", out var ignore))
            IgnoreCase = bool.Parse(ignore);
        IsEnabled = config.IsEnabled;
        Order = config.Order;
        InvalidateCache();
    }
}
