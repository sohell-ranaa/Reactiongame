# Reaction Game - PowerShell Build Script

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "   REACTION GAME - Build Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if dotnet is available
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Host "ERROR: .NET SDK not found!" -ForegroundColor Red
    Write-Host "Please install .NET 6 SDK or later from:" -ForegroundColor Yellow
    Write-Host "https://dotnet.microsoft.com/download" -ForegroundColor Yellow
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host "[1/3] Restoring packages..." -ForegroundColor Yellow
dotnet restore

Write-Host ""
Write-Host "[2/3] Building Release version..." -ForegroundColor Yellow
dotnet build -c Release

Write-Host ""
Write-Host "[3/3] Publishing standalone executable..." -ForegroundColor Yellow
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o ./publish

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "   BUILD COMPLETE!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Your executable is located at:" -ForegroundColor White
Write-Host "  $PWD\publish\ReactionGame.exe" -ForegroundColor Cyan
Write-Host ""
Write-Host "You can copy this single .exe file anywhere" -ForegroundColor White
Write-Host "and run it without installing .NET!" -ForegroundColor White
Write-Host ""
Read-Host "Press Enter to exit"
