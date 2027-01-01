using Microsoft.Extensions.Logging;
using V0XCleaner.Core.Abstractions;
using V0XCleaner.Core.Models;
using V0XCleaner.Services.FileSystem;

namespace V0XCleaner.Services.Cleaners;

/// <summary>
/// Après le nettoyage des fichiers, retire les sous-dossiers vides des dossiers temporaires.
/// Un dossier de moins de 24 h est gardé : un programme en cours peut être sur le point de s'en servir.
/// </summary>
public sealed class EmptyFolderCleaner(
    ICleaner files,
    IReadOnlyList<string> rootPatterns,
    IPathGuard pathGuard,
    ISettingsService settingsService,
    ILogger logger) : ICleaner
{
    private static readonly TimeSpan MinimumAge = TimeSpan.FromHours(24);

    public string Key => files.Key;

    public async Task<CleanupResult> CleanAsync(
        IReadOnlyList<CleanupItem> items,
        OperationMode mode,
        CancellationToken cancellationToken = default)
    {
        var result = await files.CleanAsync(items, mode, cancellationToken);
        if (mode == OperationMode.Execute)
        {
            var removed = rootPatterns
                .SelectMany(PathPatternExpander.Expand)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Sum(root => RemoveEmptySubfolders(new DirectoryInfo(root), cancellationToken));
            logger.LogInformation("Dossiers temporaires vides supprimés : {Count}", removed);
        }

        return result;
    }

    private int RemoveEmptySubfolders(DirectoryInfo root, CancellationToken cancellationToken)
    {
        List<DirectoryInfo> children;
        try
        {
            children = root.EnumerateDirectories().ToList();
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            return 0;
        }

        var removed = 0;
        foreach (var child in children)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Ni les liens (leur cible est ailleurs), ni les dossiers exclus par l'utilisateur.
            if (child.LinkTarget is not null
                || ExclusionMatcher.IsExcluded(child.FullName, settingsService.Current.ExcludedPaths))
            {
                continue;
            }

            removed += RemoveEmptySubfolders(child, cancellationToken);
            try
            {
                // Delete non récursif : Windows refuse si le dossier contient encore quelque chose.
                if (DateTime.UtcNow - child.CreationTimeUtc >= MinimumAge
                    && pathGuard.IsSafeToDelete(child.FullName, out _)
                    && !child.EnumerateFileSystemInfos().Any())
                {
                    child.Delete(recursive: false);
                    removed++;
                }
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
            {
                // Dossier utilisé par un programme : on le laisse.
            }
        }

        return removed;
    }
}
