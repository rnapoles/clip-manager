using System;
using System.Collections.Generic;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test for Task 18: Show last x items in Systray context menu
/// Tests:
/// 1. Configuration has MaxTrayMenuItems property
/// 2. Configuration saves and loads MaxTrayMenuItems correctly
/// 3. Default value is 15
/// </summary>
class TestTask18
{
    static void Main()
    {
        Console.WriteLine("=== Task 18 Test: Show last x items in Systray context menu ===\n");

        bool allTestsPassed = true;

        // Test 1: Configuration has MaxTrayMenuItems property
        Console.WriteLine("Test 1: Configuration has MaxTrayMenuItems property");
        try
        {
            Configuration config = new Configuration();
            int maxItems = config.MaxTrayMenuItems;
            Console.WriteLine("  PASS: MaxTrayMenuItems property exists with value: " + maxItems);
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: " + ex.Message);
            allTestsPassed = false;
        }

        // Test 2: Default value is 15
        Console.WriteLine("\nTest 2: Default MaxTrayMenuItems value is 15");
        try
        {
            Configuration config = new Configuration();
            if (config.MaxTrayMenuItems == 15)
            {
                Console.WriteLine("  PASS: Default value is 15");
            }
            else
            {
                Console.WriteLine("  FAIL: Expected 15, got " + config.MaxTrayMenuItems);
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: " + ex.Message);
            allTestsPassed = false;
        }

        // Test 3: Configuration saves and loads MaxTrayMenuItems correctly
        Console.WriteLine("\nTest 3: Configuration saves and loads MaxTrayMenuItems correctly");
        try
        {
            ConfigurationManager configManager = new ConfigurationManager();
            
            // Create a configuration with custom MaxTrayMenuItems
            Configuration config = new Configuration();
            config.MaxTrayMenuItems = 25;
            config.MaxClipCount = 30;
            
            // Save the configuration
            bool saved = configManager.Save(config);
            if (!saved)
            {
                Console.WriteLine("  FAIL: Failed to save configuration");
                allTestsPassed = false;
            }
            else
            {
                // Load the configuration
                Configuration loadedConfig = configManager.Load();
                
                if (loadedConfig.MaxTrayMenuItems == 25)
                {
                    Console.WriteLine("  PASS: MaxTrayMenuItems saved and loaded correctly (25)");
                }
                else
                {
                    Console.WriteLine("  FAIL: Expected 25, got " + loadedConfig.MaxTrayMenuItems);
                    allTestsPassed = false;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: " + ex.Message);
            allTestsPassed = false;
        }

        // Test 4: MaxTrayMenuItems can be set to different values
        Console.WriteLine("\nTest 4: MaxTrayMenuItems can be set to different values");
        try
        {
            Configuration config = new Configuration();
            config.MaxTrayMenuItems = 10;
            
            if (config.MaxTrayMenuItems == 10)
            {
                Console.WriteLine("  PASS: MaxTrayMenuItems can be set to 10");
            }
            else
            {
                Console.WriteLine("  FAIL: Expected 10, got " + config.MaxTrayMenuItems);
                allTestsPassed = false;
            }
            
            config.MaxTrayMenuItems = 50;
            if (config.MaxTrayMenuItems == 50)
            {
                Console.WriteLine("  PASS: MaxTrayMenuItems can be set to 50");
            }
            else
            {
                Console.WriteLine("  FAIL: Expected 50, got " + config.MaxTrayMenuItems);
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: " + ex.Message);
            allTestsPassed = false;
        }

        // Summary
        Console.WriteLine("\n=== Test Summary ===");
        if (allTestsPassed)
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
