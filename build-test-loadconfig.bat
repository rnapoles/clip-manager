@echo off
echo ========================================
echo Building TestLoadConfigurationToUI.exe
echo ========================================
echo.

set CSC=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe

echo Compiling TestLoadConfigurationToUI.exe from source files...
%CSC% /target:exe /out:TestLoadConfigurationToUI.exe ^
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
    TestLoadConfigurationToUI.cs

if %ERRORLEVEL% NEQ 0 (
    echo ERROR: Failed to build TestLoadConfigurationToUI.exe
    exit /b 1
)

echo.
echo ========================================
echo Build completed successfully!
echo ========================================
echo.
echo Running test...
echo.
TestLoadConfigurationToUI.exe
