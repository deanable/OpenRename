using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using OpenRename.Core.Models;

namespace OpenRename.Core.Services;

public class PresetService
{
    private readonly string _presetsDirectory;

    public PresetService(string? presetsDirectory = null)
    {
        _presetsDirectory = presetsDirectory ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".openrename", "presets");
        Directory.CreateDirectory(_presetsDirectory);
    }

    public async Task SavePresetAsync(RulePreset preset)
    {
        var filename = $"{preset.Id}.json";
        var path = Path.Combine(_presetsDirectory, filename);
        var json = JsonSerializer.Serialize(preset, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(path, json);
    }

    public async Task<RulePreset?> LoadPresetAsync(string presetId)
    {
        var filename = $"{presetId}.json";
        var path = Path.Combine(_presetsDirectory, filename);
        
        if (!File.Exists(path))
            return null;

        var json = await File.ReadAllTextAsync(path);
        return JsonSerializer.Deserialize<RulePreset>(json);
    }

    public async Task<List<RulePreset>> LoadAllPresetsAsync()
    {
        var presets = new List<RulePreset>();
        
        if (!Directory.Exists(_presetsDirectory))
            return presets;

        var files = Directory.GetFiles(_presetsDirectory, "*.json");
        foreach (var file in files)
        {
            try
            {
                var json = await File.ReadAllTextAsync(file);
                var preset = JsonSerializer.Deserialize<RulePreset>(json);
                if (preset != null)
                    presets.Add(preset);
            }
            catch
            {
                // Skip invalid preset files
            }
        }

        return presets.OrderBy(p => p.Name).ToList();
    }

    public async Task DeletePresetAsync(string presetId)
    {
        var filename = $"{presetId}.json";
        var path = Path.Combine(_presetsDirectory, filename);
        
        if (File.Exists(path))
        {
            await Task.Run(() => File.Delete(path));
        }
    }

    public async Task ExportPresetAsync(RulePreset preset, string exportPath)
    {
        var json = JsonSerializer.Serialize(preset, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(exportPath, json);
    }

    public async Task<RulePreset?> ImportPresetAsync(string importPath)
    {
        if (!File.Exists(importPath))
            return null;

        var json = await File.ReadAllTextAsync(importPath);
        return JsonSerializer.Deserialize<RulePreset>(json);
    }

    public static List<RulePreset> GetBuiltInPresets()
    {
        return new List<RulePreset>
        {
            new()
            {
                Id = "web-safe",
                Name = "Web Safe Names",
                Description = "Convert filenames to web-safe format",
                Rules = new List<RuleConfig>
                {
                    new() { RuleType = "CaseTransformationRule", Parameters = new() { ["TransformationType"] = "LowerCase" } },
                    new() { RuleType = "TextManipulationRule", Parameters = new() { ["ManipulationType"] = "TrimBoth" } },
                    new() { RuleType = "RegexRule", Parameters = new() { ["Pattern"] = @"[^\w\-\.]", ["Replacement"] = "_" } },
                    new() { RuleType = "RegexRule", Parameters = new() { ["Pattern"] = @"_+", ["Replacement"] = "_" } }
                }
            },
            new()
            {
                Id = "remove-spaces",
                Name = "Remove Spaces",
                Description = "Replace spaces with underscores",
                Rules = new List<RuleConfig>
                {
                    new() { RuleType = "RegexRule", Parameters = new() { ["Pattern"] = @"\s+", ["Replacement"] = "_" } }
                }
            },
            new()
            {
                Id = "add-date-prefix",
                Name = "Add Date Prefix",
                Description = "Add modified date as prefix",
                Rules = new List<RuleConfig>
                {
                    new() { RuleType = "RegexRule", Parameters = new() { ["Pattern"] = @"^(.+)$", ["Replacement"] = "2024-01-01_$1" } }
                }
            },
            new()
            {
                Id = "episode-numbering",
                Name = "Episode Numbering",
                Description = "Add episode numbers with zero padding",
                Rules = new List<RuleConfig>
                {
                    new() { RuleType = "EnumerationRule", Parameters = new() { ["StartIndex"] = "1", ["Padding"] = "2", ["Separator"] = " - ", ["Position"] = "Prefix" } }
                }
            }
        };
    }
}
