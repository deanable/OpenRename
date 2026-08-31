# Task 3: Implement DryRunCommand and add dry-run support to engines

**Goal:** Add dry-run functionality that allows users to simulate renaming operations without actually modifying files on disk.

**Files:**
- Create: `src/OpenRename.Core/Engine/DryRunEngine.cs`
- Modify: `src/OpenRename.Core/Engine/RenameEngine.cs` (to accept dry-run mode)
- Modify: `src/OpenRename.App/ViewModels/MainViewModel.cs` (add IsDryRun property and DryRunCommand)

**Interfaces:**
- Consumes: Existing RenameEngine, UndoManager, CollisionDetector
- Produces: DryRunEngine service that simulates renames and reports results without touching disk
- MainViewModel: IsDryRun bindable property and DryRunCommand to toggle dry-run mode

**Steps:**
1. Create DryRunEngine.cs that:
   - Takes UndoManager and CollisionDetector as dependencies
   - Has ExecuteAsync method that simulates renaming (validates names, detects collisions)
   - Returns RenameResult list without actually renaming files
   - Optionally tracks pending operations for undo preview

2. Modify MainViewModel.cs to:
   - Add IsDryRun ObservableProperty (default false)
   - Add DryRunCommand RelayCommand that toggles IsDryRun
   - Modify ApplyRenameAsync to use DryRunEngine when IsDryRun is true
   - Update StatusText to indicate dry-run mode

3. Ensure existing RenameEngine functionality remains unchanged when IsDryRun=false

4. Build the solution to ensure no compilation errors

5. Write tests that verify:
   - DryRunEngine returns correct results without touching filesystem
   - MainViewModel.IsDryRun toggles correctly
   - ApplyRenameAsync uses DryRunEngine when IsDryRun=true

6. Commit the changes using a conventional‑commit message

**Note:** The dry-run should:
- Validate proposed filenames (invalid characters, reserved names, length limits)
- Detect collisions (same directory, same name)
- Show warnings for potential issues
- Not actually rename any files
- Still update the UndoManager for preview purposes (but not commit to disk)