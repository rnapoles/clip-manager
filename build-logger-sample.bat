@echo off
echo Building Logger Sample...

csc /target:exe /out:LoggerSample.exe ILogger.cs Logger.cs Test\LoggerSample.cs

if %ERRORLEVEL% NEQ 0 (
    echo Build failed!
    exit /b 1
)

echo Build successful!
echo.
echo Running Logger Sample...
echo.

LoggerSample.exe

echo.
echo Done!
pause
