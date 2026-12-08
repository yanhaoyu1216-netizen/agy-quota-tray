@echo off
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build.ps1"
if errorlevel 1 (
    echo.
    echo [Error] Build failed. Press any key to exit...
    pause >nul
    exit /b 1
)
echo.
echo [OK] Starting AgyQuotaTray.exe ...
start "" "%~dp0AgyQuotaTray.exe" --settings
