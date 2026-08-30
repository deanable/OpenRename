using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using OpenRename.Core.Models;
using OpenRename.Core.Rules;

namespace OpenRename.App.ViewModels;

public class RuleViewModel : INotifyPropertyChanged
{
    public IRule Rule { get; }
    private bool _isEnabled = true;
    private string _findText = string.Empty;
    private string _replaceText = string.Empty;
    private string _pattern = string.Empty;
    private string _regexReplacement = string.Empty;
    private int _startIndex = 1;
    private int _padding = 3;
    private int _caseTypeIndex = 0;
    private int _enumPositionIndex = 1;
    private string _separator = "_";

    public RuleViewModel(IRule rule)
    {
        Rule = rule;
        _isEnabled = rule.IsEnabled;

        // Initialize from rule type
        if (rule is FindAndReplaceRule findReplace)
        {
            _findText = findReplace.FindText;
            _replaceText = findReplace.ReplaceText;
            _useRegex = findReplace.UseRegex;
            _caseSensitive = findReplace.CaseSensitive;
        }
        else if (rule is CaseTransformationRule caseTransform)
        {
            _caseTypeIndex = (int)caseTransform.TransformationType;
        }
        else if (rule is EnumerationRule enumeration)
        {
            _startIndex = enumeration.StartIndex;
            _padding = enumeration.Padding;
            _enumPositionIndex = (int)enumeration.Position;
            _separator = enumeration.Separator;
        }
        else if (rule is RegexRule regex)
        {
            _pattern = regex.Pattern;
            _regexReplacement = regex.Replacement;
            _ignoreCase = regex.IgnoreCase;
        }
    }

    public string RuleName => Rule.Name;

    public bool IsEnabled
    {
        get => _isEnabled;
        set
        {
            _isEnabled = value;
            Rule.IsEnabled = value;
            OnPropertyChanged();
        }
    }

    public bool IsFindAndReplace => Rule.Type == RuleType.FindAndReplace;
    public bool IsCaseTransform => Rule.Type == RuleType.CaseTransformation;
    public bool IsEnumeration => Rule.Type == RuleType.Enumeration;
    public bool IsRegex => Rule.Type == RuleType.RegularExpression;

    public string FindText
    {
        get => _findText;
        set
        {
            _findText = value;
            if (Rule is FindAndReplaceRule findReplace)
                findReplace.FindText = value;
            OnPropertyChanged();
        }
    }

    public string ReplaceText
    {
        get => _replaceText;
        set
        {
            _replaceText = value;
            if (Rule is FindAndReplaceRule findReplace)
                findReplace.ReplaceText = value;
            OnPropertyChanged();
        }
    }

    private bool _useRegex;
    public bool UseRegex
    {
        get => _useRegex;
        set
        {
            _useRegex = value;
            if (Rule is FindAndReplaceRule findReplace)
                findReplace.UseRegex = value;
            OnPropertyChanged();
        }
    }

    private bool _caseSensitive;
    public bool CaseSensitive
    {
        get => _caseSensitive;
        set
        {
            _caseSensitive = value;
            if (Rule is FindAndReplaceRule findReplace)
                findReplace.CaseSensitive = value;
            OnPropertyChanged();
        }
    }

    public int CaseTypeIndex
    {
        get => _caseTypeIndex;
        set
        {
            _caseTypeIndex = value;
            if (Rule is CaseTransformationRule caseTransform)
                caseTransform.TransformationType = (CaseType)value;
            OnPropertyChanged();
        }
    }

    public int StartIndex
    {
        get => _startIndex;
        set
        {
            _startIndex = value;
            if (Rule is EnumerationRule enumeration)
                enumeration.StartIndex = value;
            OnPropertyChanged();
        }
    }

    public int Padding
    {
        get => _padding;
        set
        {
            _padding = value;
            if (Rule is EnumerationRule enumeration)
                enumeration.Padding = value;
            OnPropertyChanged();
        }
    }

    public int EnumPositionIndex
    {
        get => _enumPositionIndex;
        set
        {
            _enumPositionIndex = value;
            if (Rule is EnumerationRule enumeration)
                enumeration.Position = (EnumerationPosition)value;
            OnPropertyChanged();
        }
    }

    public string Separator
    {
        get => _separator;
        set
        {
            _separator = value;
            if (Rule is EnumerationRule enumeration)
                enumeration.Separator = value;
            OnPropertyChanged();
        }
    }

    public string Pattern
    {
        get => _pattern;
        set
        {
            _pattern = value;
            if (Rule is RegexRule regex)
                regex.Pattern = value;
            OnPropertyChanged();
        }
    }

    public string RegexReplacement
    {
        get => _regexReplacement;
        set
        {
            _regexReplacement = value;
            if (Rule is RegexRule regex)
                regex.Replacement = value;
            OnPropertyChanged();
        }
    }

    private bool _ignoreCase;
    public bool IgnoreCase
    {
        get => _ignoreCase;
        set
        {
            _ignoreCase = value;
            if (Rule is RegexRule regex)
                regex.IgnoreCase = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
