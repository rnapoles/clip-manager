# Requirements Document

## Introduction

The ClipX Configuration UI provides a comprehensive settings interface for customizing clipboard manager behavior, appearance, and interaction patterns. The configuration window uses a tabbed interface to organize settings into logical categories: General settings for history and system behavior, Hotkeys for keyboard shortcuts, Popup settings for menu appearance and positioning.

## Glossary

- **ConfigurationForm**: The main configuration dialog window with tabbed interface
- **ConfigurationManager**: The service responsible for loading, saving, and validating configuration settings
- **Configuration**: The data model containing all application settings
- **Tab Panel**: A category section within the configuration window (General, Hotkeys, Popup)
- **System Tray Icon**: The icon displayed in the Windows system tray notification area
- **Popup Menu**: The context menu that appears when the clipboard history hotkey is triggered
- **Caret Position**: The current text cursor location in an active text field
- **Graphical Menu Items**: Menu entries that display bitmap clipboard content as images
- **Default Item**: The initially selected menu item when the popup appears

## Requirements

### Requirement 1

**User Story:** As a user, I want to configure how many clipboard items are remembered, so that I can balance memory usage with history depth.

#### Acceptance Criteria

1. WHEN a user opens the General tab, THEN ConfigurationForm SHALL display a numeric input field labeled "Remember the last [value] clipboards [4-1024]"
2. WHEN a user enters a value between 4 and 1024, THEN ConfigurationForm SHALL accept the value as valid
3. WHEN a user enters a value less than 4 or greater than 1024, THEN ConfigurationForm SHALL reject the value and display validation feedback
4. WHEN the configuration is saved with a new maximum clipboard count, THEN ConfigurationManager SHALL persist the value to storage
5. WHEN the maximum clipboard count is reduced below the current history size, THEN the system SHALL trim the oldest items to match the new limit

### Requirement 2

**User Story:** As a user, I want to control whether clipboard history persists across application sessions, so that I can choose between privacy and convenience.

#### Acceptance Criteria

1. WHEN a user opens the General tab, THEN ConfigurationForm SHALL display a checkbox labeled "Save history across sessions"
2. WHEN the "Save history across sessions" checkbox is checked, THEN ConfigurationManager SHALL persist clipboard history to disk on application exit
3. WHEN the "Save history across sessions" checkbox is unchecked, THEN ConfigurationManager SHALL clear clipboard history on application exit
4. WHEN the application starts with "Save history across sessions" enabled, THEN ConfigurationManager SHALL restore the previous session's clipboard history

### Requirement 3

**User Story:** As a user, I want to automatically purge bitmap entries between sessions, so that I can reduce storage space while keeping text history.

#### Acceptance Criteria

1. WHEN a user opens the General tab, THEN ConfigurationForm SHALL display a checkbox labeled "Purge bitmap entries between sessions"
2. WHEN "Purge bitmap entries between sessions" is checked and the application exits, THEN ConfigurationManager SHALL remove all bitmap clipboard items before saving history
3. WHEN "Purge bitmap entries between sessions" is checked and the application starts, THEN ConfigurationManager SHALL load only text clipboard items from the saved history
4. WHEN "Purge bitmap entries between sessions" is unchecked, THEN ConfigurationManager SHALL preserve both text and bitmap items across sessions

### Requirement 4

**User Story:** As a user, I want to enable multi-user support, so that multiple users on the same computer can maintain separate clipboard histories.

#### Acceptance Criteria

1. WHEN a user opens the General tab, THEN ConfigurationForm SHALL display a checkbox labeled "Multi-user support"
2. WHEN "Multi-user support" is enabled, THEN ConfigurationManager SHALL store configuration and history files in the current user's profile directory
3. WHEN "Multi-user support" is disabled, THEN ConfigurationManager SHALL store configuration and history files in a shared application directory
4. WHEN the multi-user setting changes, THEN ConfigurationManager SHALL migrate existing data to the new storage location

