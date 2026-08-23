using System;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Automated test program to verify HotkeyInputControl functionality
/// </summary>
class TestHotkeyInputControlAutomated
{
    static int testsPassed = 0;
    static int testsFailed = 0;

    [STAThread]
    static void Main()
    {
        Console.WriteLine("=== HotkeyInputControl Automated Tests ===\n");

        // Test 1: FormatHotkeyDisplay with various combinations
        TestFormatHotkeyDisplay();

        // Test 2: SetHotkeyConfig and GetHotkeyConfig
        TestSetAndGetHotkeyConfig();

        // Test 3: Clear functionality
        TestClear();

        // Test 4: Null handling
        TestNullHandling();

        // Test 5: Special keys formatting
        TestSpecialKeysFormatting();

        // Summary
        Console.WriteLine("\n=== Test Summary ===");
        Console.WriteLine("Tests Passed: " + testsPassed);
        Console.WriteLine("Tests Failed: " + testsFailed);

        if (testsFailed == 0)
        {
            Console.WriteLine("\nAll tests passed!");
            Environment.Exit(0);
        }
        else
        {
            Console.WriteLine("\nSome tests failed!");
            Environment.Exit(1);
        }
    }

    static void TestFormatHotkeyDisplay()
    {
        Console.WriteLine("Test 1: FormatHotkeyDisplay");
        HotkeyInputControl control = new HotkeyInputControl();

        // Test Ctrl+Shift+F3
        string result1 = control.FormatHotkeyDisplay(Keys.F3, KeyModifiers.Control | KeyModifiers.Shift);
        AssertEquals("CTRL + SHIFT + F3", result1, "Ctrl+Shift+F3 formatting");

        // Test Ctrl+Insert
        string result2 = control.FormatHotkeyDisplay(Keys.Insert, KeyModifiers.Control);
        AssertEquals("CTRL + INSERT", result2, "Ctrl+Insert formatting");

        // Test Ctrl+Alt+Shift+V
        string result3 = control.FormatHotkeyDisplay(Keys.V, KeyModifiers.Control | KeyModifiers.Alt | KeyModifiers.Shift);
        AssertEquals("CTRL + ALT + SHIFT + V", result3, "Ctrl+Alt+Shift+V formatting");

        // Test Alt+G
        string result4 = control.FormatHotkeyDisplay(Keys.G, KeyModifiers.Alt);
        AssertEquals("ALT + G", result4, "Alt+G formatting");

        // Test None
        string result5 = control.FormatHotkeyDisplay(Keys.None, KeyModifiers.None);
        AssertEquals("", result5, "None formatting");

        Console.WriteLine();
    }

    static void TestSetAndGetHotkeyConfig()
    {
        Console.WriteLine("Test 2: SetHotkeyConfig and GetHotkeyConfig");
        HotkeyInputControl control = new HotkeyInputControl();

        // Set a hotkey config
        HotkeyConfig config = new HotkeyConfig(Keys.V, KeyModifiers.Control | KeyModifiers.Shift);
        control.SetHotkeyConfig(config);

        // Get it back
        HotkeyConfig retrieved = control.GetHotkeyConfig();
        
        AssertNotNull(retrieved, "Retrieved config should not be null");
        if (retrieved != null)
        {
            AssertEquals(Keys.V, retrieved.Key, "Retrieved key should be V");
            AssertEquals(KeyModifiers.Control | KeyModifiers.Shift, retrieved.Modifiers, "Retrieved modifiers should be Ctrl+Shift");
        }

        // Check display text
        AssertEquals("CTRL + SHIFT + V", control.Text, "Display text should be formatted correctly");

        Console.WriteLine();
    }

    static void TestClear()
    {
        Console.WriteLine("Test 3: Clear functionality");
        HotkeyInputControl control = new HotkeyInputControl();

        // Set a hotkey
        control.SetHotkeyConfig(new HotkeyConfig(Keys.F3, KeyModifiers.Control));
        AssertEquals("CTRL + F3", control.Text, "Text should be set");

        // Clear it
        control.Clear();
        AssertEquals("", control.Text, "Text should be empty after clear");

        HotkeyConfig retrieved = control.GetHotkeyConfig();
        AssertNull(retrieved, "Config should be null after clear");

        Console.WriteLine();
    }

