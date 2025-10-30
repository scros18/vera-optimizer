using System.Windows;

namespace ModernOptimizer;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Check for administrator privileges
        if (!IsRunningAsAdministrator())
        {
            MessageBox.Show(
                "Vera Optimizer requires administrator privileges to modify system settings.\n\nPlease run as administrator.",
                "Vera Optimizer - Administrator Required",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            
            Current.Shutdown();
            return;
        }
    }

    private static bool IsRunningAsAdministrator()
    {
        var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
        var principal = new System.Security.Principal.WindowsPrincipal(identity);
        return principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
    }
}
