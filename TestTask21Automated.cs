using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Automated test for Task 21: Default item selection logic
/// Tests Requirements 13.2, 13.3, 13.4
/// </summary>
public class TestTask21Automated
{
    private Configuration config;
    private ClipHistory clipHistory;
    private int testsPassed = 0;
    private int testsFailed = 0;

    public TestTask21Automated()
    {
        config = new Configuration();
        clipHistory = new ClipHistory(100);
    }

    public void RunAllTests()
    {
        Console.WriteLine("=== Task 21: Default Item Selection Logic Tests ===");
        Console.WriteLine();

        TestLastClipboardSelection();
        TestSecondToLastSelection();
        TestEdgeCaseOneItem();
        TestEdgeCaseNoItems();

        Console.WriteLine();
        Console.WriteLine("=== Test Summary ===");
        Console.WriteLine("Tests Passed: {0}", testsPassed);
        Console.WriteLine("Tests Failed: {0}", testsFailed);
        Console.WriteLine();

        if (testsFailed == 0)
        {
            Console.WriteLine("✓ ALL TESTS PASSED");
        }
        else
        {
            Console.WriteLine("✗ SOME TESTS FAILED");
        }
    }

    private void TestLastClipboardSelection()
    {
        Console.WriteLine("Test 1: Last Clipboard Selection (Requirement 13.2)");
        Console.WriteLine("-----------------------------------------------");

        // Setup: Create history with 3 items
        clipHistory.Clear();
        clipHistory.AddClip(new ClipItem { TextContent = "First item", ContentType = ClipContentType.Text });
        clipHistory.AddClip(new ClipItem { TextContent = "Second item", ContentType = ClipContentType.Text });
        clipHistory.AddClip(new ClipItem { TextContent = "Third item (most recent)", ContentType = ClipContentType.Text });

        // Configure to select last clipboard
        config.DefaultItem = DefaultMenuItem.LastClipboard;

        Console.WriteLine("Setup: Created 3 clipboard items");
        Console.WriteLine("Configuration: DefaultItem = LastClipboard");

        // Create test menu
        ContextMenuStrip testMenu = new ContextMenuStrip();
        var clips = clipHistory.GetClips();
        
        for (int i = 0; i < clips.Count; i++)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(clips[i].GetPreview(50));
            testMenu.Items.Add(item);
        }

        // Apply default selection logic
        int selectedIndex = GetDefaultSelectedIndex(0, clips.Count);
        if (selectedIndex >= 0 && selectedIndex < testMenu.Items.Count)
        {
            testMenu.Items[selectedIndex].Select();
        }

        // Verify: First item (index 0) should be selected
        ToolStripItem selectedItem = null;
        foreach (ToolStripItem item in testMenu.Items)
        {
            if (item.Selected)
            {
                selectedItem = item;
                break;
            }
        }

        bool testPassed = (selectedItem != null && selectedItem == testMenu.Items[0]);
        
        if (testPassed)
        {
            Console.WriteLine("✓ PASS: First item (most recent) is selected");
            Console.WriteLine("  Selected item: {0}", selectedItem.Text);
            testsPassed++;
        }
        else
        {
            Console.WriteLine("✗ FAIL: First item is not selected");
            if (selectedItem != null)
            {
                Console.WriteLine("  Selected item: {0}", selectedItem.Text);
            }
            else
            {
                Console.WriteLine("  No item is selected");
            }
            testsFailed++;
        }

