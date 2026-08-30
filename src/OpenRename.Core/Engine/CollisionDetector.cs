using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using OpenRename.Core.Models;

namespace OpenRename.Core.Engine;

public class CollisionDetector
{
    private static readonly HashSet<string> WindowsReservedNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "CON", "PRN", "AUX", "NUL",
        "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
        "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
    };

    public List<RenameResult> DetectCollisions(List<FileEntry> files)
    {
        var results = new List<RenameResult>();
        var nameGroups = files
            .Where(f => f.IsSelected)
            .GroupBy(f => new { f.Directory, Name = f.ProposedName.ToLowerInvariant() });

        foreach (var file in files.Where(f => f.IsSelected))
        {
            var issues = new List<string>();

            // Check for duplicates in batch
            var duplicatesInBatch = files
                .Where(f => f.IsSelected && f != file &&
                           f.Directory == file.Directory &&
                           f.ProposedName.Equals(file.ProposedName, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (duplicatesInBatch.Any())
                issues.Add($"Duplicate name in batch: {file.ProposedName}");

            // Check for target exists on disk
            var fullPath = file.GetFullPath();
            if (File.Exists(fullPath) && !file.OriginalPath.Equals(fullPath, StringComparison.OrdinalIgnoreCase))
                issues.Add($"Target file already exists: {file.ProposedName}");

            // Check for invalid characters
            var invalidChars = Path.GetInvalidFileNameChars();
            if (file.ProposedName.Any(c => invalidChars.Contains(c)))
                issues.Add("Contains invalid filename characters");

            // Check for length
            if (file.ProposedName.Length > 255)
                issues.Add("Filename exceeds 255 character limit");

            // Check for Windows reserved names (without extension)
            var nameWithoutExt = Path.GetFileNameWithoutExtension(file.ProposedName);
            if (OperatingSystem.IsWindows() && WindowsReservedNames.Contains(nameWithoutExt))
                issues.Add("Filename is a Windows reserved name");

            // Check for extension change
            var originalExt = Path.GetExtension(file.OriginalName);
            var newExt = Path.GetExtension(file.ProposedName);
            if (!string.Equals(originalExt, newExt, StringComparison.OrdinalIgnoreCase))
                issues.Add($"Extension changed from {originalExt} to {newExt}");

            // Check for leading/trailing spaces
            if (file.ProposedName.StartsWith(' ') || file.ProposedName.EndsWith(' '))
                issues.Add("Filename has leading or trailing spaces");

            // Check for double extensions (e.g., file.txt.bak)
            var allExtensions = GetAllExtensions(file.ProposedName);
            if (allExtensions.Count > 2)
                issues.Add("Multiple extensions detected");

            if (issues.Any())
                results.Add(RenameResult.Warning(file, string.Join("; ", issues)));
            else
                results.Add(RenameResult.Ok(file));
        }

        return results;
    }

    private static List<string> GetAllExtensions(string filename)
    {
        var extensions = new List<string>();
        var dotIndex = filename.LastIndexOf('.');
        while (dotIndex > 0)
        {
            extensions.Add(filename[dotIndex..]);
            dotIndex = filename.LastIndexOf('.', dotIndex - 1);
        }
        return extensions;
    }
}
