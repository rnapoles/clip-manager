# Configuration UI Enhancement Design Document

## Overview

The Configuration UI Enhancement extends the existing ConfigurationForm to provide a comprehensive, tabbed settings interface matching the ClipX configuration window design. The implementation uses Windows Forms with a custom tab control on the left side and dynamic content panels on the right. The ConfigurationManager is enhanced to handle additional settings including popup positioning, graphical menu options, system tray icon selection, and Windows startup integration. The design maintains backward compatibility with existing configuration files while adding new optional settings.

The application is built with C# 5 targeting .NET Framework 4.0 and compiled using the C# compiler located at C:\Windows\Microsoft.NET\Framework\v4.0.30319\.

## Architecture

The configuration system follows a Model-View-Controller pattern:

1. **View Layer**: ConfigurationForm with tabbed interface and validation UI
2. **Controller Layer**: ConfigurationManager for persistence and validation logic
3. **Model Layer**: Enhanced Configuration class with new properties
4. **Integration Layer**: Registry access for startup, icon management, caret position detection

Key architectural decisions:
- Use a ListBox styled as tabs for the left navigation panel
- Create separate Panel controls for each tab's content
- Extend the existing Configuration model with new properties using default values for backward compatibility
- Implement validation at both the UI level (immediate feedback) and controller level (pre-save validation)
- Use Windows Registry for startup configuration
- Store system tray icons as embedded resources

## Components and Interfaces

### ConfigurationForm (Enhanced)

The main configuration dialog with tabbed interface.

**Responsibilities:**
- Display tabbed navigation (General, Hotkeys, Popup)
- Render appropriate settings panel based on selected tab
- Validate user input in real-time
- Coordinate with ConfigurationManager for save/load operations
- Handle OK, Cancel, Apply, and Exit ClipX button actions

**Key Methods:**
- `InitializeTabControl()`: Creates the left-side tab navigation ListBox
- `InitializeGeneralTab()`: Creates controls for General settings panel
- `InitializeHotkeysTab()`: Creates controls for Hotkeys settings panel
- `InitializePopupTab()`: Creates controls for Popup settings panel
- `SwitchTab(string tabName)`: Switches the visible settings panel
- `ValidateAllSettings()`: Runs validation across all tabs before saving
- `LoadConfigurationToUI()`: Populates all UI controls from Configuration object
- `SaveUIToConfiguration()`: Extracts values from UI controls into Configuration object
- `ShowValidationError(string message)`: Displays validation error to user

**UI Controls (General Tab):**
- `numMaxClipboards`: NumericUpDown for clipboard history size (4-1024)
- `chkSaveHistory`: CheckBox for "Save history across sessions"
- `chkPurgeBitmaps`: CheckBox for "Purge bitmap entries between sessions"
- `chkMultiUser`: CheckBox for "Multi-user support"
- `chkIgnoreText`: CheckBox for "Ignore text clipboard entries"
- `chkIgnoreBitmap`: CheckBox for "Ignore bitmap clipboard entries"
- `chkIgnoreFileList`: CheckBox for "Ignore file list clipboard entries"
- `chkShowTrayIcon`: CheckBox for "Show icon in system tray"
- `btnPrevIcon`: Button for previous system tray icon
- `btnNextIcon`: Button for next system tray icon
- `picTrayIcon`: PictureBox for icon preview
- `chkRunOnStartup`: CheckBox for "Run ClipX on Startup"

**UI Controls (Hotkeys Tab):**
- `txtPrimaryPaste`: TextBox for Primary Paste hotkey display
- `txtSecondaryPaste`: TextBox for Secondary Paste hotkey display
- `txtSearchHistory`: TextBox for Search History hotkey display
- `txtNavigate`: TextBox for Navigate hotkey display
- `txtGoogleSearch`: TextBox for Google Search hotkey display
- `chkAutoQuotes`: CheckBox for "Auto quotes" (Google Search)
- `chkAutoNavigate`: CheckBox for "Auto navigate" (Google Search)

