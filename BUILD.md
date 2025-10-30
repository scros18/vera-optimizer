# Build and Run Instructions

## Prerequisites

To build and run Modern Optimizer, you need:

1. **.NET 8 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/8.0)
2. **Windows 10 or 11** - Required for WPF applications
3. **Administrator Rights** - Needed to run the application

## How to Install .NET 8 SDK

### Option 1: Direct Download
1. Visit https://dotnet.microsoft.com/download/dotnet/8.0
2. Download the ".NET 8.0 SDK" installer for Windows
3. Run the installer and follow the prompts
4. Restart your terminal/PowerShell after installation

### Option 2: Using winget (Windows Package Manager)
```powershell
winget install Microsoft.DotNet.SDK.8
```

### Verify Installation
After installing, open PowerShell and run:
```powershell
dotnet --version
```
You should see version 8.0.x displayed.

## Building the Application

### Using Command Line

1. Open PowerShell as Administrator
2. Navigate to the project directory:
   ```powershell
   cd "c:\Users\scros\Optimizer"
   ```

3. Restore dependencies:
   ```powershell
   dotnet restore ModernOptimizer.csproj
   ```

4. Build the project:
   ```powershell
   dotnet build ModernOptimizer.csproj -c Release
   ```

5. Run the application:
   ```powershell
   dotnet run --project ModernOptimizer.csproj
   ```

### Using Visual Studio 2022

1. Open `ModernOptimizer.csproj` in Visual Studio 2022
2. Press `Ctrl+Shift+B` to build
3. Press `F5` to run with debugging or `Ctrl+F5` to run without debugging
4. Make sure to run Visual Studio as Administrator

## Publishing the Application

To create a standalone executable:

```powershell
dotnet publish ModernOptimizer.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The executable will be in: `bin\Release\net8.0-windows\win-x64\publish\`

## Troubleshooting

### "dotnet is not recognized"
- .NET SDK is not installed or not in PATH
- Restart your terminal after installing .NET SDK
- Reinstall .NET 8 SDK

### "This application requires administrator privileges"
- Right-click the executable and select "Run as administrator"
- Or run PowerShell/Terminal as administrator first

### Build Errors
- Ensure .NET 8 SDK is installed: `dotnet --version`
- Clean and rebuild: `dotnet clean && dotnet build`
- Delete `bin` and `obj` folders and rebuild

## Development Tools (Optional)

- **Visual Studio 2022** - Full IDE with designer support
- **Visual Studio Code** - Lightweight editor with C# extension
- **Rider** - JetBrains IDE for .NET development

## Project Structure

```
ModernOptimizer/
├── ModernOptimizer.csproj   # Project configuration
├── App.xaml                 # Application entry point
├── MainWindow.xaml          # Main UI
├── Helpers/                 # Utility classes
└── Themes/                  # UI styling
```

## Next Steps

After successfully building:
1. Run the application as Administrator
2. Explore the different optimization categories
3. Review system information
4. Test optimizations on a non-critical system first

For more information, see README.md
