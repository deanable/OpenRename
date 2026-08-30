using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OpenRename.Core.Engine;
using OpenRename.Core.Models;

namespace OpenRename.Core.Engine;

public class DryRunEngine
{
    private readonly UndoManager _undoManager;
    private readonly CollisionDetector _collisionDetector;

    public DryRunEngine(UndoManager undoManager, CollisionDetector collisionDetector)
    {
        _undoManager = undoManager;
        _collisionDetector = collisionDetector;
    }

    public async Task<List<RenameResult>> ExecuteAsync(
        List<FileEntry> files,
        CancellationToken cancellationToken = default)
    {
        var selectedFiles = files.Where(f => f.IsSelected && f.OriginalName != f.ProposedName).ToList();

        // Pre-flight collision check using the existing CollisionDetector
        var collisionResults = _collisionDetector.DetectCollisions(files);
        if (collisionResults.Any(r => r.Status == RenameStatus.Error))
        {
            return collisionResults;
        }

        // Create undo record for preview purposes (but don't actually push to undo manager)
        var undoEntry = new UndoRecord
        {
            Description = $"Dry run: Rename {selectedFiles.Count} files",
            Timestamp = DateTime.UtcNow
        };

        var results = new List<RenameResult>();
        int completed = 0;
        foreach (var file in selectedFiles)
        {
            if (cancellationToken.IsCancellationRequested)
                break;

            try
            {
                // In dry-run mode, we simulate success without touching the filesystem
                // Add to undo record for preview purposes
                undoEntry.Entries.Add(new UndoEntry
                {
                    OriginalPath = file.OriginalPath,
                    RenamedPath = file.GetFullPath(),
                    OriginalHash = string.Empty // Not calculated in dry-run
                });

                // Use the collision result for this file if it exists, otherwise Ok
                var collisionResult = collisionResults.FirstOrDefault(r => r.File.OriginalPath == file.OriginalPath);
                results.Add(collisionResult ?? RenameResult.Ok(file));
            }
            catch (Exception ex)
            {
                results.Add(RenameResult.Error(file, ex.Message));
            }

            completed++;
        }

        // Note: We don't actually push to the undo manager in dry-run mode
        // The undoEntry is created only for preview/validation purposes

        return results;
    }
}