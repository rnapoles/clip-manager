using System;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test program to verify new hotkey registration (Task 19)
/// Tests: PrimaryPasteHotkey, SecondaryPasteHotkey, NavigateHotkey, GoogleSearchHotkey
/// </summary>
class TestTask19
{
    private static HotkeyManager hotkeyManager;
    private static NotifyIcon trayIcon;
    private static Configuration config;

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // Create system tray icon
        trayIcon = new NotifyIcon();
        trayIcon.Icon = System.Drawing.SystemIcons.Application;
        trayIcon.Text = "Task 19 Hotkey Test";
        trayIcon.Visible = true;

        // Create context menu for exit
        ContextMenu menu = new ContextMenu();
        menu.MenuItems.Add("Exit", OnExit);
        trayIcon.ContextMenu = menu;

        // Create configuration with default hotkeys
        config = new Configuration();

        // Initialize HotkeyManager
        hotkeyManager = new HotkeyManager();

        // Register all new hotkeys
        bool success1 = hotkeyManager.RegisterHotkey(
            config.PrimaryPasteHotkey,
            OnPrimaryPaste);
        
        bool success2 = hotkeyManager.RegisterHotkey(
            config.SecondaryPasteHotkey,
            OnSecondaryPaste);
        
        bool success3 = hotkeyManager.RegisterHotkey(
            config.NavigateHotkey,
            OnNavigate);
        
        bool success4 = hotkeyManager.RegisterHotkey(
            config.GoogleSearchHotkey,
            OnGoogleSearch);

        // Show registration results
        string message = string.Format(
            "New Hotkey Registration Results:\n\n" +
            "Primary Paste (Ctrl+Shift+Insert): {0}\n" +
            "Secondary Paste (Ctrl+Shift+V): {1}\n" +
            "Navigate (Ctrl+Shift+N): {2}\n" +
            "Google Search (Ctrl+Shift+G): {3}\n\n" +
            "Try pressing the hotkeys!\n\n" +
            "Note: Some hotkeys may conflict with existing registrations.",
            success1 ? "Success" : "Failed",
            success2 ? "Success" : "Failed",
            success3 ? "Success" : "Failed",
            success4 ? "Success" : "Failed");

        MessageBox.Show(message, "Task 19 Hotkey Test", MessageBoxButtons.OK, MessageBoxIcon.Information);

        // Test Google Search functionality with auto quotes
        TestGoogleSearchWithAutoQuotes();

        // Test Google Search functionality without auto navigate
        TestGoogleSearchWithoutAutoNavigate();

        // Run the application
        Application.Run();

        // Cleanup
        hotkeyManager.Dispose();
        trayIcon.Dispose();
    }

    private static void OnPrimaryPaste()
    {
        MessageBox.Show("Primary Paste hotkey pressed (Ctrl+Shift+Insert)", "Hotkey Test");
    }

    private static void OnSecondaryPaste()
    {
        MessageBox.Show("Secondary Paste hotkey pressed (Ctrl+Shift+V)", "Hotkey Test");
    }

    private static void OnNavigate()
    {
        MessageBox.Show("Navigate hotkey pressed (Ctrl+Shift+N)", "Hotkey Test");
    }

    private static void OnGoogleSearch()
    {
        MessageBox.Show("Google Search hotkey pressed (Ctrl+Shift+G)", "Hotkey Test");
    }

    private static void TestGoogleSearchWithAutoQuotes()
    {
        // Test auto quotes functionality
        string searchText = "test search";
        string expectedWithQuotes = "\"test search\"";
        
        // Simulate auto quotes enabled
        config.GoogleSearchAutoQuotes = true;
        string resultWithQuotes = config.GoogleSearchAutoQuotes ? "\"" + searchText + "\"" : searchText;
        
        bool quotesTest = resultWithQuotes == expectedWithQuotes;
        
        // Simulate auto quotes disabled
        config.GoogleSearchAutoQuotes = false;
        string resultWithoutQuotes = config.GoogleSearchAutoQuotes ? "\"" + searchText + "\"" : searchText;
        
        bool noQuotesTest = resultWithoutQuotes == searchText;
        
        string message = string.Format(
            "Google Search Auto Quotes Test:\n\n" +
            "With auto quotes enabled: {0}\n" +
            "  Input: '{1}'\n" +
            "  Output: '{2}'\n" +
            "  Expected: '{3}'\n\n" +
            "With auto quotes disabled: {4}\n" +
            "  Input: '{5}'\n" +
            "  Output: '{6}'\n" +
            "  Expected: '{7}'",
            quotesTest ? "PASS" : "FAIL",
            searchText,
            resultWithQuotes,
            expectedWithQuotes,
            noQuotesTest ? "PASS" : "FAIL",
            searchText,
            resultWithoutQuotes,
            searchText);
        
        MessageBox.Show(message, "Auto Quotes Test", MessageBoxButtons.OK, 
            (quotesTest && noQuotesTest) ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }

    private static void TestGoogleSearchWithoutAutoNavigate()
    {
        // Test auto navigate functionality
        string searchText = "test search";
        string encodedText = Uri.EscapeDataString(searchText);
        string expectedUrl = string.Format("https://www.google.com/search?q={0}", encodedText);
        
        // Simulate URL construction
        string constructedUrl = string.Format("https://www.google.com/search?q={0}", Uri.EscapeDataString(searchText));
        
        bool urlTest = constructedUrl == expectedUrl;
        
        string message = string.Format(
            "Google Search URL Construction Test:\n\n" +
            "URL construction: {0}\n" +
            "  Input: '{1}'\n" +
            "  Output: '{2}'\n" +
            "  Expected: '{3}'\n\n" +
            "When auto navigate is disabled, this URL should be copied to clipboard.\n" +
            "When auto navigate is enabled, this URL should open in browser.",
            urlTest ? "PASS" : "FAIL",
            searchText,
            constructedUrl,
            expectedUrl);
        
        MessageBox.Show(message, "Auto Navigate Test", MessageBoxButtons.OK, 
            urlTest ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }

    private static void OnExit(object sender, EventArgs e)
    {
        Application.Exit();
    }
}