### Requirement 5

**User Story:** As a user, I want to filter which types of clipboard content are captured, so that I can focus on the content types I use most.

#### Acceptance Criteria

1. WHEN a user opens the General tab, THEN ConfigurationForm SHALL display checkboxes for "Ignore text clipboard entries", "Ignore bitmap clipboard entries", and "Ignore file list clipboard entries"
2. WHEN "Ignore text clipboard entries" is checked, THEN the clipboard monitor SHALL not capture text content
3. WHEN "Ignore bitmap clipboard entries" is checked, THEN the clipboard monitor SHALL not capture bitmap content
4. WHEN "Ignore file list clipboard entries" is checked, THEN the clipboard monitor SHALL not capture file list content
5. WHEN all three ignore options are checked, THEN ConfigurationForm SHALL display a warning that no clipboard content will be captured

### Requirement 6

**User Story:** As a user, I want to customize the system tray icon, so that I can personalize the application appearance.

#### Acceptance Criteria

1. WHEN a user opens the General tab, THEN ConfigurationForm SHALL display a checkbox labeled "Show icon in system tray"
2. WHEN "Show icon in system tray" is checked, THEN ConfigurationForm SHALL display a "System Tray Icon" section with previous/next navigation buttons and an icon preview
3. WHEN a user clicks the previous or next button, THEN ConfigurationForm SHALL cycle through available system tray icons
4. WHEN a user selects a different icon, THEN ConfigurationManager SHALL save the icon selection
5. WHEN the application starts, THEN the system tray SHALL display the user-selected icon

### Requirement 7

**User Story:** As a user, I want to configure whether the application starts automatically with Windows, so that I can control when clipboard monitoring is active.

#### Acceptance Criteria

1. WHEN a user opens the General tab, THEN ConfigurationForm SHALL display a checkbox labeled "Run ClipX on Startup"
2. WHEN "Run ClipX on Startup" is checked and configuration is saved, THEN ConfigurationManager SHALL create a Windows startup registry entry
3. WHEN "Run ClipX on Startup" is unchecked and configuration is saved, THEN ConfigurationManager SHALL remove the Windows startup registry entry
4. WHEN Windows starts with the startup option enabled, THEN the application SHALL launch automatically

### Requirement 8

**User Story:** As a user, I want to configure keyboard shortcuts for clipboard operations, so that I can access features efficiently without using the mouse.

#### Acceptance Criteria

1. WHEN a user opens the Hotkeys tab, THEN ConfigurationForm SHALL display text input fields for "Primary Paste", "Secondary Paste", "Search History", "Navigate", and "Google Search" hotkeys
2. WHEN a user clicks on a hotkey input field and presses a key combination, THEN ConfigurationForm SHALL capture and display the key combination in the format "CTRL + SHIFT + KEY"
3. WHEN a user configures a hotkey that conflicts with an existing hotkey, THEN ConfigurationForm SHALL display a warning about the conflict
4. WHEN a user saves hotkey configuration, THEN ConfigurationManager SHALL persist the hotkey assignments
5. WHEN the application starts, THEN HotkeyManager SHALL register all configured hotkeys with the operating system

### Requirement 9

**User Story:** As a user, I want to configure Google Search hotkey options, so that I can control how web searches are performed with clipboard content.

#### Acceptance Criteria

1. WHEN a user opens the Hotkeys tab, THEN ConfigurationForm SHALL display checkboxes for "Auto quotes" and "Auto navigate" under the Google Search hotkey
2. WHEN "Auto quotes" is checked and the Google Search hotkey is triggered, THEN the system SHALL wrap the clipboard text in quotation marks before searching
3. WHEN "Auto navigate" is checked and the Google Search hotkey is triggered, THEN the system SHALL automatically open the search results in the default browser
4. WHEN "Auto navigate" is unchecked, THEN the system SHALL copy the search URL to the clipboard without opening the browser

