# Implementation Plan

- [x] 1. Extend Configuration model with new properties

  - Add all new properties to Configuration class with default values
  - Add new enum types (DefaultMenuItem, PopupPosition, ScreenCorner)
  - Ensure backward compatibility with existing configuration files
  - _Requirements: 1.1, 2.1, 3.1, 4.1, 5.1, 6.1, 7.1, 8.1, 9.1, 10.1, 11.1, 12.1, 13.1, 14.1, 15.1, 16.1_

- [ ]* 1.1 Write property test for configuration round-trip
  - **Property 3: Configuration persistence round-trip**
  - **Validates: Requirements 1.4, 8.4, 18.4**

- [x] 2. Enhance ConfigurationManager with validation and migration

  - Implement ValidateConfiguration method with all range checks
  - Implement MigrateConfiguration for backward compatibility
  - Add validation for conflicting hotkeys
  - Add validation for all-filters-enabled warning
  - _Requirements: 1.2, 1.3, 5.5, 8.3, 18.1, 18.2, 18.3_

- [ ]* 2.1 Write property test for valid clipboard count range
  - **Property 1: Valid clipboard count range acceptance**
  - **Validates: Requirements 1.2**

- [ ]* 2.2 Write property test for invalid clipboard count rejection
  - **Property 2: Invalid clipboard count rejection**
  - **Validates: Requirements 1.3**

- [ ]* 2.3 Write property test for valid menu width range
  - **Property 24: Valid menu width range acceptance**
  - **Validates: Requirements 10.2**

- [ ]* 2.4 Write property test for invalid menu width rejection
  - **Property 25: Invalid menu width rejection**
  - **Validates: Requirements 10.3**

- [ ]* 2.5 Write property test for valid graphical dimensions
  - **Property 30: Valid graphical width range acceptance**
  - **Property 31: Valid graphical height range acceptance**
  - **Validates: Requirements 12.2, 12.3**

- [ ]* 2.6 Write property test for invalid graphical dimensions rejection
  - **Property 32: Invalid graphical dimensions rejection**
  - **Validates: Requirements 12.4**

- [ ]* 2.7 Write property test for hotkey conflict detection
  - **Property 20: Hotkey conflict detection**
  - **Validates: Requirements 8.3, 18.3**

- [ ]* 2.8 Write property test for invalid values prevent saving
  - **Property 47: Invalid values prevent saving**
  - **Validates: Requirements 18.1**

- [x] 3. Create StartupManager for Windows registry integration

  - Implement EnableStartup method to create registry entry
  - Implement DisableStartup method to remove registry entry
  - Implement IsStartupEnabled to check current state
  - Add error handling for registry access failures
  - _Requirements: 7.2, 7.3_

- [ ]* 3.1 Write property test for startup registry entry creation
  - **Property 17: Startup registry entry creation**
  - **Validates: Requirements 7.2**

- [ ]* 3.2 Write property test for startup registry entry removal
  - **Property 18: Startup registry entry removal**
  - **Validates: Requirements 7.3**

- [x] 4. Create IconManager for system tray icon resources

  - Embed multiple icon files as resources in the project
  - Implement GetAvailableIcons to return icon list
  - Implement GetIcon to retrieve specific icon by index
  - Implement GetIconCount for total icon count
  - _Requirements: 6.2, 6.3, 6.4, 6.5_

- [ ]* 4.1 Write property test for icon cycling
  - **Property 15: Icon cycling wraps around**
  - **Validates: Requirements 6.3**

- [ ]* 4.2 Write property test for icon selection persistence
  - **Property 16: Icon selection persistence**
  - **Validates: Requirements 6.4, 6.5**

- [x] 5. Create HotkeyInputControl for capturing hotkey input

  - Create custom control that inherits from TextBox
  - Implement OnKeyDown to capture key combinations
  - Implement FormatHotkeyDisplay to format as "CTRL + SHIFT + KEY"
  - Implement GetHotkeyConfig and SetHotkeyConfig methods
  - Prevent invalid key combinations (e.g., modifier-only)
  - _Requirements: 8.2_

- [ ]* 5.1 Write property test for hotkey format display
  - **Property 19: Hotkey format display**
  - **Validates: Requirements 8.2**

