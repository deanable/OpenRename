using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using OpenRename.Core.Models;

namespace OpenRename.Core.Services;

/// <summary>
/// Manages the text-based directory listing workflow: exports filenames to a
/// temporary text file, watches it for external edits, and parses edited lines
/// back so they can be re-imported as proposed names.
/// </summary>
public class TextListingService : IDisposable
{
    private readonly FileSystemService _fileSystemService;
    private FileSystemWatcher? _watcher;
    private CancellationTokenSource? _debounceCts;
    private string _listingPath = string.Empty;
    private string _baseDirectory = string.Empty;

    /// <summary>
    /// Raised (debounced) when the listing file changes on disk, e.g. after the
    /// user saves it in an external text editor.
    /// </summary>
    public event EventHandler? ListingChanged;

    /// <summary>Full path of the current listing file, or empty if none is active.</summary>
    public string ListingPath => _listingPath;

    /// <summary>True when a listing file is being watched.</summary>
    public bool IsActive => _listingPath.Length > 0;

    public TextListingService(FileSystemService fileSystemService)
    {
        _fileSystemService = fileSystemService ?? throw new ArgumentNullException(nameof(fileSystemService));
    }

    /// <summary>
    /// Creates a new listing file in a known temp location, writes one filename
    /// per line, and starts watching it for external edits.
    /// </summary>
    public async Task<string> CreateListingAsync(
        IReadOnlyList<FileEntry> files,
        string baseDirectory,
        TextListingFormat format = TextListingFormat.FilenamesOnly,
        bool includeMetadata = false)
    {
        StopWatching();

        var dir = Path.Combine(Path.GetTempPath(), "OpenRename", "Listings");
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, $"listing-{Guid.NewGuid():N}.txt");

        var content = _fileSystemService.GenerateTextListing(files.ToList(), format, includeMetadata);
        await File.WriteAllTextAsync(path, content);

        _listingPath = path;
        _baseDirectory = baseDirectory;
        StartWatching();

        return path;
    }

    /// <summary>
    /// Reads the current listing content back as trimmed, non-empty lines.
    /// Lines correspond 1:1 (by position) to the files that were exported.
    /// </summary>
    public async Task<List<string>> ReadLinesAsync()
    {
        if (!File.Exists(_listingPath))
            return new List<string>();

        var content = await File.ReadAllTextAsync(_listingPath);
        return content
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .Where(l => l.Length > 0)
            .ToList();
    }

    /// <summary>
    /// Parses the listing back into <see cref="FileEntry"/> instances for files
    /// that still exist in the base directory.
    /// </summary>
    public List<FileEntry> ParseListing()
    {
        if (!File.Exists(_listingPath))
            return new List<FileEntry>();

        var content = File.ReadAllText(_listingPath);
        return _fileSystemService.ParseTextListing(content, _baseDirectory);
    }

    /// <summary>Stops watching the listing file.</summary>
    public void StopWatching()
    {
        _debounceCts?.Cancel();
        _debounceCts?.Dispose();
        _debounceCts = null;
        _watcher?.Dispose();
        _watcher = null;
    }

    private void StartWatching()
    {
        _watcher = new FileSystemWatcher(Path.GetDirectoryName(_listingPath)!)
        {
            Filter = Path.GetFileName(_listingPath),
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.FileName
        };
        _watcher.Changed += OnListingFileChanged;
        _watcher.Created += OnListingFileChanged;
        _watcher.Renamed += OnListingFileRenamed;
        _watcher.EnableRaisingEvents = true;
    }

    private void OnListingFileRenamed(object sender, RenamedEventArgs e)
    {
        // Editors (e.g. VS Code) often save via a temp file + rename; treat a
        // rename onto our listing path as a change.
        if (string.Equals(e.Name, Path.GetFileName(_listingPath), StringComparison.OrdinalIgnoreCase))
            OnListingFileChanged(sender, e);
    }

    private void OnListingFileChanged(object? sender, FileSystemEventArgs e)
    {
        _debounceCts?.Cancel();
        _debounceCts?.Dispose();
        _debounceCts = new CancellationTokenSource();
        var token = _debounceCts.Token;

        _ = DebounceRaiseAsync(token);
    }

    private async Task DebounceRaiseAsync(CancellationToken token)
    {
        try
        {
            // A single editor save can fire several watcher events; collapse
            // them into one ListingChanged after a short quiet period.
            await Task.Delay(400, token);
            ListingChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (TaskCanceledException)
        {
            // A newer event superseded this one.
        }
    }

    public void Dispose()
    {
        StopWatching();
        GC.SuppressFinalize(this);
    }
}