### Requirement 10

**User Story:** As a user, I want to limit the text width of popup menu items, so that long clipboard entries don't create unwieldy menus.

#### Acceptance Criteria

1. WHEN a user opens the Popup tab, THEN ConfigurationForm SHALL display a numeric input field labeled "Limit text clipboard menu width to [value] chars [5-200]"
2. WHEN a user enters a value between 5 and 200, THEN ConfigurationForm SHALL accept the value as valid
3. WHEN a user enters a value outside the range, THEN ConfigurationForm SHALL reject the value and display validation feedback
4. WHEN displaying text clipboard items in the popup menu, THEN the system SHALL truncate text content to the configured character limit
5. WHEN text is truncated, THEN the system SHALL append an ellipsis indicator to show truncation occurred

### Requirement 11

**User Story:** As a user, I want to use graphical menu items for bitmap clipboard entries, so that I can visually identify image content.

#### Acceptance Criteria

1. WHEN a user opens the Popup tab, THEN ConfigurationForm SHALL display a checkbox labeled "Use graphical menu items for bitmap entries"
2. WHEN "Use graphical menu items for bitmap entries" is checked, THEN ConfigurationForm SHALL display "Graphical menu settings" with width and height limit inputs
3. WHEN graphical menu items are enabled, THEN the popup menu SHALL display bitmap clipboard items as thumbnail images
4. WHEN graphical menu items are disabled, THEN the popup menu SHALL display bitmap clipboard items as text placeholders
5. WHEN a bitmap exceeds the configured dimensions, THEN the system SHALL scale the image proportionally to fit within the limits

### Requirement 12

**User Story:** As a user, I want to configure the dimensions of graphical menu items, so that I can balance visual clarity with menu size.

#### Acceptance Criteria

1. WHEN "Use graphical menu items for bitmap entries" is enabled, THEN ConfigurationForm SHALL display numeric inputs for "Limit items width to [value] pixels [32-1024]" and "Limit items height to [value] pixels [16-128]"
2. WHEN a user enters width values between 32 and 1024, THEN ConfigurationForm SHALL accept the value as valid
3. WHEN a user enters height values between 16 and 128, THEN ConfigurationForm SHALL accept the value as valid
4. WHEN values are outside the valid ranges, THEN ConfigurationForm SHALL reject the values and display validation feedback
5. WHEN displaying bitmap items, THEN the system SHALL scale images to fit within the configured width and height limits while maintaining aspect ratio

### Requirement 13

**User Story:** As a user, I want to choose which clipboard item is selected by default when the popup appears, so that I can optimize for my most common use case.

#### Acceptance Criteria

1. WHEN a user opens the Popup tab, THEN ConfigurationForm SHALL display radio buttons for "Last clipboard" and "Second-to-last clipboard" under "Default item"
2. WHEN "Last clipboard" is selected and the popup menu appears, THEN the system SHALL highlight the most recently copied item
3. WHEN "Second-to-last clipboard" is selected and the popup menu appears, THEN the system SHALL highlight the second most recently copied item
4. WHEN the clipboard history contains fewer than two items and "Second-to-last clipboard" is selected, THEN the system SHALL highlight the most recent item

### Requirement 14

**User Story:** As a user, I want the search interface to be automatically added to the popup menu when triggered by hotkey, so that I can search without extra navigation.

#### Acceptance Criteria

1. WHEN a user opens the Popup tab, THEN ConfigurationForm SHALL display a checkbox labeled "Add search item when triggered with hotkey"
2. WHEN "Add search item when triggered with hotkey" is checked and the search hotkey is pressed, THEN the popup menu SHALL include a search input field at the top
3. WHEN "Add search item when triggered with hotkey" is unchecked and the search hotkey is pressed, THEN the system SHALL open a separate search window
4. WHEN the search input field is displayed in the popup, THEN the system SHALL automatically focus the input field for immediate typing

