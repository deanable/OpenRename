using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using OpenRename.Core.Engine;
using OpenRename.Core.Models;

namespace OpenRename.App.ViewModels;

public class FileEntryViewModel : INotifyPropertyChanged
{
    public FileEntry FileEntry { get; }
    private string _proposedName = string.Empty;
    private string _statusIcon = "OK";
    private RenameStatus _status = RenameStatus.Ok;
    private string _statusMessage = string.Empty;

    public FileEntryViewModel(FileEntry fileEntry)
    {
        FileEntry = fileEntry;
        _proposedName = fileEntry.OriginalName;
    }

    public string OriginalName => FileEntry.OriginalName;

    public string ProposedName
    {
        get => _proposedName;
        set
        {
            if (_proposedName != value)
            {
                _proposedName = value;
                FileEntry.ProposedName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasChanges));
                OnPropertyChanged(nameof(DisplayText));
            }
        }
    }

    public string StatusIcon
    {
        get => _statusIcon;
        set { _statusIcon = value; OnPropertyChanged(); }
    }

    public RenameStatus Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(); }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set { _statusMessage = value; OnPropertyChanged(); }
    }

    public string SizeText => FormatFileSize(FileEntry.Size);

    public string LastModifiedText => FileEntry.LastModified.ToString("yyyy-MM-dd HH:mm");

    public bool IsSelected
    {
        get => FileEntry.IsSelected;
        set
        {
            FileEntry.IsSelected = value;
            OnPropertyChanged();
        }
    }

    public bool HasChanges => OriginalName != ProposedName;

    public string DisplayText => HasChanges ? $"{OriginalName} -> {ProposedName}" : OriginalName;

    public void UpdateStatus(List<RenameResult> results)
    {
        var result = results.Find(r => r.File == FileEntry);
        if (result != null)
        {
            Status = result.Status;
            StatusIcon = result.Status switch
            {
                RenameStatus.Ok => "OK",
                RenameStatus.Warning => "WARN",
                RenameStatus.Error => "ERR",
                RenameStatus.Skipped => "SKIP",
                _ => "?"
            };
            StatusMessage = result.StatusMessage;
        }
    }

    private static string FormatFileSize(long bytes)
    {
        string[] sizes = ["B", "KB", "MB", "GB", "TB"];
        int order = 0;
        double size = bytes;
        while (size >= 1024 && order < sizes.Length - 1)
        {
            order++;
            size /= 1024;
        }
        return $"{size:0.##} {sizes[order]}";
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
