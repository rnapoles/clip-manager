using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ClipManager.Models;

namespace ClipManager
{
    /// <summary>
    /// Main application form with system tray icon and clipboard management
    /// </summary>
    public class MainForm : Form
    {
        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private ClipboardMonitor clipboardMonitor;
        private ClipHistory clipHistory;
        private ConfigurationManager configManager;
        private Configuration config;
        private HotkeyManager hotkeyManager;
        private ClipboardWriter clipboardWriter;
        private ClipSetManager clipSetManager;
        
        private static readonly string HistoryFilePath = Path.Combine("data", "history.xml");

        public MainForm()
        {
            // Initialize the form as hidden
            this.WindowState = FormWindowState.Minimized;
            this.ShowInTaskbar = false;
            this.Visible = false;

            // Initialize components
            InitializeComponents();
            
            // Load configuration
            LoadConfiguration();
            
            // Initialize clipboard history
            InitializeClipHistory();
            
            // Initialize clipboard monitor
            InitializeClipboardMonitor();
            
            // Initialize hotkeys
            InitializeHotkeys();
        }

        /// <summary>
        /// Initializes the system tray icon and context menu
        /// </summary>
        private void InitializeComponents()
        {
            // Create the tray icon
            trayIcon = new NotifyIcon();
            trayIcon.Text = "ClipManager";
            trayIcon.Icon = CreateTrayIcon();
            trayIcon.Visible = true;

            // Wire up event handlers
            trayIcon.MouseClick += TrayIcon_MouseClick;

            // Create the context menu (will be rebuilt dynamically)
            trayMenu = new ContextMenuStrip();
        }

        /// <summary>
        /// Creates a simple icon for the system tray
        /// </summary>
        private Icon CreateTrayIcon()
        {
            // Create a simple 16x16 icon with a clipboard symbol
            Bitmap bitmap = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.Transparent);
                
                // Draw a simple clipboard representation
                using (Pen pen = new Pen(Color.White, 2))
                {
                    // Clipboard body
                    g.DrawRectangle(pen, 3, 4, 10, 11);
                    // Clipboard clip
                    g.DrawRectangle(pen, 6, 2, 4, 3);
                }
            }

            IntPtr hIcon = bitmap.GetHicon();
            Icon icon = Icon.FromHandle(hIcon);
            
