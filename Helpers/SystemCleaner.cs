using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace ModernOptimizer.Helpers;

public static class SystemCleaner
{
    [DllImport("Shell32.dll", CharSet = CharSet.Unicode)]
    private static extern uint SHEmptyRecycleBin(IntPtr hwnd, string? pszRootPath, uint dwFlags);

    private const uint SHERB_NOCONFIRMATION = 0x00000001;
    private const uint SHERB_NOPROGRESSUI = 0x00000002;
    private const uint SHERB_NOSOUND = 0x00000004;

    public class CleanupResult
    {
        public long TempFilesSize { get; set; }
        public long BrowserCacheSize { get; set; }
        public long UpdateCacheSize { get; set; }
        public long RecycleBinSize { get; set; }
        public long PrefetchSize { get; set; }
        public long ThumbnailSize { get; set; }
        public long TotalSize => TempFilesSize + BrowserCacheSize + UpdateCacheSize + 
                                  RecycleBinSize + PrefetchSize + ThumbnailSize;
    }

    public static CleanupResult ScanSystem()
    {
        var result = new CleanupResult();

        // Scan Windows Temp
        var tempPath = Path.GetTempPath();
        result.TempFilesSize = GetDirectorySize(tempPath);

        // Scan Windows Temp (alternative location)
        var windowsTemp = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp");
        result.TempFilesSize += GetDirectorySize(windowsTemp);

        // Scan Browser Cache (Chrome)
        var chromeCache = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            @"Google\Chrome\User Data\Default\Cache"
        );
        result.BrowserCacheSize = GetDirectorySize(chromeCache);

        // Scan Browser Cache (Edge)
        var edgeCache = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            @"Microsoft\Edge\User Data\Default\Cache"
        );
        result.BrowserCacheSize += GetDirectorySize(edgeCache);

        // Scan Windows Update Cache
        var updateCache = @"C:\Windows\SoftwareDistribution\Download";
        result.UpdateCacheSize = GetDirectorySize(updateCache);

        // Scan Prefetch
        var prefetch = @"C:\Windows\Prefetch";
        result.PrefetchSize = GetDirectorySize(prefetch);

        // Scan Thumbnail Cache
        var thumbCache = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            @"Microsoft\Windows\Explorer"
        );
        result.ThumbnailSize = GetDirectorySize(thumbCache);

        return result;
    }

    public static void CleanTempFiles()
    {
        try
        {
            var tempPath = Path.GetTempPath();
            DeleteDirectoryContents(tempPath);

            var windowsTemp = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp");
            DeleteDirectoryContents(windowsTemp);
        }
        catch { }
    }

    public static void CleanBrowserCache()
    {
        try
        {
            // Chrome Cache
            var chromeCache = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Google\Chrome\User Data\Default\Cache"
            );
            DeleteDirectoryContents(chromeCache);

            // Edge Cache
            var edgeCache = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Microsoft\Edge\User Data\Default\Cache"
            );
            DeleteDirectoryContents(edgeCache);
        }
        catch { }
    }

    public static void CleanUpdateCache()
    {
        try
        {
            var updateCache = @"C:\Windows\SoftwareDistribution\Download";
            DeleteDirectoryContents(updateCache);
        }
        catch { }
    }

    public static void CleanRecycleBin()
    {
        try
        {
            SHEmptyRecycleBin(IntPtr.Zero, null, SHERB_NOCONFIRMATION | SHERB_NOPROGRESSUI | SHERB_NOSOUND);
        }
        catch { }
    }

    public static void CleanPrefetch()
    {
        try
        {
            var prefetch = @"C:\Windows\Prefetch";
            DeleteDirectoryContents(prefetch);
        }
        catch { }
    }

    public static void CleanThumbnailCache()
    {
        try
        {
            var thumbCache = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Microsoft\Windows\Explorer"
            );
            
            var thumbFiles = Directory.GetFiles(thumbCache, "thumbcache_*.db", SearchOption.TopDirectoryOnly);
            foreach (var file in thumbFiles)
            {
                try { File.Delete(file); } catch { }
            }
        }
        catch { }
    }

    private static long GetDirectorySize(string path)
    {
        try
        {
            if (!Directory.Exists(path))
                return 0;

            var directoryInfo = new DirectoryInfo(path);
            return directoryInfo.EnumerateFiles("*", SearchOption.AllDirectories)
                .Sum(file => file.Length);
        }
        catch
        {
            return 0;
        }
    }

    private static void DeleteDirectoryContents(string path)
    {
        try
        {
            if (!Directory.Exists(path))
                return;

            var directory = new DirectoryInfo(path);
            
            foreach (var file in directory.GetFiles())
            {
                try { file.Delete(); } catch { }
            }

            foreach (var subDirectory in directory.GetDirectories())
            {
                try { subDirectory.Delete(true); } catch { }
            }
        }
        catch { }
    }

    public static string FormatBytes(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }
}
