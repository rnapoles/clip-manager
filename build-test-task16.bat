@echo off
echo Building TestTask16Integration...

C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe /target:exe /out:TestTask16Integration.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll TestTask16Integration.cs ConfigurationManager.cs Models\Configuration.cs Models\HotkeyConfig.cs Models\DefaultMenuItem.cs Models\PopupPosition.cs Models\ScreenCorner.cs Models\ClipContentType.cs

if %ERRORLEVEL% EQU 0 (
    echo Build successful!
    echo Running test...
    echo.
    TestTask16Integration.exe
) else (
    echo Build failed!
    exit /b 1
)
