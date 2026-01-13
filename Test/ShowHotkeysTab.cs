using System;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Visual test to show the Hotkeys tab implementation
/// </summary>
class ShowHotkeysTab
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        
        // Create test configuration
        Configuration config = new Configuration();
        ConfigurationManager configManager = new ConfigurationManager();
        ClipHistory clipHistory = new ClipHistory(100);
        
        // Create and show the configuration form
        ConfigurationForm form = new ConfigurationForm(config, configManager, clipHistory);
        
        // Use reflection to switch to Hotkeys tab
        var switchTabMethod = typeof(ConfigurationForm).GetMethod("SwitchTab", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        switchTabMethod.Invoke(form, new object[] { "Hotkeys" });
        
        Console.WriteLine("Opening ConfigurationForm with Hotkeys tab selected...");
        Console.WriteLine("You should see:");
        Console.WriteLine("- 5 HotkeyInputControl fields for different hotkeys");
        Console.WriteLine("- 2 CheckBoxes for Google Search options (Auto quotes and Auto navigate)");
        Console.WriteLine("- All hotkeys should be pre-populated with default values");
        Console.WriteLine("\nClick on any hotkey field and press a key combination to test hotkey capture.");
        
        Application.Run(form);
    }
}
