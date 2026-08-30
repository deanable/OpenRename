using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using OpenRename.Core.Models;

namespace OpenRename.Core.Services;

public class FileSystemService
{
    public List<FileEntry> LoadDirectory(
        string directoryPath,
        bool recursive = true,
        int maxDepth = -1,
        string? extensionFilter = null,
        string? regexFilter = null,
        bool includeHidden = false)
    {
        var results = new List<FileEntry>();
        
        if (!Directory.Exists(directoryPath))
            return results;

        var searchOption = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        
        try
        {
            var files = Directory.GetFiles(directoryPath, "*.*", searchOption);
            
            foreach (var file in files)
            {
                // Apply depth filter
                if (maxDepth >= 0)
                {
                    var relativePath = Path.GetRelativePath(directoryPath, file);
                    var depth = relativePath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Length - 1;
                    if (depth > maxDepth)
                        continue;
                }

                // Apply hidden file filter
                if (!includeHidden)
                {
                    var fileInfo = new FileInfo(file);
                    if (fileInfo.Attributes.HasFlag(FileAttributes.Hidden))
                        continue;
                }

                // Apply extension filter
                if (!string.IsNullOrEmpty(extensionFilter))
                {
                    var extensions = extensionFilter.Split(',')
                        .Select(e => e.Trim().TrimStart('*').ToLowerInvariant());
                    var fileExt = Path.GetExtension(file).ToLowerInvariant();
                    if (!extensions.Any(e => e == fileExt || e == "." + fileExt))
                        continue;
                }

                // Apply regex filter
                if (!string.IsNullOrEmpty(regexFilter))
                {
                    try
                    {
                        var filename = Path.GetFileName(file);
                        if (!Regex.IsMatch(filename, regexFilter, RegexOptions.IgnoreCase))
                            continue;
                    }
                    catch
                    {
                        // Skip invalid regex
                    }
                }

                var entry = new FileEntry(file)
                {
                    RelativePath = Path.GetRelativePath(directoryPath, file)
                };
                results.Add(entry);
            }
        }
        catch
        {
            // Return partial results on error
        }

        return results;
    }

    public List<FileEntry> LoadFromTextFile(string textFilePath, string baseDirectory)
    {
        var results = new List<FileEntry>();
        
        if (!File.Exists(textFilePath))
            return results;

        var lines = File.ReadAllLines(textFilePath);
        
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (string.IsNullOrEmpty(trimmed))
                continue;

            // Try to find the file in the base directory
            var fullPath = Path.Combine(baseDirectory, trimmed);
            if (File.Exists(fullPath))
            {
                results.Add(new FileEntry(fullPath)
                {
                    RelativePath = trimmed
                });
            }
        }

        return results;
    }

    public string GenerateTextListing(
        List<FileEntry> files,
        TextListingFormat format = TextListingFormat.FilenamesOnly,
        bool includeMetadata = false)
    {
        var lines = new List<string>();

        foreach (var file in files)
        {
            var line = format switch
            {
                TextListingFormat.FilenamesOnly => file.OriginalName,
                TextListingFormat.FullPath => file.OriginalPath,
                TextListingFormat.RelativePath => file.RelativePath,
                _ => file.OriginalName
            };

            if (includeMetadata)
            {
                var metadata = $"{file.Size}\t{file.LastModified:yyyy-MM-dd HH:mm:ss}";
                line = $"{line}\t{metadata}";
            }

            lines.Add(line);
        }

        return string.Join(Environment.NewLine, lines);
    }

    public async Task SaveTextListingAsync(string filePath, string content)
    {
        await File.WriteAllTextAsync(filePath, content);
    }

    public List<FileEntry> ParseTextListing(string content, string baseDirectory)
    {
        var results = new List<FileEntry>();
        var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in lines)
        {
            // Parse tab-separated format (filename\tsize\tdate)
            var parts = line.Split('\t');
            var filename = parts[0].Trim();

            // Skip header lines or empty lines
            if (string.IsNullOrEmpty(filename))
                continue;

            var fullPath = Path.Combine(baseDirectory, filename);
            if (File.Exists(fullPath))
            {
                results.Add(new FileEntry(fullPath)
                {
                    RelativePath = filename
                });
            }
        }

        return results;
    }
}

public enum TextListingFormat
{
    FilenamesOnly,
    FullPath,
    RelativePath,
    TreeStructure,
    Csv,
    Json
}
