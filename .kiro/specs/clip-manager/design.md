# ClipManager Design Document

## Overview

ClipManager is a Windows Forms application built with C# targeting .NET Framework 4.0. The application monitors the Windows clipboard using the `Clipboard` class and `SetClipboardViewer` Win32 API, maintains a configurable history of clipboard items, and provides user access through a system tray interface and global hotkeys. The architecture follows a layered approach with clear separation between clipboard monitoring, data storage, UI presentation, and configuration management.

## Architecture

The application uses a single-threaded Windows Forms architecture with the following layers:

1. **Presentation Layer**: System tray icon with context menus and popup forms
2. **Application Layer**: Clipboard monitoring service and hotkey manager
3. **Domain Layer**: Clip item models and clipboard history management
4. **Infrastructure Layer**: File-based persistence for configuration and clip sets

The main application flow:
- Application starts and registers as a clipboard viewer
- Clipboard changes trigger capture logic based on configuration
- Captured items are added to in-memory history with size management
- User interactions through tray icon or hotkeys access the history
- Configuration and clip sets are persisted to disk

## Components and Interfaces

### ClipboardMonitor
Monitors Windows clipboard changes and notifies subscribers.

**Responsibilities:**
- Register as clipboard viewer using Win32 API
- Detect clipboard content changes
- Determine clipboard content type (text or bitmap)
- Extract clipboard content

**Key Methods:**
- `StartMonitoring()`: Registers the clipboard viewer chain
- `StopMonitoring()`: Unregisters from clipboard viewer chain
- `OnClipboardChanged()`: Event handler for clipboard changes
- `GetClipboardContent()`: Retrieves current clipboard content and type

### ClipHistory
Manages the collection of captured clipboard items.

**Responsibilities:**
- Store clip items in chronological order
- Enforce maximum clip count limit
- Provide access to clip items
- Support filtering by content type

**Key Methods:**
- `AddClip(ClipItem item)`: Adds a new clip and manages size limit
- `GetClips()`: Returns all clips in reverse chronological order
- `GetClip(int index)`: Retrieves a specific clip by index
- `Clear()`: Removes all clips from history
- `SearchClips(string searchText)`: Filters clips by text content

### ClipItem
Represents a single clipboard entry.

**Properties:**
- `Id`: Unique identifier (GUID)
- `ContentType`: Enum (Text, Bitmap)
- `TextContent`: String content for text clips
- `BitmapContent`: Bitmap data for image clips
- `Timestamp`: DateTime when clip was captured
- `Preview`: Short preview string for display

### ConfigurationManager
Handles application settings persistence and retrieval.

**Responsibilities:**
- Load and save configuration settings
- Provide default configuration values
- Validate configuration parameters

**Configuration Properties:**
- `MaxClipCount`: Maximum number of clips to retain (default: 25)
- `IgnoreText`: Boolean to disable text capture
- `IgnoreBitmap`: Boolean to disable bitmap capture
- `HotkeyShowClips`: Key combination for showing clips
- `HotkeySearch`: Key combination for search
- `HotkeyOnlineSearch`: Key combination for online search

### ClipSetManager
Manages saving and loading of clip sets.

**Responsibilities:**
- Serialize clip history to file
- Deserialize clip history from file
- Handle file I/O errors gracefully

**Key Methods:**
- `SaveClipSet(string filePath, List<ClipItem> clips)`: Persists clips to file
- `LoadClipSet(string filePath)`: Loads clips from file
- `GetDefaultClipSetPath()`: Returns default save location

### TrayIconManager
Manages the system tray icon and context menus.

**Responsibilities:**
- Display system tray icon
- Handle left-click and right-click events
- Build and display context menus
- Show clip list popup

**Key Methods:**
- `Initialize()`: Creates and displays tray icon
- `ShowClipList()`: Displays recent clips menu
- `ShowContextMenu()`: Displays configuration menu
- `UpdateIcon()`: Updates tray icon state

### HotkeyManager
Registers and handles global hotkeys.

