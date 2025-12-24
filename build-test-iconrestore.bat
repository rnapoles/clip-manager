@echo off
echo Building Icon Restore Test...

set CSC=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe

%CSC% /target:exe /out:TestIconRestore.exe ^
    /reference:System.dll ^
    /reference:System.Windows.Forms.dll ^
    /reference:System.Drawing.dll ^
    Models\ClipContentType.cs ^
    Models\ClipItem.cs ^
    Models\ClipSet.cs ^
    Models\Configuration.cs ^
    Models\HotkeyConfig.cs ^
    Models\DefaultMenuItem.cs ^
    Models\PopupPosition.cs ^
    Models\ScreenCorner.cs ^
    ConfigurationManager.cs ^
    ClipHistory.cs ^
    ClipSetManager.cs ^
    HistoryManager.cs ^
    IconManager.cs ^
    HotkeyInputControl.cs ^
    StartupManager.cs ^
    CaretPositionDetector.cs ^
    ConfigurationForm.cs ^
    Test\TestIconRestore.cs

if %errorlevel% neq 0 (
    echo Build failed!
    exit /b 1
)

echo Build successful!
echo.
echo Running test...
TestIconRestore.exe
