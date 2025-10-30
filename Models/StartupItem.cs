namespace ModernOptimizer.Models;

public class StartupItem
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public string RegistryPath { get; set; } = string.Empty;
    public string ValueName { get; set; } = string.Empty;
}
