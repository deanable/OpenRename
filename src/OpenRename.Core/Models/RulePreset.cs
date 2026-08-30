using System;
using System.Collections.Generic;

namespace OpenRename.Core.Models;

public class RulePreset
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Created { get; set; } = DateTime.UtcNow;
    public DateTime Modified { get; set; } = DateTime.UtcNow;
    public List<RuleConfig> Rules { get; set; } = new();
}

public class RuleConfig
{
    public string RuleType { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;
    public int Order { get; set; }
    public Dictionary<string, string> Parameters { get; set; } = new();
}
