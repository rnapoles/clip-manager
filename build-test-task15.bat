@echo off
echo Building Task 15 Validation Test...
C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe /target:exe /out:TestTask15Validation.exe /reference:System.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll TestTask15Validation.cs ConfigurationForm.cs Models\*.cs HotkeyInputControl.cs IconManager.cs ConfigurationManager.cs ClipHistory.cs ClipboardMonitor.cs ClipSetManager.cs ClipboardWriter.cs HotkeyManager.cs CaretPositionDetector.cs StartupManager.cs

if %ERRORLEVEL% EQU 0 (
    echo Build successful!
    echo Running test...
    TestTask15Validation.exe
) else (
    echo Build failed!
    exit /b 1
)
