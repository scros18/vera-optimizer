using Microsoft.Win32;
using System.Diagnostics;

namespace ModernOptimizer.Helpers;

public static class OptimizationHelper
{
    #region Performance Optimizations

    public static void EnablePerformanceTweaks()
    {
        try
        {
            // Disable Visual Effects for performance
            SetRegistryValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects", "VisualFXSetting", 2, RegistryValueKind.DWord);
            
            // Enable High Performance Power Plan
            RunCommand("powercfg", "/setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c");
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to enable performance tweaks: {ex.Message}");
        }
    }

    public static void DisableNetworkThrottling()
    {
        try
        {
            SetRegistryValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "NetworkThrottlingIndex", 0xFFFFFFFF, RegistryValueKind.DWord);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to disable network throttling: {ex.Message}");
        }
    }

    public static void DisableHibernation()
    {
        try
        {
            RunCommand("powercfg", "/hibernate off");
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to disable hibernation: {ex.Message}");
        }
    }

    public static void EnableHibernation()
    {
        try
        {
            RunCommand("powercfg", "/hibernate on");
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to enable hibernation: {ex.Message}");
        }
    }

    #endregion

    #region Privacy & Telemetry

    public static void DisableWindowsTelemetry()
    {
        try
        {
            // Disable telemetry service
            SetRegistryValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", 0, RegistryValueKind.DWord);
            
            // Disable DiagTrack service
            RunCommand("sc", "config DiagTrack start= disabled");
            RunCommand("sc", "stop DiagTrack");
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to disable Windows telemetry: {ex.Message}");
        }
    }

    public static void DisableOfficeTelemetry()
    {
        try
        {
            SetRegistryValue(@"HKEY_CURRENT_USER\Software\Microsoft\Office\Common\ClientTelemetry", "DisableTelemetry", 1, RegistryValueKind.DWord);
            SetRegistryValue(@"HKEY_CURRENT_USER\Software\Microsoft\Office\16.0\Common\ClientTelemetry", "DisableTelemetry", 1, RegistryValueKind.DWord);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to disable Office telemetry: {ex.Message}");
        }
    }

    public static void DisableNvidiaTelemetry()
    {
        try
        {
            // Disable Nvidia telemetry services
            RunCommand("sc", "config NvTelemetryContainer start= disabled");
            RunCommand("sc", "stop NvTelemetryContainer");
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to disable Nvidia telemetry: {ex.Message}");
        }
    }

    public static void DisableCortana()
    {
        try
        {
            SetRegistryValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\Windows Search", "AllowCortana", 0, RegistryValueKind.DWord);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to disable Cortana: {ex.Message}");
        }
    }

    public static void DisableSmartScreen()
    {
        try
        {
            SetRegistryValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer", "SmartScreenEnabled", "Off", RegistryValueKind.String);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to disable SmartScreen: {ex.Message}");
        }
    }

    public static void DisableCoPilot()
    {
        try
        {
            SetRegistryValue(@"HKEY_CURRENT_USER\Software\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", 1, RegistryValueKind.DWord);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to disable CoPilot: {ex.Message}");
        }
    }

    #endregion

    #region Windows Services

    public static void DisableWindowsSearch()
    {
        try
        {
            RunCommand("sc", "config WSearch start= disabled");
            RunCommand("sc", "stop WSearch");
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to disable Windows Search: {ex.Message}");
        }
    }

    public static void DisableSuperfetch()
    {
        try
        {
            RunCommand("sc", "config SysMain start= disabled");
            RunCommand("sc", "stop SysMain");
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to disable Superfetch: {ex.Message}");
        }
    }

    public static void DisablePrintSpooler()
    {
        try
        {
            RunCommand("sc", "config Spooler start= disabled");
            RunCommand("sc", "stop Spooler");
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to disable Print Spooler: {ex.Message}");
        }
    }

    #endregion

    #region Helper Methods

    private static void SetRegistryValue(string keyPath, string valueName, object value, RegistryValueKind kind)
    {
        try
        {
            string[] parts = keyPath.Split('\\', 2);
            RegistryKey baseKey = parts[0] switch
            {
                "HKEY_LOCAL_MACHINE" => Registry.LocalMachine,
                "HKEY_CURRENT_USER" => Registry.CurrentUser,
                "HKEY_CLASSES_ROOT" => Registry.ClassesRoot,
                "HKEY_USERS" => Registry.Users,
                "HKEY_CURRENT_CONFIG" => Registry.CurrentConfig,
                _ => throw new ArgumentException("Invalid registry hive")
            };

            using var key = baseKey.CreateSubKey(parts[1], true);
            if (key != null)
            {
                key.SetValue(valueName, value, kind);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to set registry value: {ex.Message}");
        }
    }

    private static void RunCommand(string fileName, string arguments)
    {
        try
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = arguments,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    Verb = "runas"
                }
            };

            process.Start();
            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                var error = process.StandardError.ReadToEnd();
                throw new Exception($"Command failed with exit code {process.ExitCode}: {error}");
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to run command '{fileName} {arguments}': {ex.Message}");
        }
    }

    #endregion
}
