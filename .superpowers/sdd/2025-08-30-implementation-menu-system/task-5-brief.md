# Task 5: Implement ExportService for exporting file lists and change logs

**Goal:** Provide the ability to export the current file list and change history as JSON, CSV, or plain text files via "File → Export Change Log..." and "File → Export File List..." menu actions.

**Files:**
- Create: `src/OpenRename.Core/Services/ExportService.cs` – Service that exports data in multiple formats:
  - `ExportAsText(List<FileEntry> files)` – one filename per line
  - `ExportAsJson(List<FileEntry> files)` – JSON array
  - `ExportAsCsv(List<FileEntry> files)` – CSV with columns: OriginalPath, OriginalName, ProposedName, Size, LastModified
  - `ExportChangeLog(List<FileEntry> files)` – human-readable change log showing what would change
  - `ExportAsync(List<FileEntry> files, string outputPath, ExportFormat format)` – main entry point that writes to file
- Modify: `src/OpenRename.App/ViewModels/MainViewModel.cs`
  - Add `ExportService _exportService` field
  - Add command `ExportChangeLogCommand` (opens SaveFileDialog, calls ExportService.ExportAsync with ChangeLog format)
  - Add command `ExportFileListCommand` (opens SaveFileDialog, calls ExportService.ExportAsync with Json/Csv/Text based on extension)

**Interfaces:**
- Consumes: `FileSystemService` for file I/O
- Produces: Files written to user-specified paths with appropriate content

**Steps:**
1. Implement `ExportService` with all required export methods using `System.Text.Json` for JSON, `StringBuilder` for CSV, and simple string joining for text.
2. In `MainViewModel`, map current `FileEntries` to `List<FileEntry>` and call appropriate export method.
3. Add UI dialogs (`SaveFileDialog`) for both export commands.
4. Ensure commands are bound to menu items (File → Export Change Log..., Export File List...).
5. Write unit tests (`ExportServiceTests.cs`) to verify:
   - ExportAsText produces one filename per line
   - ExportAsJson produces valid JSON array
   - ExportAsCsv produces CSV with correct columns
   - ExportChangeLog produces human-readable summary
6. Commit changes with conventional commit message.

**No placeholders:** All implementations must be complete and functional.

**Next Steps:** After this task, proceed to Task 6 (Template system and advanced tools).