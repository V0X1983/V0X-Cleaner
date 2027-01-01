using System.Security;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using V0XCleaner.Services.Native;

namespace V0XCleaner.Services.Privacy;

public interface IPrivacyManager
{
    /// <summary>Les réglages qui concernent ce PC.</summary>
    IReadOnlyList<PrivacySetting> GetSettings();

    bool IsProtected(PrivacySetting setting);

    /// <summary>Coupe la collecte, ou remet les valeurs d'avant. Null si réussi, sinon le message d'erreur.</summary>
    string? SetProtected(PrivacySetting setting, bool protect);
}

/// <summary>
/// Applique les réglages de vie privée. Les valeurs d'origine sont mémorisées sur le disque avant
/// la première modification, pour que chaque interrupteur soit réversible.
/// </summary>
public sealed class PrivacyManager : IPrivacyManager
{
    private sealed record Saved(int? Number, string? Text, RegistryValueKind Kind);

    private readonly IPrivacyRegistry _registry;
    private readonly ILogger<PrivacyManager> _logger;
    private readonly string _backupPath;

    public PrivacyManager(IPrivacyRegistry registry, ILogger<PrivacyManager> logger)
        : this(registry, logger, Path.Combine(AppPaths.RootFolder, "privacy-backup.json"))
    {
    }

    internal PrivacyManager(IPrivacyRegistry registry, ILogger<PrivacyManager> logger, string backupPath)
    {
        _registry = registry;
        _logger = logger;
        _backupPath = backupPath;
    }

    public IReadOnlyList<PrivacySetting> GetSettings() => PrivacyCatalog.All
        .Where(s => s.RequiredKey is null || _registry.KeyExists(RegistryHive.LocalMachine, s.RequiredKey))
        .ToList();

    public bool IsProtected(PrivacySetting setting)
    {
        try
        {
            return setting.Values.All(v => _registry.Read(v.Hive, v.Path, v.Name)?.Value is int i && i == v.Protected);
        }
        catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
        {
            _logger.LogWarning(ex, "Lecture impossible du réglage {Id}.", setting.Id);
            return false;
        }
    }

    public string? SetProtected(PrivacySetting setting, bool protect)
    {
        try
        {
            var backup = LoadBackup();
            if (protect)
            {
                // La sauvegarde est écrite avant de toucher au registre : une panne ne perd pas l'état d'origine.
                if (!IsProtected(setting))
                {
                    foreach (var value in setting.Values)
                    {
                        backup[Key(value)] = ToSaved(_registry.Read(value.Hive, value.Path, value.Name));
                    }

                    SaveBackup(backup);
                }

                foreach (var value in setting.Values)
                {
                    _registry.Write(value.Hive, value.Path, value.Name, new RegistryData(value.Protected, RegistryValueKind.DWord));
                }
            }
            else
            {
                foreach (var value in setting.Values)
                {
                    Restore(value, backup.GetValueOrDefault(Key(value)), backup.ContainsKey(Key(value)));
                }

                foreach (var value in setting.Values)
                {
                    backup.Remove(Key(value));
                }

                SaveBackup(backup);
            }

            return null;
        }
        catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException)
        {
            _logger.LogWarning(ex, "Accès refusé pour le réglage {Id}.", setting.Id);
            return "Windows a refusé la modification (droits administrateur requis, ou réglage verrouillé).";
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        {
            _logger.LogError(ex, "Impossible de modifier le réglage {Id}.", setting.Id);
            return ex.Message;
        }
    }

    private void Restore(PrivacyValue value, Saved? saved, bool known)
    {
        if (known && saved is not null)
        {
            object data = saved.Number is int number ? number : saved.Text ?? string.Empty;
            _registry.Write(value.Hive, value.Path, value.Name, new RegistryData(data, saved.Kind));
        }
        else if (!known && value.Default is int original)
        {
            // Coupé par Windows ou un autre outil : on revient à la valeur d'origine de Windows.
            _registry.Write(value.Hive, value.Path, value.Name, new RegistryData(original, RegistryValueKind.DWord));
        }
        else
        {
            _registry.Delete(value.Hive, value.Path, value.Name);
        }
    }

    private static Saved? ToSaved(RegistryData? data) => data switch
    {
        null => null,
        { Value: int number } => new Saved(number, null, data.Kind),
        _ => new Saved(null, data.Value.ToString(), RegistryValueKind.String)
    };

    private static string Key(PrivacyValue value) => $@"{value.Hive}\{value.Path}\{value.Name}";

    private Dictionary<string, Saved?> LoadBackup() => File.Exists(_backupPath)
        ? JsonSerializer.Deserialize<Dictionary<string, Saved?>>(File.ReadAllText(_backupPath)) ?? []
        : [];

    private void SaveBackup(Dictionary<string, Saved?> backup)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_backupPath)!);
        File.WriteAllText(_backupPath, JsonSerializer.Serialize(backup));
    }
}
