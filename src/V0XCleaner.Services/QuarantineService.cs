using System.Security;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using V0XCleaner.Core.Abstractions;
using V0XCleaner.Core.Models;
using V0XCleaner.Services.Native;

namespace V0XCleaner.Services;

/// <summary>
/// Implémentation fichier de la "corbeille de sécurité" : chaque fichier mis en quarantaine est
/// déplacé dans un sous-dossier dédié (identifié par un GUID) sous <see cref="AppPaths.QuarantineFolder"/>,
/// et un index JSON garde la trace de son emplacement d'origine pour permettre la restauration.
/// </summary>
public sealed class QuarantineService(ILogger<QuarantineService> logger, string? rootFolder = null) : IQuarantineService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly object _lock = new();
    private List<QuarantineEntry>? _cache;
    private int _unsaved;

    private const int FlushEvery = 200;

    private string Root => rootFolder is null ? AppPaths.QuarantineFolder : Directory.CreateDirectory(rootFolder).FullName;

    private string IndexFilePath => Path.Combine(Root, "index.json");

    /// <summary>Une ligne par fichier déplacé depuis la dernière écriture de l'index.</summary>
    private string JournalFilePath => Path.Combine(Root, "journal.jsonl");

    public QuarantineEntry? Quarantine(string path)
    {
        lock (_lock)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return null;
                }

                var sizeBytes = new FileInfo(path).Length;
                var id = Guid.NewGuid().ToString("N");
                var entryFolder = Path.Combine(Root, id);
                Directory.CreateDirectory(entryFolder);

                var destination = Path.Combine(entryFolder, Path.GetFileName(path));

                var entry = new QuarantineEntry
                {
                    Id = id,
                    OriginalPath = path,
                    QuarantinedPath = destination,
                    SizeBytes = sizeBytes,
                    QuarantinedAtUtc = DateTime.UtcNow
                };

                // Lu avant d'écrire le journal, pour ne pas compter ce fichier deux fois.
                var entries = LoadIndex();

                // Noté avant le déplacement : un arrêt brutal ne fait pas perdre l'emplacement d'origine.
                File.AppendAllText(JournalFilePath, JsonSerializer.Serialize(entry) + "\n");
                File.Move(path, destination);

                entries.Add(entry);
                if (++_unsaved >= FlushEvery)
                {
                    SaveIndex(entries);
                }

                return entry;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException)
            {
                logger.LogWarning(ex, "Échec de la mise en quarantaine de {Path}", path);
                return null;
            }
        }
    }

    public void Flush()
    {
        lock (_lock)
        {
            if (_unsaved > 0)
            {
                SaveIndex(LoadIndex());
            }
        }
    }

    public IReadOnlyList<QuarantineEntry> GetEntries()
    {
        lock (_lock)
        {
            return LoadIndex().OrderByDescending(e => e.QuarantinedAtUtc).ToList();
        }
    }

    public bool Restore(string entryId, out string? error)
    {
        lock (_lock)
        {
            var entries = LoadIndex();
            var entry = entries.FirstOrDefault(e => e.Id == entryId);
            if (entry is null)
            {
                error = "Entrée de quarantaine introuvable.";
                return false;
            }

            if (File.Exists(entry.OriginalPath))
            {
                error = "Un fichier existe déjà à l'emplacement d'origine.";
                return false;
            }

            try
            {
                var directory = Path.GetDirectoryName(entry.OriginalPath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.Move(entry.QuarantinedPath, entry.OriginalPath);

                entries.Remove(entry);
                SaveIndex(entries);
                TryDeleteEntryFolder(entry.Id);

                error = null;
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException)
            {
                logger.LogWarning(ex, "Échec de la restauration de {Path}", entry.OriginalPath);
                error = ex.Message;
                return false;
            }
        }
    }

    public bool PurgeEntry(string entryId)
    {
        lock (_lock)
        {
            var entries = LoadIndex();
            var entry = entries.FirstOrDefault(e => e.Id == entryId);
            if (entry is null)
            {
                return false;
            }

            TryDeleteEntryFolder(entry.Id);
            entries.Remove(entry);
            SaveIndex(entries);
            return true;
        }
    }

    public int PurgeExpired(TimeSpan retention, IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var entries = LoadIndex();
            var cutoff = DateTime.UtcNow - retention;
            var expired = entries.Where(e => e.QuarantinedAtUtc <= cutoff).ToList();
            var orphanNames = FindOrphanFolders(entries, cutoff);
            var total = Math.Max(1, expired.Count + orphanNames.Count);
            var done = 0;
            var removedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                foreach (var entry in expired)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    TryDeleteEntryFolder(entry.Id);
                    removedIds.Add(entry.Id);
                    done++;
                    progress?.Report(done * 100.0 / total);
                }

                foreach (var name in orphanNames)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    TryDeleteEntryFolder(name);
                    done++;
                    progress?.Report(done * 100.0 / total);
                }
            }
            finally
            {
                if (removedIds.Count > 0)
                {
                    entries.RemoveAll(e => removedIds.Contains(e.Id));
                    SaveIndex(entries);
                    logger.LogInformation("{Count} élément(s) purgé(s) de la quarantaine.", removedIds.Count);
                }
            }

            return done;
        }
    }

    /// <summary>Sous-dossiers de quarantaine absents de l'index (restes d'une opération interrompue) plus vieux que la rétention.</summary>
    private List<string> FindOrphanFolders(List<QuarantineEntry> entries, DateTime cutoffUtc)
    {
        var orphans = new List<string>();
        try
        {
            var known = entries.Select(e => e.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var folder in Directory.EnumerateDirectories(Root))
            {
                var name = Path.GetFileName(folder);
                if (!known.Contains(name) && Directory.GetCreationTimeUtc(folder) <= cutoffUtc)
                {
                    orphans.Add(name);
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Échec de l'énumération des dossiers de quarantaine orphelins.");
        }

        return orphans;
    }

    private void TryDeleteEntryFolder(string id)
    {
        try
        {
            var folder = Path.Combine(Root, id);
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, recursive: true);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Échec de la suppression du dossier de quarantaine {Id}", id);
        }
    }

    private List<QuarantineEntry> LoadIndex()
    {
        if (_cache is null)
        {
            _cache = ReadIndexFromDisk();
            RecoverFromJournal(_cache);
        }

        return _cache;
    }

    private List<QuarantineEntry> ReadIndexFromDisk()
    {
        try
        {
            if (File.Exists(IndexFilePath))
            {
                var json = File.ReadAllText(IndexFilePath);
                var entries = JsonSerializer.Deserialize<List<QuarantineEntry>>(json);
                if (entries is not null)
                {
                    return entries;
                }
            }
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Index de quarantaine illisible, réinitialisation.");
            KeepDamagedIndex();
        }

        return [];
    }

    private void KeepDamagedIndex()
    {
        try
        {
            File.Copy(IndexFilePath, $"{IndexFilePath}.illisible-{DateTime.Now:yyyyMMdd-HHmmss}", overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Copie de l'index illisible impossible.");
        }
    }

    private void RecoverFromJournal(List<QuarantineEntry> entries)
    {
        try
        {
            if (!File.Exists(JournalFilePath))
            {
                return;
            }

            var known = entries.Select(e => e.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var recovered = 0;
            foreach (var line in File.ReadLines(JournalFilePath))
            {
                QuarantineEntry? entry;
                try
                {
                    entry = JsonSerializer.Deserialize<QuarantineEntry>(line);
                }
                catch (JsonException)
                {
                    continue; // ligne coupée par l'arrêt brutal
                }

                if (entry is not null && File.Exists(entry.QuarantinedPath) && known.Add(entry.Id))
                {
                    entries.Add(entry);
                    recovered++;
                }
            }

            if (recovered > 0)
            {
                logger.LogWarning("{Count} fichier(s) en quarantaine récupéré(s) après une interruption.", recovered);
                SaveIndex(entries);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Journal de quarantaine illisible.");
        }
    }

    private void SaveIndex(List<QuarantineEntry> entries)
    {
        try
        {
            var json = JsonSerializer.Serialize(entries, JsonOptions);
            // Écriture à côté puis remplacement : l'index n'est jamais à moitié écrit.
            var temporary = IndexFilePath + ".tmp";
            File.WriteAllText(temporary, json);
            File.Move(temporary, IndexFilePath, overwrite: true);
            File.Delete(JournalFilePath);
            _unsaved = 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Échec de l'écriture de l'index de quarantaine.");
        }
    }
}