    static void TestNullHandling()
    {
        Console.WriteLine("Test 4: Null handling");
        HotkeyInputControl control = new HotkeyInputControl();

        // Set null config
        control.SetHotkeyConfig(null);
        AssertEquals("", control.Text, "Text should be empty with null config");

        HotkeyConfig retrieved = control.GetHotkeyConfig();
        AssertNull(retrieved, "GetHotkeyConfig should return null when not set");

        Console.WriteLine();
    }

    static void TestSpecialKeysFormatting()
    {
        Console.WriteLine("Test 5: Special keys formatting");
        HotkeyInputControl control = new HotkeyInputControl();

        // Test various special keys
        string result1 = control.FormatHotkeyDisplay(Keys.Insert, KeyModifiers.Control);
        AssertEquals("CTRL + INSERT", result1, "Insert key formatting");

        string result2 = control.FormatHotkeyDisplay(Keys.Delete, KeyModifiers.Shift);
        AssertEquals("SHIFT + DELETE", result2, "Delete key formatting");

        string result3 = control.FormatHotkeyDisplay(Keys.Home, KeyModifiers.Control);
        AssertEquals("CTRL + HOME", result3, "Home key formatting");

        string result4 = control.FormatHotkeyDisplay(Keys.End, KeyModifiers.Control);
        AssertEquals("CTRL + END", result4, "End key formatting");

        string result5 = control.FormatHotkeyDisplay(Keys.PageUp, KeyModifiers.Alt);
        AssertEquals("ALT + PAGE UP", result5, "PageUp key formatting");

        string result6 = control.FormatHotkeyDisplay(Keys.PageDown, KeyModifiers.Alt);
        AssertEquals("ALT + PAGE DOWN", result6, "PageDown key formatting");

        string result7 = control.FormatHotkeyDisplay(Keys.Space, KeyModifiers.Control);
        AssertEquals("CTRL + SPACE", result7, "Space key formatting");

        string result8 = control.FormatHotkeyDisplay(Keys.Back, KeyModifiers.Control);
        AssertEquals("CTRL + BACKSPACE", result8, "Backspace key formatting");

        string result9 = control.FormatHotkeyDisplay(Keys.Return, KeyModifiers.Control);
        AssertEquals("CTRL + ENTER", result9, "Enter key formatting");

        string result10 = control.FormatHotkeyDisplay(Keys.Escape, KeyModifiers.Control);
        AssertEquals("CTRL + ESC", result10, "Escape key formatting");

        Console.WriteLine();
    }

    static void AssertEquals(object expected, object actual, string testName)
    {
        if (expected == null && actual == null)
        {
            Console.WriteLine("  [PASS] " + testName);
            testsPassed++;
            return;
        }

        if (expected != null && expected.Equals(actual))
        {
            Console.WriteLine("  [PASS] " + testName);
            testsPassed++;
        }
        else
        {
            Console.WriteLine("  [FAIL] " + testName);
            Console.WriteLine("    Expected: " + expected);
            Console.WriteLine("    Actual: " + actual);
            testsFailed++;
        }
    }

    static void AssertNotNull(object obj, string testName)
    {
        if (obj != null)
        {
            Console.WriteLine("  [PASS] " + testName);
            testsPassed++;
        }
        else
        {
            Console.WriteLine("  [FAIL] " + testName + " (was null)");
            testsFailed++;
        }
    }

    static void AssertNull(object obj, string testName)
    {
        if (obj == null)
        {
            Console.WriteLine("  [PASS] " + testName);
            testsPassed++;
        }
        else
        {
            Console.WriteLine("  [FAIL] " + testName + " (was not null)");
            testsFailed++;
        }
    }
}
