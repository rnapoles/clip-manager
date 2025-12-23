using System;
using System.Windows.Forms;
using System.Drawing;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Automated test for Task 8: General tab UI controls
/// </summary>
class TestTask8Automated
{
    static void Main()
    {
        Console.WriteLine("=== Task 8: General Tab UI Controls Automated Test ===\n");
        
        bool allTestsPassed = true;
        
        try
        {
            // Test 1: Create configuration form
            Console.Write("Test 1: Creating ConfigurationForm... ");
            Configuration testConfig = new Configuration();
            testConfig.MaxClipCount = 50;
            testConfig.SaveHistoryAcrossSessions = true;
            testConfig.PurgeBitmapsBetweenSessions = false;
            testConfig.MultiUserSupport = true;
            testConfig.IgnoreText = false;
            testConfig.IgnoreBitmap = false;
            testConfig.IgnoreFileList = false;
            testConfig.ShowTrayIcon = true;
            testConfig.SelectedTrayIconIndex = 2;
            testConfig.RunOnStartup = false;
            
            ConfigurationManager configManager = new ConfigurationManager();
            ClipHistory clipHistory = new ClipHistory(100);
            ConfigurationForm form = new ConfigurationForm(testConfig, configManager, clipHistory);
            Console.WriteLine("PASS");
            
            // Test 2: Verify form properties
            Console.Write("Test 2: Verifying form title... ");
            if (form.Text == "ClipX - Configuration")
            {
                Console.WriteLine("PASS");
            }
            else
            {
                Console.WriteLine("FAIL (Expected 'ClipX - Configuration', got '" + form.Text + "')");
                allTestsPassed = false;
            }
            
            // Test 3: Verify form size
            Console.Write("Test 3: Verifying form size... ");
            if (form.Width == 550 && form.Height == 320)
            {
                Console.WriteLine("PASS");
            }
            else
            {
                Console.WriteLine("FAIL (Expected 550x320, got " + form.Width + "x" + form.Height + ")");
                allTestsPassed = false;
            }
            
            // Test 4: Verify minimum size
            Console.Write("Test 4: Verifying minimum size... ");
            if (form.MinimumSize.Width == 500 && form.MinimumSize.Height == 280)
            {
                Console.WriteLine("PASS");
            }
            else
            {
                Console.WriteLine("FAIL");
                allTestsPassed = false;
            }
            
            // Test 5: Count controls
            Console.Write("Test 5: Verifying General tab controls exist... ");
            int totalControls = CountAllControls(form);
            if (totalControls >= 30)
            {
                Console.WriteLine("PASS (" + totalControls + " controls)");
            }
            else
            {
                Console.WriteLine("FAIL (Only " + totalControls + " controls, expected 30+)");
                allTestsPassed = false;
            }
            
            // Test 6: IconManager integration
            Console.Write("Test 6: Verifying IconManager integration... ");
            int iconCount = IconManager.GetIconCount();
            if (iconCount > 0)
            {
                Icon testIcon = IconManager.GetIcon(0);
                if (testIcon != null)
                {
                    Console.WriteLine("PASS (" + iconCount + " icons available)");
                }
                else
                {
                    Console.WriteLine("FAIL (IconManager returned null)");
                    allTestsPassed = false;
                }
            }
            else
            {
                Console.WriteLine("FAIL (No icons available)");
                allTestsPassed = false;
            }
            
            // Test 7: Icon cycling with wraparound
            Console.Write("Test 7: Verifying icon cycling wraparound... ");
            Icon icon0 = IconManager.GetIcon(0);
            Icon iconWrap = IconManager.GetIcon(iconCount); // Should wrap to 0
            if (icon0 != null && iconWrap != null)
            {
                Console.WriteLine("PASS");
            }
            else
            {
                Console.WriteLine("FAIL");
                allTestsPassed = false;
            }
            
            // Test 8: Verify specific controls exist
            Console.Write("Test 8: Verifying specific General tab controls... ");
            bool hasNumericUpDown = false;
            bool hasCheckBoxes = false;
            bool hasPictureBox = false;
            bool hasButtons = false;
            
            foreach (Control ctrl in form.Controls)
            {
                CheckControlsRecursive(ctrl, ref hasNumericUpDown, ref hasCheckBoxes, ref hasPictureBox, ref hasButtons);
            }
            
            if (hasNumericUpDown && hasCheckBoxes && hasPictureBox && hasButtons)
            {
                Console.WriteLine("PASS");
            }
            else
            {
                Console.WriteLine("FAIL (Missing: " + 
                    (!hasNumericUpDown ? "NumericUpDown " : "") +
                    (!hasCheckBoxes ? "CheckBoxes " : "") +
                    (!hasPictureBox ? "PictureBox " : "") +
                    (!hasButtons ? "Buttons" : "") + ")");
                allTestsPassed = false;
            }
            
            // Clean up
            form.Dispose();
            
            Console.WriteLine("\n" + new string('=', 50));
            if (allTestsPassed)
            {
                Console.WriteLine("ALL TESTS PASSED");
                Console.WriteLine(new string('=', 50));
                Environment.Exit(0);
            }
            else
            {
                Console.WriteLine("SOME TESTS FAILED");
                Console.WriteLine(new string('=', 50));
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("\nFAIL - Exception occurred:");
            Console.WriteLine(ex.ToString());
            Environment.Exit(1);
        }
    }
    
    static int CountAllControls(Control parent)
    {
        int count = parent.Controls.Count;
        foreach (Control child in parent.Controls)
        {
            count += CountAllControls(child);
        }
        return count;
    }
    
    static void CheckControlsRecursive(Control parent, ref bool hasNumericUpDown, ref bool hasCheckBoxes, ref bool hasPictureBox, ref bool hasButtons)
    {
        if (parent is NumericUpDown) hasNumericUpDown = true;
        if (parent is CheckBox) hasCheckBoxes = true;
        if (parent is PictureBox) hasPictureBox = true;
        if (parent is Button) hasButtons = true;
        
        foreach (Control child in parent.Controls)
        {
            CheckControlsRecursive(child, ref hasNumericUpDown, ref hasCheckBoxes, ref hasPictureBox, ref hasButtons);
        }
    }
}
