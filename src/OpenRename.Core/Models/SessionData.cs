using System;
using System.Collections.Generic;
using OpenRename.Core.Models;

namespace OpenRename.Core.Models;

/// <summary>
/// DTO representing a persisted UI session.
/// Includes the opened directory, file list, rule definitions, and UI flags.
/// </summary>
public class SessionData
{
    public string DirectoryPath { get; set; } = string.Empty;
    public List<FileEntryDto> Files { get; set; } = new();
    public List<RuleConfig> Rules { get; set; } = new();
    public bool ShowToolbar { get; set; }
    public bool ShowStatusBar { get; set; }
    public bool IsFullScreen { get; set; }
}

/// <summary>
/// Simple serialisable representation of <see cref="FileEntry"/>.
/// </summary>
public class FileEntryDto
{
    public string OriginalPath { get; set; } = string.Empty;
    public string OriginalName { get; set; } = string.Empty;
    public string Directory { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public long Size { get; set; }
    public DateTime LastModified { get; set; }
    public string RelativePath { get; set; } = string.Empty;
    public string ProposedName { get; set; } = string.Empty;
    public bool IsSelected { get; set; } = true;
}
