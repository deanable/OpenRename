using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenRename.Core.Engine;
using OpenRename.Core.Models;
using Xunit;

namespace OpenRename.Core.Tests;

public class DryRunEngineTests
{
    [Fact]
    public async Task DryRunEngine_ReturnsSuccessResults_WithoutModifyingFiles()
    {
        // Arrange
        var undoManager = new UndoManager();
        var collisionDetector = new CollisionDetector();
        var dryRunEngine = new DryRunEngine(undoManager, collisionDetector);

        var files = new List<FileEntry>
        {
            new FileEntry(@"C:\temp\test1.txt") { ProposedName = "renamed1.txt", IsSelected = true },
            new FileEntry(@"C:\temp\test2.txt") { ProposedName = "renamed2.txt", IsSelected = true }
        };

        // Act
        var results = await dryRunEngine.ExecuteAsync(files, CancellationToken.None);

        // Assert
        Assert.Equal(2, results.Count);
        Assert.All(results, r => Assert.Equal(RenameStatus.Ok, r.Status));
        Assert.Equal(@"C:\temp\test1.txt", results[0].File.OriginalPath);
        Assert.Equal(@"C:\temp\renamed1.txt", results[0].File.GetFullPath());
        Assert.Equal(@"C:\temp\test2.txt", results[1].File.OriginalPath);
        Assert.Equal(@"C:\temp\renamed2.txt", results[1].File.GetFullPath());

        // Verify no files were actually moved (this is implicit in dry-run)
        // Verify undo manager is unchanged
        Assert.False(undoManager.CanUndo());
    }

    [Fact]
    public async Task DryRunEngine_DetectsCollisionsAndReturnsErrors()
    {
        // Arrange
        var undoManager = new UndoManager();
        var collisionDetector = new CollisionDetector();
        var dryRunEngine = new DryRunEngine(undoManager, collisionDetector);

        var files = new List<FileEntry>
        {
            new FileEntry(@"C:\temp\test1.txt") { ProposedName = "same.txt", IsSelected = true },
            new FileEntry(@"C:\temp\test2.txt") { ProposedName = "same.txt", IsSelected = true } // Duplicate name
        };

        // Act
        var results = await dryRunEngine.ExecuteAsync(files, CancellationToken.None);

        // Assert
        Assert.Equal(2, results.Count);
        Assert.All(results, r => Assert.Equal(RenameStatus.Warning, r.Status)); // Collision detector returns warnings for duplicates
        Assert.Contains(results, r => r.StatusMessage.Contains("Duplicate name in batch"));
    }

    [Fact]
    public async Task DryRunEngine_RespectsCancellationToken()
    {
        // Arrange
        var undoManager = new UndoManager();
        var collisionDetector = new CollisionDetector();
        var dryRunEngine = new DryRunEngine(undoManager, collisionDetector);

        var files = new List<FileEntry>
        {
            new FileEntry(@"C:\temp\test1.txt") { ProposedName = "renamed1.txt", IsSelected = true },
            new FileEntry(@"C:\temp\test2.txt") { ProposedName = "renamed2.txt", IsSelected = true },
            new FileEntry(@"C:\temp\test3.txt") { ProposedName = "renamed3.txt", IsSelected = true }
        };

        // Use a cancellation token that will be cancelled immediately
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act
        var results = await dryRunEngine.ExecuteAsync(files, cts.Token);

        // Assert
        Assert.Empty(results); // Should return empty list when cancelled immediately
    }
}