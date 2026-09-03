using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using OpenRename.Core.Models;
using OpenRename.Core.Services;
using Xunit;

namespace OpenRename.Core.Tests;

public class TextListingServiceTests : IDisposable
{
    private readonly string _baseDir;
    private readonly FileSystemService _fileSystemService;

    public TextListingServiceTests()
    {
        _baseDir = Path.Combine(Path.GetTempPath(), "OpenRenameTextListingTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_baseDir);
        _fileSystemService = new FileSystemService();
    }

    private List<FileEntry> CreateSampleFiles()
    {
        var files = new List<FileEntry>();
        foreach (var name in new[] { "episode_01_raw.mov", "episode_02_raw.mov", "bonus_featurette.mp4" })
        {
            var path = Path.Combine(_baseDir, name);
            File.WriteAllText(path, "test");
            files.Add(new FileEntry(path));
        }
        return files;
    }

    [Fact]
    public async Task CreateListingAsync_WritesOneFilenamePerLine()
    {
        using var service = new TextListingService(_fileSystemService);
        var files = CreateSampleFiles();

        var path = await service.CreateListingAsync(files, _baseDir);

        Assert.True(File.Exists(path));
        Assert.True(service.IsActive);
        Assert.Equal(path, service.ListingPath);

        var lines = (await File.ReadAllLinesAsync(path))
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .Select(l => l.Trim())
            .ToArray();
        Assert.Equal(new[] { "episode_01_raw.mov", "episode_02_raw.mov", "bonus_featurette.mp4" }, lines);
    }

    [Fact]
    public async Task ReadLinesAsync_ReturnsTrimmedNonEmptyLines()
    {
        using var service = new TextListingService(_fileSystemService);
        var files = CreateSampleFiles();
        await service.CreateListingAsync(files, _baseDir);

        await File.WriteAllTextAsync(service.ListingPath, "  a.txt  \r\n\r\nb.txt\n   \nc.mp4");

        var lines = await service.ReadLinesAsync();
        Assert.Equal(new[] { "a.txt", "b.txt", "c.mp4" }, lines);
    }

    [Fact]
    public async Task ParseListing_ReturnsEntriesForExistingFiles()
    {
        using var service = new TextListingService(_fileSystemService);
        var files = CreateSampleFiles();
        await service.CreateListingAsync(files, _baseDir);

        var parsed = service.ParseListing();

        Assert.Equal(3, parsed.Count);
        Assert.Equal("episode_01_raw.mov", parsed[0].OriginalName);
        Assert.Equal(_baseDir, parsed[0].Directory);
    }

    [Fact]
    public async Task ListingChanged_Raises_AfterExternalEdit()
    {
        using var service = new TextListingService(_fileSystemService);
        var files = CreateSampleFiles();
        await service.CreateListingAsync(files, _baseDir);

        var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        service.ListingChanged += (_, _) => tcs.TrySetResult(true);

        await File.WriteAllTextAsync(service.ListingPath, "renamed_episode.mov\n");

        var completed = await Task.WhenAny(tcs.Task, Task.Delay(10_000));
        Assert.True(tcs.Task.IsCompleted, "ListingChanged was not raised after the listing file was edited.");
    }

    [Fact]
    public async Task StopWatching_StopsRaisingListingChanged()
    {
        using var service = new TextListingService(_fileSystemService);
        var files = CreateSampleFiles();
        await service.CreateListingAsync(files, _baseDir);
        service.StopWatching();

        var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        service.ListingChanged += (_, _) => tcs.TrySetResult(true);

        await File.WriteAllTextAsync(service.ListingPath, "edited.txt\n");

        var completed = await Task.WhenAny(tcs.Task, Task.Delay(2_000));
        Assert.False(tcs.Task.IsCompleted, "ListingChanged should not be raised after StopWatching.");
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(_baseDir, true);
        }
        catch
        {
            // Ignore cleanup failures.
        }
    }
}