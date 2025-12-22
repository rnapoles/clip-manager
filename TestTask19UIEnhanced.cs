using System;
using System.Drawing;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// UI Integration test for enhanced Task 19: SearchForm with new buttons
/// </summary>
class TestTask19UIEnhanced
{
    static void Main()
    {
        Console.WriteLine("Testing Task 19 UI Enhanced: New buttons");
        Console.WriteLine("=========================================\n");

        bool allTestsPassed = true;

        // Test 1: SearchForm has all required buttons including new ones
        Console.WriteLine("Test 1: SearchForm has all required buttons");
        try
        {
            ClipHistory history = new ClipHistory(10);
            ClipboardWriter writer = new ClipboardWriter(null);
            
            SearchForm form = new SearchForm(history, writer);
            
            // Check for required controls
            bool hasClearButton = false;
            bool hasMoveToTopButton = false;
            bool hasMoveUpButton = false;
            bool hasMoveDownButton = false;
            bool hasMoveToBottomButton = false;
            bool hasEditButton = false;
            bool hasRemoveButton = false;
            
            foreach (Control control in form.Controls)
            {
                if (control is Button)
                {
                    Button button = (Button)control;
                    if (button.Text == "Clear History") hasClearButton = true;
                    if (button.Text == "Move to Top") hasMoveToTopButton = true;
                    if (button.Text == "Move Up") hasMoveUpButton = true;
                    if (button.Text == "Move Down") hasMoveDownButton = true;
                    if (button.Text == "Move to Bottom") hasMoveToBottomButton = true;
                    if (button.Text == "Edit Text") hasEditButton = true;
                    if (button.Text == "Remove") hasRemoveButton = true;
                }
            }
            
            if (hasClearButton && hasMoveToTopButton && hasMoveUpButton && 
                hasMoveDownButton && hasMoveToBottomButton && hasEditButton && hasRemoveButton)
            {
                Console.WriteLine("  PASS: All required buttons present");
            }
            else
            {
                Console.WriteLine("  FAIL: Missing buttons");
                Console.WriteLine("    Clear History: " + hasClearButton);
                Console.WriteLine("    Move to Top: " + hasMoveToTopButton);
                Console.WriteLine("    Move Up: " + hasMoveUpButton);
                Console.WriteLine("    Move Down: " + hasMoveDownButton);
                Console.WriteLine("    Move to Bottom: " + hasMoveToBottomButton);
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

        // Test 2: All movement buttons initially disabled
        Console.WriteLine("\nTest 2: Movement buttons initially disabled");
        try
        {
            ClipHistory history = new ClipHistory(10);
            ClipboardWriter writer = new ClipboardWriter(null);
            
            SearchForm form = new SearchForm(history, writer);
            
            Button moveToTopButton = null;
            Button moveUpButton = null;
            Button moveDownButton = null;
            Button moveToBottomButton = null;
            
            foreach (Control control in form.Controls)
            {
                if (control is Button)
                {
                    Button button = (Button)control;
                    if (button.Text == "Move to Top") moveToTopButton = button;
                    if (button.Text == "Move Up") moveUpButton = button;
                    if (button.Text == "Move Down") moveDownButton = button;
                    if (button.Text == "Move to Bottom") moveToBottomButton = button;
                }
            }
            
            bool allDisabled = moveToTopButton != null && !moveToTopButton.Enabled &&
                              moveUpButton != null && !moveUpButton.Enabled &&
                              moveDownButton != null && !moveDownButton.Enabled &&
                              moveToBottomButton != null && !moveToBottomButton.Enabled;
            
            if (allDisabled)
            {
                Console.WriteLine("  PASS: All movement buttons initially disabled");
            }
            else
            {
                Console.WriteLine("  FAIL: Movement buttons should be disabled initially");
                allTestsPassed = false;
            }
            
            form.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 3: Button count is correct (7 buttons total)
        Console.WriteLine("\nTest 3: Correct number of buttons");
        try
        {
            ClipHistory history = new ClipHistory(10);
            ClipboardWriter writer = new ClipboardWriter(null);
            
            SearchForm form = new SearchForm(history, writer);
            
            int buttonCount = 0;
            foreach (Control control in form.Controls)
            {
                if (control is Button)
                {
                    buttonCount++;
                }
            }
            
            if (buttonCount == 7)
            {
                Console.WriteLine("  PASS: Correct number of buttons (7)");
            }
            else
            {
                Console.WriteLine("  FAIL: Expected 7 buttons, found " + buttonCount);
                allTestsPassed = false;
            }
            
            form.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 4: Button layout is correct (vertical arrangement)
        Console.WriteLine("\nTest 4: Buttons are arranged vertically");
        try
        {
            ClipHistory history = new ClipHistory(10);
            ClipboardWriter writer = new ClipboardWriter(null);
            
            SearchForm form = new SearchForm(history, writer);
            
            Button moveToTopButton = null;
            Button moveUpButton = null;
            Button moveDownButton = null;
            Button moveToBottomButton = null;
            Button editButton = null;
            Button removeButton = null;
            
            foreach (Control control in form.Controls)
            {
                if (control is Button)
                {
                    Button button = (Button)control;
                    if (button.Text == "Move to Top") moveToTopButton = button;
                    if (button.Text == "Move Up") moveUpButton = button;
                    if (button.Text == "Move Down") moveDownButton = button;
                    if (button.Text == "Move to Bottom") moveToBottomButton = button;
                    if (button.Text == "Edit Text") editButton = button;
                    if (button.Text == "Remove") removeButton = button;
                }
            }
            
            // Check that buttons are arranged vertically (Y coordinates increase)
            bool correctLayout = moveToTopButton != null && moveUpButton != null &&
                                moveDownButton != null && moveToBottomButton != null &&
                                editButton != null && removeButton != null &&
                                moveToTopButton.Location.Y < moveUpButton.Location.Y &&
                                moveUpButton.Location.Y < moveDownButton.Location.Y &&
                                moveDownButton.Location.Y < moveToBottomButton.Location.Y &&
                                moveToBottomButton.Location.Y < editButton.Location.Y &&
                                editButton.Location.Y < removeButton.Location.Y;
            
            if (correctLayout)
            {
                Console.WriteLine("  PASS: Buttons arranged vertically in correct order");
            }
            else
            {
                Console.WriteLine("  FAIL: Button layout incorrect");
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
        Console.WriteLine("\n=========================================");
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
