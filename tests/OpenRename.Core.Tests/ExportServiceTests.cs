using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRename.Core.Models;
using OpenRename.Core.Services;
using Xunit;

namespace OpenRename.Core.Tests;

public class ExportServiceTests
{
    private readonly ExportService _exportService;
    private readonly string _tempDir;

    public ExportServiceTests()
    {
        var fileSystemService = new FileSystemService();
        _exportService = new ExportService(fileSystemService);
        _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempDir);
    }

    private List<FileEntry> SampleFiles()
    {
        var file1 = new FileEntry(Path.Combine(_tempDir, "file1.txt")) { ProposedName = "file1_renamed.txt" };
        var file2 = new FileEntry(Path.Combine(_tempDir, "file2.txt")) { ProposedName = "file2_renamed.txt" };
        return new List<FileEntry> { file1, file2 };
    }

    [Fact]
    public void ExportAsText_ProducesOneFilenamePerLine()
    {
        var files = SampleFiles();
        var result = _exportService.ExportAsText(files);
        var lines = result.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(2, lines.Length);
        Assert.Contains("file1.txt", lines[0]);
        Assert.Contains("file2.txt", lines[1]);
    }

    [Fact]
    public void ExportAsJson_ProducesValidJsonArray()
    {
        var files = SampleFiles();
        var json = _exportService.ExportAsJson(files);
        Assert.StartsWith("[", json);
        Assert.EndsWith("]", json);
        // Simple deserialization check
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<List<FileEntry>>(json);
        Assert.NotNull(deserialized);
        Assert.Equal(2, deserialized!.Count);
    }

    [Fact]
    public void ExportAsCsv_ContainsHeaderAndRows()
    {
        var files = SampleFiles();
        var csv = _exportService.ExportAsCsv(files);
        var lines = csv.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(3, lines.Length); // header + 2 rows
        Assert.Contains("OriginalPath,OriginalName,ProposedName,Size,LastModified", lines[0]);
        Assert.Contains("file1_renamed.txt", lines[1]);
        Assert.Contains("file2_renamed.txt", lines[2]);
    }

    [Fact]
    public void ExportChangeLog_ProducesHumanReadableLog()
    {
        var files = SampleFiles();
        var log = _exportService.ExportChangeLog(files);
        Assert.Contains("=== OpenRename Change Log ===", log);
        Assert.Contains("→ file1.txt", log);
        Assert.Contains("From: file1.txt", log);
        Assert.Contains("To:   file1_renamed.txt", log);
    }

    [Fact]
    public async Task ExportAsync_WritesFile_WithCorrectExtension()
    {
        var files = SampleFiles();
        var outputPath = Path.Combine(_tempDir, "export.txt");
        await _exportService.ExportAsync(files, outputPath, ExportService.ExportFormat.Text);
        Assert.True(File.Exists(outputPath));
        var content = await File.ReadAllTextAsync(outputPath);
        Assert.Contains("file1.txt", content);
        Assert.Contains("file2.txt", content);
    }

    // Cleanup temporary directory after tests
    ~ExportServiceTests()
    {
        try
        {
            Directory.Delete(_tempDir, true);
        }
        catch { /* ignore */ }
    }
}
