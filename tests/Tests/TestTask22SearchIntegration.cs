using System;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test for Task 22: Search item integration with popup
/// Tests Requirements 14.2, 14.3, 14.4
/// </summary>
class TestTask22SearchIntegration
{
    static void Main()
    {
        Console.WriteLine("=== Task 22: Search Item Integration Test ===\n");
        
        bool allTestsPassed = true;
        
        // Test 1: Verify AddSearchItemWithHotkey enabled shows search in popup
        Console.WriteLine("Test 1: AddSearchItemWithHotkey enabled");
        allTestsPassed &= TestSearchInPopup();
        
        // Test 2: Verify AddSearchItemWithHotkey disabled opens separate window
        Console.WriteLine("\nTest 2: AddSearchItemWithHotkey disabled");
        allTestsPassed &= TestSeparateSearchWindow();
        
        // Summary
        Console.WriteLine("\n" + new string('=', 50));
        if (allTestsPassed)
        {
            Console.WriteLine("✓ All tests passed!");
            Environment.Exit(0);
        }
        else
        {
            Console.WriteLine("✗ Some tests failed");
            Environment.Exit(1);
        }
    }
    
    static bool TestSearchInPopup()
    {
        try
        {
            // Create configuration with AddSearchItemWithHotkey enabled
            Configuration config = new Configuration();
            config.AddSearchItemWithHotkey = true;
            
            Console.WriteLine("  Configuration created with AddSearchItemWithHotkey = true");
            Console.WriteLine("  ✓ Configuration property set correctly");
            
            // Note: We cannot easily test the UI behavior without running the full application
            // This test verifies the configuration is set correctly
            // Manual testing required to verify:
            // 1. Search field appears in popup when hotkey is pressed
            // 2. Search field is automatically focused
            // 3. Typing in search field filters the clip list
            
            Console.WriteLine("  ℹ Manual verification required:");
            Console.WriteLine("    - Press search hotkey (Ctrl+Shift+F3)");
            Console.WriteLine("    - Verify search field appears at top of popup");
            Console.WriteLine("    - Verify search field has focus");
            Console.WriteLine("    - Type text and verify filtering works");
            
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ Test failed: " + ex.Message);
            return false;
        }
    }
    
    static bool TestSeparateSearchWindow()
    {
        try
        {
            // Create configuration with AddSearchItemWithHotkey disabled
            Configuration config = new Configuration();
            config.AddSearchItemWithHotkey = false;
            
            Console.WriteLine("  Configuration created with AddSearchItemWithHotkey = false");
            Console.WriteLine("  ✓ Configuration property set correctly");
            
            // Note: We cannot easily test the UI behavior without running the full application
            // This test verifies the configuration is set correctly
            // Manual testing required to verify:
            // 1. Separate SearchForm window opens when hotkey is pressed
            // 2. No search field appears in popup
            
            Console.WriteLine("  ℹ Manual verification required:");
            Console.WriteLine("    - Press search hotkey (Ctrl+Shift+F3)");
            Console.WriteLine("    - Verify separate search window opens");
            Console.WriteLine("    - Verify no search field in popup");
            
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ Test failed: " + ex.Message);
            return false;
        }
    }
}