**UI Controls (Popup Tab):**
- `numMenuWidth`: NumericUpDown for text menu width (5-200 chars)
- `chkGraphicalMenuItems`: CheckBox for "Use graphical menu items for bitmap entries"
- `numGraphicalWidth`: NumericUpDown for graphical item width (32-1024 pixels)
- `numGraphicalHeight`: NumericUpDown for graphical item height (16-128 pixels)
- `radioLastClipboard`: RadioButton for "Last clipboard" default item
- `radioSecondToLast`: RadioButton for "Second-to-last clipboard" default item
- `chkAddSearchItem`: CheckBox for "Add search item when triggered with hotkey"
- `chkUseCaretPosition`: CheckBox for "Use caret position when possible"
- `radioMousePosition`: RadioButton for "Mouse position" popup location
- `radioScreenCorner`: RadioButton for "Screen corner" popup location
- `radioTopLeft`: RadioButton for "Top-Left" corner
- `radioTopRight`: RadioButton for "Top-Right" corner
- `radioBottomLeft`: RadioButton for "Bottom-Left" corner
- `radioBottomRight`: RadioButton for "Bottom-Right" corner

### ConfigurationManager (Enhanced)

Manages configuration persistence, validation, and migration.

**Responsibilities:**
- Load and save enhanced Configuration objects
- Validate configuration values against acceptable ranges
- Migrate legacy configuration files to new format
- Handle file I/O errors gracefully
- Manage Windows Registry entries for startup

**Key Methods:**
- `Load()`: Loads configuration from disk with migration support
- `Save(Configuration config)`: Validates and saves configuration
- `ValidateConfiguration(Configuration config)`: Checks all values are within valid ranges
- `MigrateConfiguration(Configuration oldConfig)`: Adds default values for new properties
- `SetStartupRegistry(bool enabled)`: Creates or removes Windows startup registry entry
- `GetStartupRegistryStatus()`: Checks if startup registry entry exists

**Validation Rules:**
- MaxClipboards: 4-1024
- MenuWidthChars: 5-200
- GraphicalItemWidth: 32-1024
- GraphicalItemHeight: 16-128
- At least one content type filter must be disabled
- Hotkeys must not conflict with each other

### Configuration (Enhanced Model)

Extended configuration data model with new properties.

**New Properties:**
- `bool SaveHistoryAcrossSessions`: Whether to persist clipboard history (default: true)
- `bool PurgeBitmapsBetweenSessions`: Whether to remove bitmaps on exit (default: false)
- `bool MultiUserSupport`: Whether to use per-user storage (default: true)
- `bool IgnoreFileList`: Whether to ignore file list clipboard content (default: false)
- `bool ShowTrayIcon`: Whether to display system tray icon (default: true)
- `int SelectedTrayIconIndex`: Index of selected tray icon (default: 0)
- `bool RunOnStartup`: Whether to start with Windows (default: false)
- `HotkeyConfig PrimaryPasteHotkey`: Primary paste hotkey (default: Ctrl+Shift+Insert)
- `HotkeyConfig SecondaryPasteHotkey`: Secondary paste hotkey (default: Ctrl+Shift+V)
- `HotkeyConfig NavigateHotkey`: Navigate hotkey (default: Ctrl+Shift+N)
- `HotkeyConfig GoogleSearchHotkey`: Google search hotkey (default: Ctrl+Shift+G)
- `bool GoogleSearchAutoQuotes`: Wrap search in quotes (default: false)
- `bool GoogleSearchAutoNavigate`: Auto-open browser (default: true)
- `int MenuWidthChars`: Max characters for text menu items (default: 45)
- `bool UseGraphicalMenuItems`: Display bitmaps as images (default: true)
- `int GraphicalItemWidth`: Max width for bitmap items in pixels (default: 512)
- `int GraphicalItemHeight`: Max height for bitmap items in pixels (default: 64)
- `DefaultMenuItem DefaultItem`: Which item to select by default (default: SecondToLast)
- `bool AddSearchItemWithHotkey`: Add search to popup when hotkey triggered (default: true)
- `PopupPosition PopupPositionMode`: Where popup appears (default: MousePosition)
- `bool UseCaretPosition`: Try to use caret position (default: true)
- `ScreenCorner PopupScreenCorner`: Which corner if using corner mode (default: TopLeft)

**New Enums:**
```csharp
public enum DefaultMenuItem
{
    LastClipboard,
    SecondToLastClipboard
}

public enum PopupPosition
{
    MousePosition,
    ScreenCorner
}

public enum ScreenCorner
{
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight
}
```

### StartupManager

Manages Windows startup registry integration.

