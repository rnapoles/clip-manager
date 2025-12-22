# Implementation Plan

- [x] 1. Set up project structure and core data models

  - Create C# Windows Forms project targeting .NET Framework 4.0
  - Define ClipItem class with Id, ContentType, TextContent, BitmapContent, Timestamp properties
  - Define ClipContentType enum (Text, Bitmap)
  - Define Configuration class with MaxClipCount, IgnoreText, IgnoreBitmap, hotkey settings
  - Define HotkeyConfig class for hotkey configuration
  - Define ClipSet class for serialization
  - _Requirements: 1.1, 1.2, 4.1_

- [ ]* 1.1 Write property test for text formatting removal
  - **Property 3: Text formatting is removed**
  - **Validates: Requirements 1.3**

- [x] 2. Implement ClipHistory manager

  - Create ClipHistory class to manage collection of ClipItem objects
  - Implement AddClip method that enforces maximum clip count by removing oldest items
  - Implement GetClips method returning clips in reverse chronological order
  - Implement GetClip method to retrieve specific clip by index
  - Implement Clear method to remove all clips
  - Implement SearchClips method to filter clips by text content
  - _Requirements: 1.4, 6.2_

- [ ]* 2.1 Write property test for history size limit
  - **Property 4: History size never exceeds maximum**
  - **Validates: Requirements 1.4**

- [ ]* 2.2 Write property test for search filtering
  - **Property 12: Search filters text clips correctly**
  - **Validates: Requirements 6.2**

- [ ]* 2.3 Write property test for bitmap search inclusion
  - **Property 13: Bitmap clips always appear in search**
  - **Validates: Requirements 6.4**

- [x] 3. Implement ConfigurationManager for settings persistence

  - Create ConfigurationManager class with Load and Save methods
  - Implement XML or JSON serialization for Configuration object
  - Define default configuration values (MaxClipCount=25, default hotkeys)
  - Implement file I/O with error handling for missing or corrupted files
  - Store configuration in %APPDATA%\ClipManager\config.xml
  - _Requirements: 4.1, 4.5_

- [ ]* 3.1 Write property test for configuration round-trip
  - **Property 9: Configuration persistence round-trip**
  - **Validates: Requirements 4.5**

- [x] 4. Implement ClipSetManager for clip set persistence

  - Create ClipSetManager class with SaveClipSet and LoadClipSet methods
  - Implement serialization that preserves both text and bitmap content
  - Handle file I/O errors gracefully with user-friendly error messages
  - Implement GetDefaultClipSetPath method returning %APPDATA%\ClipManager\clipsets\
  - _Requirements: 5.1, 5.2, 5.4_

- [ ]* 4.1 Write property test for clip set round-trip
  - **Property 10: Clip set serialization round-trip**
  - **Validates: Requirements 5.1, 5.2, 5.4**

- [ ]* 4.2 Write property test for clip set replacement
  - **Property 11: Loaded clip set replaces history**
  - **Validates: Requirements 5.3**

- [x] 5. Implement ClipboardMonitor for clipboard change detection

  - Create ClipboardMonitor class using Win32 API SetClipboardViewer
  - Override WndProc to handle WM_DRAWCLIPBOARD and WM_CHANGECBCHAIN messages
  - Implement StartMonitoring and StopMonitoring methods
  - Implement GetClipboardContent method to extract text or bitmap from clipboard
  - Add logic to strip formatting from text (convert RTF/HTML to plain text)
  - Raise ClipboardChanged event with ClipItem when clipboard changes
  - _Requirements: 1.1, 1.2, 1.3_

- [ ]* 5.1 Write property test for text capture
  - **Property 1: Text capture adds to history**
  - **Validates: Requirements 1.1**

- [ ]* 5.2 Write property test for bitmap capture
  - **Property 2: Bitmap capture adds to history**
  - **Validates: Requirements 1.2**

- [x] 6. Implement ClipboardWriter for writing clips back to clipboard

  - Create ClipboardWriter class with WriteToClipboard method
  - Implement logic to set clipboard content based on ClipItem type
  - Add SuspendMonitoring and ResumeMonitoring to prevent capturing own writes
  - Handle clipboard access errors with retry logic
  - _Requirements: 2.3_

- [ ]* 6.1 Write property test for clip selection
  - **Property 7: Selecting clip places it on clipboard**
  - **Validates: Requirements 2.3, 6.3**

- [x] 7. Implement HotkeyManager for global hotkey registration

  - Create HotkeyManager class using Win32 API RegisterHotKey
  - Implement RegisterHotkey method with key, modifiers, and callback
  - Override WndProc to handle WM_HOTKEY messages
  - Implement UnregisterAll method for cleanup
  - Handle hotkey registration failures gracefully
  - Define default hotkeys (Ctrl+Shift+V for show clips, Ctrl+Shift+F for search, Ctrl+Shift+S for online search)
  - _Requirements: 3.1, 3.2, 3.3_

