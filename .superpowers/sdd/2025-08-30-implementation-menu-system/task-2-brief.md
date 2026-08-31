# Task 2: Create MainViewModel commands for basic menu items

**Goal:** Add RelayCommand properties and initialization logic to MainViewModel.cs for the basic menu commands referenced in MenuBar.axaml:
- NewCommand, OpenCommand, SaveCommand, ExitCommand
- UndoCommand, RedoCommand, CutCommand, CopyCommand, PasteCommand, SelectAllCommand
- ShowToolbar, ShowStatusBar, IsFullScreen (bindable properties for checkable menu items)
- ApplyRulesCommand, PreviewChangesCommand, ResetPreviewCommand
- OptionsCommand, PreferencesCommand, ExtensionsCommand
- DocumentationCommand, AboutCommand

**Files:**
- Modify: src/OpenRename.App/ViewModels/MainViewModel.cs

**Interfaces:**
- Consumes: Existing services (_ruleEngine, _renameEngine, _undoManager, _fileSystemService, _sessionManager, _exportService)
- Produces: New IRelayCommand properties and bindable boolean properties for menu item states

**Steps:**
1. Add new ObservableProperty fields for bindable boolean states (ShowToolbar, ShowStatusBar, IsFullScreen)
2. Add new RelayCommand properties for each menu command
3. Implement the command methods (NewSessionAsync, OpenFolderAsync, SaveSessionAsync, ExitAsync, etc.)
4. Initialize menu commands in the constructor or an InitializeCommands method
5. Ensure existing commands (OpenFolderCommand, ApplyRulesCommand, UndoCommand, AddRuleCommand) remain functional
6. Add minimal implementations for new commands (many can be stubbed for now with StatusText updates)
7. Build the solution to ensure no compilation errors
8. Write a simple test that verifies the new commands exist and can be invoked
9. Commit the changes using a conventional‑commit message

Note: Many commands will be stubbed for now and implemented in later tasks (session management, export, etc.). The goal is to have the menu bindings compile and not throw null reference exceptions.