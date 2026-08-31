using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using OpenRename.Core.Models;
using OpenRename.Core.Services;

namespace OpenRename.Core.Services;

/// <summary>
/// Manages persistence of user sessions to disk.
/// </summary>
public class SessionManager
{
    private readonly string _sessionDirectory;
    private readonly FileSystemService _fileSystemService;

    /// <summary>
    /// Initializes a new instance of the <see cref="SessionManager"/> class.
    /// </summary>
    /// <param name="fileSystemService">The file system service for I/O operations.</param>
    /// <param name="sessionDirectory">Optional custom session directory. If null, uses platform-specific app data folder.</param>
    public SessionManager(FileSystemService fileSystemService, string? sessionDirectory = null)
    {
        _fileSystemService = fileSystemService ?? throw new ArgumentNullException(nameof(fileSystemService));

        if (string.IsNullOrEmpty(sessionDirectory))
        {
            // Use platform-specific app data folder for sessions
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            _sessionDirectory = Path.Combine(appData, "OpenRename", "Sessions");
        }
        else
        {
            _sessionDirectory = sessionDirectory;
        }

        // Ensure the session directory exists
        Directory.CreateDirectory(_sessionDirectory);
    }

    /// <summary>
    /// Saves the session data to the specified file path asynchronously.
    /// </summary>
    /// <param name="data">The session data to save.</param>
    /// <param name="path">The file path to save to.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task SaveSessionAsync(SessionData data, string path)
    {
        if (data == null)
            throw new ArgumentNullException(nameof(data));

        if (string.IsNullOrEmpty(path))
            throw new ArgumentException("Path cannot be null or empty.", nameof(path));

        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(path, json);
    }

    /// <summary>
    /// Loads session data from the specified file path asynchronously.
    /// </summary>
    /// <param name="path">The file path to load from.</param>
    /// <returns>The loaded session data, or null if the file does not exist or contains invalid data.</returns>
    public async Task<SessionData?> LoadSessionAsync(string path)
    {
        if (string.IsNullOrEmpty(path))
            throw new ArgumentException("Path cannot be null or empty.", nameof(path));

        if (!File.Exists(path))
            return null;

        try
        {
            var json = await File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<SessionData>(json);
        }
        catch (JsonException)
        {
            // Invalid JSON
            return null;
        }
        catch (IOException)
        {
            // File I/O error
            return null;
        }
    }

    /// <summary>
    /// Gets the most recent session files from the session directory.
    /// </summary>
    /// <returns>A list of up to 10 most recent session file paths, ordered by last write time descending.</returns>
    public List<string> GetRecentSessions()
    {
        if (!Directory.Exists(_sessionDirectory))
            return new List<string>();

        var files = Directory.GetFiles(_sessionDirectory, "*.json")
            .Select(f => new FileInfo(f))
            .OrderByDescending(f => f.LastWriteTime)
            .Take(10)
            .Select(f => f.FullName)
            .ToList();

        return files;
    }
}