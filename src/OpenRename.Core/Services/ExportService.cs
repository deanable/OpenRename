using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using OpenRename.Core.Models;

namespace OpenRename.Core.Services;

public class ExportService
{
    private readonly FileSystemService _fileSystemService;

    public ExportService(FileSystemService fileSystemService)
    {
        _fileSystemService = fileSystemService;
    }

    public enum ExportFormat
    {
        Text,
        Json,
        Csv,
        ChangeLog
    }

    public string ExportAsText(List<FileEntry> files)
    {
        var lines = new List<string>();
        foreach (var file in files)
        {
            lines.Add(file.OriginalName);
        }
        return string.Join(Environment.NewLine, lines);
    }

    public string ExportAsJson(List<FileEntry> files)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        return JsonSerializer.Serialize(files, options);
    }

    public string ExportAsCsv(List<FileEntry> files)
    {
        var sb = new StringBuilder();

        // Header
        sb.AppendLine("OriginalPath,OriginalName,ProposedName,Size,LastModified");

        // Data rows
        foreach (var file in files)
        {
            sb.AppendLine($"\"{EscapeCsv(file.OriginalPath)}\",\"{EscapeCsv(file.OriginalName)}\",\"{EscapeCsv(file.ProposedName)}\",{file.Size},\"{file.LastModified:yyyy-MM-dd HH:mm:ss}\"");
        }

        return sb.ToString();
    }

    public string ExportChangeLog(List<FileEntry> files)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== OpenRename Change Log ===");
        sb.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"Total files: {files.Count}");
        sb.AppendLine();

        foreach (var file in files)
        {
            if (file.OriginalName == file.ProposedName)
            {
                sb.AppendLine($"✓ {file.OriginalName} - No changes");
            }
            else
            {
                sb.AppendLine($"→ {file.OriginalName}");
                sb.AppendLine($"  From: {file.OriginalName}");
                sb.AppendLine($"  To:   {file.ProposedName}");
                sb.AppendLine();
            }
        }

        return sb.ToString();
    }

    public async Task ExportAsync(List<FileEntry> files, string outputPath, ExportFormat format)
    {
        if (files == null || files.Count == 0)
        {
            throw new ArgumentException("No files to export");
        }

        if (string.IsNullOrWhiteSpace(outputPath))
        {
            throw new ArgumentException("Output path cannot be empty");
        }

        string content = format switch
        {
            ExportFormat.Text => ExportAsText(files),
            ExportFormat.Json => ExportAsJson(files),
            ExportFormat.Csv => ExportAsCsv(files),
            ExportFormat.ChangeLog => ExportChangeLog(files),
            _ => throw new ArgumentOutOfRangeException(nameof(format), format, null)
        };

        // Ensure directory exists
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await File.WriteAllTextAsync(outputPath, content);
    }

    private string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        // Escape quotes by doubling them
        return value.Replace("\"", "\"\"")
            .Replace("\r", " ")
            .Replace("\n", " ");
    }
}