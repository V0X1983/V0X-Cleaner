using V0XCleaner.Core.Models;
using V0XCleaner.Services.Startup;
using Xunit;

namespace V0XCleaner.Tests;

public class SlowdownAnalyzerTests
{
    private const long Mo = 1024 * 1024;

    private static StartupEntry Entry(string exe, bool enabled = true) => new()
    {
        Id = exe,
        Name = exe,
        Command = $"\"C:\\Apps\\{exe}\" --silent",
        Source = StartupEntrySource.RegistryRun,
        IsEnabled = enabled,
        Location = @"HKCU\Software\Microsoft\Windows\CurrentVersion\Run"
    };

    [Fact]
    public void Compte_seulement_les_programmes_facultatifs_qui_pesent()
    {
        var memory = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase)
        {
            ["Discord"] = 300 * Mo,
            ["steam"] = 10 * Mo,
            ["SecurityHealthSystray"] = 200 * Mo,
            ["inconnu"] = 500 * Mo,
            ["Spotify"] = 400 * Mo
        };

        var result = SlowdownAnalyzer.Find(
            [Entry("Discord.exe"), Entry("steam.exe"), Entry("SecurityHealthSystray.exe"),
                Entry("inconnu.exe"), Entry("Spotify.exe", enabled: false), Entry("OneDrive.exe")],
            memory);

        var program = Assert.Single(result);
        Assert.Equal("Discord.exe", program.Name);
        Assert.Equal(300 * Mo, program.MemoryBytes);
    }
}