- [x] 6. Create CaretPositionDetector for caret position detection

  - Implement TryGetCaretPosition using Win32 GetGUIThreadInfo API
  - Implement IsCaretPositionAvailable to check if detection is possible
  - Convert window coordinates to screen coordinates using ClientToScreen
  - Handle cases where caret position is unavailable
  - _Requirements: 16.1, 16.2_

- [ ]* 6.1 Write property test for caret position detection
  - **Property 39: Popup at caret position**
  - **Validates: Requirements 16.1**

- [ ]* 6.2 Write property test for caret fallback
  - **Property 40: Caret fallback to configured position**
  - **Validates: Requirements 16.2**

- [x] 7. Redesign ConfigurationForm with tabbed interface

  - Create left-side ListBox styled as tab navigation
  - Create Panel controls for each tab (General, Hotkeys, Popup, Plugins)
  - Implement InitializeTabControl to set up tab navigation
  - Implement SwitchTab method to show/hide appropriate panels
  - Set up form dimensions (1024x600) and layout
  - _Requirements: 19.1, 19.2, 19.3, 19.4_

- [ ]* 7.1 Write property test for tab switching
  - **Property 49: Tab switching displays correct panel**
  - **Validates: Requirements 19.2**

- [ ]* 7.2 Write property test for selected tab highlight
  - **Property 50: Selected tab visual highlight**
  - **Validates: Requirements 19.3**

- [x] 8. Implement General tab UI controls

  - Add NumericUpDown for maximum clipboard count (4-1024)
  - Add CheckBox for "Save history across sessions"
  - Add CheckBox for "Purge bitmap entries between sessions"
  - Add CheckBox for "Multi-user support"
  - Add CheckBoxes for content type filters (text, bitmap, file list)
  - Add CheckBox for "Show icon in system tray"
  - Add icon preview PictureBox with prev/next buttons
  - Add CheckBox for "Run ClipX on Startup"
  - Wire up event handlers for control interactions
  - _Requirements: 1.1, 2.1, 3.1, 4.1, 5.1, 6.1, 6.2, 7.1_

- [x] 9. Implement Hotkeys tab UI controls

  - Add HotkeyInputControl for Primary Paste hotkey
  - Add HotkeyInputControl for Secondary Paste hotkey
  - Add HotkeyInputControl for Search History hotkey
  - Add HotkeyInputControl for Navigate hotkey
  - Add HotkeyInputControl for Google Search hotkey
  - Add CheckBoxes for "Auto quotes" and "Auto navigate"
  - Wire up event handlers for hotkey capture
  - _Requirements: 8.1, 9.1_

- [x] 10. Implement Popup tab UI controls


  - Add NumericUpDown for menu width in characters (5-200)
  - Add CheckBox for "Use graphical menu items for bitmap entries"
  - Add NumericUpDown controls for graphical width (32-1024) and height (16-128)
  - Add RadioButtons for default item selection (Last/Second-to-last)
  - Add CheckBox for "Add search item when triggered with hotkey"
  - Add CheckBox for "Use caret position when possible"
  - Add RadioButtons for popup position (Mouse/Screen corner)
  - Add RadioButtons for screen corner selection (Top-Left/Top-Right/Bottom-Left/Bottom-Right)
  - Wire up event handlers for conditional visibility
  - _Requirements: 10.1, 11.1, 11.2, 12.1, 13.1, 14.1, 15.1, 15.2, 15.5_

- [x] 11. Implement Plugins tab placeholder

  - Add placeholder label indicating plugins functionality
  - Set up panel structure for future plugin configuration
  - Hide plugin tab
  - _Requirements: 19.1_

- [x] 12. Implement button bar (OK, Cancel, Apply, Exit ClipX)

  - Add OK button that saves and closes form
  - Add Cancel button that discards changes and closes form
  - Add Apply button that saves without closing form
  - Add Exit ClipX button that saves and terminates application
  - Position buttons according to UI layout specifications
  - _Requirements: 17.1, 17.2, 17.3, 17.4, 17.5_

- [ ]* 12.1 Write property test for OK button behavior
  - **Property 43: OK button saves and closes**
  - **Validates: Requirements 17.2**

- [ ]* 12.2 Write property test for Cancel button behavior
  - **Property 44: Cancel button discards and closes**
  - **Validates: Requirements 17.3**

- [ ]* 12.3 Write property test for Apply button behavior
  - **Property 45: Apply button saves without closing**
  - **Validates: Requirements 17.4**

