using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Win32;
using V0XCleaner.Core.Abstractions;
using V0XCleaner.Core.Models;
using V0XCleaner.Services;
using V0XCleaner.Services.Cleaners;
using V0XCleaner.Services.FileSystem;
using V0XCleaner.Services.RegistryCleanup;
using V0XCleaner.Services.Startup;

namespace V0XCleaner.Tests;

/// <summary>N'utilise que des fichiers temporaires et une clé HKCU créée par le test.</summary>
public class CorrectionsTests : IDisposable
{
    private sealed class FakeSettings : ISettingsService
    {
        public AppSettings Current { get; } = new() { QuarantineEnabled = true };
        public event EventHandler? SettingsChanged { add { } remove { } }
        public Task SaveAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private readonly string _root = Path.Combine(Path.GetTempPath(), "v0x-corr-" + Guid.NewGuid());
    private readonly string _key = @"Software\V0XCleanerTest-" + Guid.NewGuid().ToString("N");
    private readonly List<string> _backups = [];
    private readonly RegistryBackupService _backup = new(NullLogger<RegistryBackupService>.Instance);

    public CorrectionsTests() => Directory.CreateDirectory(_root);

    public void Dispose()
    {
        Registry.CurrentUser.DeleteSubKeyTree(_key, throwOnMissingSubKey: false);
        _backups.ForEach(File.Delete);
        Directory.Delete(_root, recursive: true);
    }

    [Fact]
    public async Task QuarantaineImpossible_LeFichierEstConserve()
    {
        var file = Path.Combine(_root, "important.txt");
        File.WriteAllText(file, "x");
        var notAFolder = Path.Combine(_root, "bloque");
        File.WriteAllText(notAFolder, "");
        var quarantine = new QuarantineService(NullLogger<QuarantineService>.Instance, notAFolder);
        var cleaner = new FileDeletionCleaner(new PathGuard(), quarantine, new FakeSettings(), NullLogger<FileDeletionCleaner>.Instance);

        var result = await cleaner.CleanAsync(
            [new CleanupItem { Id = file, DisplayPath = file, Category = CleanupCategory.Registry, SizeBytes = 1 }],
            OperationMode.Execute);

        Assert.True(File.Exists(file));
        Assert.Equal(1, result.FailedCount);
        Assert.Equal(0, result.SucceededCount);
    }

    [Fact]
    public async Task DeuxSauvegardesDeSuite_NeSEcrasentPas()
    {
        Registry.CurrentUser.CreateSubKey(_key + @"\a").Dispose();
        Registry.CurrentUser.CreateSubKey(_key + @"\b").Dispose();

        var first = await _backup.BackupKeysAsync([@"HKCU\" + _key + @"\a"]);
        var second = await _backup.BackupKeysAsync([@"HKCU\" + _key + @"\b", @"HKCU\" + _key + @"\absente"]);
        _backups.AddRange([first!, second!]);

        Assert.NotEqual(first, second);
        Assert.Contains(@"\a]", File.ReadAllText(first!));
        Assert.Contains(@"\b]", File.ReadAllText(second!));
    }

    [Fact]
    public void ExistenceDesClesEtValeurs()
    {
        using (var key = Registry.CurrentUser.CreateSubKey(_key))
        {
            key.SetValue("v", "1");
        }

        Assert.True(RegistryPathHelper.KeyExists(@"HKCU\" + _key));
        Assert.True(RegistryPathHelper.ValueExists(@"HKCU\" + _key, "v"));
        Assert.False(RegistryPathHelper.ValueExists(@"HKCU\" + _key, "autre"));
        Assert.False(RegistryPathHelper.KeyExists(@"HKCU\" + _key + @"\absente"));
    }

    [Theory]
    [InlineData(2, true)]
    [InlineData(6, true)]
    [InlineData(3, false)]
    public void EtatDeDemarrage(int firstByte, bool expected)
    {
        using (var key = Registry.CurrentUser.CreateSubKey(_key))
        {
            key.SetValue("app", new byte[] { (byte)firstByte, 0, 0, 0 }, RegistryValueKind.Binary);
        }

        Assert.Equal(expected, StartupApprovedHelper.IsEnabled(Registry.CurrentUser, _key, "app"));
    }

    [Theory]
    [InlineData("pagefile.sys", false)]
    [InlineData("hiberfil.sys", false)]
    [InlineData(@"dossier\pagefile.sys", true)]
    public void FichiersSystemeProteges(string relative, bool expected)
    {
        var path = Path.Combine(Path.GetPathRoot(Environment.SystemDirectory)!, relative);
        Assert.Equal(expected, new PathGuard().IsSafeToDelete(path, out _));
    }
}
