@echo off
echo Building TestTask22SearchIntegration...
C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe /target:exe /out:Test\TestTask22SearchIntegration.exe /reference:System.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll Models\*.cs Test\TestTask22SearchIntegration.cs

if %errorlevel% equ 0 (
    echo Build successful! Running test...
    Test\TestTask22SearchIntegration.exe
) else (
    echo Build failed with error code %errorlevel%
    exit /b %errorlevel%
)
