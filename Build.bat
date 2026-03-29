@echo off
chcp 65001 >nul
echo.
echo  ================================================
echo   GAG Sound Manager  —  Build ^& Publish
echo  ================================================
echo.

:: Check .NET SDK
where dotnet >nul 2>&1
if %ERRORLEVEL% neq 0 (
    echo  [ERROR] .NET SDK is not installed.
    echo  Download: https://dotnet.microsoft.com/download
    echo.
    pause & exit /b 1
)

:: Stop running instance (prevents "access denied" during publish)
echo  Stopping running instance (if any)...
powershell -NoProfile -Command "Stop-Process -Name 'GagSoundManager' -Force -ErrorAction SilentlyContinue"
ping -n 2 127.0.0.1 >nul

:: Publish
echo  Building...
echo.

dotnet publish GagSoundManager.csproj -c Release --nologo -v minimal

if %ERRORLEVEL% neq 0 (
    echo.
    echo  [ERROR] Build failed — check output above.
    echo.
    pause & exit /b 1
)

:: Show result
echo.
echo  ================================================
powershell -NoProfile -Command ^
    "$f = '..\GagSoundManager.exe'; " ^
    "if (Test-Path $f) { $mb = (Get-Item $f).Length / 1MB; Write-Host ('  OK  GagSoundManager.exe  —  {0:N1} MB' -f $mb) } " ^
    "else { Write-Host '  [WARN] Output file not found.' }"
echo  Output: Gag addon\GagSoundManager.exe
echo  ================================================
echo.
pause
