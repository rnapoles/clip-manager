@echo off
echo Building Task 23 Popup Positioning Test...

C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe /target:exe /out:Test\TestTask23PopupPositioning.exe /reference:System.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll Test\TestTask23PopupPositioning.cs CaretPositionDetector.cs Models\Configuration.cs Models\HotkeyConfig.cs Models\DefaultMenuItem.cs Models\PopupPosition.cs Models\ScreenCorner.cs

if %errorlevel% equ 0 (
    echo Build successful!
    echo Running test...
    Test\TestTask23PopupPositioning.exe
) else (
    echo Build failed with error code %errorlevel%
)
