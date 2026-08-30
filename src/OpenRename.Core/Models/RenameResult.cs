namespace OpenRename.Core.Models;

public class RenameResult
{
    public FileEntry File { get; }
    public RenameStatus Status { get; }
    public string StatusMessage { get; }

    public RenameResult(FileEntry file, RenameStatus status, string message)
    {
        File = file;
        Status = status;
        StatusMessage = message;
    }

    public static RenameResult Ok(FileEntry file) =>
        new(file, RenameStatus.Ok, string.Empty);

    public static RenameResult Warning(FileEntry file, string message) =>
        new(file, RenameStatus.Warning, message);

    public static RenameResult Error(FileEntry file, string message) =>
        new(file, RenameStatus.Error, message);

    public static RenameResult Skipped(FileEntry file, string message) =>
        new(file, RenameStatus.Skipped, message);
}
