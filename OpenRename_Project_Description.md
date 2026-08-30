# Software Requirement Specification and Project Roadmap

## Project Name: **OpenRename** (Working Title)
**Subtitle:** A Lightweight, Rule-Based Bulk File Renaming Tool
**Status:** Architecture and Specification Phase
**Target Release:** Open-Source Cross-Platform Desktop Utility
**License:** MIT License

---

## 1. Executive Summary and Vision

while preserving its strengths: the text-based directory listing workflow (export filenames as plain text, regex-edit in any editor, save to rename), real-time preview, regex support, and directory flattening.

### RenPhoric Legacy Features Preserved
| RenPhoric Feature | OpenRename Enhancement |
|-------------------|------------------------|
| Search and replace in filenames | Multi-rule chaining with drag-reorder |
| Regular expressions | Full .NET regex + preset library + match highlighting |
| Real-time preview | Dual-pane with diff coloring and collision detection |
| Subdirectory flattening | Configurable depth limit + extension filters |
| **Text-based directory listing workflow** | **Export filenames as text, edit with any editor/regex, save to rename -- the RenPhoric killer feature, enhanced** |
| File list copy/export | JSON/CSV export + change log persistence |

### Core Philosophy
* **Zero Latency Feedback:** Real-time visual comparison of original vs. proposed filenames with less than 50ms render latency for lists up to 10,000 files.
* **Safety and Non-Destruction:** Full transactional undo history, collision detection, and dry-run mode before any disk writes.
* **Cross-Platform Parity:** Identical feature set and behavior on Windows, macOS, and Linux via Avalonia UI.
* **Metadata Awareness:** Extract and use EXIF, ID3, XMP, and video metadata in renaming rules.
* **Extensibility:** Plugin system for third-party rule types and template variables.

---

## 2. Functional Requirements

### 2.1 File Loading and Discovery

#### 2.1.1 Directory Loading
- **Single folder selection** via native OS folder picker dialog.
- **Drag-and-drop** of folders onto the application window.
- **Path input** with autocomplete for recent paths.
- **Recursive subdirectory scanning** with configurable depth (1-10 levels, or unlimited).
- **Directory flattening toggle:** When enabled, all files from subdirectories appear in a single flat list with their relative path shown in a Source Path column.
- **Maximum file count:** Support up to 50,000 files without UI degradation (virtualized list rendering required).

#### 2.1.2 File Filtering (New -- addresses RenPhoric limitation)
- **Extension filter:** Comma-separated list (e.g., *.mov, *.mp4, *.avi) or wildcard patterns.
- **Regex filter:** Include/exclude files matching custom regex patterns on filename.
- **Size filter:** Minimum/maximum file size (KB/MB/GB).
- **Date filter:** Created/modified date range picker.
- **Hidden files toggle:** Show/hide dotfiles and system files.
- **Filter presets:** Save and load filter configurations (e.g., Video Files Only, RAW Photos).

### 2.2 Rule-Based String Transformation Engine

Rules are applied **sequentially in order**. Each rule transforms the output of the previous rule. Rules can be enabled/disabled individually without removing them.

#### 2.2.1 Find and Replace
- **Find text:** Plain string or regex pattern.
- **Replace text:** Supports capture group references for regex mode.
- **Options:** Case-sensitive toggle, Whole word match toggle, Regex mode toggle, First occurrence only / All occurrences toggle

#### 2.2.2 Case Transformation
- **Title Case:** Capitalize first letter of each word.
- **UPPERCASE:** All characters uppercase.
- **lowercase:** All characters lowercase.
- **Sentence case:** Capitalize first letter of sentence only.
- **Toggle Case:** Swap upper/lowercase for each character.
- **CamelCase:** Remove spaces, capitalize each word start.
- **snake_case:** Lowercase, spaces/separator replaced with underscores.
- **kebab-case:** Lowercase, spaces/separator replaced with hyphens.

