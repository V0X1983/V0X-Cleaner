using Microsoft.Win32;

namespace V0XCleaner.Services.Privacy;

/// <summary>Valeur du registre telle qu'elle existait, pour pouvoir la remettre à l'identique.</summary>
public sealed record RegistryData(object Value, RegistryValueKind Kind);

/// <summary>Accès minimal au registre, remplaçable en test.</summary>
public interface IPrivacyRegistry
{
    bool KeyExists(RegistryHive hive, string path);

    RegistryData? Read(RegistryHive hive, string path, string name);

    void Write(RegistryHive hive, string path, string name, RegistryData data);

    void Delete(RegistryHive hive, string path, string name);
}

public sealed class WindowsPrivacyRegistry : IPrivacyRegistry
{
    public bool KeyExists(RegistryHive hive, string path)
    {
        using var root = Open(hive);
        using var key = root.OpenSubKey(path);
        return key is not null;
    }

    public RegistryData? Read(RegistryHive hive, string path, string name)
    {
        using var root = Open(hive);
        using var key = root.OpenSubKey(path);
        var value = key?.GetValue(name, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
        return value is null ? null : new RegistryData(value, key!.GetValueKind(name));
    }

    public void Write(RegistryHive hive, string path, string name, RegistryData data)
    {
        using var root = Open(hive);
        using var key = root.CreateSubKey(path, writable: true);
        key.SetValue(name, data.Value, data.Kind);
    }

    public void Delete(RegistryHive hive, string path, string name)
    {
        using var root = Open(hive);
        using var key = root.OpenSubKey(path, writable: true);
        key?.DeleteValue(name, throwOnMissingValue: false);
    }

    private static RegistryKey Open(RegistryHive hive) => RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
}