- [x] 8. Create main application form and system tray icon

  - Create MainForm as hidden Windows Form (not shown to user)
  - Add NotifyIcon component for system tray
  - Set tray icon image and tooltip text
  - Implement left-click handler to show recent clips menu
  - Implement right-click handler to show context menu with configuration options
  - Wire up ClipboardMonitor to capture clips based on configuration
  - Initialize ClipHistory and load configuration on startup
  - _Requirements: 2.1, 2.2, 7.3_

- [x] 9. Implement clip list display functionality

  - Create method to build dynamic context menu from ClipHistory
  - Display clip previews (first 50 characters for text, "[Image]" for bitmaps)
  - Add click handlers to each menu item to write clip to clipboard
  - Handle empty history case with "No clips available" message
  - Limit displayed clips to most recent 10-15 for usability
  - _Requirements: 2.1, 2.3, 2.4_

- [x] 10. Implement configuration UI dialog

  - Create ConfigurationForm with controls for MaxClipCount, IgnoreText, IgnoreBitmap
  - Add NumericUpDown for MaxClipCount (range 1-100)
  - Add CheckBox controls for IgnoreText and IgnoreBitmap options
  - Add hotkey configuration controls (optional - can use defaults)
  - Implement Save button to persist configuration via ConfigurationManager
  - Implement Cancel button to close without saving
  - Add validation for configuration values
  - _Requirements: 4.1, 4.2_

- [ ]* 10.1 Write property test for max clip count configuration
  - **Property 8: Max clip count change trims history**
  - **Validates: Requirements 4.2**

- [ ]* 10.2 Write property test for ignore text filter
  - **Property 5: Ignore text filter prevents capture**
  - **Validates: Requirements 1.5, 4.3**

- [ ]* 10.3 Write property test for ignore bitmap filter
  - **Property 6: Ignore bitmap filter prevents capture**
  - **Validates: Requirements 1.6, 4.4**

- [x] 11. Implement search functionality

  - Create SearchForm with TextBox for search input and ListBox for results
  - Implement real-time filtering using ClipHistory.SearchClips method
  - Display text clip previews and bitmap indicators in results
  - Add double-click handler to write selected clip to clipboard
  - Wire up search hotkey to show SearchForm
  - _Requirements: 6.1, 6.2, 6.3, 6.4_

- [x] 12. Implement online search functionality

  - Add method to get current clipboard content or selected clip
  - Construct search URL using default search engine (e.g., Google)
  - Use Process.Start to launch browser with search URL
  - Wire up online search hotkey
  - Handle cases where no clip is selected or clipboard is empty
  - _Requirements: 3.3_

- [x] 13. Implement clip set save/load UI

  - Add "Save Clip Set" menu item to context menu
  - Add "Load Clip Set" menu item to context menu
  - Use SaveFileDialog and OpenFileDialog for file selection
  - Call ClipSetManager methods to persist/restore clips
  - Display success/error messages to user
  - _Requirements: 5.1, 5.2, 5.3_

- [x] 14. Add application lifecycle management

  - Implement Application.Run with MainForm
  - Register clipboard monitor and hotkeys on startup
  - Unregister hotkeys and clipboard viewer on shutdown
  - Add "Exit" menu item to context menu
  - Ensure proper cleanup of resources
  - _Requirements: 7.3_

- [x] 15. Create build script for compilation

  - Create build.bat script that invokes C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe
  - Include all .cs files in compilation
  - Reference System.Windows.Forms.dll and System.Drawing.dll
  - Set output to ClipManager.exe
  - Add /target:winexe flag for Windows application
  - _Requirements: 7.1_

- [ ]* 16. Write unit tests for error handling scenarios
  - Test clipboard access retry logic
  - Test file I/O error handling in ConfigurationManager
  - Test file I/O error handling in ClipSetManager
  - Test hotkey registration failure handling
  - Test invalid clipboard data handling

- [x] 17. Autoload and autosave clipboard history

  - When app start autoload clipboard history from ./data/history.xml
  - When app end save clipboard history from ./data/history.xml
  - Save cliboard history every 10 changes

- [x] 18. Show last x items in Systray context menu

  - Add and option to configure the max last items to show in context menu
  - Show last x items in clipboard history in Systray context menu
  - When click the item copy the item value to clipboard

- [x] 19. Update search form






  - Update search form to allow reorder clipboard history
  - Add a Button to clear clipboard history
  - Allow edit text items in clipboard history
  - Allow remove items in clipboard history


- [ ] 20. Final checkpoint - Ensure all tests pass
  - Ensure all tests pass, ask the user if questions arise.
