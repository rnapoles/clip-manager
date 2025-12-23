using System;
using ClipManager;

/// <summary>
/// Test program for StartupManager functionality
/// </summary>
class TestStartupManager
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== StartupManager Test ===\n");
        
        StartupManager manager = new StartupManager();
        
        // Test 1: Check initial state
        Console.WriteLine("Test 1: Checking initial startup state...");
        bool initialState = manager.IsStartupEnabled();
        Console.WriteLine("  Initial state: " + (initialState ? "Enabled" : "Disabled"));
        
        // Test 2: Get application path
        Console.WriteLine("\nTest 2: Getting application path...");
        string appPath = manager.GetApplicationPath();
        Console.WriteLine("  Application path: " + appPath);
        
        if (string.IsNullOrEmpty(appPath))
        {
            Console.WriteLine("  ERROR: Failed to get application path");
            return;
        }
        
        // Test 3: Enable startup
        Console.WriteLine("\nTest 3: Enabling startup...");
        bool enableResult = manager.EnableStartup(appPath);
        Console.WriteLine("  Enable result: " + (enableResult ? "Success" : "Failed"));
        
        if (enableResult)
        {
            // Test 4: Verify startup is enabled
            Console.WriteLine("\nTest 4: Verifying startup is enabled...");
            bool isEnabled = manager.IsStartupEnabled();
            Console.WriteLine("  Startup enabled: " + (isEnabled ? "Yes" : "No"));
            
            if (!isEnabled)
            {
                Console.WriteLine("  ERROR: Startup should be enabled but isn't");
            }
        }
        
        // Test 5: Disable startup
        Console.WriteLine("\nTest 5: Disabling startup...");
        bool disableResult = manager.DisableStartup();
        Console.WriteLine("  Disable result: " + (disableResult ? "Success" : "Failed"));
        
        if (disableResult)
        {
            // Test 6: Verify startup is disabled
            Console.WriteLine("\nTest 6: Verifying startup is disabled...");
            bool isDisabled = !manager.IsStartupEnabled();
            Console.WriteLine("  Startup disabled: " + (isDisabled ? "Yes" : "No"));
            
            if (!isDisabled)
            {
                Console.WriteLine("  ERROR: Startup should be disabled but isn't");
            }
        }
        
        // Test 7: Test double disable (should succeed)
        Console.WriteLine("\nTest 7: Testing double disable (should succeed)...");
        bool doubleDisableResult = manager.DisableStartup();
        Console.WriteLine("  Double disable result: " + (doubleDisableResult ? "Success" : "Failed"));
        
        // Test 8: Test with invalid path
        Console.WriteLine("\nTest 8: Testing with invalid path...");
        bool invalidPathResult = manager.EnableStartup("");
        Console.WriteLine("  Invalid path result: " + (invalidPathResult ? "Success (unexpected)" : "Failed (expected)"));
        
        // Restore initial state
        Console.WriteLine("\nRestoring initial state...");
        if (initialState)
        {
            manager.EnableStartup(appPath);
            Console.WriteLine("  Restored to enabled");
        }
        else
        {
            manager.DisableStartup();
            Console.WriteLine("  Restored to disabled");
        }
        
        Console.WriteLine("\n=== All tests completed ===");
    }
}
