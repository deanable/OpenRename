using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using OpenRename.Core.Engine;
using OpenRename.Core.Models;
using OpenRename.Core.Rules;
using OpenRename.Core.Services;

namespace OpenRename.CLI;

class Program
{
    static async Task<int> Main(string[] args)
    {
        if (args.Length == 0 || args.Contains("--help") || args.Contains("-h"))
        {
            PrintUsage();
            return 0;
        }

        // Parse arguments
        string? inputDir = null;
        string? find = null;
        string? replace = null;
        string? rulesFile = null;
        string? extension = null;
        bool recursive = true;
        bool dryRun = false;

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "-i":
                case "--input":
                    if (i + 1 < args.Length) inputDir = args[++i];
                    break;
                case "-f":
                case "--find":
                    if (i + 1 < args.Length) find = args[++i];
                    break;
                case "-r":
                case "--replace":
                    if (i + 1 < args.Length) replace = args[++i];
                    break;
                case "-p":
                case "--rules":
                    if (i + 1 < args.Length) rulesFile = args[++i];
                    break;
                case "-e":
                case "--extension":
                    if (i + 1 < args.Length) extension = args[++i];
                    break;
                case "-R":
                case "--no-recursive":
                    recursive = false;
                    break;
                case "-d":
                case "--dry-run":
                    dryRun = true;
                    break;
            }
        }

        if (string.IsNullOrEmpty(inputDir))
        {
            Console.Error.WriteLine("Error: --input directory is required");
            PrintUsage();
            return 1;
        }

        var input = new DirectoryInfo(inputDir);
        if (!input.Exists)
        {
            Console.Error.WriteLine($"Error: Directory not found: {inputDir}");
            return 1;
        }

        await ExecuteRename(input, find, replace,
            rulesFile != null ? new FileInfo(rulesFile) : null,
            extension, recursive, dryRun);
        return 0;
    }

    static void PrintUsage()
    {
        Console.WriteLine("OpenRename - Cross-platform batch file renaming tool");
        Console.WriteLine();
        Console.WriteLine("Usage: openrename --input <directory> [options]");
        Console.WriteLine();
        Console.WriteLine("Options:");
        Console.WriteLine("  -i, --input <dir>      Input directory (required)");
        Console.WriteLine("  -f, --find <text>      Text to find in filenames");
        Console.WriteLine("  -r, --replace <text>   Text to replace with");
        Console.WriteLine("  -p, --rules <file>     JSON file containing rename rules");
        Console.WriteLine("  -e, --extension <ext>  Filter by extension (e.g., *.mp4)");
        Console.WriteLine("  -R, --no-recursive     Don't scan subdirectories");
        Console.WriteLine("  -d, --dry-run          Simulate without modifying files");
        Console.WriteLine("  -h, --help             Show this help message");
        Console.WriteLine();
        Console.WriteLine("Examples:");
        Console.WriteLine("  openrename -i ./photos -f \" \" -r \"_\"");
        Console.WriteLine("  openrename -i ./videos -e \"*.mp4\" -f \"raw_\" -r \"\"");
        Console.WriteLine("  openrename -i ./docs -p rules.json");
    }

    static async Task ExecuteRename(
        DirectoryInfo input,
        string? find,
        string? replace,
        FileInfo? rulesFile,
        string? extension,
        bool recursive,
        bool dryRun)
    {
        Console.WriteLine("OpenRename - Batch File Renaming Tool");
        Console.WriteLine("=====================================");
        Console.WriteLine();

        var fileService = new FileSystemService();
        var ruleEngine = new RuleEngine();
        var undoManager = new UndoManager();
        var collisionDetector = new CollisionDetector();
        var renameEngine = new RenameEngine(undoManager, collisionDetector);

        // Load files
        var files = fileService.LoadDirectory(input.FullName, recursive, extensionFilter: extension);

        Console.WriteLine($"Loaded {files.Count} files from {input.FullName}");
        Console.WriteLine();

        // Add simple find/replace rule if provided
        if (!string.IsNullOrEmpty(find))
        {
            var rule = new FindAndReplaceRule
            {
                FindText = find,
                ReplaceText = replace ?? string.Empty
            };
            ruleEngine.AddRule(rule);
        }

        // Load rules from JSON file
        if (rulesFile != null && File.Exists(rulesFile.FullName))
        {
            var json = await File.ReadAllTextAsync(rulesFile.FullName);
            var preset = JsonSerializer.Deserialize<RulePreset>(json);
            if (preset != null)
            {
                ruleEngine.LoadFromPreset(preset);
                Console.WriteLine($"Loaded {preset.Rules.Count} rules from {rulesFile.Name}");
            }
        }

        // Apply rules
        Console.WriteLine("Applying rules...");
        foreach (var file in files)
        {
            file.ProposedName = ruleEngine.ApplyRules(file.OriginalName, file);
        }

        // Show preview
        Console.WriteLine();
        Console.WriteLine("Preview:");
        Console.WriteLine(new string('-', 80));
        foreach (var file in files.Take(20))
        {
            var indicator = file.OriginalName == file.ProposedName ? "  " : "->";
            Console.WriteLine($"  {file.OriginalName,-40} {indicator} {file.ProposedName}");
        }
        if (files.Count > 20)
        {
            Console.WriteLine($"  ... and {files.Count - 20} more files");
        }
        Console.WriteLine(new string('-', 80));
        Console.WriteLine();

        // Check for collisions
        var collisions = collisionDetector.DetectCollisions(files);
        var hasErrors = collisions.Any(c => c.Status == RenameStatus.Error);
        var warnings = collisions.Count(c => c.Status == RenameStatus.Warning);

        if (warnings > 0)
        {
            Console.WriteLine($"Warning: {warnings} files have potential issues");
        }

        if (hasErrors)
        {
            Console.WriteLine("Error: Collision detected. Rename aborted.");
            foreach (var collision in collisions.Where(c => c.Status == RenameStatus.Error))
            {
                Console.WriteLine($"  {collision.File.OriginalName}: {collision.StatusMessage}");
            }
            return;
        }

        // Execute rename
        if (dryRun)
        {
            Console.WriteLine("Dry run complete. No files were modified.");
        }
        else
        {
            Console.WriteLine("Executing rename...");
            renameEngine.ProgressChanged += (current, total, name) =>
            {
                Console.Write($"\r  Progress: {current}/{total} ({name})");
            };

            var results = await renameEngine.ExecuteAsync(files);
            Console.WriteLine();

            var success = results.Count(r => r.Status == RenameStatus.Ok);
            var errors = results.Count(r => r.Status == RenameStatus.Error);

            Console.WriteLine($"Complete: {success} renamed, {errors} errors");
        }
    }
}
