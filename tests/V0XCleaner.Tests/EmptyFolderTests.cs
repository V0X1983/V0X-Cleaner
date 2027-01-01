using Microsoft.Extensions.Logging.Abstractions;
using V0XCleaner.Core.Abstractions;
using V0XCleaner.Core.Models;
using V0XCleaner.Services;
using V0XCleaner.Services.Cleaners;
using V0XCleaner.Services.FileSystem;
using Xunit;

namespace V0XCleaner.Tests;

public sealed class EmptyFolderTests
{
    private sealed class NoFiles : ICleaner
    {
        public string Key => "file-deletion";

        public Task<CleanupResult> CleanAsync(IReadOnlyList<CleanupItem> items, OperationMode mode, CancellationToken cancellationToken = default) =>
            Task.FromResult(new CleanupResult { Mode = mode, SucceededCount = 0, FailedCount = 0, FreedBytes = 0, Errors = [] });
    }

    [Theory]
    [InlineData(OperationMode.Execute, false)]
    [InlineData(OperationMode.Simulate, true)]
    public async Task RemovesOnlyOldEmptySubfolders(OperationMode mode, bool oldStillThere)
    {
        var root = Directory.CreateTempSubdirectory("v0x-empty-").FullName;
        try
        {
            var old = Directory.CreateDirectory(Path.Combine(root, "old", "nested")).Parent!;
            var full = Directory.CreateDirectory(Path.Combine(root, "full"));
            File.WriteAllText(Path.Combine(full.FullName, "a.txt"), "x");
            var yesterday = DateTime.UtcNow.AddDays(-2);
            old.CreationTimeUtc = full.CreationTimeUtc = yesterday;
            Directory.SetCreationTimeUtc(Path.Combine(old.FullName, "nested"), yesterday);
            var recent = Directory.CreateDirectory(Path.Combine(root, "recent"));
            var cleaner = new EmptyFolderCleaner(new NoFiles(), [root], new PathGuard(), new SettingsService(NullLogger<SettingsService>.Instance), NullLogger.Instance);

            await cleaner.CleanAsync([], mode);

            Assert.Equal(oldStillThere, Directory.Exists(old.FullName));
            Assert.True(full.Exists && Directory.Exists(recent.FullName) && Directory.Exists(root));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
}