- [ ]* 12.4 Write property test for Exit ClipX behavior
  - **Property 46: Exit ClipX saves and terminates**
  - **Validates: Requirements 17.5**

- [x] 13. Implement LoadConfigurationToUI method

  - Load all configuration values into General tab controls
  - Load all hotkey configurations into Hotkeys tab controls
  - Load all popup settings into Popup tab controls
  - Handle null or missing configuration properties gracefully
  - _Requirements: All tabs_

- [x] 14. Implement SaveUIToConfiguration method

  - Extract values from General tab controls into Configuration object
  - Extract hotkey values from Hotkeys tab controls
  - Extract popup settings from Popup tab controls
  - Validate all values before creating Configuration object
  - _Requirements: All tabs_

- [ ]* 14.1 Write property test for unsaved changes preservation
  - **Property 51: Unsaved changes preserved across tabs**
  - **Validates: Requirements 19.5**

- [x] 15. Implement real-time validation feedback

  - Add validation on NumericUpDown value changes
  - Display inline error messages for invalid values
  - Highlight invalid controls with error styling
  - Implement ValidateAllSettings method for pre-save validation
  - _Requirements: 1.3, 10.3, 12.4, 18.1_

- [x] 16. Integrate ConfigurationManager enhancements

  - Update ConfigurationManager.Save to call validation
  - Update ConfigurationManager.Load to handle migration
  - Add error handling for file system errors
  - Display error dialogs for save/load failures
  - _Requirements: 1.4, 18.4, 18.5_

- [ ]* 16.1 Write property test for file system error handling
  - **Property 48: File system error handling**
  - **Validates: Requirements 18.5**

- [x] 17. Implement history management features

  - Update ClipHistory to support SetMaxClipCount with trimming
  - Implement history persistence based on SaveHistoryAcrossSessions setting
  - Implement bitmap purging based on PurgeBitmapsBetweenSessions setting
  - Implement multi-user storage path logic
  - _Requirements: 1.5, 2.2, 2.3, 2.4, 3.2, 3.3, 3.4, 4.2, 4.3, 4.4_

- [ ]* 17.1 Write property test for history trimming
  - **Property 4: History trimming on size reduction**
  - **Validates: Requirements 1.5**

- [ ]* 17.2 Write property test for history persistence
  - **Property 5: History persistence round-trip**
  - **Validates: Requirements 2.2, 2.4**

- [ ]* 17.3 Write property test for history clearing
  - **Property 6: History clearing on exit**
  - **Validates: Requirements 2.3**

- [ ]* 17.4 Write property test for bitmap purging
  - **Property 7: Bitmap purging preserves text**
  - **Validates: Requirements 3.2, 3.3**

- [ ]* 17.5 Write property test for full content preservation
  - **Property 8: Full content preservation without purging**
  - **Validates: Requirements 3.4**

- [ ]* 17.6 Write property test for multi-user storage
  - **Property 9: Multi-user storage location**
  - **Property 10: Shared storage location**
  - **Validates: Requirements 4.2, 4.3**

- [ ]* 17.7 Write property test for data migration
  - **Property 11: Data migration on multi-user toggle**
  - **Validates: Requirements 4.4**

- [x] 18. Implement clipboard content filtering

  - Update ClipboardMonitor to check IgnoreText setting
  - Update ClipboardMonitor to check IgnoreBitmap setting
  - Update ClipboardMonitor to check IgnoreFileList setting
  - Ensure filters are applied before adding to history
  - _Requirements: 5.2, 5.3, 5.4_

- [ ]* 18.1 Write property test for text filter
  - **Property 12: Text filter prevents capture**
  - **Validates: Requirements 5.2**

- [ ]* 18.2 Write property test for bitmap filter
  - **Property 13: Bitmap filter prevents capture**
  - **Validates: Requirements 5.3**

- [ ]* 18.3 Write property test for file list filter
  - **Property 14: File list filter prevents capture**
  - **Validates: Requirements 5.4**

- [x] 19. Implement hotkey registration with new hotkeys

  - Register PrimaryPasteHotkey with HotkeyManager
  - Register SecondaryPasteHotkey with HotkeyManager
  - Register NavigateHotkey with HotkeyManager
  - Register GoogleSearchHotkey with HotkeyManager
  - Implement Google Search functionality with auto quotes and auto navigate
  - _Requirements: 8.5, 9.2, 9.3, 9.4_

