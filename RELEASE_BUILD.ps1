# Vera Optimizer - Release Build Script
# Builds military-grade obfuscated executable for distribution

Write-Host "========================================" -ForegroundColor Cyan
Write-Host " Vera Optimizer - Release Builder" -ForegroundColor Cyan
Write-Host " Version 1.2.0 - Vera RP" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Clean previous builds
Write-Host "🧹 Cleaning previous builds..." -ForegroundColor Yellow
Remove-Item ".\Published" -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item ".\bin" -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item ".\obj" -Recurse -Force -ErrorAction SilentlyContinue
Write-Host "✅ Clean complete" -ForegroundColor Green
Write-Host ""

# Build release
Write-Host "🔨 Building obfuscated release..." -ForegroundColor Yellow
Write-Host "   - Self-contained: Yes" -ForegroundColor Gray
Write-Host "   - Single file: Yes" -ForegroundColor Gray
Write-Host "   - ReadyToRun: Yes" -ForegroundColor Gray
Write-Host "   - Compression: Yes" -ForegroundColor Gray
Write-Host "   - Debug symbols: No" -ForegroundColor Gray
Write-Host ""

dotnet publish -c Release -o ".\Published"

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host " ✅ BUILD SUCCESSFUL!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    
    # Get executable info
    $exe = Get-Item ".\Published\Vera Optimizer.exe"
    $sizeMB = [math]::Round($exe.Length / 1MB, 2)
    
    Write-Host "📦 Release Package:" -ForegroundColor Cyan
    Write-Host "   Location: .\Published\Vera Optimizer.exe" -ForegroundColor White
    Write-Host "   Size: $sizeMB MB" -ForegroundColor White
    Write-Host "   Modified: $($exe.LastWriteTime)" -ForegroundColor White
    Write-Host ""
    
    # List included files
    Write-Host "📁 Included Assets:" -ForegroundColor Cyan
    $scriptCount = (Get-ChildItem ".\Published\Scripts" -Recurse -File).Count
    $gameCount = (Get-ChildItem ".\Published\GameConfigs" -Recurse -File).Count
    Write-Host "   - Scripts: $scriptCount files" -ForegroundColor White
    Write-Host "   - Game Configs: $gameCount files" -ForegroundColor White
    Write-Host "   - Assets: click.wav, background.jpg" -ForegroundColor White
    Write-Host ""
    
    Write-Host "🚀 Ready for distribution!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Next steps:" -ForegroundColor Yellow
    Write-Host "1. Test the executable: .\Published\Vera Optimizer.exe" -ForegroundColor White
    Write-Host "2. Commit to Git: git add . && git commit -m 'Release v1.2.0'" -ForegroundColor White
    Write-Host "3. Push to GitHub: git push" -ForegroundColor White
    Write-Host "4. Create release: git tag -a v1.2.0 -m 'Release v1.2.0' && git push --tags" -ForegroundColor White
    Write-Host ""
    
} else {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host " ❌ BUILD FAILED!" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Check the error messages above." -ForegroundColor Red
    Write-Host ""
}

Write-Host "Press any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
