using System;
using System.Globalization;
using System.IO;
using OpenRename.Core.Models;

namespace OpenRename.Core.Rules;

public class CaseTransformationRule : IRule
{
    public string Name => "Case Transformation";
    public string Description => "Change the case of the filename";
    public RuleType Type => RuleType.CaseTransformation;
    public bool IsEnabled { get; set; } = true;
    public int Order { get; set; }

    public CaseType TransformationType { get; set; } = CaseType.TitleCase;

    public string Apply(string input, FileEntry context)
    {
        if (!IsEnabled)
            return input;

        // Preserve extension for most transformations
        var nameWithoutExt = Path.GetFileNameWithoutExtension(input);
        var ext = Path.GetExtension(input);

        var transformed = TransformationType switch
        {
            CaseType.UpperCase => nameWithoutExt.ToUpper() + ext.ToLower(),
            CaseType.LowerCase => nameWithoutExt.ToLower() + ext.ToLower(),
            CaseType.TitleCase => ToTitleCase(nameWithoutExt) + ext.ToLower(),
            CaseType.SentenceCase => ToSentenceCase(nameWithoutExt) + ext.ToLower(),
            CaseType.ToggleCase => ToggleCase(nameWithoutExt) + ext,
            CaseType.CamelCase => ToCamelCase(nameWithoutExt) + ext.ToLower(),
            CaseType.SnakeCase => ToSnakeCase(nameWithoutExt) + ext.ToLower(),
            CaseType.KebabCase => ToKebabCase(nameWithoutExt) + ext.ToLower(),
            _ => input
        };

        return transformed;
    }

    private static string ToTitleCase(string input)
    {
        var textInfo = CultureInfo.CurrentCulture.TextInfo;
        return textInfo.ToTitleCase(input.ToLower());
    }

    private static string ToSentenceCase(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        return char.ToUpper(input[0]) + input[1..].ToLower();
    }

    private static string ToggleCase(string input)
    {
        var result = new char[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            result[i] = char.IsUpper(input[i]) ? char.ToLower(input[i]) : char.ToUpper(input[i]);
        }
        return new string(result);
    }

    private static string ToCamelCase(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var words = input.Split(new[] { ' ', '_', '-', '.' }, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
            return input;

        var result = words[0].ToLower();
        for (int i = 1; i < words.Length; i++)
        {
            if (words[i].Length > 0)
                result += char.ToUpper(words[i][0]) + words[i][1..].ToLower();
        }
        return result;
    }

    private static string ToSnakeCase(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var words = input.Split(new[] { ' ', '-', '.' }, StringSplitOptions.RemoveEmptyEntries);
        return string.Join("_", words).ToLower();
    }

    private static string ToKebabCase(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var words = input.Split(new[] { ' ', '_', '.' }, StringSplitOptions.RemoveEmptyEntries);
        return string.Join("-", words).ToLower();
    }

    public RuleConfig ToConfig() => new()
    {
        RuleType = nameof(CaseTransformationRule),
        IsEnabled = IsEnabled,
        Order = Order,
        Parameters = new()
        {
            ["TransformationType"] = TransformationType.ToString()
        }
    };

    public void LoadFromConfig(RuleConfig config)
    {
        if (config.Parameters.TryGetValue("TransformationType", out var type))
            TransformationType = Enum.Parse<CaseType>(type);
        IsEnabled = config.IsEnabled;
        Order = config.Order;
    }
}

public enum CaseType
{
    UpperCase,
    LowerCase,
    TitleCase,
    SentenceCase,
    ToggleCase,
    CamelCase,
    SnakeCase,
    KebabCase
}
