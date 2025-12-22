# ClipManager

A Windows clipboard management application that captures and maintains a history of text and image items copied to the clipboard.

## Requirements

- Windows OS
- .NET Framework 4.0 or higher

## Building

Run the build script:
```
build.bat
```

This will compile the application using the .NET Framework 4.0 C# compiler located at:
`C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe`

## Project Structure

- `Models/` - Core data models
  - `ClipItem.cs` - Represents a clipboard entry
  - `ClipContentType.cs` - Enum for content types (Text, Bitmap)
  - `Configuration.cs` - Application settings
  - `HotkeyConfig.cs` - Hotkey configuration
  - `ClipSet.cs` - Saved clip collection for serialization

## Features

- Automatic capture of text and bitmap clipboard content
- Configurable history size
- System tray interface
- Global hotkeys for quick access
- Search functionality
- Save/load clip sets
- Persistent configuration

## Configuration

Configuration is stored in: `%APPDATA%\ClipManager\config.xml`

Default settings:
- Maximum clips: 25
- Show clips hotkey: Ctrl+Shift+V
- Search hotkey: Ctrl+Shift+F
- Online search hotkey: Ctrl+Shift+S