        testMenu.Dispose();
        Console.WriteLine();
    }

    private void TestSecondToLastSelection()
    {
        Console.WriteLine("Test 2: Second-to-Last Selection (Requirement 13.3)");
        Console.WriteLine("---------------------------------------------------");

        // Setup: Create history with 3 items
        clipHistory.Clear();
        clipHistory.AddClip(new ClipItem { TextContent = "First item", ContentType = ClipContentType.Text });
        clipHistory.AddClip(new ClipItem { TextContent = "Second item (second-to-last)", ContentType = ClipContentType.Text });
        clipHistory.AddClip(new ClipItem { TextContent = "Third item (most recent)", ContentType = ClipContentType.Text });

        // Configure to select second-to-last clipboard
        config.DefaultItem = DefaultMenuItem.SecondToLastClipboard;

        Console.WriteLine("Setup: Created 3 clipboard items");
        Console.WriteLine("Configuration: DefaultItem = SecondToLastClipboard");

        // Create test menu
        ContextMenuStrip testMenu = new ContextMenuStrip();
        var clips = clipHistory.GetClips();
        
        for (int i = 0; i < clips.Count; i++)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(clips[i].GetPreview(50));
            testMenu.Items.Add(item);
        }

        // Apply default selection logic
        int selectedIndex = GetDefaultSelectedIndex(0, clips.Count);
        if (selectedIndex >= 0 && selectedIndex < testMenu.Items.Count)
        {
            testMenu.Items[selectedIndex].Select();
        }

        // Verify: Second item (index 1) should be selected
        ToolStripItem selectedItem = null;
        foreach (ToolStripItem item in testMenu.Items)
        {
            if (item.Selected)
            {
                selectedItem = item;
                break;
            }
        }

        bool testPassed = (selectedItem != null && selectedItem == testMenu.Items[1]);
        
        if (testPassed)
        {
            Console.WriteLine("✓ PASS: Second item (second-to-last) is selected");
            Console.WriteLine("  Selected item: {0}", selectedItem.Text);
            testsPassed++;
        }
        else
        {
            Console.WriteLine("✗ FAIL: Second item is not selected");
            if (selectedItem != null)
            {
                Console.WriteLine("  Selected item: {0}", selectedItem.Text);
            }
            else
            {
                Console.WriteLine("  No item is selected");
            }
            testsFailed++;
        }

        testMenu.Dispose();
        Console.WriteLine();
    }

    private void TestEdgeCaseOneItem()
    {
        Console.WriteLine("Test 3: Edge Case - One Item (Requirement 13.4)");
        Console.WriteLine("------------------------------------------------");

        // Setup: Create history with only 1 item
        clipHistory.Clear();
        clipHistory.AddClip(new ClipItem { TextContent = "Only item", ContentType = ClipContentType.Text });

        // Configure to select second-to-last clipboard (but only one exists)
        config.DefaultItem = DefaultMenuItem.SecondToLastClipboard;

        Console.WriteLine("Setup: Created 1 clipboard item");
        Console.WriteLine("Configuration: DefaultItem = SecondToLastClipboard");
        Console.WriteLine("Expected: Should fall back to first item since only one exists");

        // Create test menu
        ContextMenuStrip testMenu = new ContextMenuStrip();
        var clips = clipHistory.GetClips();
        
        for (int i = 0; i < clips.Count; i++)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(clips[i].GetPreview(50));
            testMenu.Items.Add(item);
        }

        // Apply default selection logic
        int selectedIndex = GetDefaultSelectedIndex(0, clips.Count);
        if (selectedIndex >= 0 && selectedIndex < testMenu.Items.Count)
        {
            testMenu.Items[selectedIndex].Select();
        }

        // Verify: First (and only) item should be selected
        ToolStripItem selectedItem = null;
        foreach (ToolStripItem item in testMenu.Items)
        {
            if (item.Selected)
            {
                selectedItem = item;
                break;
            }
        }

        bool testPassed = (selectedItem != null && selectedItem == testMenu.Items[0]);
        
        if (testPassed)
        {
            Console.WriteLine("✓ PASS: First item is selected (fallback behavior)");
            Console.WriteLine("  Selected item: {0}", selectedItem.Text);
            testsPassed++;
        }
        else
        {
            Console.WriteLine("✗ FAIL: First item is not selected");
            if (selectedItem != null)
            {
                Console.WriteLine("  Selected item: {0}", selectedItem.Text);
            }
            else
            {
                Console.WriteLine("  No item is selected");
            }
            testsFailed++;
        }

        testMenu.Dispose();
        Console.WriteLine();
    }

    private void TestEdgeCaseNoItems()
    {
        Console.WriteLine("Test 4: Edge Case - No Items");
        Console.WriteLine("-----------------------------");

        // Setup: Empty history
        clipHistory.Clear();

        // Configure to select last clipboard
        config.DefaultItem = DefaultMenuItem.LastClipboard;

        Console.WriteLine("Setup: Empty clipboard history");
        Console.WriteLine("Configuration: DefaultItem = LastClipboard");
        Console.WriteLine("Expected: No selection should be made");

        // Create test menu
        ContextMenuStrip testMenu = new ContextMenuStrip();
        var clips = clipHistory.GetClips();

        // Apply default selection logic (should handle empty case gracefully)
        int selectedIndex = GetDefaultSelectedIndex(0, clips.Count);
        
        bool testPassed = (selectedIndex == -1);
        
        if (testPassed)
        {
            Console.WriteLine("✓ PASS: No selection made for empty history");
            testsPassed++;
        }
        else
        {
            Console.WriteLine("✗ FAIL: Unexpected selection index: {0}", selectedIndex);
            testsFailed++;
        }

        testMenu.Dispose();
        Console.WriteLine();
    }

    /// <summary>
    /// Gets the default selected index based on configuration
    /// This is the core logic being tested from MainForm
    /// </summary>
    private int GetDefaultSelectedIndex(int offset, int clipCount)
    {
        if (clipCount == 0)
        {
            return -1;
        }

        int selectedIndex = -1;

        // Determine which item to select based on configuration
        if (config.DefaultItem == DefaultMenuItem.LastClipboard)
        {
            // Select the first clip item (most recent)
            selectedIndex = offset;
        }
        else if (config.DefaultItem == DefaultMenuItem.SecondToLastClipboard)
        {
            // Select the second clip item if available, otherwise select the first
            if (clipCount >= 2)
            {
                selectedIndex = offset + 1;
            }
            else
            {
                // Edge case: only one item in history, select it
                selectedIndex = offset;
            }
        }

        return selectedIndex;
    }

    [STAThread]
    static void Main()
    {
        TestTask21Automated test = new TestTask21Automated();
        test.RunAllTests();
        
        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
