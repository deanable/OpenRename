# Software Requirement Specification and Project Roadmap

## Project Name: **OpenRename** (Working Title)
**Subtitle:** A Lightweight, Rule-Based Bulk File Renaming Tool
**Status:** Architecture and Specification Phase
**Target Release:** Open-Source Cross-Platform Desktop Utility
**License:** MIT License

---

## 1. Executive Summary and Vision

**OpenRename** is a modernized, open-source successor to **RenPhoric** (the legacy Windows-only batch renaming utility developed by Neophoric, discontinued circa 2016). OpenRename addresses RenPhoric limitations -- no file filters, Windows-only, no metadata support, limited undo -- while preserving its strengths: real-time preview, regex support, text editor integration, and directory flattening.

### RenPhoric Legacy Features Preserved
| RenPhoric Feature | OpenRename Enhancement |
|-------------------|------------------------|
| Search and replace in filenames | Multi-rule chaining with drag-reorder |
| Regular expressions | Full .NET regex + preset library + match highlighting |
| Real-time preview | Dual-pane with diff coloring and collision detection |
| Subdirectory flattening | Configurable depth limit + extension filters |
| Text editor bridge | Cross-platform editor detection + live sync |
| File list copy/export | JSON/CSV export + change log persistence |

### Core Philosophy
* **Zero Latency Feedback:** Real-time visual comparison of original vs. proposed filenames with less than 50ms render latency for lists up to 10,000 files.
* **Safety and Non-Destruction:** Full transactional undo history, collision detection, and dry-run mode before any disk writes.
* **Cross-Platform Parity:** Identical feature set and behavior on Windows, macOS, and Linux via Avalonia UI.
* **Metadata Awareness:** Extract and use EXIF, ID3, XMP, and video metadata in renaming rules.