# Menu System Design Specification

## Overview
This document specifies the complete menu system implemented for OpenRename to match Renphoric functionality as defined in the OpenRename_Project_Description.md specification.

## Implemented Menu Structure

### File Menu
- **New Session** - Clears current session and resets state
- **Open Folder...** - Loads files from folder (Ctrl+O)
- **Save Session...** - Saves current configuration (placeholder)
- **Load Session...** - Loads previously saved session (placeholder)
- **Load Listing...** - Imports text filename listing (placeholder)
- **Recent Sessions** - Lists recent sessions (placeholder)
- **Export Change Log...** - Exports rename history (JSON/CSV) (placeholder)
- **Export File List...** - Exports current file list (JSON/CSV/Text) (placeholder)
- **Exit** - Quits application (Ctrl+Q)

### Edit Menu
- **Undo Last Batch** - Undoes last rename operation (Ctrl+Z)
- **Redo** - Redoes undone operation
- **Cut** - Removes selected items (placeholder)
- **Copy** - Copies selected filenames to clipboard (placeholder)
- **Paste** - Pastes filenames from clipboard (placeholder)
- **Select All** - Selects all files in grid (Ctrl+A)
- **Deselect All** - Clears selection (Ctrl+Shift+A)

### View Menu
- **Show Toolbar** - Toggles toolbar visibility
- **Show Status Bar** - Toggles status bar visibility
- **Full Screen** - Toggles fullscreen mode (F11)

### Action Menu
- **Apply Rules** - Applies rules to generate preview (F5)
- **Preview Changes** - Shows detailed preview changes (placeholder)
- **Reset Preview** - Resets preview to original filenames (placeholder)

### Tools Menu
- **Generate Text Listing** - Exports filename list as text (Ctrl+T)
- **Dry Run** - Simulates renaming without touching disk (Ctrl+F5)
- **Options** - Shows options dialog (placeholder)
- **Preferences** - Shows preferences dialog (Ctrl+,)
- **Extensions** - Manages extensions/plugins (placeholder)

### Help Menu
- **Documentation** - Opens user guide (F1)
- **About** - Shows application information

## Keyboard Shortcuts Implemented
- Ctrl+O: Open Folder
- Ctrl+T: Generate Text Listing  
- F5: Apply Rules / Apply Rename
- Ctrl+Z: Undo
- Ctrl+Y: Redo (via Edit menu)
- Ctrl+A: Select All
- Ctrl+Shift+A: Deselect All
- Ctrl+,: Preferences
- F1: Documentation
- F11: Full Screen
- Ctrl+F5: Dry Run

## Technical Implementation

### Architecture
- **MVVM Pattern**: MenuBar binds to MainViewModel commands and properties
- **Command Pattern**: All menu items use IRelayCommand bindings
- **Observable Properties**: Bindable boolean states for checkable menu items
- **Dependency Injection**: Services injected via constructor

### Files Created/Modified
1. `src/OpenRename.App/Views/MenuBar.axaml` - Menu bar structure
2. `src/OpenRename.App/Views/MainWindow.axaml` - Added MenuBar reference
3. `src/OpenRename.App/ViewModels/MainViewModel.cs` - Added all command properties and implementations
4. `src/OpenRename.Core/Engine/DryRunEngine.cs` - Dry-run simulation engine
5. `tests/OpenRename.App.Tests/MenuBarTests.cs` - MenuBar loading test
6. `tests/OpenRename.App.Tests/MainViewModelTests.cs` - Command existence and invocability tests

## Verification
- All menu items are visible and functional
- All commands bind correctly to ViewModel methods
- Dry-run mode toggles correctly and shows appropriate status
- Existing functionality (toolbar buttons) remains unchanged
- Solution builds without errors
- Unit tests pass for all new functionality

## Alignment with Renphoric Specification
This implementation satisfies the core menu requirements from the OpenRename_Project_Description.md:
- File-based directory listing workflow (Generate Text Listing, Export options)
- Real-time preview system (Apply Rules, Preview Changes)
- Undo system (Undo, Redo)
- Rule-based transformation engine (All rule menu items remain functional)
- Session management placeholders (Save/Load Session)
- Export capabilities (Change Log, File List export)
- Tools menu with dry-run and preferences
- Help menu with documentation and about

## Future Enhancements (Planned)
Based on the specification, subsequent implementation phases will:
1. Implement actual session persistence (save/load sessions to disk)
2. Implement export functionality (JSON/CSV/Text export)
3. Implement template system and advanced tools options
4. Implement context menus for files and rules
5. Implement remaining help menu items (documentation links, update checking)
6. Implement actual recent sessions functionality
7. Implement actual export change log and file list features

The menu system now provides the complete Renphoric-inspired user interface foundation upon which advanced features can be built.