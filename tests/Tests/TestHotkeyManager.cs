using System;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test program to verify HotkeyManager functionality
/// </summary>
class TestHotkeyManager
{
    private static HotkeyManager hotkeyManager;
    private static NotifyIcon trayIcon;

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // Create system tray icon
        trayIcon = new NotifyIcon();
        trayIcon.Icon = System.Drawing.SystemIcons.Application;
        trayIcon.Text = "HotkeyManager Test";
        trayIcon.Visible = true;

        // Create context menu for exit
        ContextMenu menu = new ContextMenu();
        menu.MenuItems.Add("Exit", OnExit);
        trayIcon.ContextMenu = menu;

        // Initialize HotkeyManager
        hotkeyManager = new HotkeyManager();

        // Register default hotkeys
        bool success1 = hotkeyManager.RegisterHotkey(
            Keys.V, 
            KeyModifiers.Control | KeyModifiers.Shift, 
            OnShowClips);
        
        bool success2 = hotkeyManager.RegisterHotkey(
            Keys.F, 
            KeyModifiers.Control | KeyModifiers.Shift, 
            OnSearch);
        
        bool success3 = hotkeyManager.RegisterHotkey(
            Keys.S, 
            KeyModifiers.Control | KeyModifiers.Shift, 
            OnOnlineSearch);

        // Show registration results
        string message = string.Format(
            "Hotkey Registration Results:\n" +
            "Ctrl+Shift+V (Show Clips): {0}\n" +
            "Ctrl+Shift+F (Search): {1}\n" +
            "Ctrl+Shift+S (Online Search): {2}\n\n" +
            "Try pressing the hotkeys!",
            success1 ? "Success" : "Failed",
            success2 ? "Success" : "Failed",
            success3 ? "Success" : "Failed");

        MessageBox.Show(message, "HotkeyManager Test", MessageBoxButtons.OK, MessageBoxIcon.Information);

        // Run the application
        Application.Run();

        // Cleanup
        hotkeyManager.Dispose();
        trayIcon.Dispose();
    }

    private static void OnShowClips()
    {
        MessageBox.Show("Show Clips hotkey pressed (Ctrl+Shift+V)", "Hotkey Test");
    }

    private static void OnSearch()
    {
        MessageBox.Show("Search hotkey pressed (Ctrl+Shift+F)", "Hotkey Test");
    }

    private static void OnOnlineSearch()
    {
        MessageBox.Show("Online Search hotkey pressed (Ctrl+Shift+S)", "Hotkey Test");
    }

    private static void OnExit(object sender, EventArgs e)
    {
        Application.Exit();
    }
}
