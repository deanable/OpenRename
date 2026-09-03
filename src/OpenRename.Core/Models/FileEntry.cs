using System;
using System.IO;
using System.Text.Json.Serialization;

namespace OpenRename.Core.Models;

public class FileEntry
{
    public string Id { get; } = Guid.NewGuid().ToString();
    public string OriginalName { get; }
    public string OriginalPath { get; }
    public string Directory { get; }
    public string Extension { get; }
    public string ProposedName { get; set; } = string.Empty;
    public long Size { get; }
    public DateTime LastModified { get; }
    public string RelativePath { get; set; } = string.Empty;
    public bool IsSelected { get; set; } = true;

    public FileEntry(string filePath)
    {
        OriginalPath = filePath;
        OriginalName = Path.GetFileName(filePath);
        Directory = Path.GetDirectoryName(filePath) ?? string.Empty;
        Extension = Path.GetExtension(filePath);
        
        if (File.Exists(filePath))
        {
            var info = new FileInfo(filePath);
            Size = info.Length;
            LastModified = info.LastWriteTime;
        }
    }

    [JsonConstructor]
    public FileEntry(string id, string originalName, string originalPath, string directory, string extension, long size, DateTime lastModified)
    {
        Id = id;
        OriginalName = originalName;
        OriginalPath = originalPath;
        Directory = directory;
        Extension = extension;
        Size = size;
        LastModified = lastModified;
    }

    public string GetFullPath(string? directory = null)
    {
        var dir = directory ?? Directory;
        return Path.Combine(dir, ProposedName);
    }

    public override string ToString() => $"{OriginalName} -> {ProposedName}";
}
