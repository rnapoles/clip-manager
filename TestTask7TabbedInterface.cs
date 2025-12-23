using System;
using System.Drawing;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test for Task 7: Tabbed interface implementation
/// Tests tab navigation, panel switching, and visual highlighting
/// </summary>
class TestTask7TabbedInterface
{
    static void Main()
    {
        Console.WriteLine("=== Task 7: Tabbed Interface Test ===\n");
        
        // Create test configuration and dependencies
        Configuration testConfig = new Configuration();
        ConfigurationManager configManager = new ConfigurationManager();
        ClipHistory clipHistory = new ClipHistory(100);
        
        // Create the form
        ConfigurationForm form = new ConfigurationForm(testConfig, configManager, clipHistory);
        
        // Force the form to be created (handle created)
        IntPtr handle = form.Handle; // This forces handle creation
        
        // Test 1: Verify form dimensions
        Console.WriteLine("Test 1: Form Dimensions");
        if (form.Width == 1024 && form.Height == 600)
        {
            Console.WriteLine("  ✓ Form dimensions are 1024x600");
        }
        else
        {
            Console.WriteLine("  ✗ Form dimensions incorrect: " + form.Width + "x" + form.Height);
        }
        
        // Test 2: Verify tab controls exist
        Console.WriteLine("\nTest 2: Tab Controls Existence");
        ListBox tabListBox = FindControl<ListBox>(form, "tabListBox");
        if (tabListBox != null)
        {
            Console.WriteLine("  ✓ Tab ListBox found");
            Console.WriteLine("    - Items count: " + tabListBox.Items.Count);
            Console.WriteLine("    - Items: " + string.Join(", ", GetListBoxItems(tabListBox)));
        }
        else
        {
            Console.WriteLine("  ✗ Tab ListBox not found");
        }
        
        // Test 3: Verify panels exist
        Console.WriteLine("\nTest 3: Panel Controls Existence");
        Panel panelGeneral = FindControl<Panel>(form, "panelGeneral");
        Panel panelHotkeys = FindControl<Panel>(form, "panelHotkeys");
        Panel panelPopup = FindControl<Panel>(form, "panelPopup");
        Panel panelPlugins = FindControl<Panel>(form, "panelPlugins");
        
        if (panelGeneral != null)
            Console.WriteLine("  ✓ General panel found");
        else
            Console.WriteLine("  ✗ General panel not found");
            
        if (panelHotkeys != null)
            Console.WriteLine("  ✓ Hotkeys panel found");
        else
            Console.WriteLine("  ✗ Hotkeys panel not found");
            
        if (panelPopup != null)
            Console.WriteLine("  ✓ Popup panel found");
        else
            Console.WriteLine("  ✗ Popup panel not found");
            
        if (panelPlugins != null)
            Console.WriteLine("  ✓ Plugins panel found");
        else
            Console.WriteLine("  ✗ Plugins panel not found");
        
        // Test 4: Verify button bar
        Console.WriteLine("\nTest 4: Button Bar");
        Button btnOK = FindControl<Button>(form, "btnOK");
        Button btnCancel = FindControl<Button>(form, "btnCancel");
        Button btnApply = FindControl<Button>(form, "btnApply");
        Button btnExitClipX = FindControl<Button>(form, "btnExitClipX");
        
        if (btnOK != null)
            Console.WriteLine("  ✓ OK button found");
        else
            Console.WriteLine("  ✗ OK button not found");
            
        if (btnCancel != null)
            Console.WriteLine("  ✓ Cancel button found");
        else
            Console.WriteLine("  ✗ Cancel button not found");
            
        if (btnApply != null)
            Console.WriteLine("  ✓ Apply button found");
        else
            Console.WriteLine("  ✗ Apply button not found");
            
        if (btnExitClipX != null)
            Console.WriteLine("  ✓ Exit ClipX button found");
        else
            Console.WriteLine("  ✗ Exit ClipX button not found");
        
        // Test 5: Verify default tab is General
        Console.WriteLine("\nTest 5: Default Tab Selection");
        if (tabListBox != null && panelGeneral != null)
        {
            if (panelGeneral.Visible)
            {
                Console.WriteLine("  ✓ General panel is visible by default");
            }
            else
            {
                Console.WriteLine("  ✗ General panel is not visible by default");
            }
            
            if (tabListBox.SelectedItem != null && tabListBox.SelectedItem.ToString() == "General")
            {
                Console.WriteLine("  ✓ General tab is selected by default");
            }
            else
            {
                Console.WriteLine("  ✗ General tab is not selected by default");
            }
        }
        
        // Test 6: Test tab switching programmatically
        Console.WriteLine("\nTest 6: Tab Switching");
        if (tabListBox != null)
        {
            // Get the SwitchTab method using reflection
            var switchTabMethod = form.GetType().GetMethod("SwitchTab", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            // Switch to Hotkeys tab
            switchTabMethod.Invoke(form, new object[] { "Hotkeys" });
            Console.WriteLine("DEBUG TEST: After SwitchTab, panelHotkeys.Visible = " + panelHotkeys.Visible);
            Console.WriteLine("DEBUG TEST: After SwitchTab, panelGeneral.Visible = " + panelGeneral.Visible);
            
            if (panelHotkeys != null && panelHotkeys.Visible && !panelGeneral.Visible)
            {
                Console.WriteLine("  ✓ Switching to Hotkeys tab works");
            }
            else
            {
                Console.WriteLine("  ✗ Switching to Hotkeys tab failed (Hotkeys visible: " + (panelHotkeys != null ? panelHotkeys.Visible.ToString() : "null") + ", General visible: " + (panelGeneral != null ? panelGeneral.Visible.ToString() : "null") + ")");
            }
            
            // Switch to Popup tab
            switchTabMethod.Invoke(form, new object[] { "Popup" });
            
            if (panelPopup != null && panelPopup.Visible && !panelHotkeys.Visible)
            {
                Console.WriteLine("  ✓ Switching to Popup tab works");
            }
            else
            {
                Console.WriteLine("  ✗ Switching to Popup tab failed (Popup visible: " + (panelPopup != null ? panelPopup.Visible.ToString() : "null") + ", Hotkeys visible: " + (panelHotkeys != null ? panelHotkeys.Visible.ToString() : "null") + ")");
            }
            
            // Switch to Plugins tab
            switchTabMethod.Invoke(form, new object[] { "Plugins" });
            
            if (panelPlugins != null && panelPlugins.Visible && !panelPopup.Visible)
            {
                Console.WriteLine("  ✓ Switching to Plugins tab works");
            }
            else
            {
                Console.WriteLine("  ✗ Switching to Plugins tab failed (Plugins visible: " + (panelPlugins != null ? panelPlugins.Visible.ToString() : "null") + ", Popup visible: " + (panelPopup != null ? panelPopup.Visible.ToString() : "null") + ")");
            }
            
            // Switch back to General
            switchTabMethod.Invoke(form, new object[] { "General" });
            
            if (panelGeneral != null && panelGeneral.Visible && !panelPlugins.Visible)
            {
                Console.WriteLine("  ✓ Switching back to General tab works");
            }
            else
            {
                Console.WriteLine("  ✗ Switching back to General tab failed (General visible: " + (panelGeneral != null ? panelGeneral.Visible.ToString() : "null") + ", Plugins visible: " + (panelPlugins != null ? panelPlugins.Visible.ToString() : "null") + ")");
            }
        }
        
        Console.WriteLine("\n=== Test Complete ===");
        Console.WriteLine("\nPress any key to show the form visually...");
        Console.ReadKey();
        
        // Show the form for visual inspection
        Application.Run(form);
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
