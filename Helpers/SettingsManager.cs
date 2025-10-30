using System.IO;
using System.Text.Json;

namespace ModernOptimizer.Helpers;

public class UserSettings
{
    public bool PerformanceTweaksEnabled { get; set; }
    public bool NetworkThrottlingDisabled { get; set; }
    public bool HibernationDisabled { get; set; }
    public bool GameModeEnabled { get; set; }
    public bool WindowsSearchDisabled { get; set; }
    public bool SuperfetchDisabled { get; set; }
    public bool PrintSpoolerDisabled { get; set; }
    public bool WindowsTelemetryDisabled { get; set; }
    public bool OfficeTelemetryDisabled { get; set; }
    public bool NvidiaTelemetryDisabled { get; set; }
    public bool CortanaDisabled { get; set; }
    public bool SmartScreenDisabled { get; set; }
    public bool CoPilotDisabled { get; set; }
}

public static class SettingsManager
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ModernOptimizer",
        "settings.json"
    );

    public static UserSettings LoadSettings()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                return JsonSerializer.Deserialize<UserSettings>(json) ?? new UserSettings();
            }
        }
        catch
        {
            // If loading fails, return default settings
        }

        return new UserSettings();
    }

    public static void SaveSettings(UserSettings settings)
    {
        try
        {
            var directory = Path.GetDirectoryName(SettingsPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsPath, json);
        }
        catch
        {
            // Silently fail if we can't save settings
        }
    }
}
