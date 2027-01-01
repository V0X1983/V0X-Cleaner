using V0XCleaner.Core.Models;

namespace V0XCleaner.Services.Startup;

/// <summary>Un programme de démarrage facultatif qui tourne et occupe de la mémoire.</summary>
public sealed record SlowingProgram(string Name, long MemoryBytes);

/// <summary>
/// Trie les programmes de démarrage qui pèsent vraiment sur le PC : désactiver un programme absent de la
/// mémoire, une mise à jour ou un élément de Windows ne change rien de mesurable.
/// </summary>
public static class SlowdownAnalyzer
{
    public const long MinimumBytes = 50L * 1024 * 1024;

    /// <param name="memoryByProcess">Mémoire privée occupée, par nom de processus sans « .exe ».</param>
    public static IReadOnlyList<SlowingProgram> Find(
        IEnumerable<StartupEntry> entries, IReadOnlyDictionary<string, long> memoryByProcess)
    {
        var found = new Dictionary<string, SlowingProgram>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in entries.Where(e => e.IsEnabled))
        {
            var path = CommandLineHelper.ExtractFilePath(entry.Command);
            var process = Path.GetFileNameWithoutExtension(path);

            // Un programme non reconnu n'est jamais dit facultatif, donc jamais compté.
            if (process.Equals("V0XCleaner", StringComparison.OrdinalIgnoreCase)
                || !StartupAdvisor.Describe(path, entry.Command, entry.Location).IsOptional
                || !memoryByProcess.TryGetValue(process, out var bytes)
                || bytes < MinimumBytes)
            {
                continue;
            }

            found.TryAdd(process, new SlowingProgram(entry.Name, bytes));
        }

        return found.Values.OrderByDescending(p => p.MemoryBytes).ToList();
    }
}
