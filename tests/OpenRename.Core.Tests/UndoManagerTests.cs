using System;
using System.IO;
using System.Threading.Tasks;
using OpenRename.Core.Engine;
using OpenRename.Core.Models;
using Xunit;

namespace OpenRename.Core.Tests;

public class UndoManagerTests : IDisposable
{
    private readonly string _tempDir;

    public UndoManagerTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "OpenRenameUndoTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    private UndoManager CreateManager() => new UndoManager(Path.Combine(_tempDir, "backups"))
    {
        IsPersistEnabled = false
    };

    /// <summary>Simulates a rename on disk and returns the record describing it.</summary>
    private UndoRecord CreateRenameRecord(string fromName, string toName)
    {
        var original = Path.Combine(_tempDir, fromName);
        var renamed = Path.Combine(_tempDir, toName);
        File.Move(original, renamed);
        return new UndoRecord
        {
            Description = $"Rename {fromName} -> {toName}",
            Entries = { new UndoEntry { OriginalPath = original, RenamedPath = renamed } }
        };
    }

    [Fact]
    public void NewManager_CanRedo_IsFalse()
    {
        var manager = CreateManager();
        Assert.False(manager.CanRedo());
        Assert.False(manager.CanUndo());
    }

    [Fact]
    public async Task RedoAsync_WithEmptyStack_ReturnsNull()
    {
        var manager = CreateManager();
        var result = await manager.RedoAsync();
        Assert.Null(result);
        Assert.False(manager.CanRedo());
    }

    [Fact]
    public async Task UndoThenRedo_RestoresRenamedFiles()
    {
        var manager = CreateManager();
        var fileA = Path.Combine(_tempDir, "a.txt");
        File.WriteAllText(fileA, "x");

        manager.Push(CreateRenameRecord("a.txt", "b.txt"));

        Assert.True(File.Exists(Path.Combine(_tempDir, "b.txt")));
        Assert.False(File.Exists(fileA));

        // Undo: b.txt -> a.txt
        var undoRecord = await manager.UndoAsync();
        Assert.NotNull(undoRecord);
        Assert.True(File.Exists(fileA));
        Assert.False(File.Exists(Path.Combine(_tempDir, "b.txt")));
        Assert.True(manager.CanRedo());
        Assert.False(manager.CanUndo());

        // Redo: a.txt -> b.txt
        var redoRecord = await manager.RedoAsync();
        Assert.NotNull(redoRecord);
        Assert.False(File.Exists(fileA));
        Assert.True(File.Exists(Path.Combine(_tempDir, "b.txt")));
        Assert.False(manager.CanRedo());
    }

    [Fact]
    public async Task UndoThenRedo_HandlesMultipleFilesInBatch()
    {
        var manager = CreateManager();
        File.WriteAllText(Path.Combine(_tempDir, "1.txt"), "x");
        File.WriteAllText(Path.Combine(_tempDir, "2.txt"), "x");

        var original1 = Path.Combine(_tempDir, "1.txt");
        var original2 = Path.Combine(_tempDir, "2.txt");
        var renamed1 = Path.Combine(_tempDir, "one.txt");
        var renamed2 = Path.Combine(_tempDir, "two.txt");
        File.Move(original1, renamed1);
        File.Move(original2, renamed2);

        manager.Push(new UndoRecord
        {
            Description = "Batch rename",
            Entries =
            {
                new UndoEntry { OriginalPath = original1, RenamedPath = renamed1 },
                new UndoEntry { OriginalPath = original2, RenamedPath = renamed2 }
            }
        });

        await manager.UndoAsync();
        Assert.True(File.Exists(original1));
        Assert.True(File.Exists(original2));
        Assert.False(File.Exists(renamed1));
        Assert.False(File.Exists(renamed2));

        await manager.RedoAsync();
        Assert.False(File.Exists(original1));
        Assert.False(File.Exists(original2));
        Assert.True(File.Exists(renamed1));
        Assert.True(File.Exists(renamed2));
    }

    [Fact]
    public async Task Push_ClearsRedoStack()
    {
        var manager = CreateManager();
        File.WriteAllText(Path.Combine(_tempDir, "a.txt"), "x");

        manager.Push(CreateRenameRecord("a.txt", "b.txt"));
        await manager.UndoAsync();
        Assert.True(manager.CanRedo());

        // A brand new batch invalidates any pending redo.
        File.WriteAllText(Path.Combine(_tempDir, "a.txt"), "x");
        manager.Push(CreateRenameRecord("a.txt", "c.txt"));

        Assert.False(manager.CanRedo());
        Assert.Null(await manager.RedoAsync());
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(_tempDir, true);
        }
        catch
        {
            // Ignore cleanup failures.
        }
    }
}