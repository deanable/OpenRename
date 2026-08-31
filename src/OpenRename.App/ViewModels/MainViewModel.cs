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
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia;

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
    private readonly SessionManager _sessionManager;
    private readonly ExportService _exportService;

    private string _currentDirectory = string.Empty;

    [ObservableProperty]
    private string _statusText = "Ready";

    [ObservableProperty]
    private bool _isDryRun = false;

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

    [ObservableProperty]
    private bool _showToolbar = true;

    [ObservableProperty]
    private bool _showStatusBar = true;

    [ObservableProperty]
    private bool _isFullScreen;

    public MainViewModel()
    {
        _ruleEngine = new RuleEngine();
        _undoManager = new UndoManager();
        _collisionDetector = new CollisionDetector();
        _renameEngine = new RenameEngine(_undoManager, _collisionDetector);
        _fileSystemService = new FileSystemService();
        _metadataService = new MetadataExtractorService();
        _presetService = new PresetService();
        _sessionManager = new SessionManager(_fileSystemService);
        _exportService = new ExportService(_fileSystemService);

        CanUndo = _undoManager.CanUndo();
    }

    [RelayCommand]
    private async Task NewSessionAsync()
    {
        StatusText = "New session initiated";
        await Task.CompletedTask;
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

    [RelayCommand]
    private async Task SaveSessionCommand()
    {
        StatusText = "Save Session command not implemented (dialogs require Avalonia UI)";
        await Task.CompletedTask;
    }

    [RelayCommand]
    private async Task LoadSessionCommand()
    {
        StatusText = "Load Session command not implemented (dialogs require Avalonia UI)";
        await Task.CompletedTask;
    }

    private SessionData CreateSessionData()
    {
        return new SessionData
        {
            DirectoryPath = _currentDirectory,
            Files = FileEntries.Select(f => new FileEntryDto
            {
                OriginalPath = f.FileEntry.OriginalPath,
                OriginalName = f.FileEntry.OriginalName,
                Directory = f.FileEntry.Directory,
                Extension = f.FileEntry.Extension,
                Size = f.FileEntry.Size,
                LastModified = f.FileEntry.LastModified,
                RelativePath = f.FileEntry.RelativePath,
                ProposedName = f.FileEntry.ProposedName,
                IsSelected = f.FileEntry.IsSelected
            }).ToList(),
            Rules = _ruleEngine.Rules.Select(r => r.ToConfig()).ToList(),
            ShowToolbar = ShowToolbar,
            ShowStatusBar = ShowStatusBar,
            IsFullScreen = IsFullScreen
        };
    }

    private IRule? CreateRuleFromConfig(RuleConfig config)
    {
        return config.RuleType switch
        {
            nameof(FindAndReplaceRule) => new FindAndReplaceRule(),
            nameof(CaseTransformationRule) => new CaseTransformationRule(),
            nameof(EnumerationRule) => new EnumerationRule(),
            nameof(RegexRule) => new RegexRule(),
            _ => null
        };
    }

    [RelayCommand]
    private async Task ExitAsync()
    {
        StatusText = "Exiting application...";
        await Task.CompletedTask;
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
    private async Task RedoAsync()
    {
        StatusText = "Redo action initiated";
        await Task.CompletedTask;
    }

    [RelayCommand]
    private void CutAsync()
    {
        StatusText = "Cut action initiated";
    }

    [RelayCommand]
    private void CopyAsync()
    {
        StatusText = "Copy action initiated";
    }

    [RelayCommand]
    private void PasteAsync()
    {
        StatusText = "Paste action initiated";
    }

    [RelayCommand]
    private void SelectAllAsync()
    {
        StatusText = "Select all action initiated";
    }

    [RelayCommand]
    private void ToggleToolbarCommand()
    {
        ShowToolbar = !ShowToolbar;
        StatusText = ShowToolbar ? "Toolbar shown" : "Toolbar hidden";
    }

    [RelayCommand]
    private void ToggleStatusBarCommand()
    {
        ShowStatusBar = !ShowStatusBar;
        StatusText = ShowStatusBar ? "Status bar shown" : "Status bar hidden";
    }

    [RelayCommand]
    private void ToggleFullScreenCommand()
    {
        IsFullScreen = !IsFullScreen;
        StatusText = IsFullScreen ? "Full screen mode enabled" : "Full screen mode disabled";
    }

    [RelayCommand]
    private void PreviewChangesAsync()
    {
        StatusText = "Preview changes initiated";
    }

    [RelayCommand]
    private void ResetPreview()
    {
        StatusText = "Preview reset";
    }

    [RelayCommand]
    private void ShowOptions()
    {
        StatusText = "Options dialog shown";
    }

    [RelayCommand]
    private void ShowPreferences()
    {
        StatusText = "Preferences dialog shown";
    }

    [RelayCommand]
    private void ShowExtensions()
    {
        StatusText = "Extensions dialog shown";
    }

    [RelayCommand]
    private void ShowDocumentation()
    {
        StatusText = "Documentation opened";
    }

    [RelayCommand]
    private void ShowAbout()
    {
        StatusText = "About dialog shown";
    }

    [RelayCommand]
    private void ToggleDryRun()
    {
        IsDryRun = !IsDryRun;
        StatusText = IsDryRun ? "Dry run mode enabled" : "Dry run mode disabled";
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
        var results = IsDryRun
            ? await new DryRunEngine(_undoManager, _collisionDetector).ExecuteAsync(files)
            : await _renameEngine.ExecuteAsync(files);

        var errors = results.Count(r => r.Status == RenameStatus.Error);
        var warnings = results.Count(r => r.Status == RenameStatus.Warning);

        StatusText = $"{(IsDryRun ? "Dry run" : "Rename")} complete: {results.Count - errors - warnings} OK, {warnings} warnings, {errors} errors";
        CanUndo = _undoManager.CanUndo();
    }

    [RelayCommand]
    private async Task ExportChangeLog()
    {
        var dialog = new SaveFileDialog
        {
            Title = "Export Change Log",
            Filters = new List<FileDialogFilter>
            {
                new FileDialogFilter { Name = "Text Files", Extensions = { "txt" } }
            },
            DefaultExtension = "txt"
        };

        var lifetime = (IClassicDesktopStyleApplicationLifetime)App.Current!.ApplicationLifetime!;
        var result = await dialog.ShowAsync(lifetime!.MainWindow!);
        if (result != null)
        {
            var files = FileEntries.Select(f => f.FileEntry).ToList();
            await _exportService.ExportAsync(files, result, ExportService.ExportFormat.ChangeLog);
            StatusText = $"Change log exported to {result}";
        }
    }

    [RelayCommand]
    private async Task ExportFileListAsync()
    {
        if (string.IsNullOrEmpty(_currentDirectory) || !FileEntries.Any())
            return;

        var dialog = new SaveFileDialog
        {
            Title = "Export File List",
            Filters = new List<FileDialogFilter>
            {
                new FileDialogFilter { Name = "JSON Files", Extensions = { "json" } },
                new FileDialogFilter { Name = "CSV Files", Extensions = { "csv" } },
                new FileDialogFilter { Name = "Text Files", Extensions = { "txt" } }
            },
            DefaultExtension = "txt"
        };

        var lifetime = (IClassicDesktopStyleApplicationLifetime)App.Current!.ApplicationLifetime!;
        var result = await dialog.ShowAsync(lifetime!.MainWindow!);
        if (result != null)
        {
            var files = FileEntries.Select(f => f.FileEntry).ToList();
            var ext = Path.GetExtension(result).ToLowerInvariant();
            var format = ext switch
            {
                ".json" => ExportService.ExportFormat.Json,
                ".csv" => ExportService.ExportFormat.Csv,
                _ => ExportService.ExportFormat.Text
            };

            await _exportService.ExportAsync(files, result, format);
            StatusText = $"File list exported to {result}";
        }
    }

    [RelayCommand]
    private void AddRule()
    {
        var rule = new FindAndReplaceRule();
        _ruleEngine.AddRule(rule);
        Rules.Add(new RuleViewModel(rule));
        ApplyRulesToAll();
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
}
