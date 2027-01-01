using V0XCleaner.Core.Models;

namespace V0XCleaner.App.Helpers;

public static class CleanupMessage
{
    /// <summary>Prévient que les fichiers en quarantaine occupent encore le disque.</summary>
    public static string PendingSpace(AppSettings settings) => settings.QuarantineEnabled
        ? $" Les fichiers placés dans la Corbeille de sécurité (Outils) occupent encore le disque pendant {Math.Max(1, settings.QuarantineRetentionDays)} jour(s)."
        : string.Empty;
}
