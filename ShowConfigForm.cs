using System;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Simple launcher to show the improved ConfigurationForm UI
/// </summary>
class ShowConfigForm
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        
        // Create test configuration and dependencies
        Configuration testConfig = new Configuration();
        ConfigurationManager configManager = new ConfigurationManager();
        ClipHistory clipHistory = new ClipHistory(100);
        
        // Create and show the form
        ConfigurationForm form = new ConfigurationForm(testConfig, configManager, clipHistory);
        Application.Run(form);
    }
}
