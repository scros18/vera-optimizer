using System.IO;
using System.Text.Json;

namespace ModernOptimizer.Helpers;

public class Settings
{
    public bool PerformanceTweaksEnabled { get; set; }
    public bool NetworkThrottlingDisabled { get; set; }
    public bool HibernationDisabled { get; set; }
    public bool WindowsTelemetryDisabled { get; set; }
    public bool CoPilotDisabled { get; set; }
    public bool WindowsSearchDisabled { get; set; }
    public bool SuperfetchDisabled { get; set; }
    public bool PrintSpoolerDisabled { get; set; }

    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "VeraOptimizer",
        "settings.json"
    );

    public static string GetSettingsPath() => SettingsPath;

    public static Settings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                var settings = JsonSerializer.Deserialize<Settings>(json) ?? new Settings();
                System.Diagnostics.Debug.WriteLine($"[Settings] Loaded from: {SettingsPath}");
                return settings;
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[Settings] No settings file found at: {SettingsPath}");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Settings] Load error: {ex.Message}");
        }
        
        return new Settings();
    }

    public void Save()
    {
        try
        {
            var directory = Path.GetDirectoryName(SettingsPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
                System.Diagnostics.Debug.WriteLine($"[Settings] Created directory: {directory}");
            }

            var json = JsonSerializer.Serialize(this, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            });
            File.WriteAllText(SettingsPath, json);
            System.Diagnostics.Debug.WriteLine($"[Settings] Saved successfully to: {SettingsPath}");
            System.Diagnostics.Debug.WriteLine($"[Settings] Content: {json}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Settings] Save error: {ex.Message}");
        }
    }
}
