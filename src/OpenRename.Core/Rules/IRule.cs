using OpenRename.Core.Models;

namespace OpenRename.Core.Rules;

public interface IRule
{
    string Name { get; }
    string Description { get; }
    RuleType Type { get; }
    bool IsEnabled { get; set; }
    int Order { get; set; }
    
    string Apply(string input, FileEntry context);
    RuleConfig ToConfig();
    void LoadFromConfig(RuleConfig config);
}
