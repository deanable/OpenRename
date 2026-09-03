using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using OpenRename.Core.Models;

namespace OpenRename.Core.Engine;

public class UndoManager
{
    private readonly Stack<UndoRecord> _undoStack = new();
    private readonly Stack<UndoRecord> _redoStack = new();
    private readonly string _backupDirectory;

    public int MaxHistory { get; set; } = 100;
    public bool IsPersistEnabled { get; set; } = true;

    public UndoManager(string? backupDirectory = null)
    {
        _backupDirectory = backupDirectory ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".openrename", "backups");
        Directory.CreateDirectory(_backupDirectory);
    }

    public void Push(UndoRecord record)
    {
        _undoStack.Push(record);
        _redoStack.Clear();

        // Trim stack if too large
        while (_undoStack.Count > MaxHistory)
        {
            var array = _undoStack.ToArray();
            _undoStack.Clear();
            for (int i = array.Length - 1; i >= 1; i--)
            {
                _undoStack.Push(array[i]);
            }
        }

        if (IsPersistEnabled)
        {
            _ = PersistAsync(record);
        }
    }

    public UndoRecord? Peek() => _undoStack.Count > 0 ? _undoStack.Peek() : null;

    public bool CanUndo() => _undoStack.Count > 0;

    public async Task<UndoRecord?> UndoAsync()
    {
        if (_undoStack.Count == 0)
            return null;

        var record = _undoStack.Pop();
        _redoStack.Push(record);

        // Reverse the renames
        foreach (var entry in record.Entries.AsEnumerable().Reverse())
        {
            try
            {
                if (File.Exists(entry.RenamedPath))
                {
                    File.Move(entry.RenamedPath, entry.OriginalPath);
                }
            }
            catch
            {
                // Log error but continue
            }
        }

        return record;
    }

    public bool CanRedo() => _redoStack.Count > 0;

    public async Task<UndoRecord?> RedoAsync()
    {
        if (_redoStack.Count == 0)
            return null;

        var record = _redoStack.Pop();

        // Re-apply the renames in the original order
        foreach (var entry in record.Entries)
        {
            try
            {
                if (File.Exists(entry.OriginalPath))
                {
                    File.Move(entry.OriginalPath, entry.RenamedPath);
                }
            }
            catch
            {
                // Log error but continue
            }
        }

        return record;
    }

    public List<UndoRecord> GetHistory()
    {
        return _undoStack.ToArray().ToList();
    }

    public async Task<List<UndoRecord>> LoadHistoryAsync()
    {
        var records = new List<UndoRecord>();
        
        try
        {
            if (Directory.Exists(_backupDirectory))
            {
                var files = Directory.GetFiles(_backupDirectory, "*.json")
                    .OrderByDescending(f => File.GetLastWriteTime(f))
                    .Take(MaxHistory);

                foreach (var file in files)
                {
                    var json = await File.ReadAllTextAsync(file);
                    var record = JsonSerializer.Deserialize<UndoRecord>(json);
                    if (record != null)
                        records.Add(record);
                }
            }
        }
        catch
        {
            // Return empty list on error
        }

        return records;
    }

    private async Task PersistAsync(UndoRecord record)
    {
        try
        {
            var filename = $"{record.BatchId:N}.json";
            var path = Path.Combine(_backupDirectory, filename);
            var json = JsonSerializer.Serialize(record, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(path, json);
        }
        catch
        {
            // Ignore persistence errors
        }
    }
}
