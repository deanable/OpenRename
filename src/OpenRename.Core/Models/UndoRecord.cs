using System;
using System.Collections.Generic;

namespace OpenRename.Core.Models;

public class UndoRecord
{
    public Guid BatchId { get; set; } = Guid.NewGuid();
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string Description { get; set; } = string.Empty;
    public List<UndoEntry> Entries { get; set; } = new();
}

public class UndoEntry
{
    public string OriginalPath { get; set; } = string.Empty;
    public string RenamedPath { get; set; } = string.Empty;
    public bool WasMoved { get; set; }
    public string OriginalHash { get; set; } = string.Empty;
}
