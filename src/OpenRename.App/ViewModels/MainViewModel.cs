using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OpenRename.Core.Engine;
using OpenRename.Core.Metadata;
using OpenRename.Core.Models;
using OpenRename.Core.Rules;
using OpenRename.Core.Services;

namespace OpenRename.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly RuleEngine _ruleEngine;
    private readonly RenameEngine _renameEngine;
    private readonly UndoManager _undoManager;
    private readonly CollisionDetector _collisionDetector;
    private readonly FileSystemService _fileSystemService;
    private readonly MetadataExtractorService _metadataService;
    private readonly PresetService _presetService;

    private string _currentDirectory = string.Empty;

    [ObservableProperty]
    private string _statusText = "Ready";

    [ObservableProperty]
    private string _fileInfoText = "0 files loaded";

    [ObservableProperty]
    private string _extensionFilter = string.Empty;

    [ObservableProperty]
    private string _searchFilter = string.Empty;

    [ObservableProperty]
    private bool _flattenSubdirs;

    [ObservableProperty]
    private bool _canUndo;

    [ObservableProperty]
    private ObservableCollection<FileEntryViewModel> _fileEntries = new();

    [ObservableProperty]
    private ObservableCollection<RuleViewModel> _rules = new();

    public MainViewModel()
    {
        _ruleEngine = new RuleEngine();
        _undoManager = new UndoManager();
        _collisionDetector = new CollisionDetector();
        _renameEngine = new RenameEngine(_undoManager, _collisionDetector);
        _fileSystemService = new FileSystemService();
        _metadataService = new MetadataExtractorService();
        _presetService = new PresetService();

        CanUndo = _undoManager.CanUndo();
    }

    [RelayCommand]
    private async Task OpenFolderAsync()
    {
        // In a real app, we'd use a folder picker dialog
        // For now, use a simple input
        StatusText = "Selecting folder...";
        
        // Placeholder - would use Avalonia folder dialog
        await Task.CompletedTask;
    }

    public void LoadDirectory(string path)
    {
        _currentDirectory = path;
        var files = _fileSystemService.LoadDirectory(
            path,
            recursive: true,
            extensionFilter: ExtensionFilter);

        FileEntries.Clear();
        foreach (var file in files)
        {
            FileEntries.Add(new FileEntryViewModel(file));
        }

        FileInfoText = $"{FileEntries.Count} files loaded";
        StatusText = $"Loaded {FileEntries.Count} files from {Path.GetFileName(path)}";
        
        ApplyRulesToAll();
    }

    [RelayCommand]
    private void ApplyRules()
    {
        ApplyRulesToAll();
        StatusText = $"Applied {Rules.Count} rules to {FileEntries.Count} files";
    }

    private void ApplyRulesToAll()
    {
        foreach (var file in FileEntries)
        {
            file.ProposedName = _ruleEngine.ApplyRules(file.OriginalName, file.FileEntry);
            file.UpdateStatus(_collisionDetector.DetectCollisions(new List<FileEntry> { file.FileEntry }));
        }
    }

    [RelayCommand]
    private async Task ApplyRenameAsync()
    {
        if (!FileEntries.Any())
            return;

        var files = FileEntries.Select(f => f.FileEntry).ToList();
        var results = await _renameEngine.ExecuteAsync(files);

        var errors = results.Count(r => r.Status == RenameStatus.Error);
        var warnings = results.Count(r => r.Status == RenameStatus.Warning);

        StatusText = $"Rename complete: {results.Count - errors - warnings} OK, {warnings} warnings, {errors} errors";
        CanUndo = _undoManager.CanUndo();
    }

    [RelayCommand]
    private async Task UndoAsync()
    {
        var record = await _undoManager.UndoAsync();
        if (record != null)
        {
            StatusText = $"Undone: {record.Description}";
            CanUndo = _undoManager.CanUndo();
            LoadDirectory(_currentDirectory);
        }
    }

    [RelayCommand]
    private void AddRule()
    {
        var rule = new FindAndReplaceRule();
        _ruleEngine.AddRule(rule);
        Rules.Add(new RuleViewModel(rule));
    }

    [RelayCommand]
    private void RemoveRule(RuleViewModel rule)
    {
        _ruleEngine.RemoveRule(rule.Rule);
        Rules.Remove(rule);
        ApplyRulesToAll();
    }

    [RelayCommand]
    private void MoveRuleUp(RuleViewModel rule)
    {
        var index = Rules.IndexOf(rule);
        if (index > 0)
        {
            _ruleEngine.MoveRule(index, index - 1);
            Rules.Move(index, index - 1);
            ApplyRulesToAll();
        }
    }

    [RelayCommand]
    private void MoveRuleDown(RuleViewModel rule)
    {
        var index = Rules.IndexOf(rule);
        if (index < Rules.Count - 1)
        {
            _ruleEngine.MoveRule(index, index + 1);
            Rules.Move(index, index + 1);
            ApplyRulesToAll();
        }
    }

    [RelayCommand]
    private async Task GenerateTextListingAsync()
    {
        if (string.IsNullOrEmpty(_currentDirectory) || !FileEntries.Any())
            return;

        var content = _fileSystemService.GenerateTextListing(
            FileEntries.Select(f => f.FileEntry).ToList(),
            TextListingFormat.FilenamesOnly);

        var tempPath = Path.Combine(Path.GetTempPath(), "openrename_listing.txt");
        await _fileSystemService.SaveTextListingAsync(tempPath, content);

        StatusText = $"Text listing saved to: {tempPath}";
    }
}