**Responsibilities:**
- Create registry entry in HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run
- Remove registry entry when startup is disabled
- Handle registry access errors gracefully

**Key Methods:**
- `EnableStartup(string applicationPath)`: Adds registry entry
- `DisableStartup()`: Removes registry entry
- `IsStartupEnabled()`: Checks if entry exists
- `GetApplicationPath()`: Returns current executable path

### IconManager

Manages system tray icon resources and selection.

**Responsibilities:**
- Load embedded icon resources
- Provide icon enumeration for UI selection
- Return Icon objects for system tray display

**Key Methods:**
- `GetAvailableIcons()`: Returns list of available icons
- `GetIcon(int index)`: Returns specific icon by index
- `GetIconCount()`: Returns total number of available icons

### HotkeyInputControl

Custom control for capturing hotkey input.

**Responsibilities:**
- Capture key press events
- Display hotkey in readable format (e.g., "CTRL + SHIFT + F3")
- Prevent invalid key combinations
- Provide validation feedback

**Key Methods:**
- `OnKeyDown(KeyEventArgs e)`: Captures key press
- `FormatHotkeyDisplay(Keys key, KeyModifiers modifiers)`: Formats display string
- `GetHotkeyConfig()`: Returns HotkeyConfig object
- `SetHotkeyConfig(HotkeyConfig config)`: Sets the displayed hotkey

### CaretPositionDetector

Detects the text caret position in the active window.

**Responsibilities:**
- Use Win32 API to get caret position from active window
- Convert caret position to screen coordinates
- Handle cases where caret position is unavailable

**Key Methods:**
- `TryGetCaretPosition(out Point position)`: Attempts to get caret screen position
- `IsCaretPositionAvailable()`: Checks if caret detection is possible

**Win32 APIs Used:**
- `GetGUIThreadInfo`: Gets caret position in window coordinates
- `ClientToScreen`: Converts to screen coordinates

## Data Models

### Configuration (Complete)

```csharp
public class Configuration
{
    // Existing properties
    public int MaxClipCount { get; set; }
    public bool IgnoreText { get; set; }
    public bool IgnoreBitmap { get; set; }
    public int MaxTrayMenuItems { get; set; }
    public HotkeyConfig ShowClipsHotkey { get; set; }
    public HotkeyConfig SearchHotkey { get; set; }
    public HotkeyConfig OnlineSearchHotkey { get; set; }
    
    // New properties for enhanced UI
    public bool SaveHistoryAcrossSessions { get; set; }
    public bool PurgeBitmapsBetweenSessions { get; set; }
    public bool MultiUserSupport { get; set; }
    public bool IgnoreFileList { get; set; }
    public bool ShowTrayIcon { get; set; }
    public int SelectedTrayIconIndex { get; set; }
    public bool RunOnStartup { get; set; }
    
    public HotkeyConfig PrimaryPasteHotkey { get; set; }
    public HotkeyConfig SecondaryPasteHotkey { get; set; }
    public HotkeyConfig NavigateHotkey { get; set; }
    public HotkeyConfig GoogleSearchHotkey { get; set; }
    public bool GoogleSearchAutoQuotes { get; set; }
    public bool GoogleSearchAutoNavigate { get; set; }
    
    public int MenuWidthChars { get; set; }
    public bool UseGraphicalMenuItems { get; set; }
    public int GraphicalItemWidth { get; set; }
    public int GraphicalItemHeight { get; set; }
    public DefaultMenuItem DefaultItem { get; set; }
    public bool AddSearchItemWithHotkey { get; set; }
    public PopupPosition PopupPositionMode { get; set; }
    public bool UseCaretPosition { get; set; }
    public ScreenCorner PopupScreenCorner { get; set; }
    
    public Configuration()
    {
        // Set all default values
        MaxClipCount = 100;
        IgnoreText = false;
        IgnoreBitmap = false;
        IgnoreFileList = false;
        MaxTrayMenuItems = 15;
        
        SaveHistoryAcrossSessions = true;
        PurgeBitmapsBetweenSessions = false;
        MultiUserSupport = true;
        ShowTrayIcon = true;
        SelectedTrayIconIndex = 0;
        RunOnStartup = false;
        
        ShowClipsHotkey = new HotkeyConfig(Keys.V, KeyModifiers.Control | KeyModifiers.Shift);
        SearchHotkey = new HotkeyConfig(Keys.F3, KeyModifiers.Control | KeyModifiers.Shift);
        OnlineSearchHotkey = new HotkeyConfig(Keys.S, KeyModifiers.Control | KeyModifiers.Shift);
        PrimaryPasteHotkey = new HotkeyConfig(Keys.Insert, KeyModifiers.Control | KeyModifiers.Shift);
        SecondaryPasteHotkey = new HotkeyConfig(Keys.V, KeyModifiers.Control | KeyModifiers.Shift);
        NavigateHotkey = new HotkeyConfig(Keys.N, KeyModifiers.Control | KeyModifiers.Shift);
        GoogleSearchHotkey = new HotkeyConfig(Keys.G, KeyModifiers.Control | KeyModifiers.Shift);
        GoogleSearchAutoQuotes = false;
        GoogleSearchAutoNavigate = true;
        
        MenuWidthChars = 45;
        UseGraphicalMenuItems = true;
        GraphicalItemWidth = 512;
        GraphicalItemHeight = 64;
        DefaultItem = DefaultMenuItem.SecondToLastClipboard;
        AddSearchItemWithHotkey = true;
        PopupPositionMode = PopupPosition.MousePosition;
        UseCaretPosition = true;
        PopupScreenCorner = ScreenCorner.TopLeft;
    }
}
```