### Requirement 15

**User Story:** As a user, I want to configure where the popup menu appears on screen, so that it appears in a convenient location for my workflow.

#### Acceptance Criteria

1. WHEN a user opens the Popup tab, THEN ConfigurationForm SHALL display popup positioning options under "On Hotkey, pop at"
2. WHEN a user opens the Popup tab, THEN ConfigurationForm SHALL display radio buttons for "Mouse position" and "Screen corner" with sub-options "Top-Left", "Top-Right", "Bottom-Left", "Bottom-Right"
3. WHEN "Mouse position" is selected and the popup hotkey is triggered, THEN the popup menu SHALL appear at the current mouse cursor location
4. WHEN "Screen corner" is selected with a specific corner and the popup hotkey is triggered, THEN the popup menu SHALL appear at the selected screen corner
5. WHEN a user opens the Popup tab, THEN ConfigurationForm SHALL display a checkbox labeled "Use caret position when possible"

### Requirement 16

**User Story:** As a user, I want the popup to appear at the text caret position when possible, so that the menu appears near where I'm actively working.

#### Acceptance Criteria

1. WHEN "Use caret position when possible" is checked and the caret position is available, THEN the popup menu SHALL appear at the text caret location
2. WHEN "Use caret position when possible" is checked and the caret position is not available, THEN the popup menu SHALL fall back to the configured position (mouse or screen corner)
3. WHEN "Use caret position when possible" is unchecked, THEN the popup menu SHALL always use the configured position setting
4. WHEN the caret position would place the menu off-screen, THEN the system SHALL adjust the menu position to remain fully visible

### Requirement 17

**User Story:** As a user, I want to save or cancel configuration changes, so that I can control when settings take effect.

#### Acceptance Criteria

1. WHEN a user opens ConfigurationForm, THEN the form SHALL display "OK", "Cancel", "Apply", and "Exit ClipX" buttons at the bottom
2. WHEN a user clicks "OK", THEN ConfigurationManager SHALL save all configuration changes and close the form
3. WHEN a user clicks "Cancel", THEN ConfigurationForm SHALL discard all changes and close the form
4. WHEN a user clicks "Apply", THEN ConfigurationManager SHALL save all configuration changes without closing the form
5. WHEN a user clicks "Exit ClipX", THEN the application SHALL save configuration and terminate completely

### Requirement 18

**User Story:** As a user, I want configuration validation to occur before saving, so that I don't accidentally save invalid settings.

#### Acceptance Criteria

1. WHEN a user attempts to save configuration with invalid numeric values, THEN ConfigurationForm SHALL display an error message and prevent saving
2. WHEN a user attempts to save configuration with all content type filters enabled, THEN ConfigurationForm SHALL display a warning that no content will be captured
3. WHEN a user attempts to save configuration with conflicting hotkeys, THEN ConfigurationForm SHALL display a warning about the conflicts
4. WHEN all validation checks pass, THEN ConfigurationManager SHALL persist the configuration to disk
5. WHEN configuration saving fails due to file system errors, THEN ConfigurationForm SHALL display an error message and keep the form open

### Requirement 19

**User Story:** As a user, I want the configuration window to have a clean tabbed interface, so that I can easily navigate between setting categories.

#### Acceptance Criteria

1. WHEN a user opens ConfigurationForm, THEN the form SHALL display a vertical tab list on the left with "General", "Hotkeys" and "Popup" tabs
2. WHEN a user clicks on a tab, THEN ConfigurationForm SHALL display the corresponding settings panel on the right
3. WHEN a tab is selected, THEN ConfigurationForm SHALL highlight the selected tab with a distinct visual style
4. WHEN the form opens, THEN ConfigurationForm SHALL display the General tab by default
5. WHEN switching between tabs, THEN ConfigurationForm SHALL preserve unsaved changes in all tabs until the user saves or cancels

