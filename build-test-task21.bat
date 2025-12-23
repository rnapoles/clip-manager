@echo off
echo Building TestTask21DefaultSelection...
C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe /target:winexe /out:TestTask21DefaultSelection.exe TestTask21DefaultSelection.cs ClipboardMonitor.cs ClipHistory.cs Models\ClipItem.cs Models\ClipContentType.cs Models\Configuration.cs Models\HotkeyConfig.cs Models\DefaultMenuItem.cs Models\PopupPosition.cs Models\ScreenCorner.cs /reference:System.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll

if %errorlevel% equ 0 (
    echo Build successful!
    echo Running test...
    TestTask21DefaultSelection.exe
) else (
    echo Build failed!
)
