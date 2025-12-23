using System;
using System.Linq;
using ClipManager;
using ClipManager.Models;
using System.Windows.Forms;

/// <summary>
/// Test for ConfigurationManager validation and migration functionality
/// </summary>
class TestConfigurationManagerValidation
{
    static void Main()
    {
        Console.WriteLine("Testing ConfigurationManager Validation and Migration");
        Console.WriteLine("=====================================================\n");

        var manager = new ConfigurationManager();
        int passedTests = 0;
        int totalTests = 0;

        // Test 1: Valid configuration should pass validation
        totalTests++;
        Console.WriteLine("Test 1: Valid configuration should pass validation");
        var validConfig = new Configuration();
        // Fix the default hotkey conflict in Configuration
        validConfig.SecondaryPasteHotkey = new HotkeyConfig(Keys.C, KeyModifiers.Control | KeyModifiers.Shift);
        var errors = manager.ValidateConfiguration(validConfig);
        if (errors.Count == 0)
        {
            Console.WriteLine("  PASS: Valid configuration accepted\n");
            passedTests++;
        }
        else
        {
            Console.WriteLine("  FAIL: Valid configuration rejected with errors:");
            foreach (var error in errors)
            {
                Console.WriteLine("    - " + error);
            }
            Console.WriteLine();
        }

        // Test 2: Invalid MaxClipCount (too low) should fail validation
        totalTests++;
        Console.WriteLine("Test 2: Invalid MaxClipCount (too low) should fail validation");
        var invalidConfig1 = new Configuration();
        invalidConfig1.MaxClipCount = 2;
        errors = manager.ValidateConfiguration(invalidConfig1);
        if (errors.Any(e => e.Contains("clipboard count")))
        {
            Console.WriteLine("  PASS: Invalid MaxClipCount rejected\n");
            passedTests++;
        }
        else
        {
            Console.WriteLine("  FAIL: Invalid MaxClipCount not detected\n");
        }

        // Test 3: Invalid MaxClipCount (too high) should fail validation
        totalTests++;
        Console.WriteLine("Test 3: Invalid MaxClipCount (too high) should fail validation");
        var invalidConfig2 = new Configuration();
        invalidConfig2.MaxClipCount = 2000;
        errors = manager.ValidateConfiguration(invalidConfig2);
        if (errors.Any(e => e.Contains("clipboard count")))
        {
            Console.WriteLine("  PASS: Invalid MaxClipCount rejected\n");
            passedTests++;
        }
        else
        {
            Console.WriteLine("  FAIL: Invalid MaxClipCount not detected\n");
        }

        // Test 4: Invalid MenuWidthChars should fail validation
        totalTests++;
        Console.WriteLine("Test 4: Invalid MenuWidthChars should fail validation");
        var invalidConfig3 = new Configuration();
        invalidConfig3.MenuWidthChars = 300;
        errors = manager.ValidateConfiguration(invalidConfig3);
        if (errors.Any(e => e.Contains("Menu width")))
        {
            Console.WriteLine("  PASS: Invalid MenuWidthChars rejected\n");
            passedTests++;
        }
        else
        {
            Console.WriteLine("  FAIL: Invalid MenuWidthChars not detected\n");
        }

        // Test 5: Invalid GraphicalItemWidth should fail validation
        totalTests++;
        Console.WriteLine("Test 5: Invalid GraphicalItemWidth should fail validation");
        var invalidConfig4 = new Configuration();
        invalidConfig4.GraphicalItemWidth = 20;
        errors = manager.ValidateConfiguration(invalidConfig4);
        if (errors.Any(e => e.Contains("Graphical item width")))
        {
            Console.WriteLine("  PASS: Invalid GraphicalItemWidth rejected\n");
            passedTests++;
        }
        else
        {
            Console.WriteLine("  FAIL: Invalid GraphicalItemWidth not detected\n");
        }

        // Test 6: Invalid GraphicalItemHeight should fail validation
        totalTests++;
        Console.WriteLine("Test 6: Invalid GraphicalItemHeight should fail validation");
        var invalidConfig5 = new Configuration();
        invalidConfig5.GraphicalItemHeight = 200;
        errors = manager.ValidateConfiguration(invalidConfig5);
        if (errors.Any(e => e.Contains("Graphical item height")))
        {
            Console.WriteLine("  PASS: Invalid GraphicalItemHeight rejected\n");
            passedTests++;
        }
        else
        {
            Console.WriteLine("  FAIL: Invalid GraphicalItemHeight not detected\n");
        }

        // Test 7: All filters enabled should generate warning
        totalTests++;
        Console.WriteLine("Test 7: All filters enabled should generate warning");
        var invalidConfig6 = new Configuration();
        invalidConfig6.IgnoreText = true;
        invalidConfig6.IgnoreBitmap = true;
        invalidConfig6.IgnoreFileList = true;
        errors = manager.ValidateConfiguration(invalidConfig6);
        if (errors.Any(e => e.Contains("All content type filters")))
        {
            Console.WriteLine("  PASS: All-filters-enabled warning generated\n");
            passedTests++;
        }
        else
        {
            Console.WriteLine("  FAIL: All-filters-enabled warning not detected\n");
        }

        // Test 8: Conflicting hotkeys should be detected
        totalTests++;
        Console.WriteLine("Test 8: Conflicting hotkeys should be detected");
        var invalidConfig7 = new Configuration();
        invalidConfig7.PrimaryPasteHotkey = new HotkeyConfig(Keys.V, KeyModifiers.Control | KeyModifiers.Shift);
        invalidConfig7.SecondaryPasteHotkey = new HotkeyConfig(Keys.V, KeyModifiers.Control | KeyModifiers.Shift);
        errors = manager.ValidateConfiguration(invalidConfig7);
        if (errors.Any(e => e.Contains("Conflicting hotkeys")))
        {
            Console.WriteLine("  PASS: Hotkey conflict detected\n");
            passedTests++;
        }
        else
        {
            Console.WriteLine("  FAIL: Hotkey conflict not detected\n");
        }

        // Test 9: Migration should add default values for missing properties
        totalTests++;
        Console.WriteLine("Test 9: Migration should add default values for missing properties");
        var oldConfig = new Configuration();
        oldConfig.MenuWidthChars = 0; // Simulate missing property
        oldConfig.GraphicalItemWidth = 0; // Simulate missing property
        var migratedConfig = manager.MigrateConfiguration(oldConfig);
        if (migratedConfig.MenuWidthChars == 45 && migratedConfig.GraphicalItemWidth == 512)
        {
            Console.WriteLine("  PASS: Missing properties migrated with defaults\n");
            passedTests++;
        }
        else
        {
            Console.WriteLine("  FAIL: Migration did not set default values correctly\n");
            Console.WriteLine("    MenuWidthChars: " + migratedConfig.MenuWidthChars + " (expected 45)");
            Console.WriteLine("    GraphicalItemWidth: " + migratedConfig.GraphicalItemWidth + " (expected 512)");
        }

        // Test 10: Save should fail for invalid configuration
        totalTests++;
        Console.WriteLine("Test 10: Save should fail for invalid configuration");
        var invalidConfigForSave = new Configuration();
        invalidConfigForSave.MaxClipCount = 5000;
        bool saveResult = manager.Save(invalidConfigForSave);
        if (!saveResult)
        {
            Console.WriteLine("  PASS: Save rejected invalid configuration\n");
            passedTests++;
        }
        else
        {
            Console.WriteLine("  FAIL: Save accepted invalid configuration\n");
        }

        // Summary
        Console.WriteLine("=====================================================");
        Console.WriteLine("Test Results: " + passedTests + "/" + totalTests + " passed");
        
        if (passedTests == totalTests)
        {
            Console.WriteLine("All tests PASSED!");
            Environment.Exit(0);
        }
        else
        {
            Console.WriteLine("Some tests FAILED!");
            Environment.Exit(1);
        }
    }
}
