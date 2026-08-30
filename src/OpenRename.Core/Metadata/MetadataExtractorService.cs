using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using OpenRename.Core.Models;

namespace OpenRename.Core.Metadata;

public class MetadataExtractorService
{
    public Dictionary<string, string> ExtractMetadata(FileEntry file)
    {
        var metadata = new Dictionary<string, string>();

        // Always include file system metadata
        metadata["OriginalName"] = file.OriginalName;
        metadata["Extension"] = file.Extension.TrimStart('.');
        metadata["Size"] = FormatFileSize(file.Size);
        metadata["Created"] = File.Exists(file.OriginalPath)
            ? File.GetCreationTime(file.OriginalPath).ToString("yyyy-MM-dd")
            : string.Empty;
        metadata["Modified"] = File.GetLastWriteTime(file.OriginalPath).ToString("yyyy-MM-dd");

        // Try to extract image metadata
        if (IsImageFile(file.Extension))
        {
            ExtractImageMetadata(file.OriginalPath, metadata);
        }

        // Try to extract audio metadata
        if (IsAudioFile(file.Extension))
        {
            ExtractAudioMetadata(file.OriginalPath, metadata);
        }

        // Try to extract video metadata
        if (IsVideoFile(file.Extension))
        {
            ExtractVideoMetadata(file.OriginalPath, metadata);
        }

        return metadata;
    }

    public string ApplyTemplate(string template, Dictionary<string, string> metadata)
    {
        var result = template;

        // Replace metadata tags like <Artist>, <DateTaken:yyyy-MM-dd>, etc.
        var tagPattern = new Regex(@"<(\w+)(?::([^>]+))?>");
        result = tagPattern.Replace(result, match =>
        {
            var tagName = match.Groups[1].Value;
            var format = match.Groups[2].Value;

            if (metadata.TryGetValue(tagName, out var value))
            {
                if (!string.IsNullOrEmpty(format) && DateTime.TryParse(value, out var date))
                {
                    return date.ToString(format);
                }
                return value;
            }

            return match.Value; // Keep original if tag not found
        });

        return result;
    }

    private static void ExtractImageMetadata(string filePath, Dictionary<string, string> metadata)
    {
        try
        {
            using var file = TagLib.File.Create(filePath);
            
            if (file.Tag != null)
            {
                if (file.Tag.Title != null) metadata["Title"] = file.Tag.Title;
                if (file.Tag.Comment != null) metadata["Description"] = file.Tag.Comment;
                if (file.Tag.Year > 0) metadata["Year"] = file.Tag.Year.ToString();
            }

            // Add basic image info
            if (file.Properties != null)
            {
                metadata["Resolution"] = $"{file.Properties.PhotoWidth}x{file.Properties.PhotoHeight}";
            }
        }
        catch
        {
            // Ignore errors for unsupported formats
        }
    }

    private static void ExtractAudioMetadata(string filePath, Dictionary<string, string> metadata)
    {
        try
        {
            using var file = TagLib.File.Create(filePath);
            
            if (file.Tag != null)
            {
                if (file.Tag.FirstPerformer != null) metadata["Artist"] = file.Tag.FirstPerformer;
                if (file.Tag.Album != null) metadata["Album"] = file.Tag.Album;
                if (file.Tag.Title != null) metadata["Title"] = file.Tag.Title;
                if (file.Tag.FirstGenre != null) metadata["Genre"] = file.Tag.FirstGenre;
                if (file.Tag.Track > 0) metadata["Track"] = file.Tag.Track.ToString("D2");
                if (file.Tag.Year > 0) metadata["Year"] = file.Tag.Year.ToString();
            }
        }
        catch
        {
            // Ignore errors for unsupported formats
        }
    }

    private static void ExtractVideoMetadata(string filePath, Dictionary<string, string> metadata)
    {
        try
        {
            using var file = TagLib.File.Create(filePath);
            
            if (file.Properties != null)
            {
                metadata["Duration"] = file.Properties.Duration.ToString(@"hh\:mm\:ss");
                metadata["VideoWidth"] = file.Properties.VideoWidth.ToString();
                metadata["VideoHeight"] = file.Properties.VideoHeight.ToString();
                metadata["Resolution"] = $"{file.Properties.VideoWidth}x{file.Properties.VideoHeight}";
            }

            if (file.Tag != null)
            {
                if (file.Tag.Title != null) metadata["Title"] = file.Tag.Title;
                if (file.Tag.FirstPerformer != null) metadata["Artist"] = file.Tag.FirstPerformer;
            }
        }
        catch
        {
            // Ignore errors for unsupported formats
        }
    }

    private static bool IsImageFile(string extension) =>
        extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".png", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".gif", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".bmp", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".tiff", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".webp", StringComparison.OrdinalIgnoreCase);

    private static bool IsAudioFile(string extension) =>
        extension.Equals(".mp3", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".flac", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".wav", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".m4a", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".ogg", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".wma", StringComparison.OrdinalIgnoreCase);

    private static bool IsVideoFile(string extension) =>
        extension.Equals(".mp4", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".avi", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".mkv", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".mov", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".wmv", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".flv", StringComparison.OrdinalIgnoreCase);

    private static string FormatFileSize(long bytes)
    {
        string[] sizes = ["B", "KB", "MB", "GB", "TB"];
        int order = 0;
        double size = bytes;
        while (size >= 1024 && order < sizes.Length - 1)
        {
            order++;
            size /= 1024;
        }
        return $"{size:0.##} {sizes[order]}";
    }
}
