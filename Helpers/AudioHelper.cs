using System;
using System.IO;
using System.Media;
using System.Windows.Media;

namespace ModernOptimizer.Helpers;

public static class AudioHelper
{
    private static MediaPlayer? _clickPlayer;
    private static bool _isInitialized = false;

    public static void Initialize()
    {
        if (_isInitialized) return;

        try
        {
            _clickPlayer = new MediaPlayer();
            _clickPlayer.Volume = 0.15; // Very subtle volume (15%)
            
            // Create the click sound data in memory (minimal GTA-style UI click)
            var soundPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "click.wav");
            
            // If sound file doesn't exist, we'll use a simple beep alternative
            if (!File.Exists(soundPath))
            {
                // Use system sound as fallback - very minimal
                _clickPlayer = null; // Will use SystemSounds instead
            }
            else
            {
                _clickPlayer.Open(new Uri(soundPath, UriKind.Absolute));
            }
            
            _isInitialized = true;
        }
        catch
        {
            // Silently fail - audio is non-critical
            _clickPlayer = null;
        }
    }

    public static void PlayClickSound()
    {
        try
        {
            if (_clickPlayer != null)
            {
                _clickPlayer.Stop(); // Stop any previous sound
                _clickPlayer.Position = TimeSpan.Zero; // Reset to start
                _clickPlayer.Play();
            }
            else
            {
                // Fallback to very subtle system sound
                // We'll use a custom very brief sound
                Task.Run(() =>
                {
                    try
                    {
                        // Play a very brief, subtle beep at low frequency
                        Console.Beep(800, 15); // 800Hz for 15ms - very subtle
                    }
                    catch { /* Ignore */ }
                });
            }
        }
        catch
        {
            // Silently fail - audio is non-critical
        }
    }

    public static void Cleanup()
    {
        try
        {
            _clickPlayer?.Close();
            _clickPlayer = null;
            _isInitialized = false;
        }
        catch { /* Ignore */ }
    }
}
