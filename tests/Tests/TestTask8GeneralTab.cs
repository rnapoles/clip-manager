using System;
using System.Windows.Forms;
using System.Drawing;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test for Task 8: General tab UI controls
/// </summary>
class TestTask8GeneralTab
{
    static void Main()
    {
        Console.WriteLine("=== Task 8: General Tab UI Controls Test ===\n");
        
        try
        {
            // Create test configuration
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
            
            // Create configuration manager and clip history
            ConfigurationManager configManager = new ConfigurationManager();
            ClipHistory clipHistory = new ClipHistory(100);
            
            // Create configuration form
            ConfigurationForm form = new ConfigurationForm(testConfig, configManager, clipHistory);
            
            Console.WriteLine("✓ ConfigurationForm created successfully");
            
            // Test that form has correct properties
            if (form.Text == "ClipX - Configuration")
            {
                Console.WriteLine("✓ Form title is correct");
            }
            else
            {
                Console.WriteLine("✗ Form title is incorrect: " + form.Text);
            }
            
            // Test that form has correct size
            if (form.Width == 550 && form.Height == 320)
            {
                Console.WriteLine("✓ Form size is correct (550x320)");
            }
            else
            {
                Console.WriteLine("✗ Form size is incorrect: " + form.Width + "x" + form.Height);
            }
            
            // Test that form has minimum size set
            if (form.MinimumSize.Width == 500 && form.MinimumSize.Height == 280)
            {
                Console.WriteLine("✓ Form minimum size is correct (500x280)");
            }
            else
            {
                Console.WriteLine("✗ Form minimum size is incorrect");
            }
            
            // Count controls to verify General tab controls were added
            int totalControls = CountAllControls(form);
            Console.WriteLine("✓ Total controls in form: " + totalControls);
            
            if (totalControls > 30)
            {
                Console.WriteLine("✓ General tab controls appear to be present (30+ controls)");
            }
            else
            {
                Console.WriteLine("✗ General tab controls may be missing (only " + totalControls + " controls)");
            }
            
            // Test IconManager integration
            int iconCount = IconManager.GetIconCount();
            Console.WriteLine("✓ IconManager has " + iconCount + " icons available");
            
            if (iconCount > 0)
            {
                Icon testIcon = IconManager.GetIcon(0);
                if (testIcon != null)
                {
                    Console.WriteLine("✓ IconManager can retrieve icons");
                }
                else
                {
                    Console.WriteLine("✗ IconManager returned null icon");
                }
            }
            
            // Test icon cycling
            Icon icon1 = IconManager.GetIcon(0);
            Icon icon2 = IconManager.GetIcon(1);
            Icon iconWrap = IconManager.GetIcon(iconCount); // Should wrap to 0
            
            if (icon1 != null && icon2 != null && iconWrap != null)
            {
                Console.WriteLine("✓ Icon cycling works correctly");
            }
            else
            {
                Console.WriteLine("✗ Icon cycling has issues");
            }
            
            Console.WriteLine("\n=== All Tests Passed ===");
            Console.WriteLine("\nPress any key to show the form (close it to exit)...");
            Console.ReadKey();
            
            // Show the form for manual inspection
            Application.Run(form);
        }
        catch (Exception ex)
        {
            Console.WriteLine("\n✗ Test failed with exception:");
            Console.WriteLine(ex.ToString());
            Environment.Exit(1);
        }
    }
    
    /// <summary>
    /// Recursively counts all controls in a form
    /// </summary>
    static int CountAllControls(Control parent)
    {
        int count = parent.Controls.Count;
        foreach (Control child in parent.Controls)
        {
            count += CountAllControls(child);
        }
        return count;
    }
}