            return icon;
        }

        /// <summary>
        /// Loads configuration from disk
        /// </summary>
        private void LoadConfiguration()
        {
            configManager = new ConfigurationManager();
            config = configManager.Load();
        }

        /// <summary>
        /// Initializes the clipboard history with configured maximum size
        /// </summary>
        private void InitializeClipHistory()
        {
            clipHistory = new ClipHistory(config.MaxClipCount);
            clipSetManager = new ClipSetManager();
            
            // Subscribe to auto-save event
            clipHistory.AutoSaveRequested += ClipHistory_AutoSaveRequested;
            
            // Auto-load history from file
            AutoLoadHistory();
        }

        /// <summary>
        /// Initializes and starts the clipboard monitor
        /// </summary>
        private void InitializeClipboardMonitor()
        {
            clipboardMonitor = new ClipboardMonitor();
            clipboardWriter = new ClipboardWriter(clipboardMonitor);
            
            // Subscribe to clipboard changes
            clipboardMonitor.ClipboardChanged += ClipboardMonitor_ClipboardChanged;
            
            // Start monitoring
            clipboardMonitor.StartMonitoring();
        }

        /// <summary>
        /// Initializes global hotkeys
        /// </summary>
        private void InitializeHotkeys()
        {
            hotkeyManager = new HotkeyManager();
            
            // Register show clips hotkey
            if (config.ShowClipsHotkey != null)
            {
                bool success = hotkeyManager.RegisterHotkey(
                    config.ShowClipsHotkey,
                    () => ShowClipList()
                );
                
                if (!success)
                {
                    Console.WriteLine("Failed to register show clips hotkey");
                }
            }

            // Register search hotkey
            if (config.SearchHotkey != null)
            {
                bool success = hotkeyManager.RegisterHotkey(
                    config.SearchHotkey,
                    () => ShowSearchDialog()
                );
                
                if (!success)
                {
                    Console.WriteLine("Failed to register search hotkey");
                }
            }

            // Register online search hotkey
            if (config.OnlineSearchHotkey != null)
            {
                bool success = hotkeyManager.RegisterHotkey(
                    config.OnlineSearchHotkey,
                    () => PerformOnlineSearch()
                );
                
                if (!success)
                {
                    Console.WriteLine("Failed to register online search hotkey");
                }
            }
        }

        /// <summary>
        /// Handles clipboard change events
        /// </summary>
        private void ClipboardMonitor_ClipboardChanged(object sender, ClipItem item)
        {
            if (item == null)
            {
                return;
            }

            // Check if we should ignore this content type based on configuration
            if (item.ContentType == ClipContentType.Text && config.IgnoreText)
            {
                return;
            }

            if (item.ContentType == ClipContentType.Bitmap && config.IgnoreBitmap)
            {
                return;
            }

            // Add to history
            clipHistory.AddClip(item);
        }

        /// <summary>
        /// Handles tray icon mouse clicks
        /// </summary>
        private void TrayIcon_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Left click - show recent clips
                ShowClipList();
            }
            else if (e.Button == MouseButtons.Right)
            {
                // Right click - show context menu with clips
                BuildAndShowContextMenu();
            }
        }

        /// <summary>
        /// Builds and shows the context menu with recent clips
        /// </summary>
        private void BuildAndShowContextMenu()
        {
            // Clear existing items
            trayMenu.Items.Clear();

            // Add recent clips at the top
            var clips = clipHistory.GetClips();
            int maxItems = Math.Min(clips.Count, config.MaxTrayMenuItems);

            if (maxItems > 0)
            {
                for (int i = 0; i < maxItems; i++)
                {
                    ClipItem clip = clips[i];
                    string preview = clip.GetPreview(50);
                    
                    ToolStripMenuItem clipItem = new ToolStripMenuItem(preview);
                    
                    // Capture the clip in a closure for the click handler
                    ClipItem capturedClip = clip;
                    clipItem.Click += (s, e) => OnClipSelected(capturedClip);
                    
                    trayMenu.Items.Add(clipItem);
                }

                // Add separator after clips
                trayMenu.Items.Add(new ToolStripSeparator());
            }

            // Add standard menu items
            ToolStripMenuItem configItem = new ToolStripMenuItem("Configuration");
            configItem.Click += ConfigItem_Click;
            trayMenu.Items.Add(configItem);

            ToolStripMenuItem saveClipSetItem = new ToolStripMenuItem("Save Clip Set");
            saveClipSetItem.Click += SaveClipSetItem_Click;
            trayMenu.Items.Add(saveClipSetItem);

            ToolStripMenuItem loadClipSetItem = new ToolStripMenuItem("Load Clip Set");
            loadClipSetItem.Click += LoadClipSetItem_Click;
            trayMenu.Items.Add(loadClipSetItem);

            trayMenu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem exitItem = new ToolStripMenuItem("Exit");
            exitItem.Click += ExitItem_Click;
            trayMenu.Items.Add(exitItem);

            // Show the menu at cursor position
            trayMenu.Show(Cursor.Position);
        }

        /// <summary>
        /// Shows the list of recent clips
        /// </summary>
        private void ShowClipList()
        {
            // Create a temporary context menu for clips
            ContextMenuStrip clipMenu = new ContextMenuStrip();

            var clips = clipHistory.GetClips();
            
            if (clips.Count == 0)
            {
                ToolStripMenuItem emptyItem = new ToolStripMenuItem("No clips available");
                emptyItem.Enabled = false;
                clipMenu.Items.Add(emptyItem);
            }
            else
            {
                // Use configured max tray menu items
                int displayCount = Math.Min(clips.Count, config.MaxTrayMenuItems);
                
                for (int i = 0; i < displayCount; i++)
                {
                    ClipItem clip = clips[i];
                    string preview = clip.GetPreview(50);
                    
                    ToolStripMenuItem clipItem = new ToolStripMenuItem(preview);
                    
                    // Capture the clip in a closure for the click handler
                    ClipItem capturedClip = clip;
                    clipItem.Click += (s, e) => OnClipSelected(capturedClip);
                    
                    clipMenu.Items.Add(clipItem);
                }
            }

            // Show the menu at cursor position
            clipMenu.Show(Cursor.Position);
        }

        /// <summary>
        /// Handles clip selection from the menu
        /// </summary>
        private void OnClipSelected(ClipItem clip)
        {
            if (clip != null)
            {
                bool success = clipboardWriter.WriteToClipboard(clip);
                
                if (!success)
                {
                    MessageBox.Show(
                        "Failed to write clip to clipboard. The clipboard may be locked by another application.",
                        "ClipManager",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
        }

        /// <summary>
        /// Shows the search dialog
        /// </summary>
        private void ShowSearchDialog()
        {
            SearchForm searchForm = new SearchForm(clipHistory, clipboardWriter);
            searchForm.ShowDialog();
        }

        /// <summary>
        /// Performs online search using current clipboard content or most recent clip
        /// </summary>
        private void PerformOnlineSearch()
        {
            string searchText = GetSearchText();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show(
                    "No text available for search. Please copy some text to the clipboard first.",
                    "ClipManager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            // Construct Google search URL
            string encodedSearchText = Uri.EscapeDataString(searchText);
            string searchUrl = string.Format("https://www.google.com/search?q={0}", encodedSearchText);

            try
            {
                // Launch browser with search URL
                System.Diagnostics.Process.Start(searchUrl);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format("Failed to launch browser: {0}", ex.Message),
                    "ClipManager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        /// <summary>
        /// Gets text for online search from current clipboard or most recent clip
        /// </summary>
        /// <returns>Text to search for, or null if no text available</returns>
        private string GetSearchText()
        {
            // First, try to get current clipboard content
            try
            {
                ClipItem currentClip = clipboardMonitor.GetClipboardContent();
                if (currentClip != null && currentClip.ContentType == ClipContentType.Text)
                {
                    return currentClip.TextContent;
                }
            }
            catch
            {
                // Clipboard access failed, fall through to history
            }

            // If clipboard is empty or contains non-text, try most recent text clip from history
            var clips = clipHistory.GetClips();
            foreach (var clip in clips)
            {
                if (clip.ContentType == ClipContentType.Text && !string.IsNullOrWhiteSpace(clip.TextContent))
                {
                    return clip.TextContent;
                }
            }

            return null;
        }

        /// <summary>
        /// Handles configuration menu item click
        /// </summary>
        private void ConfigItem_Click(object sender, EventArgs e)
        {
            // Show configuration dialog
            ConfigurationForm configForm = new ConfigurationForm(config, configManager, clipHistory);
            DialogResult result = configForm.ShowDialog();

            if (result == DialogResult.OK)
            {
                // Reload configuration
                config = configManager.Load();

                // Update clipboard history max count
                clipHistory.SetMaxClipCount(config.MaxClipCount);

                // Show success message
                trayIcon.ShowBalloonTip(
                    2000,
                    "ClipManager",
                    "Configuration saved successfully.",
                    ToolTipIcon.Info
                );
            }
        }

        /// <summary>
        /// Handles save clip set menu item click
        /// </summary>
        private void SaveClipSetItem_Click(object sender, EventArgs e)
        {
            // Get current clips from history
            var clips = clipHistory.GetClips();

            if (clips.Count == 0)
            {
                MessageBox.Show(
                    "No clips available to save. Please copy some content to the clipboard first.",
                    "ClipManager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            // Show save file dialog
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Title = "Save Clip Set";
            saveDialog.Filter = "Clip Set Files (*.xml)|*.xml|All Files (*.*)|*.*";
            saveDialog.DefaultExt = "xml";
            saveDialog.InitialDirectory = clipSetManager.GetDefaultClipSetPath();
            saveDialog.FileName = "ClipSet_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

            DialogResult result = saveDialog.ShowDialog();

            if (result == DialogResult.OK)
            {
                // Save the clip set
                bool success = clipSetManager.SaveClipSet(saveDialog.FileName, clips);

                if (success)
                {
                    MessageBox.Show(
                        "Clip set saved successfully.",
                        "ClipManager",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    MessageBox.Show(
                        "Failed to save clip set. Please check the file path and try again.",
                        "ClipManager",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        /// <summary>
        /// Handles load clip set menu item click
        /// </summary>
        private void LoadClipSetItem_Click(object sender, EventArgs e)
        {
            // Show open file dialog
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Title = "Load Clip Set";
            openDialog.Filter = "Clip Set Files (*.xml)|*.xml|All Files (*.*)|*.*";
            openDialog.DefaultExt = "xml";
            openDialog.InitialDirectory = clipSetManager.GetDefaultClipSetPath();

            DialogResult result = openDialog.ShowDialog();

            if (result == DialogResult.OK)
            {
                // Load the clip set
                List<ClipItem> loadedClips = clipSetManager.LoadClipSet(openDialog.FileName);

                if (loadedClips != null)
                {
                    // Replace current history with loaded clips
                    clipHistory.Clear();
                    
                    foreach (var clip in loadedClips)
                    {
                        clipHistory.AddClip(clip);
                    }

                    MessageBox.Show(
                        string.Format("Clip set loaded successfully. {0} clips restored.", loadedClips.Count),
                        "ClipManager",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    MessageBox.Show(
                        "Failed to load clip set. The file may be corrupted or in an invalid format.",
                        "ClipManager",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        /// <summary>
        /// Handles exit menu item click
        /// </summary>
        private void ExitItem_Click(object sender, EventArgs e)
        {
            // Close the form, which will trigger OnFormClosing for cleanup
            this.Close();
        }

        /// <summary>
        /// Auto-loads clipboard history from ./data/history.xml on startup
        /// </summary>
        private void AutoLoadHistory()
        {
            try
            {
                if (File.Exists(HistoryFilePath))
                {
                    List<ClipItem> loadedClips = clipSetManager.LoadClipSet(HistoryFilePath);
                    
                    if (loadedClips != null && loadedClips.Count > 0)
                    {
                        // Load clips into history
                        foreach (var clip in loadedClips)
                        {
                            clipHistory.AddClip(clip);
                        }
                        
                        // Reset the auto-save counter since we just loaded
                        clipHistory.ResetAutoSaveCounter();
                        
                        Console.WriteLine("Auto-loaded {0} clips from history", loadedClips.Count);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to auto-load history: {0}", ex.Message);
                // Continue without history - not a critical error
            }
        }

        /// <summary>
        /// Auto-saves clipboard history to ./data/history.xml
        /// </summary>
        private void AutoSaveHistory()
        {
            try
            {
                // Ensure data directory exists
                string directory = Path.GetDirectoryName(HistoryFilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var clips = clipHistory.GetClips();
                bool success = clipSetManager.SaveClipSet(HistoryFilePath, clips);
                
                if (success)
                {
                    clipHistory.ResetAutoSaveCounter();
                    Console.WriteLine("Auto-saved {0} clips to history", clips.Count);
                }
                else
                {
                    Console.WriteLine("Failed to auto-save history");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error during auto-save: {0}", ex.Message);
                // Continue - not a critical error
            }
        }

        /// <summary>
        /// Handles auto-save event triggered every 10 clipboard changes
        /// </summary>
        private void ClipHistory_AutoSaveRequested(object sender, EventArgs e)
        {
            AutoSaveHistory();
        }

        /// <summary>
        /// Cleanup resources when form is closing
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Auto-save history before exit
            AutoSaveHistory();
            
            // Stop clipboard monitoring
            if (clipboardMonitor != null)
            {
                clipboardMonitor.StopMonitoring();
                clipboardMonitor.Dispose();
            }

            // Unregister hotkeys
            if (hotkeyManager != null)
            {
                hotkeyManager.UnregisterAll();
                hotkeyManager.Dispose();
            }

            // Hide and dispose tray icon
            if (trayIcon != null)
            {
                trayIcon.Visible = false;
                trayIcon.Dispose();
            }

            base.OnFormClosing(e);
            
            // Ensure application exits
            Application.Exit();
        }

        /// <summary>
        /// Application entry point
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            MainForm mainForm = new MainForm();
            Application.Run(mainForm);
        }
    }
}
