# Task 1: Add basic menu‑bar structure

**Goal:** Create a new Avalonia XAML file `MenuBar.axaml` containing a top‑level `MenuBar` with cascading `File`, `Edit`, `View`, `Action`, `Tools`, and `Help` menus. Each menu should expose placeholder `Header` values and bind to a placeholder `Command` property.

**Files:**
- Create: `src/OpenRename.App/Views/MenuBar.axaml`
- Modify: `src/OpenRename.App/Views/MainWindow.axaml` – insert `<menus:MenuBar .../>` at the top of the `DockPanel`.

**Interfaces:**
- Consumes: None (pure UI). No code‑behind needed at this stage.
- Produces: XAML UI that can later be bound to `MainViewModel` commands.

**Steps:**
1. Write `MenuBar.axaml` with Avalonia `<MenuBar>` element and placeholder `<MenuItem Header="File"/>` etc.
2. Add a XAML namespace alias `menus` pointing to the current assembly.
3. Insert the `MenuBar` into `MainWindow.axaml` before the existing toolbar.
4. Build the solution to ensure no XAML errors.
5. Commit the new files with a conventional commit message.