**Responsibilities:**
- Register global hotkeys using Win32 API
- Handle hotkey press events
- Unregister hotkeys on shutdown

**Key Methods:**
- `RegisterHotkey(Keys key, KeyModifiers modifiers, Action callback)`: Registers a hotkey
- `UnregisterAll()`: Removes all registered hotkeys
- `OnHotkeyPressed(int hotkeyId)`: Handles hotkey events

### ClipboardWriter
Writes clip items back to the Windows clipboard.

**Responsibilities:**
- Set clipboard content from ClipItem
- Handle clipboard access errors
- Temporarily disable clipboard monitoring during write

**Key Methods:**
- `WriteToClipboard(ClipItem item)`: Places clip content on clipboard
- `SuspendMonitoring()`: Temporarily stops clipboard monitoring
- `ResumeMonitoring()`: Resumes clipboard monitoring

## Data Models

### ClipItem
```csharp
public class ClipItem
{
    public Guid Id { get; set; }
    public ClipContentType ContentType { get; set; }
    public string TextContent { get; set; }
    public byte[] BitmapContent { get; set; }
    public DateTime Timestamp { get; set; }
    
    public string GetPreview(int maxLength = 50)
    {
        // Returns preview string for display
    }
}

public enum ClipContentType
{
    Text,
    Bitmap
}
```

### Configuration
```csharp
public class Configuration
{
    public int MaxClipCount { get; set; }
    public bool IgnoreText { get; set; }
    public bool IgnoreBitmap { get; set; }
    public HotkeyConfig ShowClipsHotkey { get; set; }
    public HotkeyConfig SearchHotkey { get; set; }
    public HotkeyConfig OnlineSearchHotkey { get; set; }
}

public class HotkeyConfig
{
    public Keys Key { get; set; }
    public KeyModifiers Modifiers { get; set; }
}
```

### ClipSet
```csharp
public class ClipSet
{
    public string Name { get; set; }
    public DateTime SavedDate { get; set; }
    public List<ClipItem> Clips { get; set; }
}
```

## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system—essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*


### Property 1: Text capture adds to history
*For any* text string copied to the clipboard, when clipboard monitoring is active and text capture is enabled, the text should appear in the clipboard history.
**Validates: Requirements 1.1**

### Property 2: Bitmap capture adds to history
*For any* bitmap image copied to the clipboard, when clipboard monitoring is active and bitmap capture is enabled, the bitmap should appear in the clipboard history.
**Validates: Requirements 1.2**

### Property 3: Text formatting is removed
*For any* formatted text (RTF or HTML) copied to the clipboard, the captured clip item should contain only plain text without formatting.
**Validates: Requirements 1.3**

### Property 4: History size never exceeds maximum
*For any* sequence of clipboard operations, the clipboard history size should never exceed the configured maximum clip count, with oldest items removed first.
**Validates: Requirements 1.4**

### Property 5: Ignore text filter prevents capture
*For any* text content copied to the clipboard, when the ignore text configuration is enabled, the text should not appear in the clipboard history.
**Validates: Requirements 1.5, 4.3**

### Property 6: Ignore bitmap filter prevents capture
*For any* bitmap content copied to the clipboard, when the ignore bitmap configuration is enabled, the bitmap should not appear in the clipboard history.
**Validates: Requirements 1.6, 4.4**

### Property 7: Selecting clip places it on clipboard
*For any* clip item in the history, when a user selects that clip, the clip's content should be placed on the Windows clipboard.
**Validates: Requirements 2.3, 6.3**

### Property 8: Max clip count change trims history
*For any* new maximum clip count value less than the current history size, changing the configuration should result in the history containing only the most recent clips up to the new maximum.
**Validates: Requirements 4.2**

### Property 9: Configuration persistence round-trip
*For any* valid configuration settings, saving the configuration and then loading it should result in identical configuration values.
**Validates: Requirements 4.5**

### Property 10: Clip set serialization round-trip
*For any* clipboard history containing both text and bitmap clips, saving the clip set to a file and then loading it should result in an identical set of clips with both content types preserved.
**Validates: Requirements 5.1, 5.2, 5.4**