#### 2.2.3 Enumeration and Indexing
- **Start index:** Custom starting number (default: 1).
- **Step interval:** Increment step (default: 1).
- **Padding:** Zero-pad to fixed width (e.g., 001, 0001).
- **Position:** Prefix, Suffix, or Replace (replaces entire filename with sequence).
- **Separator:** Character between sequence and original name.
- **Counter reset:** Reset counter per subfolder, per extension, or never.

#### 2.2.4 Text Manipulation
- **Insert text:** Add string at specific position.
- **Remove text:** Delete characters at position range.
- **Trim:** Remove leading/trailing characters, spaces, or specific characters.
- **Move text:** Move substring from one position to another.
- **Swap parts:** Swap two substrings delimited by a separator.
- **Truncate:** Limit filename length with optional ellipsis.

#### 2.2.5 Regular Expression Engine
- Full **.NET System.Text.RegularExpressions** support.
- **Compiled regex** for performance on large file sets.
- **Capture groups** in replacement strings.
- **Named groups:** (?<name>pattern) with named references.
- **Built-in preset library:** Remove leading zeros, format date, clean whitespace, remove special chars, episode number, remove duplicates.
- **Regex tester:** Inline match preview showing which parts of the filename match.

#### 2.2.6 Metadata-Based Naming (New -- beyond RenPhoric)
- **EXIF data** (images): Date taken, camera model, dimensions, ISO, aperture.
- **ID3 tags** (audio): Artist, album, track number, genre, year.
- **XMP/IPTC** (images): Keywords, creator, description.
- **Video metadata:** Codec, resolution, frame rate, duration.
- **GPS data:** Reverse-geocoded city/country from image coordinates.
- **File system metadata:** Created date, modified date, file size.
- **Tag syntax:** angle-bracket tags like Artist, DateTaken:yyyy-MM-dd, Resolution, etc.

#### 2.2.7 Rule Presets
- **Save rule set:** Name and save current rule chain as a reusable preset.
- **Load preset:** Apply a saved preset to the current file list.
- **Export/Import:** Share presets as JSON files.
- **Built-in presets:** Web Safe Names, Remove Spaces, Add Date Prefix, Episode Numbering.
- **Preset storage location:** cross-platform config directory.

### 2.3 Template Variables (New)
- **Date** insertion with format strings: Date:yyyy-MM-dd, Date:yyyyMMdd, Date:MM-dd-yy.
- **Time** insertion with format strings: Time:HH-mm-ss, Time:HHmmss.
- **DateTime** combined date-time: DateTime:yyyy-MM-dd_HH-mm-ss.
- **Random:N** random alphanumeric string of length N (e.g., Random:6 = a1B2c3).
- **UUID** full UUID/GUID.
- **MD5** MD5 hash of the original filename (first 8 characters).
- **Original** reference to the original filename before any rules are applied.
- **Extension** reference to the file extension (without dot).
- **Index** current file index in the list (0-based or 1-based, configurable).
- **Count** total number of files in the list.

### 2.4 Conditional Rules (New)
- **Apply if:** rule only applies when a condition is met.
- **Conditions:** File extension matches a pattern, File size threshold, Filename regex match, File date range, Directory path match.
- **Logic:** AND/OR combinations of conditions.
- **Use case:** Only add episode numbers to .mov files, only lowercase .txt files, etc.

### 2.5 Text-Based Directory Listing Workflow (RenPhoric Core Feature)

This is the **defining feature** inherited from RenPhoric. The user generates a plain-text directory listing, edits filenames as raw text using any editor or regex tools, and saves the changes back to rename files on disk.

#### 2.5.1 Generate Directory Listing
- **Export filenames as plain text:** Generate a one-filename-per-line text representation of the current file list.
- **Directory tree mode:** Optionally include the directory tree structure (like a recursive dir /b output), showing nested folders and their contents.
- **Customizable output format:**
  - Filenames only (one per line)
  - Full paths (relative or absolute)
  - Tree structure with indentation (like tree /f output)
  - CSV format (path, size, modified date)
  - JSON format for programmatic editing
