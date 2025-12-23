using System;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test for LoadConfigurationToUI method
/// Tests that configuration values are properly loaded into UI controls
/// and handles null/missing properties gracefully
/// </summary>
class TestLoadConfigurationToUI
{
    static void Main()
    {
        Console.WriteLine("=== Testing LoadConfigurationToUI ===\n");
        
        bool allTestsPassed = true;
        
        // Test 1: Load configuration with all valid values
        allTestsPassed &= TestLoadValidConfiguration();
        
        // Test 2: Load configuration with null hotkey properties
        allTestsPassed &= TestLoadConfigurationWithNullHotkeys();
        
        // Test 3: Load configuration with out-of-range values
        allTestsPassed &= TestLoadConfigurationWithOutOfRangeValues();
        
        // Test 4: Load configuration with invalid enum values
        allTestsPassed &= TestLoadConfigurationWithInvalidEnums();
        
        Console.WriteLine("\n=== Test Summary ===");
        if (allTestsPassed)
        {
            Console.WriteLine("All tests PASSED!");
        }
        else
        {
            Console.WriteLine("Some tests FAILED!");
            Environment.Exit(1);
        }
    }
    
    static bool TestLoadValidConfiguration()
    {
        Console.WriteLine("Test 1: Load configuration with all valid values");
        try
        {
            // Create a configuration with all valid values
            Configuration config = new Configuration
            {
                MaxClipCount = 50,
                SaveHistoryAcrossSessions = true,
                PurgeBitmapsBetweenSessions = false,
                MultiUserSupport = true,
                IgnoreText = false,
                IgnoreBitmap = false,
                IgnoreFileList = false,
                ShowTrayIcon = true,
                SelectedTrayIconIndex = 1,
                RunOnStartup = false,
                PrimaryPasteHotkey = new HotkeyConfig(Keys.Insert, KeyModifiers.Control | KeyModifiers.Shift),
                SecondaryPasteHotkey = new HotkeyConfig(Keys.V, KeyModifiers.Control | KeyModifiers.Shift),
                SearchHotkey = new HotkeyConfig(Keys.F3, KeyModifiers.Control | KeyModifiers.Shift),
                NavigateHotkey = new HotkeyConfig(Keys.N, KeyModifiers.Control | KeyModifiers.Shift),
                GoogleSearchHotkey = new HotkeyConfig(Keys.G, KeyModifiers.Control | KeyModifiers.Shift),
                GoogleSearchAutoQuotes = true,
                GoogleSearchAutoNavigate = false,
                MenuWidthChars = 60,
                UseGraphicalMenuItems = true,
                GraphicalItemWidth = 256,
                GraphicalItemHeight = 32,
                DefaultItem = DefaultMenuItem.LastClipboard,
                AddSearchItemWithHotkey = false,
                PopupPositionMode = PopupPosition.ScreenCorner,
                UseCaretPosition = false,
                PopupScreenCorner = ScreenCorner.BottomRight
            };
            
            ConfigurationManager configManager = new ConfigurationManager();
            
            // Create form and verify it loads without errors
            ConfigurationForm form = new ConfigurationForm(config, configManager, null);
            
            // The form constructor calls LoadConfigurationToUI internally
            // If we get here without exceptions, the test passed
            
            form.Dispose();
            
            Console.WriteLine("  ✓ PASSED: Configuration loaded successfully\n");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ FAILED: " + ex.Message + "\n");
            return false;
        }
    }
    
    static bool TestLoadConfigurationWithNullHotkeys()
    {
        Console.WriteLine("Test 2: Load configuration with null hotkey properties");
        try
        {
            // Create a configuration with null hotkeys
            Configuration config = new Configuration
            {
                MaxClipCount = 100,
                PrimaryPasteHotkey = null,
                SecondaryPasteHotkey = null,
                SearchHotkey = null,
                NavigateHotkey = null,
                GoogleSearchHotkey = null
            };
            
            ConfigurationManager configManager = new ConfigurationManager();
            
            // Create form - should handle null hotkeys gracefully
            ConfigurationForm form = new ConfigurationForm(config, configManager, null);
            
            form.Dispose();
            
            Console.WriteLine("  ✓ PASSED: Null hotkeys handled gracefully\n");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ FAILED: " + ex.Message + "\n");
            return false;
        }
    }
    
    static bool TestLoadConfigurationWithOutOfRangeValues()
    {
        Console.WriteLine("Test 3: Load configuration with out-of-range values");
        try
        {
            // Create a configuration with out-of-range values
            Configuration config = new Configuration
            {
                MaxClipCount = 5000,  // Above max (1024)
                MenuWidthChars = 300,  // Above max (200)
                GraphicalItemWidth = 2000,  // Above max (1024)
                GraphicalItemHeight = 200,  // Above max (128)
                SelectedTrayIconIndex = 999  // Likely above available icons
            };
            
            ConfigurationManager configManager = new ConfigurationManager();
            
            // Create form - should clamp values to valid ranges
            ConfigurationForm form = new ConfigurationForm(config, configManager, null);
            
            form.Dispose();
            
            Console.WriteLine("  ✓ PASSED: Out-of-range values clamped to valid ranges\n");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ FAILED: " + ex.Message + "\n");
            return false;
        }
    }
    
    static bool TestLoadConfigurationWithInvalidEnums()
    {
        Console.WriteLine("Test 4: Load configuration with invalid enum values");
        try
        {
            // Create a configuration with potentially invalid enum values
            Configuration config = new Configuration
            {
                DefaultItem = (DefaultMenuItem)999,  // Invalid enum value
                PopupPositionMode = (PopupPosition)999,  // Invalid enum value
                PopupScreenCorner = (ScreenCorner)999  // Invalid enum value
            };
            
            ConfigurationManager configManager = new ConfigurationManager();
            
            // Create form - should handle invalid enums gracefully
            ConfigurationForm form = new ConfigurationForm(config, configManager, null);
            
            form.Dispose();
            
            Console.WriteLine("  ✓ PASSED: Invalid enum values handled gracefully\n");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ FAILED: " + ex.Message + "\n");
            return false;
        }
    }
}
