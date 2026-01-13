@echo off
csc /target:winexe /out:MessengerSample.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll IMessenger.cs MessengerUI.cs MessengerFactory.cs MessengerSample.cs
if %errorlevel% equ 0 (
    echo Build successful: MessengerSample.exe
) else (
    echo Build failed
)