- **Include metadata columns:** Optionally append file size, date modified, or other metadata as tab-separated columns alongside each filename.
- **Filter before export:** Apply extension filters, regex filters, or date filters to control which files appear in the listing.

#### 2.5.2 Open in External Text Editor
- **One-click open:** Export the listing to a temporary .txt file and open it in the user configured external editor.
- **Auto-detect editors:**
  - Windows: Notepad, Notepad++, VS Code, Sublime Text
  - macOS: TextEdit, VS Code, Sublime Text, nano
  - Linux: nano, vim, gedit, VS Code, Sublime Text
- **Configurable editor path:** User can specify a custom editor executable in settings.
- **Persistent temp file:** The exported file is saved to a known location so the user can manually open it later if preferred.

#### 2.5.3 Edit with Regex and Text Tools
- **Any text editor works:** Since the listing is plain text, users can leverage any text editors regex find/replace capabilities (VS Code, Notepad++, Sublime, vim, etc.).
- **Built-in regex apply:** Alternatively, use OpenRename built-in regex engine to transform the text listing before re-import.
- **Multi-pass editing:** Users can export, edit with one regex pass, save, re-export, edit again, save -- iterate until the filenames look right.
- **Line-number preservation:** Each line in the exported text corresponds 1:1 to a file in the list. Lines are matched by position for re-import.

#### 2.5.4 Save and Re-Import
- **File watching:** Monitor the exported temp file for changes and automatically detect when the user saves.
- **Re-import on save:** When the file is saved, parse it back and update the Proposed Filename column in the preview grid.
- **Diff preview:** Show a side-by-side comparison of what changed between the last state and the newly imported filenames.
- **Conflict handling:** If lines were added or deleted in the editor, show a warning dialog explaining which files were affected and offer options: Skip added lines, Re-match by filename, or Cancel.
- **Manual re-import button:** User can click Re-Import at any time to re-parse the temp file.

#### 2.5.5 Example Workflow
```
1. User loads folder: /Media/Project/Season1/
2. User clicks Generate Text Listing (Ctrl+T)
3. OpenRename creates temp file with:
   episode_01_raw.mov
   episode_02_raw.mov
   episode_03_raw.mov
   bonus_featurette.mp4
   commentary_track.wav

4. User opens file in VS Code
5. User applies regex in VS Code:
   Find:    episode_(\d+)_raw
   Replace: Ep$1 - Raw Footage

6. User saves the file (now contains):
   Ep01 - Raw Footage
   Ep02 - Raw Footage
   Ep03 - Raw Footage
   bonus_featurette.mp4
   commentary_track.wav

7. OpenRename detects the save, re-imports
8. Preview grid shows old vs new filenames
9. User clicks Apply to rename files on disk
```

#### 2.5.6 Save Listing to Persistent File
- **Save as:** Export the directory listing to a permanent file (not just temp) for later use.
- **Load listing:** Import a previously saved text file as the basis for renaming (useful for sharing rename plans with collaborators).
- **Session integration:** Auto-save the current listing with the session for restore on restart.

### 2.6 Preview System

#### 2.6.1 Real-Time Preview Grid
- **Virtualized DataGrid** for performance (only renders visible rows).
- **Columns:** Status icon, Original filename, Proposed filename, File size, Source path, Last modified date.
- **Diff highlighting:** Changed characters shown in green (additions) and red (deletions).
- **Comparison Mode (New):** Side-by-side character diff view showing exactly what changed.
- **Sort:** Click column headers to sort by any column.
- **Search:** Filter the preview list by typing in a search box.
- **Filename Length Analysis (New):** Show character count per file, warn when approaching OS limits.

