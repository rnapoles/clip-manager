@echo off
echo Building Task 24 Integration Test...

C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe /target:exe /out:TestTask24MainFormIntegration.exe /main:TestTask24MainFormIntegration /reference:System.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll TestTask24MainFormIntegration.cs Models\Configuration.cs Models\HotkeyConfig.cs Models\ClipItem.cs Models\ClipContentType.cs Models\DefaultMenuItem.cs Models\PopupPosition.cs Models\ScreenCorner.cs Models\ClipSet.cs ConfigurationManager.cs ClipHistory.cs ConfigurationForm.cs IconManager.cs ClipSetManager.cs HistoryManager.cs HotkeyInputControl.cs ShowHotkeysTab.cs CaretPositionDetector.cs StartupManager.cs

if %errorlevel% neq 0 (
    echo Build failed!
    exit /b %errorlevel%
)

echo Build successful!
echo.
echo Running test...
echo.

TestTask24MainFormIntegration.exe

if %errorlevel% neq 0 (
    echo Test failed!
    exit /b %errorlevel%
)

echo.
echo Test completed successfully!
