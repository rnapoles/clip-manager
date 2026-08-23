@echo off
REM Build script for ClipManager using .NET Framework 4.0 compiler
set CSC_PATH=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe
set MSBUILD_PATH=C:\Windows\Microsoft.NET\Framework\v4.0.30319\msbuild.exe

if not exist "%CSC_PATH%" (
    echo Error: C# compiler not found at %CSC_PATH%
    echo Please ensure .NET Framework 4.0 is installed
    exit /b 1
)

echo Building ClipManager...
taskkill /F /IM ClipManager.exe /T

REM Compile all C# files
:: /p:Platform="Any CPU" Specifies the target platform (e.g., x64, x86).
%MSBUILD_PATH% src/ClipManager.sln /p:Configuration=Release /t:Rebuild /m /property:WarningLevel=2;OutDir="./"
::/p:FrameworkPathOverride="C:\Windows\Microsoft.NET\Framework\v4.0.30319"

if %ERRORLEVEL% EQU 0 (
    echo Build successful! Output: ClipManager.exe
    copy src\ClipManager.exe ClipManager.exe
) else (
    echo Build failed with error code %ERRORLEVEL%
    exit /b %ERRORLEVEL%
)