### HotkeyConfig (Existing)

```csharp
public class HotkeyConfig
{
    public Keys Key { get; set; }
    public KeyModifiers Modifiers { get; set; }
}

[Flags]
public enum KeyModifiers
{
    None = 0,
    Alt = 1,
    Control = 2,
    Shift = 4,
    Windows = 8
}
```


## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system—essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*

### Property 1: Valid clipboard count range acceptance
*For any* numeric value between 4 and 1024, the configuration form should accept the value as valid for maximum clipboard count.
**Validates: Requirements 1.2**

### Property 2: Invalid clipboard count rejection
*For any* numeric value less than 4 or greater than 1024, the configuration form should reject the value and display validation feedback.
**Validates: Requirements 1.3**

### Property 3: Configuration persistence round-trip
*For any* valid configuration object, saving the configuration and then loading it should result in identical configuration values.
**Validates: Requirements 1.4, 8.4, 18.4**

### Property 4: History trimming on size reduction
*For any* clipboard history and new maximum count less than the current history size, changing the maximum should result in only the most recent items being retained up to the new limit.
**Validates: Requirements 1.5**

### Property 5: History persistence round-trip
*For any* clipboard history, when "Save history across sessions" is enabled, saving on exit and loading on start should restore the same history.
**Validates: Requirements 2.2, 2.4**

### Property 6: History clearing on exit
*For any* clipboard history, when "Save history across sessions" is disabled, the history should be cleared on application exit.
**Validates: Requirements 2.3**

### Property 7: Bitmap purging preserves text
*For any* clipboard history containing both text and bitmap items, when "Purge bitmap entries between sessions" is enabled, saving and loading should result in only text items being preserved.
**Validates: Requirements 3.2, 3.3**

### Property 8: Full content preservation without purging
*For any* clipboard history containing both text and bitmap items, when "Purge bitmap entries between sessions" is disabled, saving and loading should preserve both content types.
**Validates: Requirements 3.4**

### Property 9: Multi-user storage location
*For any* configuration, when "Multi-user support" is enabled, configuration and history files should be stored in the current user's profile directory.
**Validates: Requirements 4.2**

### Property 10: Shared storage location
*For any* configuration, when "Multi-user support" is disabled, configuration and history files should be stored in a shared application directory.
**Validates: Requirements 4.3**

### Property 11: Data migration on multi-user toggle
*For any* existing configuration and history data, toggling the multi-user setting should migrate the data to the new storage location.
**Validates: Requirements 4.4**

### Property 12: Text filter prevents capture
*For any* text clipboard content, when "Ignore text clipboard entries" is enabled, the content should not be captured to history.
**Validates: Requirements 5.2**

### Property 13: Bitmap filter prevents capture
*For any* bitmap clipboard content, when "Ignore bitmap clipboard entries" is enabled, the content should not be captured to history.
**Validates: Requirements 5.3**

### Property 14: File list filter prevents capture
*For any* file list clipboard content, when "Ignore file list clipboard entries" is enabled, the content should not be captured to history.
**Validates: Requirements 5.4**