#### 2.6.2 Collision and Error Detection
- **Duplicate detection:** Highlight files that would result in the same filename in the same directory.
- **Duplicate File Detection (New):** Hash-based detection of files with identical content before renaming.
- **Invalid character detection:** Flag filenames containing OS-invalid characters.
- **Length validation:** Flag filenames exceeding OS limits.
- **Reserved names:** Flag Windows reserved names (CON, PRN, AUX, NUL, COM1-COM9, LPT1-LPT9).
- **Extension mismatch warning:** Warn if renaming changes the file extension.
- **Target exists:** If a file with the proposed name already exists on disk, flag it.
- **User-Defined Validation Rules (New):** Custom regex rules for what makes a valid filename.

### 2.7 Execution Engine

#### 2.7.1 Rename Operations
- **Rename in place:** Rename files in their current directory (default).
- **Move to folder:** Move files to a new directory with the new names.
- **Copy to folder:** Copy files to a new directory with the new names (preserving originals).
- **Smart Folder Creation (New):** Auto-create destination folders from metadata (e.g., organize photos into Year/Month/Day folders).
- **Conflict resolution:** When target exists, offer: Skip, Overwrite, Auto-rename, or Abort.

#### 2.7.2 Execution Safety
- **Dry-run mode:** Simulate the entire batch without touching the disk.
- **Confirmation dialog:** Before any disk write, show a summary and require explicit confirmation.
- **Atomic batch:** All renames in a batch are tracked; if any fail, offer to rollback completed renames.
- **Progress bar:** Show real-time progress during execution with file count and ETA.
- **Cancellation:** Allow user to cancel mid-batch.

#### 2.7.3 Timestamp Preservation
- **Option:** Preserve original file creation/modification timestamps after rename.
- **Option:** Update modification timestamp to current time after rename.
- **Option:** Set custom timestamp from metadata.

### 2.8 Undo System
- **Session-based undo stack:** Every batch operation is recorded.
- **Undo granularity:** Undo individual files or entire batches.
- **Undo data stored:** Original filename, new filename, directory path, timestamp of operation.
- **Undo persistence:** Undo history saved to disk; survives application restart.
- **Undo limit:** Configurable (default: last 100 batches or 10,000 files, whichever is larger).

### 2.9 Export and Logging
- **Change log export:** Save rename history as JSON or CSV.
- **File list export:** Export current file list as text, JSON, or CSV.
- **Clipboard copy:** Copy rename mapping to clipboard as tab-separated text.
- **Session replay:** Re-apply a previous batch rule set to a new set of files.
- **Filename History/Audit Trail (New):** Persistent log of all changes with timestamps, viewable in the app.
- **Clipboard Batch Import (New):** Paste a list of filenames directly into the preview for manual batch editing.

### 2.10 Session Management (New)
- **Auto-save:** Automatically save current session (rules, file list, scroll position) on exit.
- **Auto-restore:** Resume exactly where you left off after app restart.
- **Session files:** Stored in the platform config directory as JSON.
- **Multiple sessions:** Support opening/saving named sessions.

### 2.11 Plugin System (New)
- **Plugin interface:** IRulePlugin interface for third-party rule types.
- **Plugin discovery:** Scan a plugins directory for .NET assemblies implementing IRulePlugin.
- **Plugin loading:** Dynamic loading with isolation (separate AssemblyLoadContext).
- **Plugin management UI:** Enable/disable plugins from the settings dialog.
- **Plugin API documentation:** Ship with sample plugin project template.

### 2.13 Command-Line Interface (CLI) (New)
- **Full CLI for scripting and automation:** All renaming operations available via command line.
- **Batch script integration:** Use in shell scripts, CI/CD pipelines, or automation workflows.
- **JSON configuration:** Define rules and settings in JSON files for reproducible operations.
- **Dry-run flag:** Simulate operations without modifying files (--dry-run).
- **Progress output:** Machine-readable progress updates for automation.
- **Exit codes:** Standard exit codes for success/failure/partial completion.
- **Example usage:**
  ```
  openrename --input /path/to/folder --rules rules.json --apply
  openrename --input /path/to/folder --find "old" --replace "new" --dry-run
  openrename --import filenames.txt --output /path/to/dest --move
  ```

