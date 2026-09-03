using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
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
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using Avalonia.Threading;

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
    private readonly TextListingService _listingService;

    private string _currentDirectory = string.Empty;
    private readonly List<FileEntryViewModel> _allFileEntries = new();
    private List<FileEntryViewModel> _listingSnapshot = new();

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
    private bool _flattenSubdirs = true;

    [ObservableProperty]
    private bool _canUndo;

    [ObservableProperty]
    private bool _canRedo;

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
        _listingService = new TextListingService(_fileSystemService);
        _listingService.ListingChanged += OnListingChanged;
        Rules.CollectionChanged += OnRulesCollectionChanged;

        CanUndo = _undoManager.CanUndo();
        CanRedo = _undoManager.CanRedo();
    }

    [RelayCommand]
    private async Task NewSessionAsync()
    {
        _currentDirectory = string.Empty;
        _allFileEntries.Clear();
        FileEntries.Clear();
        _ruleEngine.ClearRules();
        Rules.Clear();
        _listingService.StopWatching();
        _listingSnapshot.Clear();
        FileInfoText = "0 files loaded";
        StatusText = "New session started";
        await Task.CompletedTask;
    }

    [RelayCommand]
    private async Task OpenFolderAsync()
    {
        var lifetime = (IClassicDesktopStyleApplicationLifetime)App.Current!.ApplicationLifetime!;
        var window = lifetime!.MainWindow!;

        var folders = await window.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Open Folder",
            AllowMultiple = false
        });

        if (folders.Count > 0)
        {
            LoadDirectory(folders[0].Path.LocalPath);
        }
    }

    [RelayCommand]
    private async Task SaveSession()
    {
        var lifetime = (IClassicDesktopStyleApplicationLifetime)App.Current!.ApplicationLifetime!;
        var window = lifetime!.MainWindow!;

        var file = await window.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save Session",
            SuggestedFileName = "session",
            DefaultExtension = "json",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("JSON Files") { Patterns = new[] { "*.json" } }
            }
        });

        if (file != null)
        {
            await SaveSessionToFileAsync(file.Path.LocalPath);
            StatusText = $"Session saved to {file.Path.LocalPath}";
        }
    }

    /// <summary>Saves the current session (files, rules, UI flags) to a specific file path.</summary>
    public async Task SaveSessionToFileAsync(string path)
    {
        await _sessionManager.SaveSessionAsync(CreateSessionData(), path);
    }

    /// <summary>Loads a session from a specific file path; returns false if the file is missing or invalid.</summary>
    public async Task<bool> LoadSessionFromFileAsync(string path)
    {
        var data = await _sessionManager.LoadSessionAsync(path);
        if (data == null)
            return false;

        ApplySession(data);
        return true;
    }

    [RelayCommand]
    private async Task LoadSession()
    {
        var lifetime = (IClassicDesktopStyleApplicationLifetime)App.Current!.ApplicationLifetime!;
        var window = lifetime!.MainWindow!;

        var files = await window.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Load Session",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("JSON Files") { Patterns = new[] { "*.json" } }
            }
        });

        if (files.Count > 0)
        {
            var loaded = await LoadSessionFromFileAsync(files[0].Path.LocalPath);
            StatusText = loaded
                ? $"Session loaded from {files[0].Path.LocalPath}"
                : "Failed to load session";
        }
    }

    private void ApplySession(SessionData data)
    {
        _currentDirectory = data.DirectoryPath;

        _allFileEntries.Clear();
        foreach (var dto in data.Files)
        {
            var entry = new FileEntry(
                Guid.NewGuid().ToString(),
                dto.OriginalName,
                dto.OriginalPath,
                dto.Directory,
                dto.Extension,
                dto.Size,
                dto.LastModified)
            {
                ProposedName = dto.ProposedName,
                RelativePath = dto.RelativePath,
                IsSelected = dto.IsSelected
            };
            _allFileEntries.Add(new FileEntryViewModel(entry));
        }
        ApplySearchFilter();

        _ruleEngine.ClearRules();
        Rules.Clear();
        foreach (var config in data.Rules.OrderBy(r => r.Order))
        {
            var rule = CreateRuleFromConfig(config);
            if (rule != null)
            {
                rule.LoadFromConfig(config);
                _ruleEngine.AddRule(rule);
                Rules.Add(new RuleViewModel(rule));
            }
        }

        ShowToolbar = data.ShowToolbar;
        ShowStatusBar = data.ShowStatusBar;
        IsFullScreen = data.IsFullScreen;

        ApplyRulesToAll();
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
            nameof(TextManipulationRule) => new TextManipulationRule(),
            nameof(RegexRule) => new RegexRule(),
            _ => null
        };
    }

    [RelayCommand]
    private void Exit()
    {
        if (App.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime lifetime)
        {
            lifetime.Shutdown();
        }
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
        var record = await _undoManager.RedoAsync();
        if (record != null)
        {
            StatusText = $"Redone: {record.Description}";
            CanRedo = _undoManager.CanRedo();
            LoadDirectory(_currentDirectory);
        }
    }

    [RelayCommand]
    private void Cut()
    {
        StatusText = "Cut action initiated";
    }

    [RelayCommand]
    private void Copy()
    {
        StatusText = "Copy action initiated";
    }

    [RelayCommand]
    private void Paste()
    {
        StatusText = "Paste action initiated";
    }

    [RelayCommand]
    private void SelectAll()
    {
        StatusText = "Select all action initiated";
    }

    [RelayCommand]
    private void ToggleToolbar()
    {
        ShowToolbar = !ShowToolbar;
        StatusText = ShowToolbar ? "Toolbar shown" : "Toolbar hidden";
    }

    [RelayCommand]
    private void ToggleStatusBar()
    {
        ShowStatusBar = !ShowStatusBar;
        StatusText = ShowStatusBar ? "Status bar shown" : "Status bar hidden";
    }

    [RelayCommand]
    private void ToggleFullScreen()
    {
        IsFullScreen = !IsFullScreen;
        StatusText = IsFullScreen ? "Full screen mode enabled" : "Full screen mode disabled";
    }

    [RelayCommand]
    private void PreviewChanges()
    {
        var changed = _allFileEntries.Count(f => f.HasChanges);
        StatusText = changed == 0
            ? "No changes to preview"
            : $"{changed} of {_allFileEntries.Count} files will be renamed";
    }

    [RelayCommand]
    private void ResetPreview()
    {
        foreach (var file in _allFileEntries)
        {
            file.ProposedName = file.OriginalName;
        }
        StatusText = "Preview reset";
    }

    [RelayCommand]
    private void Options()
    {
        StatusText = "Options dialog shown";
    }

    [RelayCommand]
    private void Preferences()
    {
        StatusText = "Preferences dialog shown";
    }

    [RelayCommand]
    private void Extensions()
    {
        StatusText = "Extensions dialog shown";
    }

    [RelayCommand]
    private void Documentation()
    {
        StatusText = "Documentation opened";
    }

    [RelayCommand]
    private void About()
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
            recursive: FlattenSubdirs,
            extensionFilter: ExtensionFilter);

        _allFileEntries.Clear();
        foreach (var file in files)
        {
            _allFileEntries.Add(new FileEntryViewModel(file));
        }
        ApplySearchFilter();

        StatusText = $"Loaded {_allFileEntries.Count} files from {Path.GetFileName(path)}";

        ApplyRulesToAll();
    }

    private void ApplySearchFilter()
    {
        FileEntries.Clear();
        IEnumerable<FileEntryViewModel> visible = _allFileEntries;
        if (!string.IsNullOrWhiteSpace(SearchFilter))
        {
            visible = _allFileEntries.Where(f =>
                f.OriginalName.Contains(SearchFilter, StringComparison.OrdinalIgnoreCase) ||
                f.ProposedName.Contains(SearchFilter, StringComparison.OrdinalIgnoreCase));
        }

        foreach (var file in visible)
        {
            FileEntries.Add(file);
        }

        FileInfoText = $"{FileEntries.Count} files loaded";
    }

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.PropertyName is nameof(ExtensionFilter) or nameof(FlattenSubdirs))
        {
            if (!string.IsNullOrEmpty(_currentDirectory))
            {
                LoadDirectory(_currentDirectory);
            }
        }
        else if (e.PropertyName == nameof(SearchFilter))
        {
            ApplySearchFilter();
        }
    }

    [RelayCommand]
    private void ApplyRules()
    {
        ApplyRulesToAll();
        StatusText = $"Applied {Rules.Count} rules to {_allFileEntries.Count} files";
    }

    private void ApplyRulesToAll()
    {
        _ruleEngine.ResetRuleState();

        foreach (var file in _allFileEntries)
        {
            file.ProposedName = _ruleEngine.ApplyRules(file.OriginalName, file.FileEntry);
            file.UpdateStatus(_collisionDetector.DetectCollisions(new List<FileEntry> { file.FileEntry }));
        }
    }

    private void OnRulesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
        {
            foreach (RuleViewModel rule in e.NewItems)
                rule.PropertyChanged += OnRulePropertyChanged;
        }

        if (e.OldItems != null)
        {
            foreach (RuleViewModel rule in e.OldItems)
                rule.PropertyChanged -= OnRulePropertyChanged;
        }
    }

    private void OnRulePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        // Live preview: any rule edit re-applies the chain to every file.
        ApplyRulesToAll();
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
        CanRedo = _undoManager.CanRedo();
    }

    [RelayCommand]
    private async Task GenerateTextListingAsync()
    {
        if (!_allFileEntries.Any())
        {
            StatusText = "No files to generate listing";
            return;
        }

        // Snapshot the current full file list; lines in the listing correspond
        // 1:1 (by position) to this snapshot for re-import.
        _listingSnapshot = new List<FileEntryViewModel>(_allFileEntries);

        var path = await _listingService.CreateListingAsync(
            _listingSnapshot.Select(f => f.FileEntry).ToList(),
            _currentDirectory);

        StatusText = $"Listing saved to {path} - opening in external editor...";

        // Open the listing in the default editor for .txt files.
        try
        {
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            StatusText = $"Listing saved to {path} but could not open editor: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task ReimportListingAsync()
    {
        await ReimportListingInternalAsync(showStatus: true);
    }

    private void OnListingChanged(object? sender, EventArgs e)
    {
        // Watcher events arrive on a thread-pool thread; marshal to the UI thread.
        Dispatcher.UIThread.Post(() => _ = ReimportListingInternalAsync(showStatus: true));
    }

    private async Task ReimportListingInternalAsync(bool showStatus)
    {
        if (!_listingService.IsActive || _listingSnapshot.Count == 0)
        {
            if (showStatus)
                StatusText = "No active text listing to import";
            return;
        }

        var lines = await _listingService.ReadLinesAsync();
        if (lines.Count == 0)
        {
            if (showStatus)
                StatusText = "Listing is empty - nothing to import";
            return;
        }

        // Position-based mapping: line i becomes the proposed name of file i.
        var count = Math.Min(lines.Count, _listingSnapshot.Count);
        for (var i = 0; i < count; i++)
        {
            _listingSnapshot[i].ProposedName = lines[i];
        }

        foreach (var file in _allFileEntries)
        {
            file.UpdateStatus(_collisionDetector.DetectCollisions(new List<FileEntry> { file.FileEntry }));
        }
        ApplySearchFilter();

        var delta = lines.Count - _listingSnapshot.Count;
        StatusText = delta switch
        {
            0 => $"Re-imported {count} names from editor",
            > 0 => $"Re-imported {count} names ({delta} extra line(s) ignored)",
            _ => $"Re-imported {count} names ({-delta} file(s) left unchanged)"
        };
    }

    [RelayCommand]
    private async Task ExportChangeLog()
    {
        var lifetime = (IClassicDesktopStyleApplicationLifetime)App.Current!.ApplicationLifetime!;
        var window = lifetime!.MainWindow!;

        var file = await window.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Export Change Log",
            SuggestedFileName = "changelog",
            DefaultExtension = "txt",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("Text Files") { Patterns = new[] { "*.txt" } }
            }
        });

        if (file != null)
        {
            var files = FileEntries.Select(f => f.FileEntry).ToList();
            var path = file.Path.LocalPath;
            await _exportService.ExportAsync(files, path, ExportService.ExportFormat.ChangeLog);
            StatusText = $"Change log exported to {path}";
        }
    }

    [RelayCommand]
    private async Task ExportFileListAsync()
    {
        if (string.IsNullOrEmpty(_currentDirectory) || !FileEntries.Any())
            return;

        var lifetime = (IClassicDesktopStyleApplicationLifetime)App.Current!.ApplicationLifetime!;
        var window = lifetime!.MainWindow!;

        var file = await window.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Export File List",
            SuggestedFileName = "filelist",
            DefaultExtension = "txt",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("JSON Files") { Patterns = new[] { "*.json" } },
                new FilePickerFileType("CSV Files") { Patterns = new[] { "*.csv" } },
                new FilePickerFileType("Text Files") { Patterns = new[] { "*.txt" } }
            }
        });

        if (file != null)
        {
            var files = FileEntries.Select(f => f.FileEntry).ToList();
            var path = file.Path.LocalPath;
            var ext = Path.GetExtension(path).ToLowerInvariant();
            var format = ext switch
            {
                ".json" => ExportService.ExportFormat.Json,
                ".csv" => ExportService.ExportFormat.Csv,
                _ => ExportService.ExportFormat.Text
            };

            await _exportService.ExportAsync(files, path, format);
            StatusText = $"File list exported to {path}";
        }
    }

    [RelayCommand]
    private void AddRule()
    {
        AddRule(new FindAndReplaceRule());
    }

    /// <summary>Adds a rule of any type to the chain and refreshes the preview.</summary>
    public void AddRule(IRule rule)
    {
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
