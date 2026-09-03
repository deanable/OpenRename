using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Moq;
using OpenRename.Core.Models;
using OpenRename.Core.Services;
using Xunit;

namespace OpenRename.Core.Tests;

public class SessionManagerTests
{
    [Fact]
    public async Task SaveSessionAsync_And_LoadSessionAsync_Should_RoundTrip()
    {
        // Arrange
        var fileSystemServiceMock = new Mock<FileSystemService>();
        var sessionManager = new SessionManager(fileSystemServiceMock.Object);

        var testSession = new SessionData
        {
            DirectoryPath = @"C:\Test\Directory",
            Files = new List<FileEntryDto> {
                new FileEntryDto
                {
                    OriginalPath = @"C:\Test\Directory\file1.txt",
                    OriginalName = "file1.txt",
                    Directory = @"C:\Test\Directory",
                    Extension = ".txt",
                    Size = 1024,
                    LastModified = DateTime.Now.AddDays(-1),
                    RelativePath = "file1.txt",
                    ProposedName = "file1_renamed.txt",
                    IsSelected = true
                }
            },
            Rules = new List<RuleConfig> {
                new RuleConfig
                {
                    RuleType = "FindAndReplaceRule",
                    IsEnabled = true,
                    Order = 0,
                    Parameters = new Dictionary<string, string> {
                        { "FindText", "old" },
                        { "ReplaceText", "new" }
                    }
                }
            },
            ShowToolbar = true,
            ShowStatusBar = true,
            IsFullScreen = false
        };

        // Act - Save
        var tempPath = Path.GetTempFileName() + ".openrename-session";
        await sessionManager.SaveSessionAsync(testSession, tempPath);

        // Act - Load
        var loadedSession = await sessionManager.LoadSessionAsync(tempPath);

        // Assert
        Assert.NotNull(loadedSession);
        Assert.Equal(testSession.DirectoryPath, loadedSession.DirectoryPath);
        Assert.Equal(testSession.Files.Count, loadedSession.Files.Count);
        Assert.Equal(testSession.Rules.Count, loadedSession.Rules.Count);
        Assert.Equal(testSession.ShowToolbar, loadedSession.ShowToolbar);
        Assert.Equal(testSession.ShowStatusBar, loadedSession.ShowStatusBar);
        Assert.Equal(testSession.IsFullScreen, loadedSession.IsFullScreen);

        // Cleanup
        File.Delete(tempPath);
    }

    [Fact]
    public async Task GetRecentSessions_Should_Return_UpTo10Files()
    {
        // Arrange
        var fileSystemServiceMock = new Mock<FileSystemService>();
        var sessionManager = new SessionManager(fileSystemServiceMock.Object);

        // Create test session directory
        var sessionDir = Path.Combine(Path.GetTempPath(), "OpenRenameTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(sessionDir);

        // Point the session manager at the test directory
        sessionManager = new SessionManager(fileSystemServiceMock.Object, sessionDir);

        // Create 15 test session files
        for (int i = 0; i < 15; i++)
        {
            var filePath = Path.Combine(sessionDir, $"session_{i}.json");
            await File.WriteAllTextAsync(filePath, "{}");
        }

        // Act
        var recentSessions = sessionManager.GetRecentSessions();

        // Assert
        Assert.Equal(10, recentSessions.Count);

        // Cleanup
        Directory.Delete(sessionDir, true);
    }

    [Fact]
    public async Task LoadSessionAsync_With_NonExistentFile_Should_Return_Null()
    {
        // Arrange
        var fileSystemServiceMock = new Mock<FileSystemService>();
        var sessionManager = new SessionManager(fileSystemServiceMock.Object);

        // Act
        var loadedSession = await sessionManager.LoadSessionAsync("nonexistent.json");

        // Assert
        Assert.Null(loadedSession);
    }
}