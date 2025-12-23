using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClipManager
{
    /// <summary>
    /// Test program for IconManager functionality
    /// </summary>
    class TestIconManager
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Testing IconManager...");
            Console.WriteLine();

            // Test 1: GetIconCount
            Console.WriteLine("Test 1: GetIconCount");
            int iconCount = IconManager.GetIconCount();
            Console.WriteLine("  Icon count: " + iconCount);
            Console.WriteLine("  Expected: > 0");
            Console.WriteLine("  Result: " + (iconCount > 0 ? "PASS" : "FAIL"));
            Console.WriteLine();

            // Test 2: GetIcon with valid index
            Console.WriteLine("Test 2: GetIcon with valid index");
            Icon icon0 = IconManager.GetIcon(0);
            Console.WriteLine("  Icon at index 0: " + (icon0 != null ? "Not null" : "Null"));
            Console.WriteLine("  Expected: Not null");
            Console.WriteLine("  Result: " + (icon0 != null ? "PASS" : "FAIL"));
            Console.WriteLine();

            // Test 3: GetIcon with last valid index
            Console.WriteLine("Test 3: GetIcon with last valid index");
            Icon iconLast = IconManager.GetIcon(iconCount - 1);
            Console.WriteLine("  Icon at index " + (iconCount - 1) + ": " + (iconLast != null ? "Not null" : "Null"));
            Console.WriteLine("  Expected: Not null");
            Console.WriteLine("  Result: " + (iconLast != null ? "PASS" : "FAIL"));
            Console.WriteLine();

            // Test 4: GetIcon with out-of-range index (should wrap to 0)
            Console.WriteLine("Test 4: GetIcon with out-of-range index");
            Icon iconOutOfRange = IconManager.GetIcon(999);
            Console.WriteLine("  Icon at index 999: " + (iconOutOfRange != null ? "Not null" : "Null"));
            Console.WriteLine("  Expected: Not null (should wrap to index 0)");
            Console.WriteLine("  Result: " + (iconOutOfRange != null ? "PASS" : "FAIL"));
            Console.WriteLine();

            // Test 5: GetIcon with negative index (should wrap to 0)
            Console.WriteLine("Test 5: GetIcon with negative index");
            Icon iconNegative = IconManager.GetIcon(-1);
            Console.WriteLine("  Icon at index -1: " + (iconNegative != null ? "Not null" : "Null"));
            Console.WriteLine("  Expected: Not null (should wrap to index 0)");
            Console.WriteLine("  Result: " + (iconNegative != null ? "PASS" : "FAIL"));
            Console.WriteLine();

            // Test 6: GetAvailableIcons
            Console.WriteLine("Test 6: GetAvailableIcons");
            List<Icon> icons = IconManager.GetAvailableIcons();
            Console.WriteLine("  Available icons count: " + icons.Count);
            Console.WriteLine("  Expected: " + iconCount);
            Console.WriteLine("  Result: " + (icons.Count == iconCount ? "PASS" : "FAIL"));
            Console.WriteLine();

            // Test 7: Icon cycling (next)
            Console.WriteLine("Test 7: Icon cycling (next)");
            bool cyclingWorks = true;
            for (int i = 0; i < iconCount + 2; i++)
            {
                int index = i % iconCount;
                Icon icon = IconManager.GetIcon(i);
                if (icon == null)
                {
                    cyclingWorks = false;
                    break;
                }
            }
            Console.WriteLine("  Cycling through " + (iconCount + 2) + " iterations");
            Console.WriteLine("  Expected: All icons not null");
            Console.WriteLine("  Result: " + (cyclingWorks ? "PASS" : "FAIL"));
            Console.WriteLine();

            // Test 8: Icon properties
            Console.WriteLine("Test 8: Icon properties");
            Icon testIcon = IconManager.GetIcon(0);
            bool hasValidSize = testIcon.Width > 0 && testIcon.Height > 0;
            Console.WriteLine("  Icon size: " + testIcon.Width + "x" + testIcon.Height);
            Console.WriteLine("  Expected: Width > 0 and Height > 0");
            Console.WriteLine("  Result: " + (hasValidSize ? "PASS" : "FAIL"));
            Console.WriteLine();

            // Summary
            Console.WriteLine("========================================");
            Console.WriteLine("All tests completed!");
            Console.WriteLine("Test execution finished successfully.");
        }
    }
}
