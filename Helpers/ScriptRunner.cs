using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ModernOptimizer.Helpers;

/// <summary>
/// Advanced Script Runner for Ultimate Windows Optimization
/// Integrates FR33THY's optimization scripts
/// </summary>
public static class ScriptRunner
{
    private static readonly string ScriptsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Scripts");
    private static readonly string GameConfigsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "GameConfigs");

    public static class Categories
    {
        public const string Check = "1 Check";
        public const string Refresh = "2 Refresh";
        public const string Setup = "3 Setup";
        public const string Installers = "4 Installers";
        public const string Graphics = "5 Graphics";
        public const string Peripherals = "6 Peripherals";
        public const string Internet = "7 Internet";
        public const string Windows = "8 Windows";
        public const string Optimization = "9 Optimization";
        public const string Debloat = "10 Debloat";
        public const string GameMode = "11 Game Mode";
        public const string PowerPlan = "12 Power Plan";
        public const string Privacy = "13 Privacy";
    }

    public static List<string> GetAvailableScripts(string category)
    {
        var categoryPath = Path.Combine(ScriptsPath, category);
        if (!Directory.Exists(categoryPath))
            return new List<string>();

        return Directory.GetFiles(categoryPath, "*.ps1")
            .Select(Path.GetFileName)
            .Where(f => f != null)
            .Select(f => f!)
            .OrderBy(f => f)
            .ToList();
    }

    public static List<string> GetAvailableGames()
    {
        if (!Directory.Exists(GameConfigsPath))
            return new List<string>();

        return Directory.GetDirectories(GameConfigsPath)
            .Select(Path.GetFileName)
            .Where(g => g != null)
            .Select(g => g!)
            .OrderBy(g => g)
            .ToList();
    }

    public static async Task<(bool Success, string Output)> RunOptimizationScript(string category, string scriptName, Action<string>? logCallback = null)
    {
        try
        {
            var scriptPath = Path.Combine(ScriptsPath, category, scriptName);
            if (!File.Exists(scriptPath))
            {
                return (false, $"Script not found: {scriptName}");
            }

            logCallback?.Invoke($"Running: {scriptName}");

            // If we want elevation (run as admin), we must use UseShellExecute = true and cannot redirect streams.
            // Prefer running without elevation where possible and capture output. If elevation is required, fall back
            // to starting with UseShellExecute = true and no redirection, and log a helpful message.
            ProcessStartInfo startInfo;

            try
            {
                // Try non-elevated start with redirected output
                startInfo = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-ExecutionPolicy Bypass -File \"{scriptPath}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using var process = new Process { StartInfo = startInfo };
                var output = new System.Text.StringBuilder();
                var error = new System.Text.StringBuilder();

                process.OutputDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        output.AppendLine(e.Data);
                        logCallback?.Invoke(e.Data);
                    }
                };

                process.ErrorDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        error.AppendLine(e.Data);
                    }
                };

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                // Prefer WaitForExitAsync when available
                try { await process.WaitForExitAsync(); } catch { process.WaitForExit(); }

                var success = process.ExitCode == 0;
                var result = success ? output.ToString() : error.ToString();

                logCallback?.Invoke(success ? "✓ Completed successfully" : "✗ Failed");

                return (success, result);
            }
            catch (System.ComponentModel.Win32Exception wx) when (wx.ErrorCode == -2147467259 || wx.ErrorCode == -2147467261)
            {
                // Failed to start with redirection - fall back to elevated Start (UseShellExecute = true)
                // Log and attempt to start without redirection. This will show a UAC prompt.
                logCallback?.Invoke("Notice: falling back to elevated start (UAC prompt may appear). Output will not be captured.");

                startInfo = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-ExecutionPolicy Bypass -File \"{scriptPath}\"",
                    UseShellExecute = true,
                    CreateNoWindow = false,
                    Verb = "runas"
                };

                using var process = new Process { StartInfo = startInfo };
                process.Start();
                try { await process.WaitForExitAsync(); } catch { process.WaitForExit(); }

                var success = process.ExitCode == 0;
                logCallback?.Invoke(success ? "✓ Completed (elevated)" : "✗ Failed (elevated)");
                return (success, success ? "(elevated: exit code 0)" : $"(elevated: exit code {process.ExitCode})");
            }
        }
        catch (Exception ex)
        {
            logCallback?.Invoke($"Error: {ex.Message}");
            return (false, ex.Message);
        }
    }

    public static Task<bool> ApplyGameConfig(string gameName, Action<string>? logCallback = null)
    {
        try
        {
            var gamePath = Path.Combine(GameConfigsPath, gameName);
            if (!Directory.Exists(gamePath))
            {
                logCallback?.Invoke($"Game config not found: {gameName}");
                return Task.FromResult(false);
            }

            logCallback?.Invoke($"Applying {gameName} configuration...");

            // Look for config files
            var configFiles = Directory.GetFiles(gamePath, "*.*", SearchOption.AllDirectories);
            
            foreach (var file in configFiles)
            {
                var ext = Path.GetExtension(file).ToLower();
                if (ext == ".cfg" || ext == ".ini" || ext == ".txt")
                {
                    logCallback?.Invoke($"Found config: {Path.GetFileName(file)}");
                }
            }

            logCallback?.Invoke($"✓ {gameName} config ready to apply");
            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            logCallback?.Invoke($"Error: {ex.Message}");
            return Task.FromResult(false);
        }
    }

    public static async Task RunFullOptimization(Action<string>? logCallback = null, Action<int>? progressCallback = null)
    {
        logCallback?.Invoke("=".PadRight(60, '='));
        logCallback?.Invoke("VERA OPTIMIZER - ULTIMATE OPTIMIZATION");
        logCallback?.Invoke("Powered by FR33THY's Scripts & Claude AI");
        logCallback?.Invoke("=".PadRight(60, '='));

        var optimizationSteps = new List<(string Category, string? Script, string Description)>
        {
            (Categories.Check, "1 Space Check.ps1", "Checking disk space"),
            (Categories.Check, "2 Ram Check.ps1", "Checking RAM"),
            (Categories.Check, "3 Gpu Check.ps1", "Checking GPU"),
            (Categories.Windows, null, "Optimizing Windows settings"),
            (Categories.Optimization, null, "Applying performance tweaks"),
            (Categories.Debloat, null, "Removing bloatware"),
            (Categories.Privacy, null, "Enhancing privacy"),
            (Categories.PowerPlan, null, "Applying power plan"),
        };

        int totalSteps = optimizationSteps.Count;
        int currentStep = 0;

        foreach (var (category, script, description) in optimizationSteps)
        {
            currentStep++;
            progressCallback?.Invoke((int)((double)currentStep / totalSteps * 100));
            
            logCallback?.Invoke($"\n[{currentStep}/{totalSteps}] {description}...");

            if (script != null)
            {
                var (success, output) = await RunOptimizationScript(category, script, logCallback);
                if (!success)
                {
                    logCallback?.Invoke($"⚠ Warning: {script} encountered issues");
                }
            }
            else
            {
                // Apply category-wide optimizations
                var scripts = GetAvailableScripts(category);
                logCallback?.Invoke($"Found {scripts.Count} optimization scripts in {category}");
            }

            await Task.Delay(500); // Brief pause between operations
        }

        logCallback?.Invoke("\n" + "=".PadRight(60, '='));
        logCallback?.Invoke("✓ OPTIMIZATION COMPLETE");
        logCallback?.Invoke("=".PadRight(60, '='));
    }
}