### 2.14 Regex History and Patterns (New)
- **Recent patterns:** Remember the last 50 used regex patterns with descriptions.
- **Pattern bookmarks:** Save frequently used patterns with custom names.
- **Pattern sharing:** Export/import pattern libraries as JSON.
- **Community patterns:** Download shared pattern libraries from GitHub.
- **Pattern tester:** Test regex against sample filenames before applying.
- **Pattern documentation:** Auto-generate help text explaining what each pattern does.

### 2.15 Smart Renumbering (New)
- **Auto-detect numbering:** Detect existing numbering patterns in filenames (01, 001, etc.).
- **Continue sequences:** Automatically continue detected sequences (01, 02, 03...).
- **Gap filling:** Fill gaps in existing numbering sequences.
- **Reorder support:** Drag-and-drop reorder files before applying numbering.
- **Preserve original numbers:** Option to keep original numbers when possible.

### 2.16 Drag and Drop Import (New)
- **Drag text files:** Drag a .txt file of filenames into the app to import.
- **Drag image files:** Drag image files to preview and rename based on metadata.
- **Drag folders:** Drag folders to load their contents.
- **Clipboard paste:** Paste a list of filenames from clipboard.
- **Smart parsing:** Auto-detect format (one per line, CSV, tab-separated).

### 2.17 File Preview and Thumbnails (New)
- **Image thumbnails:** Show small preview thumbnails for image files in the grid.
- **Video frame preview:** Show first frame or poster image for video files.
- **Audio waveform:** Show small waveform visualization for audio files.
- **File type icons:** Show appropriate icons for unknown file types.
- **Preview pane:** Optional side panel showing larger preview of selected file.

### 2.18 Filename Encoding Detection (New)
- **Auto-detect encoding:** Detect file encoding (UTF-8, Latin-1, etc.) for non-ASCII names.
- **Encoding conversion:** Convert filenames between encodings.
- **Unicode normalization:** Normalize Unicode characters (NFC/NFD forms).
- **Diacritics handling:** Option to strip or preserve accented characters.
- **Emoji support:** Full support for emoji in filenames where OS allows.

### 2.19 Filename Backup System (New)
- **Pre-rename backup:** Automatically backup original filenames before any rename operation.
- **Backup format:** Store backups as JSON with original path, new path, timestamp, and file hash.
- **Backup location:** Configurable backup directory (default: ~/.openrename/backups/).
- **Backup retention:** Configurable retention period (default: 30 days, max 100 backups).
- **Restore from backup:** One-click restore to revert all renames from a backup.
- **Backup verification:** Verify file integrity before and after rename using SHA-256 hashes.

### 2.20 Hash-Based Verification (New)
- **Pre-rename hash:** Calculate SHA-256 hash of each file before renaming.
- **Post-rename verification:** Verify file integrity after rename by comparing hashes.
- **Corruption detection:** Alert if file was modified during rename operation.
- **Batch verification:** Verify all files in a batch after completion.
- **Optional mode:** Can be disabled for performance on large batches.

### 2.21 Smart Collision Resolution (New)
- **Auto-rename duplicates:** Automatically append _1, _2, _3 suffix to avoid collisions.
- **Collision strategies:** Skip, Overwrite, Auto-rename, Ask user, Abort batch.
- **Cross-directory collision detection:** Detect collisions across all target directories.
- **Preview collisions:** Show all potential collisions before applying.
- **Batch collision resolution:** Apply chosen strategy to all collisions at once.

### 2.22 Undo Preview (New)
- **Preview undo impact:** Show what files would be renamed back before undoing.
- **Selective undo:** Choose which files to undo from a batch operation.
- **Undo history visualization:** Show timeline of all operations with expandable details.
- **Undo with confirmation:** Require confirmation before any undo operation.
- **Partial undo:** Undo specific files while keeping others renamed.

