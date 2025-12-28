@echo off
echo ========================================
echo    REACTION GAME - Build Script
echo ========================================
echo.

:: Check if dotnet is available
where dotnet >nul 2>nul
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: .NET SDK not found!
    echo Please install .NET 6 SDK or later from:
    echo https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

echo [1/3] Restoring packages...
dotnet restore

echo.
echo [2/3] Building Release version...
dotnet build -c Release

echo.
echo [3/3] Publishing standalone executable...
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o ./publish

echo.
echo ========================================
echo    BUILD COMPLETE!
echo ========================================
echo.
echo Your executable is located at:
echo   %CD%\publish\ReactionGame.exe
echo.
echo You can copy this single .exe file anywhere
echo and run it without installing .NET!
echo.
pause