### Property 11: Loaded clip set replaces history
*For any* saved clip set, loading it should result in the clipboard history containing exactly the clips from the file, with no clips from the previous history remaining.
**Validates: Requirements 5.3**

### Property 12: Search filters text clips correctly
*For any* search text and clipboard history, all text clips in the search results should contain the search text as a substring.
**Validates: Requirements 6.2**

### Property 13: Bitmap clips always appear in search
*For any* search text and clipboard history containing bitmap clips, all bitmap clips should appear in the search results regardless of the search text.
**Validates: Requirements 6.4**

## Error Handling

### Clipboard Access Errors
- **Scenario**: Clipboard is locked by another application
- **Handling**: Retry clipboard access with exponential backoff (3 attempts), log error if all attempts fail, notify user via tray icon tooltip

### File I/O Errors
- **Scenario**: Cannot save/load configuration or clip sets
- **Handling**: Display error message to user, fall back to default configuration, log error details

### Hotkey Registration Errors
- **Scenario**: Hotkey already registered by another application
- **Handling**: Log warning, continue without that hotkey, notify user in configuration UI

### Memory Constraints
- **Scenario**: Large bitmap clips consume excessive memory
- **Handling**: Implement maximum clip size limit (e.g., 10MB per clip), reject clips exceeding limit with user notification

### Invalid Clipboard Data
- **Scenario**: Clipboard contains unsupported format or corrupted data
- **Handling**: Skip capture, log warning, continue monitoring

## Testing Strategy

### Unit Testing
The application will use NUnit as the testing framework for unit tests. Unit tests will focus on:

- **ClipHistory operations**: Adding clips, enforcing size limits, searching, clearing
- **Configuration validation**: Valid ranges for max clip count, hotkey conflict detection
- **ClipItem model**: Preview generation, content type detection
- **File serialization**: Configuration and clip set save/load error handling
- **Search filtering**: Text matching logic, bitmap inclusion logic

### Property-Based Testing
The application will use FsCheck (compatible with NUnit) as the property-based testing framework. Property-based tests will verify the correctness properties defined above by:

- Generating random text strings and bitmaps to test capture behavior
- Generating random sequences of clipboard operations to test history management
- Generating random configuration values to test persistence and validation
- Running a minimum of 100 iterations per property test to ensure thorough coverage

Each property-based test will include a comment tag in the format:
`// Feature: clip-manager, Property {number}: {property description}`

This links the test implementation directly to the correctness property it validates.

### Integration Testing
Integration tests will verify:
- Clipboard monitoring integration with Windows API
- System tray icon creation and event handling
- Global hotkey registration and triggering
- End-to-end workflows (capture → store → retrieve → paste)

### Manual Testing
Manual testing will cover:
- Visual appearance of tray icon and menus
- Hotkey responsiveness across different applications
- Performance with large clip histories
- Compatibility across Windows versions

## Performance Considerations

- **Clipboard Monitoring**: Use efficient Win32 API clipboard viewer chain to minimize CPU usage
- **Memory Management**: Limit individual clip size and total history size to prevent memory exhaustion
- **UI Responsiveness**: Load clip lists asynchronously to prevent UI freezing with large histories
- **Bitmap Storage**: Consider compression for bitmap clips to reduce memory footprint

## Security Considerations

- **Sensitive Data**: Clipboard may contain passwords or sensitive information - consider adding option to exclude password manager applications
- **File Permissions**: Ensure configuration and clip set files have appropriate user-only permissions
- **Injection Attacks**: Sanitize clip content before displaying in UI to prevent potential issues

## Deployment

- **Build**: Compile using csc.exe from C:\Windows\Microsoft.NET\Framework\v4.0.30319\
- **Dependencies**: .NET Framework 4.0 (pre-installed on Windows 7+)
- **Installation**: Single executable, no installer required
- **Configuration**: Store settings in %APPDATA%\ClipManager\
- **Auto-start**: Optional registry entry for Windows startup
