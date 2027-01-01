using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Win32;
using V0XCleaner.Services.Privacy;
using Xunit;

namespace V0XCleaner.Tests;

public sealed class PrivacyTests : IDisposable
{
    private sealed class FakeRegistry : IPrivacyRegistry
    {
        public Dictionary<string, RegistryData> Values { get; } = [];

        public bool KeyExists(RegistryHive hive, string path) => false;

        public RegistryData? Read(RegistryHive hive, string path, string name) => Values.GetValueOrDefault($"{hive}|{path}|{name}");

        public void Write(RegistryHive hive, string path, string name, RegistryData data) => Values[$"{hive}|{path}|{name}"] = data;

        public void Delete(RegistryHive hive, string path, string name) => Values.Remove($"{hive}|{path}|{name}");
    }

    private readonly string _backup = Path.Combine(Path.GetTempPath(), $"v0x-privacy-{Guid.NewGuid():N}.json");
    private readonly FakeRegistry _registry = new();

    public void Dispose() => File.Delete(_backup);

    private PrivacyManager Manager() => new(_registry, NullLogger<PrivacyManager>.Instance, _backup);

    private static PrivacySetting Setting(string id) => PrivacyCatalog.All.Single(s => s.Id == id);

    [Fact]
    public void ProtectThenUndo_RestoresPreviousValues_EvenAfterRestart()
    {
        var setting = Setting("typing");
        var first = setting.Values[0];
        _registry.Write(first.Hive, first.Path, first.Name, new RegistryData(0, RegistryValueKind.DWord));

        Assert.Null(Manager().SetProtected(setting, true));
        Assert.True(Manager().IsProtected(setting));
        Assert.Null(Manager().SetProtected(setting, true));
        Assert.Null(Manager().SetProtected(setting, false));

        var remaining = Assert.Single(_registry.Values);
        Assert.Equal(0, remaining.Value.Value);
    }

    [Fact]
    public void Undo_WithoutBackup_ReturnsToWindowsDefault()
    {
        var setting = Setting("diagtrack");
        var value = setting.Values[0];
        _registry.Write(value.Hive, value.Path, value.Name, new RegistryData(4, RegistryValueKind.DWord));

        Assert.Null(Manager().SetProtected(setting, false));

        Assert.Equal(2, _registry.Read(value.Hive, value.Path, value.Name)!.Value);
    }

    [Fact]
    public void Settings_ForAbsentService_AreHidden() =>
        Assert.DoesNotContain(Manager().GetSettings(), s => s.Id == "diagtrack");

    [Fact]
    public void Catalog_IdsAreUnique_AndMachineSettingsNeedAdmin()
    {
        Assert.Equal(PrivacyCatalog.All.Count, PrivacyCatalog.All.Select(s => s.Id).Distinct().Count());
        Assert.True(Setting("telemetry").RequiresAdmin);
        Assert.True(Setting("bing-search").RequiresAdmin);
        Assert.False(Setting("advertising-id").RequiresAdmin);
    }
}
