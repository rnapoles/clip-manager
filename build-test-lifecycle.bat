@echo off
REM Build script for TestLifecycle

set CSC_PATH=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe

if not exist "%CSC_PATH%" (
    echo Error: C# compiler not found at %CSC_PATH%
    exit /b 1
)

echo Building TestLifecycle...

"%CSC_PATH%" /target:exe ^
    /out:TestLifecycle.exe ^
    /main:ClipManager.TestLifecycle ^
    /reference:System.Windows.Forms.dll ^
    /reference:System.Drawing.dll ^
    /reference:System.Xml.dll ^
    TestLifecycle.cs ^
    ConfigurationManager.cs ^
    ClipHistory.cs ^
    ClipboardMonitor.cs ^
    ClipboardWriter.cs ^
    ClipSetManager.cs ^
    HotkeyManager.cs ^
    IconManager.cs ^
    MainForm.cs ^
    ConfigurationForm.cs ^
    SearchForm.cs ^
    Models\*.cs

if %ERRORLEVEL% EQU 0 (
    echo Build successful! Running test...
    echo.
    TestLifecycle.exe
) else (
    echo Build failed
    exit /b %ERRORLEVEL%
)
