using Microsoft.Extensions.Logging.Abstractions;
using V0XCleaner.Services;
using Xunit;

namespace V0XCleaner.Tests;

public sealed class QuarantineRecoveryTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("v0x-journal-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private QuarantineService Service() => new(NullLogger<QuarantineService>.Instance, Path.Combine(_root, "q"));

    [Fact]
    public void FilesRemainRestorable_WhenTheAppStopsBeforeSavingTheIndex()
    {
        var first = Path.Combine(_root, "a.txt");
        var second = Path.Combine(_root, "b.txt");
        File.WriteAllText(first, "a");
        File.WriteAllText(second, "b");
        var interrupted = Service();
        interrupted.Quarantine(first);
        interrupted.Quarantine(second); // aucun Flush : arrêt brutal
        File.AppendAllText(Path.Combine(_root, "q", "journal.jsonl"), "{\"Id\":\"coup");

        var restarted = Service();
        var entries = restarted.GetEntries();

        Assert.Equal(2, entries.Count);
        Assert.True(restarted.Restore(entries[0].Id, out _));
        Assert.Single(Service().GetEntries());
    }
}