### Property 15: Icon cycling wraps around
*For any* icon collection, repeatedly clicking next should cycle through all icons and wrap back to the first, and clicking previous should cycle backward with wrapping.
**Validates: Requirements 6.3**

### Property 16: Icon selection persistence
*For any* selected icon index, saving the configuration and restarting should display the same icon in the system tray.
**Validates: Requirements 6.4, 6.5**

### Property 17: Startup registry entry creation
*For any* configuration with "Run on Startup" enabled, saving should create a registry entry in HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run.
**Validates: Requirements 7.2**

### Property 18: Startup registry entry removal
*For any* configuration with "Run on Startup" disabled, saving should remove the registry entry from HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run.
**Validates: Requirements 7.3**

### Property 19: Hotkey format display
*For any* key combination captured in a hotkey input field, the display should format it as "MODIFIER + MODIFIER + KEY" (e.g., "CTRL + SHIFT + F3").
**Validates: Requirements 8.2**

### Property 20: Hotkey conflict detection
*For any* two hotkey configurations with identical key and modifier combinations, the configuration form should display a warning about the conflict.
**Validates: Requirements 8.3, 18.3**

### Property 21: Hotkey registration on startup
*For any* saved hotkey configuration, starting the application should register all configured hotkeys with the operating system.
**Validates: Requirements 8.5**

### Property 22: Auto quotes wraps search text
*For any* clipboard text, when "Auto quotes" is enabled and Google Search is triggered, the search text should be wrapped in quotation marks.
**Validates: Requirements 9.2**

### Property 23: Search URL on clipboard without auto navigate
*For any* clipboard text, when "Auto navigate" is disabled and Google Search is triggered, the search URL should be placed on the clipboard.
**Validates: Requirements 9.4**

### Property 24: Valid menu width range acceptance
*For any* numeric value between 5 and 200, the configuration form should accept the value as valid for menu width in characters.
**Validates: Requirements 10.2**

### Property 25: Invalid menu width rejection
*For any* numeric value less than 5 or greater than 200, the configuration form should reject the value and display validation feedback.
**Validates: Requirements 10.3**

### Property 26: Text truncation with ellipsis
*For any* text clipboard item longer than the configured character limit, displaying the item in the popup menu should truncate it to the limit and append an ellipsis.
**Validates: Requirements 10.4, 10.5**

### Property 27: Bitmap rendering as images
*For any* bitmap clipboard item, when "Use graphical menu items" is enabled, the popup menu should display the item as a thumbnail image.
**Validates: Requirements 11.3**

### Property 28: Bitmap rendering as text placeholders
*For any* bitmap clipboard item, when "Use graphical menu items" is disabled, the popup menu should display the item as a text placeholder.
**Validates: Requirements 11.4**

### Property 29: Bitmap scaling with aspect ratio
*For any* bitmap exceeding the configured width or height limits, the system should scale the image proportionally to fit within both limits while maintaining aspect ratio.
**Validates: Requirements 11.5, 12.5**

### Property 30: Valid graphical width range acceptance
*For any* numeric value between 32 and 1024, the configuration form should accept the value as valid for graphical item width.
**Validates: Requirements 12.2**

### Property 31: Valid graphical height range acceptance
*For any* numeric value between 16 and 128, the configuration form should accept the value as valid for graphical item height.
**Validates: Requirements 12.3**

### Property 32: Invalid graphical dimensions rejection
*For any* width value outside 32-1024 or height value outside 16-128, the configuration form should reject the values and display validation feedback.
**Validates: Requirements 12.4**

### Property 33: Last clipboard default selection
*For any* clipboard history with at least one item, when "Last clipboard" is selected as default, the popup menu should highlight the most recently copied item.
**Validates: Requirements 13.2**

### Property 34: Second-to-last clipboard default selection
*For any* clipboard history with at least two items, when "Second-to-last clipboard" is selected as default, the popup menu should highlight the second most recently copied item.
**Validates: Requirements 13.3**

### Property 35: Search field in popup with hotkey
*For any* popup trigger, when "Add search item when triggered with hotkey" is enabled and the search hotkey is pressed, the popup menu should include a search input field at the top with focus.
**Validates: Requirements 14.2, 14.4**

### Property 36: Separate search window without hotkey option
*For any* search trigger, when "Add search item when triggered with hotkey" is disabled and the search hotkey is pressed, a separate search window should open.
**Validates: Requirements 14.3**