### 2.23 Pattern Library and Community (New)
- **Built-in pattern library:** Ship with 50+ common renaming patterns.
- **Community patterns:** Download patterns from GitHub community repository.
- **Pattern submission:** Submit your own patterns to share with the community.
- **Pattern ratings:** Rate and review patterns for quality.
- **Pattern search:** Search patterns by name, description, or use case.
- **Pattern documentation:** Auto-generated documentation for each pattern.

### 2.24 Batch Operations Beyond Rename (New)
- **Batch copy:** Copy files with new names to a different location.
- **Batch move:** Move files with new names to a different location.
- **Batch create directories:** Create folder structure from filenames.
- **Batch create symlinks:** Create symbolic links with new names.
- **Batch file operations:** Set timestamps, attributes, permissions.
- **Conditional batch:** Apply different operations based on file type.

### 2.12 Filename Templates (New)
- **Template definition:** Named collections of rules + settings that can be saved and reused.
- **Template sharing:** Export/import templates as JSON files.
- **Built-in templates:** Web Safe, Episode Numbering, Photo Organization, Music Sorting.
- **Template application:** Apply a template with one click from the toolbar.

---

## 3. Technical Architecture

### 3.1 Tech Stack

| Component | Technology | Rationale |
|-----------|-----------|-----------|
| UI Framework | **Avalonia UI 11.x** | Cross-platform .NET UI for Windows, macOS, Linux |
| Runtime | **.NET 8+ (LTS)** | Long-term support, performance, cross-platform |
| Architecture | **MVVM** | Clean separation; testable ViewModels |
| MVVM Toolkit | **CommunityToolkit.Mvvm** | Source-generated ObservableProperty, RelayCommand |
| Regex | **System.Text.RegularExpressions** | Built-in, compiled regex support |
| Metadata | **MetadataExtractor** (images) | Cross-platform EXIF/XMP extraction |
| Metadata | **TagLibSharp** (audio/video) | ID3, MP4 metadata extraction |
| File System | **System.IO** + async | Async I/O for non-blocking UI |
| Config | **System.Text.Json** | Preset serialization, app settings |
| Testing | **xUnit** + Avalonia.Headless | Unit tests for engine, UI tests for views |

### 3.2 Project Structure



### 3.3 Core Interfaces



### 3.4 Cross-Platform Considerations

| Concern | Windows | macOS | Linux |
|---------|---------|-------|-------|
| Path separators | backslash | forward slash | forward slash |
| Case sensitivity | Case-insensitive | Case-insensitive (HFS+) | Case-sensitive (ext4) |
| Invalid chars | / : * ? < > pipe | / and NUL | / and NUL |
| Max path length | 260 (or 32767 long paths) | 1024 | 4096 |
| Reserved names | CON PRN AUX NUL COM1-9 LPT1-9 | None | None |
| Editor detection | Notepad, VS Code, Sublime | TextEdit, VS Code, nano | nano, vim, gedit, VS Code |
| Config location | %APPDATA%/OpenRename/ | ~/Library/Application Support/OpenRename/ | ~/.config/OpenRename/ |

### 3.5 Performance Requirements

| Metric | Target |
|--------|--------|
| File list load (10,000 files) | Less than 2 seconds |
| Preview update after rule change | Less than 100ms |
| Preview render (visible rows only) | Less than 16ms (60fps) |
| Memory usage (10,000 files) | Less than 200MB |
| Rename execution (1,000 files) | Less than 10 seconds on SSD |
| Regex compilation (100 rules) | Less than 500ms |
| Metadata extraction (1,000 images) | Less than 5 seconds (parallel) |

---

## 4. User Interface Specification

### 4.1 Main Window Layout



### 4.2 Keyboard Shortcuts

