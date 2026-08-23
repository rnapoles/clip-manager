using System;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test to verify that SelectedTrayIconIndex is properly restored in ConfigurationForm
/// </summary>
class TestIconRestore
{
    static void Main()
    {
        Console.WriteLine("=== Testing Icon Index Restoration ===\n");
        
        bool allTestsPassed = true;
        
        // Test 1: Verify icon index is restored correctly
        Console.WriteLine("Test 1: Icon index restoration");
        try
        {
            Configuration testConfig = new Configuration();
            testConfig.SelectedTrayIconIndex = 3; // Set to icon 3
            
            ConfigurationManager configManager = new ConfigurationManager();
            ConfigurationForm form = new ConfigurationForm(testConfig, configManager, null);
            
            // Access the private currentIconIndex field using reflection
            var field = typeof(ConfigurationForm).GetField("currentIconIndex", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (field != null)
            {
                int currentIconIndex = (int)field.GetValue(form);
                
                if (currentIconIndex == 3)
                {
                    Console.WriteLine("  ✓ PASS: Icon index correctly restored to 3");
                }
                else
                {
                    Console.WriteLine("  ✗ FAIL: Icon index is " + currentIconIndex + ", expected 3");
                    allTestsPassed = false;
                }
            }
            else
            {
                Console.WriteLine("  ✗ FAIL: Could not access currentIconIndex field");
                allTestsPassed = false;
            }
            
            form.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ FAIL: " + ex.Message);
            allTestsPassed = false;
        }
        
        Console.WriteLine();
        
        // Test 2: Verify out-of-range icon index is clamped
        Console.WriteLine("Test 2: Out-of-range icon index clamping");
        try
        {
            Configuration testConfig = new Configuration();
            testConfig.SelectedTrayIconIndex = 999; // Set to invalid index
            
            ConfigurationManager configManager = new ConfigurationManager();
            ConfigurationForm form = new ConfigurationForm(testConfig, configManager, null);
            
            var field = typeof(ConfigurationForm).GetField("currentIconIndex", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (field != null)
            {
                int currentIconIndex = (int)field.GetValue(form);
                int maxIndex = IconManager.GetIconCount() - 1;
                
                if (currentIconIndex >= 0 && currentIconIndex <= maxIndex)
                {
                    Console.WriteLine("  ✓ PASS: Out-of-range index clamped to " + currentIconIndex);
                }
                else
                {
                    Console.WriteLine("  ✗ FAIL: Icon index " + currentIconIndex + " is out of range [0-" + maxIndex + "]");
                    allTestsPassed = false;
                }
            }
            else
            {
                Console.WriteLine("  ✗ FAIL: Could not access currentIconIndex field");
                allTestsPassed = false;
            }
            
            form.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ FAIL: " + ex.Message);
            allTestsPassed = false;
        }
        
        Console.WriteLine();
        
        // Test 3: Verify negative icon index is clamped to 0
        Console.WriteLine("Test 3: Negative icon index clamping");
        try
        {
            Configuration testConfig = new Configuration();
            testConfig.SelectedTrayIconIndex = -5; // Set to negative index
            
            ConfigurationManager configManager = new ConfigurationManager();
            ConfigurationForm form = new ConfigurationForm(testConfig, configManager, null);
            
            var field = typeof(ConfigurationForm).GetField("currentIconIndex", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (field != null)
            {
                int currentIconIndex = (int)field.GetValue(form);
                
                if (currentIconIndex == 0)
                {
                    Console.WriteLine("  ✓ PASS: Negative index clamped to 0");
                }
                else
                {
                    Console.WriteLine("  ✗ FAIL: Icon index is " + currentIconIndex + ", expected 0");
                    allTestsPassed = false;
                }
            }
            else
            {
                Console.WriteLine("  ✗ FAIL: Could not access currentIconIndex field");
                allTestsPassed = false;
            }
            
            form.Dispose();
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
        }
        else
        {
            Console.WriteLine("Some tests FAILED!");
        }
    }
}
