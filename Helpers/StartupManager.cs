using Microsoft.Win32;
using ModernOptimizer.Models;
using System.Collections.Generic;

namespace ModernOptimizer.Helpers;

public static class StartupManager
{
    private static readonly string[] RegistryPaths = new[]
    {
        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run",
        @"SOFTWARE\Microsoft\Windows\CurrentVersion\RunOnce",
        @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Run",
        @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\RunOnce"
    };

    public static List<StartupItem> GetStartupItems()
    {
        var items = new List<StartupItem>();

        // Check HKEY_CURRENT_USER
        foreach (var path in RegistryPaths)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(path);
                if (key != null)
                {
                    foreach (var valueName in key.GetValueNames())
                    {
                        var value = key.GetValue(valueName)?.ToString() ?? "";
                        items.Add(new StartupItem
                        {
                            Name = valueName,
                            Path = value,
                            Location = $"HKCU\\{path}",
                            IsEnabled = true,
                            RegistryPath = path,
                            ValueName = valueName
                        });
                    }
                }
            }
            catch { }
        }

        // Check HKEY_LOCAL_MACHINE
        foreach (var path in RegistryPaths)
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(path);
                if (key != null)
                {
                    foreach (var valueName in key.GetValueNames())
                    {
                        var value = key.GetValue(valueName)?.ToString() ?? "";
                        items.Add(new StartupItem
                        {
                            Name = valueName,
                            Path = value,
                            Location = $"HKLM\\{path}",
                            IsEnabled = true,
                            RegistryPath = path,
                            ValueName = valueName
                        });
                    }
                }
            }
            catch { }
        }

        return items;
    }

    public static bool DisableStartupItem(StartupItem item)
    {
        try
        {
            RegistryKey? rootKey = item.Location.StartsWith("HKCU") 
                ? Registry.CurrentUser 
                : Registry.LocalMachine;

            using var key = rootKey.OpenSubKey(item.RegistryPath, true);
            if (key != null)
            {
                key.DeleteValue(item.ValueName, false);
                return true;
            }
        }
        catch { }
        return false;
    }

    public static bool EnableStartupItem(StartupItem item)
    {
        try
        {
            RegistryKey? rootKey = item.Location.StartsWith("HKCU") 
                ? Registry.CurrentUser 
                : Registry.LocalMachine;

            using var key = rootKey.OpenSubKey(item.RegistryPath, true);
            if (key != null)
            {
                key.SetValue(item.ValueName, item.Path);
                return true;
            }
        }
        catch { }
        return false;
    }
}
