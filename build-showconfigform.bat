@echo off
REM Build script for ShowConfigForm.exe
REM This builds a standalone executable to display the ConfigurationForm

echo ========================================
echo Building ShowConfigForm.exe
echo ========================================
echo.

set CSC=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe

REM Step 1: Build Models.dll
echo [1/7] Building Models.dll...
%CSC% /target:library /out:Models.dll Models\*.cs
if errorlevel 1 (
    echo ERROR: Failed to build Models.dll
    exit /b 1
)
echo SUCCESS: Models.dll built
echo.

REM Step 2: Build HotkeyInputControl.dll
echo [2/7] Building HotkeyInputControl.dll...
%CSC% /target:library /out:HotkeyInputControl.dll /reference:System.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:Models.dll HotkeyInputControl.cs
if errorlevel 1 (
    echo ERROR: Failed to build HotkeyInputControl.dll
    exit /b 1
)
echo SUCCESS: HotkeyInputControl.dll built
echo.

REM Step 3: Build IconManager.dll
echo [3/7] Building IconManager.dll...
%CSC% /target:library /out:IconManager.dll /reference:System.dll /reference:System.Drawing.dll IconManager.cs
if errorlevel 1 (
    echo ERROR: Failed to build IconManager.dll
    exit /b 1
)
echo SUCCESS: IconManager.dll built
echo.

REM Step 4: Build StartupManager.dll
echo [4/7] Building StartupManager.dll...
%CSC% /target:library /out:StartupManager.dll /reference:System.dll StartupManager.cs
if errorlevel 1 (
    echo ERROR: Failed to build StartupManager.dll
    exit /b 1
)
echo SUCCESS: StartupManager.dll built
echo.

REM Step 5: Build ConfigurationManager.dll
echo [5/7] Building ConfigurationManager.dll...
%CSC% /target:library /out:ConfigurationManager.dll /reference:System.dll /reference:System.Xml.dll /reference:Models.dll /reference:StartupManager.dll ConfigurationManager.cs
if errorlevel 1 (
    echo ERROR: Failed to build ConfigurationManager.dll
    exit /b 1
)
echo SUCCESS: ConfigurationManager.dll built
echo.

REM Step 6: Build ConfigurationForm.dll
echo [6/7] Building ConfigurationForm.dll...
%CSC% /target:library /out:ConfigurationForm.dll /reference:System.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:Models.dll /reference:HotkeyInputControl.dll /reference:IconManager.dll /reference:ConfigurationManager.dll ClipHistory.cs ConfigurationForm.cs
if errorlevel 1 (
    echo ERROR: Failed to build ConfigurationForm.dll
    exit /b 1
)
echo SUCCESS: ConfigurationForm.dll built
echo.

REM Step 7: Build ShowConfigForm.exe
echo [7/7] Building ShowConfigForm.exe...
%CSC% /target:exe /out:ShowConfigForm.exe /reference:System.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:Models.dll /reference:HotkeyInputControl.dll /reference:IconManager.dll /reference:ConfigurationManager.dll /reference:ConfigurationForm.dll ShowConfigForm.cs
if errorlevel 1 (
    echo ERROR: Failed to build ShowConfigForm.exe
    exit /b 1
)
echo SUCCESS: ShowConfigForm.exe built
echo.

echo ========================================
echo Build Complete!
echo ========================================
echo.
echo You can now run: ShowConfigForm.exe
echo.
