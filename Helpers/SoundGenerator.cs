using System;
using System.IO;

namespace ModernOptimizer.Helpers;

/// <summary>
/// Generates a subtle click sound similar to GTA menu UI
/// </summary>
public static class SoundGenerator
{
    public static void GenerateClickSound(string outputPath)
    {
        try
        {
            // Ensure directory exists
            var directory = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // WAV file parameters for a subtle, professional click
            const int sampleRate = 44100;
            const short bitsPerSample = 16;
            const short channels = 1; // Mono
            const double durationSeconds = 0.035; // Very brief - 35ms
            
            int numSamples = (int)(sampleRate * durationSeconds);
            int dataSize = numSamples * channels * (bitsPerSample / 8);
            
            using var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
            using var bw = new BinaryWriter(fs);
            
            // WAV header
            bw.Write(new[] { 'R', 'I', 'F', 'F' });
            bw.Write(36 + dataSize); // File size - 8
            bw.Write(new[] { 'W', 'A', 'V', 'E' });
            
            // Format chunk
            bw.Write(new[] { 'f', 'm', 't', ' ' });
            bw.Write(16); // Format chunk size
            bw.Write((short)1); // PCM
            bw.Write(channels);
            bw.Write(sampleRate);
            bw.Write(sampleRate * channels * (bitsPerSample / 8)); // Byte rate
            bw.Write((short)(channels * (bitsPerSample / 8))); // Block align
            bw.Write(bitsPerSample);
            
            // Data chunk
            bw.Write(new[] { 'd', 'a', 't', 'a' });
            bw.Write(dataSize);
            
            // Generate waveform - short, punchy click with quick decay (GTA-style)
            for (int i = 0; i < numSamples; i++)
            {
                double t = (double)i / sampleRate;
                
                // Mix of frequencies for a nice "click" sound
                // Higher frequency for the initial "tick", lower for body
                double frequency1 = 1200; // Main click frequency
                double frequency2 = 2400; // Harmonic for sharpness
                double frequency3 = 600;  // Body
                
                // Very fast exponential decay for crisp, non-intrusive click
                double envelope = Math.Exp(-t * 180); // Fast decay
                
                // Mix the frequencies
                double sample = 
                    0.4 * Math.Sin(2 * Math.PI * frequency1 * t) +
                    0.3 * Math.Sin(2 * Math.PI * frequency2 * t) +
                    0.3 * Math.Sin(2 * Math.PI * frequency3 * t);
                
                sample *= envelope * 0.25; // Keep it subtle (25% max amplitude)
                
                // Convert to 16-bit PCM
                short sampleValue = (short)(sample * 32767);
                bw.Write(sampleValue);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to generate click sound: {ex.Message}");
        }
    }
}
