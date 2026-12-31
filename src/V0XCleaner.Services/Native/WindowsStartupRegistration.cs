using Microsoft.Win32;
using V0XCleaner.Services.Startup;

namespace V0XCleaner.Services.Native;

/// <summary>Lancement de V0X Cleaner à l'ouverture de session (clé HKCU Run, sans droits administrateur).</summary>
public static class WindowsStartupRegistration
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "V0XCleaner";

    private const string ApprovedKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";

    /// <summary>Vrai si l'utilisateur a désactivé l'entrée dans Windows (Gestionnaire des tâches, Paramètres).</summary>
    public static bool IsDisabledByWindows() =>
        !StartupApprovedHelper.IsEnabled(Registry.CurrentUser, ApprovedKey, ValueName);

    public static bool Apply(bool enabled)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
            if (key is null)
            {
                return false;
            }

            if (enabled)
            {
                var exe = Environment.ProcessPath;
                if (string.IsNullOrEmpty(exe))
                {
                    return false;
                }

                key.SetValue(ValueName, $"\"{exe}\"");
                StartupApprovedHelper.SetEnabled(Registry.CurrentUser, ApprovedKey, ValueName, true);
            }
            else
            {
                key.DeleteValue(ValueName, throwOnMissingValue: false);
            }

            return true;
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or System.Security.SecurityException or IOException)
        {
            return false;
        }
    }
}
