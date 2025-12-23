@echo off
echo Building TestTask19...
C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe /target:winexe /out:TestTask19.exe TestTask19.cs HotkeyManager.cs Models\HotkeyConfig.cs Models\Configuration.cs Models\DefaultMenuItem.cs Models\PopupPosition.cs Models\ScreenCorner.cs /reference:System.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll

if %errorlevel% equ 0 (
    echo Build successful! Output: TestTask19.exe
) else (
    echo Build failed!
    exit /b 1
)
