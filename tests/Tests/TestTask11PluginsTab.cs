using System;
using System.Drawing;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test for Task 11: Plugins tab placeholder
/// Verifies that the Plugins tab is hidden but the panel structure exists
/// </summary>
class TestTask11PluginsTab
{
    static void Main()
    {
        Console.WriteLine("=== Task 11: Plugins Tab Placeholder Test ===\n");
        
        // Create test configuration and dependencies
        Configuration testConfig = new Configuration();
        ConfigurationManager configManager = new ConfigurationManager();
        ClipHistory clipHistory = new ClipHistory(100);
        
        // Create the form
        ConfigurationForm form = new ConfigurationForm(testConfig, configManager, clipHistory);
        
        // Force the form to be created (handle created)
        IntPtr handle = form.Handle;
        
        bool allTestsPassed = true;
        
        // Test 1: Verify Plugins tab is NOT in the tab list
        Console.WriteLine("Test 1: Plugins Tab Hidden from Tab List");
        ListBox tabListBox = FindControl<ListBox>(form, "tabListBox");
        if (tabListBox != null)
        {
            bool pluginsTabFound = false;
            for (int i = 0; i < tabListBox.Items.Count; i++)
            {
                if (tabListBox.Items[i].ToString() == "Plugins")
                {
                    pluginsTabFound = true;
                    break;
                }
            }
            
            if (!pluginsTabFound)
            {
                Console.WriteLine("  ✓ Plugins tab is hidden from tab list");
                Console.WriteLine("    - Tab count: " + tabListBox.Items.Count);
                Console.WriteLine("    - Tabs: " + string.Join(", ", GetListBoxItems(tabListBox)));
            }
            else
            {
                Console.WriteLine("  ✗ Plugins tab is still visible in tab list");
                allTestsPassed = false;
            }
        }
        else
        {
            Console.WriteLine("  ✗ Tab ListBox not found");
            allTestsPassed = false;
        }
        
        // Test 2: Verify Plugins panel structure exists
        Console.WriteLine("\nTest 2: Plugins Panel Structure Exists");
        Panel panelPlugins = FindControl<Panel>(form, "panelPlugins");
        
        if (panelPlugins != null)
        {
            Console.WriteLine("  ✓ Plugins panel exists for future use");
            Console.WriteLine("    - Panel location: " + panelPlugins.Location);
            Console.WriteLine("    - Panel size: " + panelPlugins.Size);
        }
        else
        {
            Console.WriteLine("  ✗ Plugins panel not found");
            allTestsPassed = false;
        }
        
        // Test 3: Verify placeholder label exists
        Console.WriteLine("\nTest 3: Placeholder Label Exists");
        if (panelPlugins != null)
        {
            bool titleFound = false;
            bool placeholderFound = false;
            
            foreach (Control control in panelPlugins.Controls)
            {
                if (control is Label)
                {
                    Label label = (Label)control;
                    if (label.Text == "Plugins")
                    {
                        titleFound = true;
                        Console.WriteLine("  ✓ Title label found: '" + label.Text + "'");
                    }
                    else if (label.Text.Contains("Plugin management"))
                    {
                        placeholderFound = true;
                        Console.WriteLine("  ✓ Placeholder label found: '" + label.Text + "'");
                    }
                }
            }
            
            if (!titleFound)
            {
                Console.WriteLine("  ✗ Title label not found");
                allTestsPassed = false;
            }
            
            if (!placeholderFound)
            {
                Console.WriteLine("  ✗ Placeholder label not found");
                allTestsPassed = false;
            }
        }
        
        // Test 4: Verify panel can be switched to programmatically (even though hidden from UI)
        Console.WriteLine("\nTest 4: Panel Can Be Switched To Programmatically");
        if (panelPlugins != null)
        {
            var switchTabMethod = form.GetType().GetMethod("SwitchTab", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (switchTabMethod != null)
            {
                // Switch to Plugins tab programmatically
                switchTabMethod.Invoke(form, new object[] { "Plugins" });
                
                if (panelPlugins.Visible)
                {
                    Console.WriteLine("  ✓ Plugins panel can be switched to programmatically");
                }
                else
                {
                    Console.WriteLine("  ✗ Plugins panel cannot be switched to");
                    allTestsPassed = false;
                }
                
                // Switch back to General
                switchTabMethod.Invoke(form, new object[] { "General" });
            }
            else
            {
                Console.WriteLine("  ✗ SwitchTab method not found");
                allTestsPassed = false;
            }
        }
        
        // Summary
        Console.WriteLine("\n=== Test Summary ===");
        if (allTestsPassed)
        {
            Console.WriteLine("✓ All tests passed!");
            Console.WriteLine("\nTask 11 Requirements Met:");
            Console.WriteLine("  ✓ Placeholder label indicating plugins functionality");
            Console.WriteLine("  ✓ Panel structure set up for future plugin configuration");
            Console.WriteLine("  ✓ Plugin tab hidden from user interface");
        }
        else
        {
            Console.WriteLine("✗ Some tests failed");
        }
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
    
    /// <summary>
    /// Finds a control by field name using reflection
    /// </summary>
    static T FindControl<T>(Form form, string fieldName) where T : Control
    {
        var field = form.GetType().GetField(fieldName, 
            System.Reflection.BindingFlags.NonPublic | 
            System.Reflection.BindingFlags.Instance);
        
        if (field != null)
        {
            return field.GetValue(form) as T;
        }
        return null;
    }
    
    /// <summary>
    /// Gets all items from a ListBox as an array
    /// </summary>
    static string[] GetListBoxItems(ListBox listBox)
    {
        string[] items = new string[listBox.Items.Count];
        for (int i = 0; i < listBox.Items.Count; i++)
        {
            items[i] = listBox.Items[i].ToString();
        }
        return items;
    }
}