| Action | Windows/Linux | macOS |
|--------|--------------|-------|
| Open Folder | Ctrl+O | Command+O |
| Undo Last Batch | Ctrl+Z | Command+Z |
| Apply Rename | F5 | Command+Return |
| Toggle Rule | Space | Space |
| Move Rule Up | Ctrl+Up | Command+Up |
| Move Rule Down | Ctrl+Down | Command+Down |
| Delete Rule | Delete | Command+Backspace |
| Open in Editor | Ctrl+E | Command+E |
| Generate Text Listing | Ctrl+T | Command+T |
| Export Change Log | Ctrl+S | Command+S |
| Select All | Ctrl+A | Command+A |
| Deselect All | Ctrl+Shift+A | Command+Shift+A |
| Search Files | Ctrl+F | Command+F |
| Preferences | Ctrl+, | Command+, |

### 4.3 Theming

- **Light theme** (default on all platforms).
- **Dark theme** (respects OS setting or manual toggle).
- **High contrast theme** (accessibility).
- **Custom accent color** (user-selectable).
- **Theme persistence:** Saved in app settings, restored on launch.

### 4.4 Accessibility

- **Screen reader support:** All controls have accessible names; DataGrid rows announced.
- **Keyboard navigation:** Full keyboard navigation throughout the app.
- **Font scaling:** UI respects OS font size settings.
- **Color-blind safe:** Status icons use shapes (checkmark, warning, X) in addition to colors.
- **Minimum touch target:** 44x44px for touch interfaces.

---

## 5. Configuration and Settings

### 5.1 Settings Categories



### 5.2 Settings Storage Location

| Platform | Path |
|----------|------|
| Windows | %APPDATA%OpenRenamesettings.json |
| macOS | ~/Library/Application Support/OpenRename/settings.json |
| Linux | ~/.config/OpenRename/settings.json |

---

## 6. Implementation Milestones

### Phase 1: Core Engine and Basic UI (v0.1 - MVP)
- [ ] Project scaffold with Avalonia UI, MVVM, solution structure
- [ ] File loading: folder picker, drag-and-drop, recursive scan
- [ ] Virtualized DataGrid with original/proposed columns
- [ ] Basic rules: Find and Replace, Case Transform, Enumeration
- [ ] Real-time preview with diff highlighting
- [ ] Rename execution with progress bar
- [ ] Basic error handling and status display
- [ ] Text-based directory listing export/import
- [ ] Basic undo functionality

### Phase 2: Advanced Rules and Editor Bridge (v0.5)
- [ ] Multi-rule chaining with drag-to-reorder
- [ ] Full regex engine with capture groups and preset library
- [ ] Text manipulation rules (insert, remove, move, truncate)
- [ ] Rule enable/disable toggle
- [ ] External text editor bridge with file watching
- [ ] Subdirectory flattening with depth control
- [ ] Extension and regex file filters
- [ ] Rule preset save/load/export
- [ ] Template variables (Date, Time, Random, UUID, etc.)
- [ ] Conditional rules (extension, size, regex conditions)
- [ ] Smart renumbering with auto-detect
- [ ] Drag-and-drop import for text files
- [ ] Regex history and pattern bookmarks

### Phase 3: Safety and Metadata (v0.7)
- [ ] Collision detection (duplicates, invalid chars, reserved names)
- [ ] Dry-run mode with summary dialog
- [ ] Multi-step undo with persistence
- [ ] Metadata extraction (EXIF, ID3, XMP, video tags)
- [ ] Metadata-based naming rules with tag syntax
- [ ] Timestamp preservation/update options
- [ ] Change log export (JSON/CSV)
- [ ] Duplicate file detection (hash-based)
- [ ] Filename length analysis and validation rules
- [ ] Pre-rename backup system
- [ ] Hash-based file verification
- [ ] Smart collision resolution strategies
- [ ] Undo preview and selective undo

### Phase 4: Polish and Release (v1.0)
- [ ] Dark/light/high-contrast themes
- [ ] Keyboard shortcuts (all platform-accurate)
- [ ] Internationalization (i18n) framework with 5+ language packs
- [ ] Cross-platform installers (MSI, DMG, AppImage/DEB/RPM)
- [ ] Accessibility audit (screen reader, keyboard nav, font scaling)
- [ ] Performance optimization (10,000 file benchmark)
- [ ] CLI interface for scripting/automation
- [ ] Comprehensive test suite (80%+ coverage)
- [ ] Documentation and user guide
- [ ] Session auto-save/restore
- [ ] File preview thumbnails (images, video, audio)
- [ ] Filename encoding detection and conversion
- [ ] Pattern library and community sharing
- [ ] Batch operations (copy, move, symlinks)
- [ ] Unicode normalization and diacritics handling

