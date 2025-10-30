@echo off
echo Building Vera Optimizer...
echo.

REM Find dotnet
where dotnet >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: .NET SDK not found in PATH
    echo Please install .NET 8 SDK from https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

REM Clean
echo Cleaning previous builds...
if exist "bin\" rmdir /s /q "bin\"
if exist "obj\" rmdir /s /q "obj\"

REM Build
echo Building project...
dotnet build ModernOptimizer.csproj -c Release

if %ERRORLEVEL% EQU 0 (
    echo.
    echo Build successful!
    echo.
    echo Publishing single-file executable...
    dotnet publish ModernOptimizer.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o "./Release"
    
    if %ERRORLEVEL% EQU 0 (
        echo.
        echo ========================================
        echo BUILD COMPLETE!
        echo ========================================
        echo Executable: .\Release\Vera Optimizer.exe
        echo.
    ) else (
        echo ERROR: Publishing failed
    )
) else (
    echo ERROR: Build failed
)

pause
