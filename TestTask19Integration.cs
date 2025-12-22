using System;
using System.Drawing;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Integration test for Task 19: SearchForm UI updates
/// Tests the new UI components and their interactions
/// </summary>
class TestTask19Integration
{
    static void Main()
    {
        Console.WriteLine("Testing Task 19: SearchForm UI Integration");
        Console.WriteLine("==========================================\n");

        bool allTestsPassed = true;

        // Test 1: SearchForm has all required buttons
        Console.WriteLine("Test 1: SearchForm has all required UI components");
        try
        {
            ClipHistory history = new ClipHistory(10);
            ClipboardWriter writer = new ClipboardWriter(null);
            
            SearchForm form = new SearchForm(history, writer);
            
            // Check for required controls
            bool hasClearButton = false;
            bool hasMoveUpButton = false;
            bool hasMoveDownButton = false;
            bool hasEditButton = false;
            bool hasRemoveButton = false;
            
            foreach (Control control in form.Controls)
            {
                if (control is Button)
                {
                    Button button = (Button)control;
                    if (button.Text == "Clear History") hasClearButton = true;
                    if (button.Text == "Move Up") hasMoveUpButton = true;
                    if (button.Text == "Move Down") hasMoveDownButton = true;
                    if (button.Text == "Edit Text") hasEditButton = true;
                    if (button.Text == "Remove") hasRemoveButton = true;
                }
            }
            
            if (hasClearButton && hasMoveUpButton && hasMoveDownButton && 
                hasEditButton && hasRemoveButton)
            {
                Console.WriteLine("  PASS: All required buttons present");
            }
            else
            {
                Console.WriteLine("  FAIL: Missing buttons");
                Console.WriteLine("    Clear History: " + hasClearButton);
                Console.WriteLine("    Move Up: " + hasMoveUpButton);
                Console.WriteLine("    Move Down: " + hasMoveDownButton);
                Console.WriteLine("    Edit Text: " + hasEditButton);
                Console.WriteLine("    Remove: " + hasRemoveButton);
                allTestsPassed = false;
            }
            
            form.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 2: Form dimensions updated
        Console.WriteLine("\nTest 2: SearchForm has updated dimensions");
        try
        {
            ClipHistory history = new ClipHistory(10);
            ClipboardWriter writer = new ClipboardWriter(null);
            
            SearchForm form = new SearchForm(history, writer);
            
            // Check form size (should be 650x450 now)
            if (form.Width == 650 && form.Height == 450)
            {
                Console.WriteLine("  PASS: Form dimensions updated correctly (650x450)");
            }
            else
            {
                Console.WriteLine("  FAIL: Form dimensions incorrect");
                Console.WriteLine("    Expected: 650x450");
                Console.WriteLine("    Actual: " + form.Width + "x" + form.Height);
                allTestsPassed = false;
            }
            
            form.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 3: Buttons are initially disabled (no selection)
        Console.WriteLine("\nTest 3: Action buttons initially disabled");
        try
        {
            ClipHistory history = new ClipHistory(10);
            ClipboardWriter writer = new ClipboardWriter(null);
            
            SearchForm form = new SearchForm(history, writer);
            
            Button moveUpButton = null;
            Button moveDownButton = null;
            Button editButton = null;
            Button removeButton = null;
            
            foreach (Control control in form.Controls)
            {
                if (control is Button)
                {
                    Button button = (Button)control;
                    if (button.Text == "Move Up") moveUpButton = button;
                    if (button.Text == "Move Down") moveDownButton = button;
                    if (button.Text == "Edit Text") editButton = button;
                    if (button.Text == "Remove") removeButton = button;
                }
            }
            
            bool allDisabled = moveUpButton != null && !moveUpButton.Enabled &&
                              moveDownButton != null && !moveDownButton.Enabled &&
                              editButton != null && !editButton.Enabled &&
                              removeButton != null && !removeButton.Enabled;
            
            if (allDisabled)
            {
                Console.WriteLine("  PASS: Action buttons initially disabled");
            }
            else
            {
                Console.WriteLine("  FAIL: Action buttons should be disabled initially");
                allTestsPassed = false;
            }
            
            form.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 4: Clear History button is always enabled
        Console.WriteLine("\nTest 4: Clear History button is always enabled");
        try
        {
            ClipHistory history = new ClipHistory(10);
            ClipboardWriter writer = new ClipboardWriter(null);
            
            SearchForm form = new SearchForm(history, writer);
            
            Button clearButton = null;
            
            foreach (Control control in form.Controls)
            {
                if (control is Button)
                {
                    Button button = (Button)control;
                    if (button.Text == "Clear History") clearButton = button;
                }
            }
            
            if (clearButton != null && clearButton.Enabled)
            {
                Console.WriteLine("  PASS: Clear History button is enabled");
            }
            else
            {
                Console.WriteLine("  FAIL: Clear History button should be enabled");
                allTestsPassed = false;
            }
            
            form.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Summary
        Console.WriteLine("\n==========================================");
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
