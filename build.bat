@echo off
REM Build script for ClipManager using .NET Framework 4.0 compiler
:: C:\Windows\Microsoft.NET\Framework\v4.0.30319\msbuild.exe ClipManager.sln

set CSC_PATH=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe

if not exist "%CSC_PATH%" (
    echo Error: C# compiler not found at %CSC_PATH%
    echo Please ensure .NET Framework 4.0 is installed
    exit /b 1
)

echo Building ClipManager...
taskkill /F /IM ClipManager.exe /T

REM Compile all C# files
"%CSC_PATH%" /target:winexe ^
    /out:ClipManager.exe ^
    /main:ClipManager.ClipManager ^
    /reference:System.Windows.Forms.dll ^
    /reference:System.Drawing.dll ^
    /reference:System.Xml.dll ^
    Properties\AssemblyInfo.cs ^
    AddFixedItemDialog.cs ^
    CaretPositionDetector.cs ^
    ClipboardMonitor.cs ^
    ClipboardWriter.cs ^
    ClipHistory.cs ^
    ClipManager.cs ^
    ClipSetManager.cs ^
    ConfigurationForm.cs ^
    ConfigurationManager.cs ^
    CustomInputDialog.cs ^
    HiddenContextMenuStrip.cs ^
    HistoryManager.cs ^
    HotkeyInputControl.cs ^
    HotkeyManager.cs ^
    IconManager.cs ^
    ILogger.cs ^
    IMessenger.cs ^
    Logger.cs ^
    MainForm.cs ^
    ManageFixedItemsDialog.cs ^
    MessengerFactory.cs ^
    MessengerUI.cs ^
    SearchForm.cs ^
    StartupManager.cs ^
    Models\*.cs

if %ERRORLEVEL% EQU 0 (
    echo Build successful! Output: ClipManager.exe
) else (
    echo Build failed with error code %ERRORLEVEL%
    exit /b %ERRORLEVEL%
)
