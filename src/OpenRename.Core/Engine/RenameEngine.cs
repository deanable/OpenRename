using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using OpenRename.Core.Models;

namespace OpenRename.Core.Engine;

public class RenameEngine
{
    private readonly UndoManager _undoManager;
    private readonly CollisionDetector _collisionDetector;

    public RenameEngine(UndoManager undoManager, CollisionDetector collisionDetector)
    {
        _undoManager = undoManager;
        _collisionDetector = collisionDetector;
    }

    public event Action<int, int, string>? ProgressChanged;

    public async Task<List<RenameResult>> ExecuteAsync(
        List<FileEntry> files,
        bool dryRun = false,
        CancellationToken cancellationToken = default)
    {
        var results = new List<RenameResult>();
        var selectedFiles = files.Where(f => f.IsSelected && f.OriginalName != f.ProposedName).ToList();

        // Pre-flight collision check
        var collisionResults = _collisionDetector.DetectCollisions(files);
        if (collisionResults.Any(r => r.Status == RenameStatus.Error))
        {
            return collisionResults;
        }

        var undoEntry = new UndoRecord
        {
            Description = $"Rename {selectedFiles.Count} files",
            Timestamp = DateTime.UtcNow
        };

        int completed = 0;
        foreach (var file in selectedFiles)
        {
            if (cancellationToken.IsCancellationRequested)
                break;

            try
            {
                if (dryRun)
                {
                    results.Add(RenameResult.Ok(file));
                }
                else
                {
                    // Calculate pre-rename hash
                    var hash = await CalculateHashAsync(file.OriginalPath);

                    // Execute rename
                    var newPath = file.GetFullPath();
                    await Task.Run(() => File.Move(file.OriginalPath, newPath), cancellationToken);

                    undoEntry.Entries.Add(new UndoEntry
                    {
                        OriginalPath = file.OriginalPath,
                        RenamedPath = newPath,
                        OriginalHash = hash
                    });

                    results.Add(RenameResult.Ok(file));
                }
            }
            catch (Exception ex)
            {
                results.Add(RenameResult.Error(file, ex.Message));
            }

            completed++;
            ProgressChanged?.Invoke(completed, selectedFiles.Count, file.ProposedName);
        }

        if (!dryRun && undoEntry.Entries.Any())
        {
            _undoManager.Push(undoEntry);
        }

        return results;
    }

    private static async Task<string> CalculateHashAsync(string filePath)
    {
        using var sha256 = SHA256.Create();
        using var stream = File.OpenRead(filePath);
        var hash = await sha256.ComputeHashAsync(stream);
        return Convert.ToHexString(hash);
    }
}