### Property 37: Popup at mouse position
*For any* popup trigger, when "Mouse position" is selected, the popup menu should appear at the current mouse cursor location.
**Validates: Requirements 15.3**

### Property 38: Popup at screen corner
*For any* popup trigger and selected corner, when "Screen corner" is selected, the popup menu should appear at the specified corner coordinates.
**Validates: Requirements 15.4**

### Property 39: Popup at caret position
*For any* popup trigger, when "Use caret position when possible" is enabled and caret position is available, the popup menu should appear at the text caret location.
**Validates: Requirements 16.1**

### Property 40: Caret fallback to configured position
*For any* popup trigger, when "Use caret position when possible" is enabled and caret position is unavailable, the popup menu should appear at the configured position (mouse or screen corner).
**Validates: Requirements 16.2**

### Property 41: Caret position ignored when disabled
*For any* popup trigger, when "Use caret position when possible" is disabled, the popup menu should always use the configured position setting regardless of caret availability.
**Validates: Requirements 16.3**

### Property 42: Menu position adjustment for screen bounds
*For any* popup position that would place the menu partially off-screen, the system should adjust the position to keep the menu fully visible.
**Validates: Requirements 16.4**

### Property 43: OK button saves and closes
*For any* configuration changes, clicking "OK" should save all changes and close the form.
**Validates: Requirements 17.2**

### Property 44: Cancel button discards and closes
*For any* configuration changes, clicking "Cancel" should discard all changes and close the form without saving.
**Validates: Requirements 17.3**

### Property 45: Apply button saves without closing
*For any* configuration changes, clicking "Apply" should save all changes and keep the form open.
**Validates: Requirements 17.4**

### Property 46: Exit ClipX saves and terminates
*For any* configuration state, clicking "Exit ClipX" should save the configuration and terminate the application completely.
**Validates: Requirements 17.5**

### Property 47: Invalid values prevent saving
*For any* configuration with invalid numeric values, attempting to save should display an error message and prevent the save operation.
**Validates: Requirements 18.1**

### Property 48: File system error handling
*For any* file system error during save, the configuration form should display an error message and keep the form open.
**Validates: Requirements 18.5**

### Property 49: Tab switching displays correct panel
*For any* tab selection, clicking the tab should display the corresponding settings panel on the right side of the form.
**Validates: Requirements 19.2**

### Property 50: Selected tab visual highlight
*For any* tab selection, the selected tab should have a distinct visual style to indicate it is active.
**Validates: Requirements 19.3**

### Property 51: Unsaved changes preserved across tabs
*For any* configuration changes made in multiple tabs, switching between tabs should preserve all unsaved changes until the user saves or cancels.
**Validates: Requirements 19.5**

## Error Handling

### Validation Errors
- **Scenario**: User enters invalid numeric values (out of range)
- **Handling**: Display inline validation message near the control, prevent saving, highlight the invalid field

### File I/O Errors
- **Scenario**: Cannot save configuration due to permissions or disk space
- **Handling**: Display error dialog with specific error message, keep form open, allow user to retry or change location

### Registry Access Errors
- **Scenario**: Cannot create or remove startup registry entry
- **Handling**: Log error, display warning to user, continue with other configuration saves

### Hotkey Registration Errors
- **Scenario**: Hotkey already registered by another application
- **Handling**: Display warning in configuration UI, allow user to choose different hotkey, continue with other hotkeys

### Icon Loading Errors
- **Scenario**: Cannot load embedded icon resources
- **Handling**: Fall back to default system icon, log error, continue operation

### Caret Position Detection Errors
- **Scenario**: Cannot detect caret position in active window
- **Handling**: Silently fall back to configured position (mouse or screen corner), no user notification needed

### Data Migration Errors
- **Scenario**: Cannot migrate data when multi-user setting changes
- **Handling**: Display error dialog, revert multi-user setting change, keep existing data location

## Testing Strategy

### Unit Testing

The application will use NUnit as the testing framework. Unit tests will focus on:

- **Configuration validation**: Test all numeric range validations (clipboard count, menu width, graphical dimensions)
- **Configuration model**: Test default values, property getters/setters
- **Hotkey formatting**: Test display string generation for various key combinations
- **Icon cycling**: Test next/previous navigation with wraparound
- **Text truncation**: Test truncation logic with various text lengths
- **Bitmap scaling**: Test aspect ratio preservation with various image dimensions
- **Tab switching**: Test panel visibility logic
- **Button actions**: Test OK, Cancel, Apply, Exit ClipX behaviors
- **Validation logic**: Test conflict detection, all-filters-enabled warning

### Property-Based Testing

The application will use FsCheck (compatible with NUnit) as the property-based testing framework. Property-based tests will verify the correctness properties defined above by:

- Generating random configuration values within and outside valid ranges
- Generating random clipboard histories with mixed content types
- Generating random hotkey combinations
- Generating random text strings of various lengths
- Generating random bitmap images of various dimensions
- Running a minimum of 100 iterations per property test

Each property-based test will include a comment tag in the format:
`// Feature: config-ui-enhancement, Property {number}: {property description}`

### Integration Testing

Integration tests will verify:
- Configuration form opening and closing with actual ConfigurationManager
- Registry entry creation and removal
- File system operations for configuration save/load
- Icon resource loading and display
- Hotkey registration with HotkeyManager
- Tab switching with actual UI controls

### Manual Testing

Manual testing will cover:
- Visual appearance of tabbed interface
- Keyboard navigation through form controls
- Hotkey capture in input fields
- Icon preview display
- Validation message display
- Error dialog appearance
- Form behavior on different screen resolutions

## Performance Considerations

- **Icon Loading**: Load all icon resources once at startup, cache in memory
- **UI Responsiveness**: Use data binding where possible to minimize manual UI updates
- **Validation**: Perform validation on control value change events, not on every keystroke
- **Tab Switching**: Use lazy loading for tab panels if initialization is expensive
- **Bitmap Scaling**: Cache scaled bitmaps to avoid repeated scaling operations

## Security Considerations

- **Registry Access**: Use appropriate error handling for registry operations, don't expose system paths in error messages
- **File Permissions**: Ensure configuration files have user-only read/write permissions
- **Path Validation**: Validate and sanitize any file paths before use
- **Hotkey Security**: Don't allow registration of system-critical hotkeys (e.g., Ctrl+Alt+Delete)

## Backward Compatibility

- **Configuration Migration**: Existing configuration files without new properties should load with default values
- **Version Detection**: Add configuration version number to support future migrations
- **Graceful Degradation**: If new features fail (e.g., caret detection), fall back to existing behavior
- **File Format**: Maintain XML serialization format for compatibility

## UI Layout Specifications

### Form Dimensions
- Width: 1024 pixels
- Height: 600 pixels
- Minimum Width: 800 pixels
- Minimum Height: 500 pixels

### Tab List (Left Panel)
- Width: 180 pixels
- Background: Light gray (#F0F0F0)
- Selected tab background: Blue (#0078D7)
- Selected tab text: White
- Unselected tab text: Black
- Tab height: 40 pixels
- Font: Segoe UI, 10pt

### Content Panel (Right Panel)
- Padding: 20 pixels
- Control spacing: 10 pixels vertical
- Group box padding: 15 pixels
- Label width: 200 pixels (where applicable)
- Input control width: 100-300 pixels (varies by control type)

### Button Bar (Bottom)
- Height: 50 pixels
- Button width: 100 pixels
- Button height: 30 pixels
- Button spacing: 10 pixels
- Alignment: Right-aligned except "Exit ClipX" which is left-aligned

## Dependencies

- **System.Windows.Forms**: For UI controls and forms
- **System.Drawing**: For icon and bitmap handling
- **Microsoft.Win32**: For registry access
- **System.Xml.Serialization**: For configuration persistence
- **Existing ClipManager components**: ConfigurationManager, HotkeyManager, ClipHistory

## Deployment Considerations

- **No Breaking Changes**: Enhanced configuration should work with existing ClipManager installation
- **Configuration Upgrade**: First run with new version should migrate configuration automatically
- **Icon Resources**: Embed multiple icon files in executable as resources
- **Registry Cleanup**: Uninstaller should remove startup registry entry if present
- **Build**: Compile using csc.exe from C:\Windows\Microsoft.NET\Framework\v4.0.30319\
- **Target Framework**: .NET Framework 4.0 (C# 5 language features)
- **Dependencies**: .NET Framework 4.0 (pre-installed on Windows 7+)