- [ ]* 19.1 Write property test for hotkey registration
  - **Property 21: Hotkey registration on startup**
  - **Validates: Requirements 8.5**

- [ ]* 19.2 Write property test for auto quotes
  - **Property 22: Auto quotes wraps search text**
  - **Validates: Requirements 9.2**

- [ ]* 19.3 Write property test for search URL on clipboard
  - **Property 23: Search URL on clipboard without auto navigate**
  - **Validates: Requirements 9.4**

- [x] 20. Implement popup menu enhancements

  - Implement text truncation with ellipsis based on MenuWidthChars
  - Implement graphical menu items for bitmaps when enabled
  - Implement text placeholder display for bitmaps when disabled
  - Implement bitmap scaling with aspect ratio preservation
  - _Requirements: 10.4, 10.5, 11.3, 11.4, 11.5, 12.5_

- [ ]* 20.1 Write property test for text truncation
  - **Property 26: Text truncation with ellipsis**
  - **Validates: Requirements 10.4, 10.5**

- [ ]* 20.2 Write property test for bitmap rendering modes
  - **Property 27: Bitmap rendering as images**
  - **Property 28: Bitmap rendering as text placeholders**
  - **Validates: Requirements 11.3, 11.4**

- [ ]* 20.3 Write property test for bitmap scaling
  - **Property 29: Bitmap scaling with aspect ratio**
  - **Validates: Requirements 11.5, 12.5**

- [x] 21. Implement default item selection logic

  - Implement logic to select last clipboard item when configured
  - Implement logic to select second-to-last clipboard item when configured
  - Handle edge case when history has fewer than two items
  - _Requirements: 13.2, 13.3, 13.4_

- [ ]* 21.1 Write property test for last clipboard selection
  - **Property 33: Last clipboard default selection**
  - **Validates: Requirements 13.2**

- [ ]* 21.2 Write property test for second-to-last selection
  - **Property 34: Second-to-last clipboard default selection**
  - **Validates: Requirements 13.3**

- [x] 22. Implement search item integration with popup

  - Add search input field to popup when AddSearchItemWithHotkey is enabled
  - Open separate search window when AddSearchItemWithHotkey is disabled
  - Automatically focus search input field when displayed in popup
  - _Requirements: 14.2, 14.3, 14.4_

- [ ]* 22.1 Write property test for search field in popup
  - **Property 35: Search field in popup with hotkey**
  - **Validates: Requirements 14.2, 14.4**

- [ ]* 22.2 Write property test for separate search window
  - **Property 36: Separate search window without hotkey option**
  - **Validates: Requirements 14.3**

- [x] 23. Implement popup positioning logic

  - Implement mouse position popup placement
  - Implement screen corner popup placement for all four corners
  - Implement caret position detection and popup placement
  - Implement fallback logic when caret position unavailable
  - Implement screen bounds checking and adjustment
  - _Requirements: 15.3, 15.4, 16.1, 16.2, 16.3, 16.4_

- [ ]* 23.1 Write property test for mouse position popup
  - **Property 37: Popup at mouse position**
  - **Validates: Requirements 15.3**

- [ ]* 23.2 Write property test for screen corner popup
  - **Property 38: Popup at screen corner**
  - **Validates: Requirements 15.4**

- [ ]* 23.3 Write property test for caret position ignored when disabled
  - **Property 41: Caret position ignored when disabled**
  - **Validates: Requirements 16.3**

- [ ]* 23.4 Write property test for menu position adjustment
  - **Property 42: Menu position adjustment for screen bounds**
  - **Validates: Requirements 16.4**

- [x] 24. Update MainForm to use enhanced ConfigurationForm

  - Update configuration menu item to open new ConfigurationForm
  - Pass ConfigurationManager and ClipHistory to ConfigurationForm
  - Handle DialogResult from ConfigurationForm
  - Refresh UI elements based on new configuration settings
  - _Requirements: All_

- [x] 25. Create build script for compilation

  - Create batch file to compile with C# compiler at C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe
  - Include all source files and resources
  - Set target to .NET Framework 4.0
  - Generate ClipManager.exe output
  - Don't create or use dlls, use .cs files
  - _Requirements: Deployment_

- [x] 26. Create solution file .sln

  - Include all source files and resources
  - Set target to .NET Framework 4.0
  - Generate ClipManager.exe output

- [ ] 27. Checkpoint - Ensure all tests pass
  - Ensure all tests pass, ask the user if questions arise.
