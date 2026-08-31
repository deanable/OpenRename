# Task 4: Implement SessionManager for session persistence

**Goal:** Provide the ability to save and load the user's current session (directory, file list, applied rules, UI state) to a JSON file, enabling the "File → Save Session..." and "File → Load Session..." menu actions.

**Files:**
- Create: `src/OpenRename.Core/Models/SessionData.cs` – DTO representing the session (directory path, list of file entries, list of rule definitions, UI state flags).
- Create: `src/OpenRename.Core/Services/SessionManager.cs` – Service that serializes/deserializes `SessionData` to JSON, reads/writes files via `FileSystemService`, and provides methods:
  - `Task SaveSessionAsync(SessionData data, string path)`
  - `Task<SessionData?> LoadSessionAsync(string path)`
  - `List<string> GetRecentSessions()` (returns up to 10 most recent session file paths)
- Modify: `src/OpenRename.App/ViewModels/MainViewModel.cs`
  - Add `SessionManager _sessionManager` field
  - Add command `SaveSessionCommand` (opens SaveFileDialog, builds SessionData from current state, calls SessionManager.SaveSessionAsync)
  - Add command `LoadSessionCommand` (opens OpenFileDialog, calls SessionManager.LoadSessionAsync, restores UI state, file list, and rule list)
  - Ensure UI flags (`ShowToolbar`, `ShowStatusBar`, `IsFullScreen`) are persisted in the session.

**Interfaces:**
- Consumes: `FileSystemService` for file I/O, `RuleEngine` for rule serialization, `UndoManager` for undo stack reset on load.
- Produces: Session JSON files saved in `%APPDATA%/OpenRename/Sessions/` (Windows) or appropriate platform config directories.

**Steps:**
1. Implement `SessionData` with properties:
   - `string DirectoryPath`
   - `List<FileInfoData> Files`
   - `List<RuleData> Rules`
   - `bool ShowToolbar, ShowStatusBar, IsFullScreen`
2. Implement `SessionManager` methods using `System.Text.Json` with `WriteIndented=true`.
3. In `MainViewModel`, map current state to `SessionData` (file entries include `OriginalPath`, `OriginalName`, `Size`, `LastModified`).
4. On load, reconstruct `FileEntryViewModel` instances, rebuild rule chain via `RuleEngine.AddRule` using stored `RuleData`.
5. Add UI dialogs (`OpenFileDialog`, `SaveFileDialog`) – use Avalonia's async dialogs (placeholder if not available, but commit should compile).
6. Write unit tests (`SessionManagerTests.cs`) to verify:
   - Saving then loading a session results in identical state (file list count, rules count, UI flags).
   - `GetRecentSessions` returns correct recent files.
7. Ensure commands are bound to menu items (File → Save Session…, Load Session…). Update `MenuBar.axaml` to include these items with appropriate `Command` bindings.
8. Commit changes with conventional commit message.

**No placeholders:** All implementations must be complete; use simple UI dialogs that compile even if they are stubs.

**Next Steps:** After this task, proceed to Task 5 (Export functionality).