using System;
using System.Collections.Generic;
using System.Linq;
using OpenRename.Core.Models;
using OpenRename.Core.Rules;

namespace OpenRename.Core.Engine;

public class RuleEngine
{
    private readonly List<IRule> _rules = new();

    public IReadOnlyList<IRule> Rules => _rules.AsReadOnly();

    public void AddRule(IRule rule)
    {
        rule.Order = _rules.Count;
        _rules.Add(rule);
    }

    public void RemoveRule(IRule rule)
    {
        _rules.Remove(rule);
        ReindexRules();
    }

    public void ClearRules()
    {
        _rules.Clear();
    }

    public void MoveRule(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || fromIndex >= _rules.Count ||
            toIndex < 0 || toIndex >= _rules.Count)
            return;

        var rule = _rules[fromIndex];
        _rules.RemoveAt(fromIndex);
        _rules.Insert(toIndex, rule);
        ReindexRules();
    }

    public void ReindexRules()
    {
        for (int i = 0; i < _rules.Count; i++)
        {
            _rules[i].Order = i;
        }
    }

    /// <summary>
    /// Resets any per-batch state held by rules (e.g. enumeration counters)
    /// so a fresh application pass is deterministic.
    /// </summary>
    public void ResetRuleState()
    {
        foreach (var rule in _rules)
        {
            if (rule is EnumerationRule enumeration)
            {
                enumeration.ResetCounter();
            }
        }
    }

    public string ApplyRules(string input, FileEntry context)
    {
        var result = input;
        var orderedRules = _rules.Where(r => r.IsEnabled).OrderBy(r => r.Order);

        foreach (var rule in orderedRules)
        {
            result = rule.Apply(result, context);
        }

        return result;
    }

    public List<RulePreset> SaveAsPreset(string name, string description = "")
    {
        var preset = new RulePreset
        {
            Name = name,
            Description = description,
            Rules = _rules.Select(r => r.ToConfig()).ToList()
        };

        return new List<RulePreset> { preset };
    }

    public void LoadFromPreset(RulePreset preset)
    {
        _rules.Clear();
        foreach (var config in preset.Rules.OrderBy(r => r.Order))
        {
            var rule = CreateRuleFromConfig(config);
            if (rule != null)
            {
                rule.LoadFromConfig(config);
                _rules.Add(rule);
            }
        }
    }

    private static IRule? CreateRuleFromConfig(RuleConfig config)
    {
        return config.RuleType switch
        {
            nameof(FindAndReplaceRule) => new FindAndReplaceRule(),
            nameof(CaseTransformationRule) => new CaseTransformationRule(),
            nameof(EnumerationRule) => new EnumerationRule(),
            nameof(TextManipulationRule) => new TextManipulationRule(),
            nameof(RegexRule) => new RegexRule(),
            _ => null
        };
    }
}
