@echo off
REM Build script for ShowConfigForm.exe
REM This builds a standalone executable to display the ConfigurationForm
REM Compiles directly from .cs source files without intermediate DLLs

echo ========================================
echo Building ShowConfigForm.exe
echo ========================================
echo.

set CSC=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe

echo Compiling ShowConfigForm.exe from source files...
%CSC% /target:exe /out:ShowConfigForm.exe ^
    /reference:System.dll ^
    /reference:System.Windows.Forms.dll ^
    /reference:System.Drawing.dll ^
    /reference:System.Xml.dll ^
    Models\ClipContentType.cs ^
    Models\ClipItem.cs ^
    Models\ClipSet.cs ^
    Models\Configuration.cs ^
    Models\DefaultMenuItem.cs ^
    Models\HotkeyConfig.cs ^
    Models\PopupPosition.cs ^
    Models\ScreenCorner.cs ^
    HotkeyInputControl.cs ^
    IconManager.cs ^
    StartupManager.cs ^
    ConfigurationManager.cs ^
    ClipHistory.cs ^
    ConfigurationForm.cs ^
    ShowConfigForm.cs

if errorlevel 1 (
    echo ERROR: Failed to build ShowConfigForm.exe
    exit /b 1
)

echo.
echo ========================================
echo Build Complete!
echo ========================================
echo.
echo You can now run: ShowConfigForm.exe
echo.
