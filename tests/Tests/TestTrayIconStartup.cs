using System;
using System.IO;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test to verify that the tray icon is initialized with the configured icon index on startup
/// </summary>
class TestTrayIconStartup
{
    static void Main()
    {
        Console.WriteLine("=== Testing Tray Icon Startup ===\n");
        
        bool allTestsPassed = true;
        
        // Test 1: Verify tray icon uses configured icon index on startup
        Console.WriteLine("Test 1: Tray icon initialization with configured icon");
        try
        {
            // Create a test configuration with a specific icon index
            Configuration testConfig = new Configuration();
            testConfig.SelectedTrayIconIndex = 5; // Use icon 5
            
            // Set unique hotkeys to avoid validation errors
            testConfig.ShowClipsHotkey = new HotkeyConfig(Keys.V, KeyModifiers.Control | KeyModifiers.Shift);
            testConfig.PrimaryPasteHotkey = new HotkeyConfig(Keys.Insert, KeyModifiers.Control | KeyModifiers.Shift);
            testConfig.SecondaryPasteHotkey = new HotkeyConfig(Keys.V, KeyModifiers.Control | KeyModifiers.Alt);
            testConfig.SearchHotkey = new HotkeyConfig(Keys.F3, KeyModifiers.Control | KeyModifiers.Shift);
            testConfig.NavigateHotkey = new HotkeyConfig(Keys.N, KeyModifiers.Control | KeyModifiers.Shift);
            testConfig.GoogleSearchHotkey = new HotkeyConfig(Keys.G, KeyModifiers.Control | KeyModifiers.Shift);
            testConfig.OnlineSearchHotkey = new HotkeyConfig(Keys.O, KeyModifiers.Control | KeyModifiers.Shift);
            
            // Save the configuration to disk
            ConfigurationManager configManager = new ConfigurationManager();
            bool saved = configManager.Save(testConfig);
            
            if (!saved)
            {
                Console.WriteLine("  ✗ FAIL: Could not save test configuration");
                allTestsPassed = false;
            }
            else
            {
                Console.WriteLine("  ✓ Saved test configuration with icon index 5");
                
                // Create MainForm which should load the configuration
                // Note: We can't easily test the actual icon without running the full app,
                // but we can verify the configuration is loaded correctly
                
                // Load the configuration back
                string errorMessage;
                Configuration loadedConfig = configManager.Load(out errorMessage);
                
                if (loadedConfig.SelectedTrayIconIndex == 5)
                {
                    Console.WriteLine("  ✓ PASS: Configuration loaded with correct icon index");
                }
                else
                {
                    Console.WriteLine("  ✗ FAIL: Icon index is " + loadedConfig.SelectedTrayIconIndex + ", expected 5");
                    allTestsPassed = false;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ FAIL: " + ex.Message);
            allTestsPassed = false;
        }
        
        Console.WriteLine();
        
        // Test 2: Verify IconManager can provide the configured icon
        Console.WriteLine("Test 2: IconManager provides configured icon");
        try
        {
            int iconIndex = 5;
            System.Drawing.Icon icon = IconManager.GetIcon(iconIndex);
            
            if (icon != null)
            {
                Console.WriteLine("  ✓ PASS: IconManager returned icon for index " + iconIndex);
            }
            else
            {
                Console.WriteLine("  ✗ FAIL: IconManager returned null for index " + iconIndex);
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ FAIL: " + ex.Message);
            allTestsPassed = false;
        }
        
        Console.WriteLine();
        
        // Test 3: Verify default icon index (0) works
        Console.WriteLine("Test 3: Default icon index");
        try
        {
            Configuration defaultConfig = new Configuration();
            
            if (defaultConfig.SelectedTrayIconIndex == 0)
            {
                Console.WriteLine("  ✓ Default icon index is 0");
                
                System.Drawing.Icon icon = IconManager.GetIcon(0);
                if (icon != null)
                {
                    Console.WriteLine("  ✓ PASS: IconManager can provide default icon");
                }
                else
                {
                    Console.WriteLine("  ✗ FAIL: IconManager returned null for default icon");
                    allTestsPassed = false;
                }
            }
            else
            {
                Console.WriteLine("  ✗ FAIL: Default icon index is " + defaultConfig.SelectedTrayIconIndex + ", expected 0");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ FAIL: " + ex.Message);
            allTestsPassed = false;
        }
        
        Console.WriteLine();
        Console.WriteLine("=== Test Summary ===");
        if (allTestsPassed)
        {
            Console.WriteLine("All tests PASSED!");
            Console.WriteLine("\nNote: This test verifies the configuration and IconManager.");
            Console.WriteLine("To fully test the tray icon display, run the actual application");
            Console.WriteLine("and verify the system tray shows the configured icon color.");
        }
        else
        {
            Console.WriteLine("Some tests FAILED!");
        }
    }
}