## 7. Open Source and Community

* **License:** MIT
* **Repository:** GitHub with CI/CD (GitHub Actions) for multi-platform builds
* **Contributing:** PRs welcome for:
  - Regex preset templates
  - UI localization (new languages)
  - Platform-specific integrations (context menu, file manager plugins)
  - Bug fixes and feature requests
* **Release channels:** Stable (v1.0), Beta (v0.x), Nightly (main branch builds)
* **Bug reporting:** GitHub Issues with template for OS, version, steps to reproduce

---

## Appendix A: Regex Preset Library

| Preset Name | Pattern | Replacement | Description |
|-------------|---------|-------------|-------------|
| Remove Leading Zeros | ^0+ | (empty) | Strip leading zeros from numbers |
| Format Date | (d{4})(d{2})(d{2}) | $1-$2-$3 | Add dashes to YYYYMMDD |
| Clean Whitespace | s+ | _ | Replace spaces with underscores |
| Remove Special Chars | [^ws.-] | (empty) | Keep only alphanumeric, spaces, dots, hyphens |
| Episode Number | [Ee](d+) | Ep$1 | Standardize episode format |
| Remove Duplicates | [_s]{2,} | _ | Collapse multiple separators |
| Add Zero Padding | (d+) | Zero-pad to 3 digits | Pad numbers with leading zeros |
| CamelCase Words | (w)(w*) | Capitalize each word | Convert to CamelCase |
| Trim Extension | .[^.]+$ | (empty) | Remove file extension from name |
| Extract Year | (19|20)d{2} | $0 | Isolate 4-digit year |

## Appendix B: Supported Metadata Tags

| Tag | Source | Example Value | Example Syntax |
|-----|--------|---------------|----------------|
| Artist | ID3 | The Beatles | Artist - Album |
| Album | ID3 | Abbey Road | Album/Track - Title |
| Track | ID3 | 05 | Track_Title |
| Title | ID3 | Here Comes the Sun | Artist - Title |
| Genre | ID3 | Rock | Genre/Artist - Album |
| Year | ID3/EXIF | 1969 | Year_Title |
| DateTaken | EXIF | 2024-03-15 | DateTaken:yyyy-MM-dd_Camera |
| Camera | EXIF | Canon EOS R5 | Camera/DateTaken |
| Resolution | EXIF | 8192x5464 | Resolution_DateTaken |
| GPS | EXIF | Paris, France | GPS/DateTaken_Title |
| Duration | Video | 01:23:45 | Title_Duration |
| VideoCodec | Video | H.264 | Title_Resolution_VideoCodec |
| FileSize | FileSystem | 15.2 MB | FileSize_Title |
| Created | FileSystem | 2024-03-15 | Created:yyyyMMdd_Title |
| Modified | FileSystem | 2024-03-20 | Modified:yyyyMMdd_Title |

## Appendix C: Platform-Specific Build Targets

| Platform | Runtime Identifier | Installer Format | Package Manager |
|----------|-------------------|------------------|-----------------|
| Windows x64 | win-x64 | MSI / MSIX | winget, Chocolatey |
| Windows ARM64 | win-arm64 | MSI / MSIX | winget |
| macOS x64 | osx-x64 | DMG | Homebrew |
| macOS ARM64 | osx-arm64 | DMG | Homebrew |
| Linux x64 | linux-x64 | AppImage, DEB, RPM | Flatpak, Snap |
| Linux ARM64 | linux-arm64 | AppImage, DEB | Flatpak |

---

*Document Version: 2.0 - Last Updated: August 2026*
*Author: OpenRename Project*
