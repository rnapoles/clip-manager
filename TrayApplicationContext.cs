using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using ClipManager.Models;

namespace ClipManager
{

    /// <summary>
    /// Application context for tray-only application
    /// </summary>
    public class TrayApplicationContext : ApplicationContext
    {
        //private MainForm mainForm;
        
        // 1. Define Win32 Constants
        private const int SW_RESTORE = 9;
        private const int GWL_EXSTYLE = -20;
        private const int SW_HIDE = 0;
        private const int SW_SHOW = 5;
        private const uint WS_EX_TOOLWINDOW = 0x00000080;
        private const uint WS_EX_APPWINDOW = 0x00040000;
        private const uint WS_EX_NOACTIVATE = 0x08000000;
        private const uint WM_PASTE = 0x0302;
      
        // 2. Import Win32 API Functions

        // Win32 API imports for forcing focus
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
        
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();
        
        [DllImport("user32.dll")]
        private static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);
        
        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr ProcessId);
        
        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentThreadId();

        [DllImport("user32.dll")]
        public static extern IntPtr SetActiveWindow(IntPtr hWnd);

        [DllImport("User32.DLL")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        private NotifyIcon trayIcon;
        private ContextMenuStripEx trayMenu;
        private ContextMenuStripEx currentClipMenu;
        private ClipboardMonitor clipboardMonitor;
        private ClipHistory clipHistory;
        private ConfigurationManager configManager;
        private Configuration config;
        private HotkeyManager hotkeyManager;
        private ClipboardWriter clipboardWriter;
        private ClipSetManager clipSetManager;
        private HistoryManager historyManager;
        private System.Windows.Forms.Timer menuCloseTimer;
        private SearchForm searchForm;
        private AddFixedItemDialog addFixedItemDialog;
        private ManageFixedItemsDialog manageFixedItemsDialog;
        private Control menuOwner; // Hidden control to own context menus

        public TrayApplicationContext()
        {
            // Initialize the form as completely hidden - no size, no visibility
            /*
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Minimized;
            this.ShowInTaskbar = false;
            this.Visible = false;
            this.Size = new Size(0, 0);
            this.Opacity = 0;
            */
			
            Application.ApplicationExit += OnApplicationExit;
		
            // Force handle creation with proper window styles before anything else
            // This ensures WS_EX_TOOLWINDOW is set from the start
            /*if (!this.IsHandleCreated)
            {
                this.CreateHandle();
            }*/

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
        /// Override CreateParams to set extended window style to prevent taskbar appearance
        /// </summary>
        /*protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // Set WS_EX_TOOLWINDOW to hide from taskbar and remove WS_EX_APPWINDOW
                // Also add WS_EX_NOACTIVATE to prevent activation
                cp.ExStyle |= (int)(WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE);
                cp.ExStyle &= ~(int)WS_EX_APPWINDOW;
                return cp;
            }
        }*/

        /// <summary>
        /// Override SetVisibleCore to prevent the form from ever being shown
        /// </summary>
        /*protected override void SetVisibleCore(bool value)
        {
            // Prevent the form from being shown
            base.SetVisibleCore(false);
        }*/

        /// <summary>
        /// Initializes the system tray icon and context menu
        /// </summary>
        private void InitializeComponents()
        {
            // Create a hidden control to own the context menus
            // This prevents the MainForm from appearing in the taskbar
            menuOwner = new Control();
            menuOwner.Visible = false;
            //this.Controls.Add(menuOwner);
            
            // Create the tray icon
            trayIcon = new NotifyIcon();
            trayIcon.Text = "ClipManager";
            trayIcon.Icon = CreateTrayIcon();
            trayIcon.Visible = true;

            // Wire up event handlers
            trayIcon.MouseClick += TrayIcon_MouseClick;

            // Create the context menu (will be rebuilt dynamically)
            trayMenu = new ContextMenuStripEx();
            trayMenu.Renderer = new CustomToolStripProfessionalRenderer();

            // Configure menu to close when clicking outside
            trayMenu.AutoClose = true;
            
            // Add opened/closed event handlers to manage timer
            //trayMenu.Opening += (s, e) => EnsureHiddenFromTaskbar(); // Reapply styles before showing
            trayMenu.Opened += (s, e) => StartMenuCloseMonitoring();
            trayMenu.Closed += (s, e) => StopMenuCloseMonitoring();
            
            // Create timer for monitoring menu focus
            menuCloseTimer = new System.Windows.Forms.Timer();
            menuCloseTimer.Interval = 100; // Check every 100ms
            menuCloseTimer.Tick += MenuCloseTimer_Tick;
            
            // Ensure the window style is set correctly after handle creation
            //EnsureHiddenFromTaskbar();
        }

        /// <summary>
        /// Ensures the window is hidden from taskbar using Win32 API
        /// </summary>
        /*private void EnsureHiddenFromTaskbar()
        {
            if (this.IsHandleCreated)
            {
                IntPtr hWnd = this.Handle;
                
                // Hide the window first
                ShowWindow(hWnd, SW_HIDE);
                
                // Get current extended style
                int currentStyle = GetWindowLong(hWnd, GWL_EXSTYLE);
                
                // Set WS_EX_TOOLWINDOW and remove WS_EX_APPWINDOW
                int newStyle = (int)((currentStyle | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE) & ~WS_EX_APPWINDOW);
                
                // Apply the new style
                SetWindowLong(hWnd, GWL_EXSTYLE, newStyle);
                
                // Show the window again (it will remain hidden due to Visible = false)
                ShowWindow(hWnd, SW_HIDE);
            }
        }*/

        /// <summary>
        /// <summary>
        /// Starts monitoring for menu close conditions
        /// </summary>
        private void StartMenuCloseMonitoring()
        {
            menuCloseTimer.Start();
        }

        /// <summary>
        /// Stops monitoring for menu close conditions
        /// </summary>
        private void StopMenuCloseMonitoring()
        {
            menuCloseTimer.Stop();
        }

        /// <summary>
        /// Timer tick handler to check if menu should be closed
        /// </summary>
        private void MenuCloseTimer_Tick(object sender, EventArgs e)
        {
            // Check if tray menu is visible
            if (trayMenu != null && trayMenu.Visible)
            {
                // Get current mouse position
                Point mousePos = Control.MousePosition;
                
                // Get menu bounds
                Rectangle menuBounds = new Rectangle(trayMenu.Location, trayMenu.Size);
                
                // Check if mouse is outside menu and a mouse button is pressed
                if (!menuBounds.Contains(mousePos))
                {
                    // Check if left or right mouse button is pressed
                    if (Control.MouseButtons == MouseButtons.Left || 
                        Control.MouseButtons == MouseButtons.Right)
                    {
                        trayMenu.Close();
                    }
                }
            }
            
            // Check if clip menu is visible
            if (currentClipMenu != null && currentClipMenu.Visible)
            {
                // Get current mouse position
                Point mousePos = Control.MousePosition;
                
                // Get menu bounds
                Rectangle menuBounds = new Rectangle(currentClipMenu.Location, currentClipMenu.Size);
                
                // Check if mouse is outside menu and a mouse button is pressed
                if (!menuBounds.Contains(mousePos))
                {
                    // Check if left or right mouse button is pressed
                    if (Control.MouseButtons == MouseButtons.Left || 
                        Control.MouseButtons == MouseButtons.Right)
                    {
                        currentClipMenu.Close();
                    }
                }
            }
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
            string errorMessage;
            config = configManager.Load(out errorMessage);
            
            // Display error message if load failed
            if (!string.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show(
                    errorMessage,
                    "Configuration Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            
            // Update tray icon to match configured selection
            RefreshTrayIcon();
        }

        /// <summary>
        /// Initializes the clipboard history with configured maximum size
        /// </summary>
        private void InitializeClipHistory()
        {
            clipHistory = new ClipHistory(config.MaxClipCount);
            clipSetManager = new ClipSetManager();
            historyManager = new HistoryManager(clipSetManager, config);
            
            // Subscribe to auto-save event
            clipHistory.AutoSaveRequested += ClipHistory_AutoSaveRequested;
            
            // Auto-load history from file using HistoryManager
            historyManager.LoadHistory(clipHistory);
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
                    () => ShowClipListMenu()
                );
                
                if (!success)
                {
                    MessageBox.Show("Failed to register show clips hotkey");
                }
            }

            // Register search hotkey
            if (config.SearchHotkey != null)
            {
                bool success = hotkeyManager.RegisterHotkey(
                    config.SearchHotkey,
                    () => ShowSearchDialog(config.AddSearchItemWithHotkey)
                );
                
                if (!success)
                {
                    MessageBox.Show("Failed to register search hotkey");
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
                    MessageBox.Show("Failed to register online search hotkey");
                }
            }

            // Register primary paste hotkey
            if (config.PrimaryPasteHotkey != null)
            {
                bool success = hotkeyManager.RegisterHotkey(
                    config.PrimaryPasteHotkey,
                    () => PerformPrimaryPaste()
                );
                
                if (!success)
                {
                    MessageBox.Show("Failed to register primary paste hotkey");
                }
            }

            // Register secondary paste hotkey
            if (config.SecondaryPasteHotkey != null)
            {
                bool success = hotkeyManager.RegisterHotkey(
                    config.SecondaryPasteHotkey,
                    () => PerformSecondaryPaste()
                );
                
                if (!success)
                {
                    MessageBox.Show("Failed to register secondary paste hotkey");
                }
            }

            // Register navigate hotkey
            if (config.NavigateHotkey != null)
            {
                bool success = hotkeyManager.RegisterHotkey(
                    config.NavigateHotkey,
                    () => PerformNavigate()
                );
                
                if (!success)
                {
                    MessageBox.Show("Failed to register navigate hotkey");
                }
            }

            // Register Google search hotkey
            if (config.GoogleSearchHotkey != null)
            {
                bool success = hotkeyManager.RegisterHotkey(
                    config.GoogleSearchHotkey,
                    () => PerformGoogleSearch()
                );
                
                if (!success)
                {
                    MessageBox.Show("Failed to register Google search hotkey");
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

            if (item.ContentType == ClipContentType.FileList && config.IgnoreFileList)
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
                ShowClipListMenu();
            }
            else if (e.Button == MouseButtons.Right)
            {
                // Right click - show context menu with clips
                BuildAndShowContextMenu();
                //trayIcon.ContextMenuStrip = trayMenu;
            }
        }

        /// <summary>
        /// Builds and shows the context menu with recent clips
        /// </summary>
        private void BuildAndShowContextMenu()
        {
            // Clear existing items
            trayMenu.Items.Clear();

            // Create Clipboard submenu
            ToolStripMenuItem clipboardSubmenu = new ToolStripMenuItem("📋 Clipboard");
            //clipboardSubmenu.Font = new Font("Segoe UI Emoji", 12, FontStyle.Bold);
            // toolStripMenuItem1.Text = "Save 💾";

            // Try to get current clipboard content
            ClipItem currentClipboard = null;
            try
            {
                currentClipboard = clipboardMonitor.GetClipboardContent();
            }
            catch
            {
                // Ignore clipboard access errors
            }

            // Add current clipboard as first item in submenu if available
            if (currentClipboard != null)
            {
                ToolStripMenuItem currentItem = CreateMenuItemForClip(currentClipboard, true);
                currentItem.Font = new Font(currentItem.Font, FontStyle.Bold); // Make it bold
                
                ClipItem capturedClip = currentClipboard;
                currentItem.Click += (s, e) => OnClipSelected(capturedClip);
                
                clipboardSubmenu.DropDownItems.Add(currentItem);
                clipboardSubmenu.DropDownItems.Add(new ToolStripSeparator());
            }

            // Add recent clips to submenu
            var clips = clipHistory.GetClips();
            int maxItems = Math.Min(clips.Count, config.MaxTrayMenuItems);

            if (maxItems > 0)
            {
                for (int i = 0; i < maxItems; i++)
                {
                    ClipItem clip = clips[i];
                    ToolStripMenuItem clipItem = CreateMenuItemForClip(clip, false);
                    
                    // Capture the clip in a closure for the click handler
                    ClipItem capturedClip = clip;
                    clipItem.Click += (s, e) => OnClipSelectedAndMoveToTop(capturedClip);
                    
                    clipboardSubmenu.DropDownItems.Add(clipItem);
                }
            }
            else if (currentClipboard == null)
            {
                // If no clips and no current clipboard, show empty message
                ToolStripMenuItem emptyItem = new ToolStripMenuItem("No clips available");
                emptyItem.Enabled = false;
                clipboardSubmenu.DropDownItems.Add(emptyItem);
            }

            // Add the Clipboard submenu to the main menu
            trayMenu.Items.Add(clipboardSubmenu);
            trayMenu.Items.Add(new ToolStripSeparator());

            // Add standard menu items
            ToolStripMenuItem configItem = new ToolStripMenuItem("Configuration");
            configItem.Click += ConfigItem_Click;
            trayMenu.Items.Add(configItem);

            ToolStripMenuItem manageItem = new ToolStripMenuItem("Manage");
            manageItem.Click += ManageItem_Click;
            trayMenu.Items.Add(manageItem);

            ToolStripMenuItem saveClipSetItem = new ToolStripMenuItem("Save Clip Set");
            saveClipSetItem.Click += SaveClipSetItem_Click;
            trayMenu.Items.Add(saveClipSetItem);

            ToolStripMenuItem loadClipSetItem = new ToolStripMenuItem("Load Clip Set");
            loadClipSetItem.Click += LoadClipSetItem_Click;
            trayMenu.Items.Add(loadClipSetItem);

            ToolStripMenuItem clearBitmapsItem = new ToolStripMenuItem("Clear All Bitmaps");
            clearBitmapsItem.Click += ClearBitmapsItem_Click;
            clearBitmapsItem.Enabled = clipHistory.HasClipType(ClipContentType.Bitmap);
            trayMenu.Items.Add(clearBitmapsItem);

            ToolStripMenuItem clearFileEntriesItem = new ToolStripMenuItem("Clear All File Entries");
            clearFileEntriesItem.Click += ClearFileEntriesItem_Click;
            clearFileEntriesItem.Enabled = clipHistory.HasClipType(ClipContentType.FileList);
            trayMenu.Items.Add(clearFileEntriesItem);

            ToolStripMenuItem clearEmptyEntriesItem = new ToolStripMenuItem("Clear All Empty Entries");
            clearEmptyEntriesItem.Click += ClearEmptyEntriesItem_Click;
            clearEmptyEntriesItem.Enabled = clipHistory.HasEmptyClips();
            trayMenu.Items.Add(clearEmptyEntriesItem);

            trayMenu.Items.Add(new ToolStripSeparator());

            // Fixed Items submenu
            ToolStripMenuItem fixedItemsSubmenu = new ToolStripMenuItem("📌 Fixed Items");
            
            ToolStripMenuItem addFixedItem = new CustomToolStripMenuItem("Add fixed item");
            addFixedItem.Click += AddFixedItem_Click;
            fixedItemsSubmenu.DropDownItems.Add(addFixedItem);
            
            ToolStripMenuItem manageFixedItems = new CustomToolStripMenuItem("Manage fixed items");
            manageFixedItems.Click += ManageFixedItems_Click;
            fixedItemsSubmenu.DropDownItems.Add(manageFixedItems);

            //trayMenu.Items.Add(addFixedItem);
            //trayMenu.Items.Add(manageFixedItems);

            // Add individual fixed clips
            var fixedClips = clipHistory.GetFixedClips();
            if (fixedClips.Count > 0)
            {
                fixedItemsSubmenu.DropDownItems.Add(new ToolStripSeparator());
                for (int i = 0; i < fixedClips.Count; i++)
                {
                    ClipItem fixedClip = fixedClips[i];
                    string label = !string.IsNullOrEmpty(fixedClip.DisplayLabel)
                        ? fixedClip.DisplayLabel
                        : fixedClip.GetPreview();
                    ToolStripMenuItem fixedMenuItem = new ToolStripMenuItem(label);
                    fixedMenuItem.Name = "fixedItem" + i;
                    ClipItem capturedFixed = fixedClip;
                    fixedMenuItem.Click += (s, e) => OnClipSelected(capturedFixed);
                    fixedItemsSubmenu.DropDownItems.Add(fixedMenuItem);
                }
            }

            trayMenu.Items.Add(fixedItemsSubmenu);
            trayMenu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem exitItem = new ToolStripMenuItem("Exit");
            exitItem.Click += ExitItem_Click;
            trayMenu.Items.Add(exitItem);

            // Show the menu at calculated position
            Point menuPosition = CalculatePopupPosition(trayMenu.Size);
            // Show menu relative to the hidden control to prevent form from appearing in taskbar
            trayMenu.Show(menuOwner, menuOwner.PointToClient(menuPosition));
        }

        /// <summary>
        /// Shows the list of recent clips
        /// </summary>
        private void ShowClipListMenu()
        {
            ShowClipListMenuWithSearch(false);
        }

        /// <summary>
        /// Shows the list of recent clips with optional search field
        /// </summary>
        /// <param name="includeSearch">Whether to include a search input field</param>
        private void ShowClipListMenuWithSearch(bool includeSearch = false)
        {
            // Close any existing clip menu
            if (currentClipMenu != null && currentClipMenu.Visible)
            {
                currentClipMenu.Close();
                currentClipMenu.Dispose();
            }

            // Create a temporary context menu for clips
            currentClipMenu = new ContextMenuStripEx();
            
            // Configure menu to close when clicking outside
            currentClipMenu.AutoClose = true;
            
            // Add opened/closed event handlers to manage timer
            //currentClipMenu.Opening += (s, e) => EnsureHiddenFromTaskbar(); // Reapply styles before showing
            currentClipMenu.Opened += (s, e) => StartMenuCloseMonitoring();
            currentClipMenu.Closed += (s, e) => StopMenuCloseMonitoring();

            // Add search field if requested
            TextBox searchBox = null;
            if (includeSearch)
            {
                // Create a host control for the search textbox
                Tuple<ToolStripControlHost, TextBox> searchControl = CreateSearchControl();
                ToolStripControlHost searchHost = searchControl.Item1;
                searchBox = searchControl.Item2;
                currentClipMenu.Items.Add(searchHost);
                currentClipMenu.Items.Add(new ToolStripSeparator());
            }

            // Try to get current clipboard content
            ClipItem currentClipboard = null;
            try
            {
                currentClipboard = clipboardMonitor.GetClipboardContent();
            }
            catch
            {
                // Ignore clipboard access errors
            }

            // Track the index offset for default selection
            int currentClipboardOffset = includeSearch ? 2 : 0; // Account for search box and separator

            // Add current clipboard as first item if available
            if (currentClipboard != null)
            {
                ToolStripMenuItem currentItem = CreateMenuItemForClip(currentClipboard, true);
                currentItem.Font = new Font(currentItem.Font, FontStyle.Bold); // Make it bold
                
                ClipItem capturedClip = currentClipboard;
                currentItem.Click += (s, e) => OnClipSelectedWithPaste(capturedClip);
                
                currentClipMenu.Items.Add(currentItem);
                currentClipMenu.Items.Add(new ToolStripSeparator());
                
                // Account for current clipboard item and separator in index calculation
                currentClipboardOffset += 2;
            }

            var clips = clipHistory.GetClips();
            
            if (clips.Count == 0)
            {
                ToolStripMenuItem emptyItem = new ToolStripMenuItem("No clips available");
                emptyItem.Enabled = false;
                currentClipMenu.Items.Add(emptyItem);
            }
            else
            {
                // Use configured max tray menu items
                int displayCount = Math.Min(clips.Count, config.MaxTrayMenuItems);
                
                for (int i = 0; i < displayCount; i++)
                {
                    ClipItem clip = clips[i];
                    ToolStripMenuItem clipItem = CreateMenuItemForClip(clip, false);
                    
                    // Capture the clip in a closure for the click handler
                    ClipItem capturedClip = clip;
                    clipItem.Click += (s, e) => OnClipSelectedAndMoveToTopWithPaste(capturedClip);
                    
                    currentClipMenu.Items.Add(clipItem);
                }

                // Set default selected item based on configuration (only if not showing search)
                if (!includeSearch)
                {
                    SetDefaultSelectedItem(currentClipMenu, currentClipboardOffset, displayCount);
                }
            }

            // Show the menu at calculated position
            Point menuPosition = CalculatePopupPosition(currentClipMenu.Size);
            // Show menu relative to the hidden control to prevent form from appearing in taskbar
            currentClipMenu.Show(menuOwner, menuOwner.PointToClient(menuPosition));

            // Focus the search box if it was added
            if (searchBox != null)
            {
                // Capture the search box reference for the event handler
                TextBox capturedSearchBox = searchBox;
                ContextMenuStrip capturedMenu = currentClipMenu;
                
                // Use multiple approaches to ensure focus
                currentClipMenu.Opening += (s, e) =>
                {
                    capturedSearchBox.Select();
                    capturedSearchBox.Focus();
                };
                
                // Also use BeginInvoke to focus after the menu is fully shown
                currentClipMenu.BeginInvoke(new Action(() =>
                {
                    // Force the menu window to foreground first
                    ForceControlFocus(capturedSearchBox);
                    
                    capturedSearchBox.Select();
                    capturedSearchBox.Focus();
                    
                    // Clear placeholder text immediately if present
                    if (capturedSearchBox.Text == "Search..." && capturedSearchBox.ForeColor == Color.Gray)
                    {
                        capturedSearchBox.Text = "";
                        capturedSearchBox.ForeColor = Color.Black;
                    }
                }));
            } else {
              ForceControlFocus(currentClipMenu);
            }
        }

        /// <summary>
        /// Forces focus to a control using Win32 API
        /// </summary>
        /// <param name="control">The control to focus</param>
        private void ForceControlFocus(Control control)
        {
            try
            {
                // Get the handle of the control's top-level parent (the menu)
                IntPtr menuHandle = control.TopLevelControl != null ? 
                    control.TopLevelControl.Handle : control.Handle;
                
                // Get current foreground window
                IntPtr foregroundWindow = GetForegroundWindow();
                
                if (foregroundWindow != menuHandle)
                {
                    // Get thread IDs
                    uint foregroundThreadId = GetWindowThreadProcessId(foregroundWindow, IntPtr.Zero);
                    uint currentThreadId = GetCurrentThreadId();
                    
                    // Attach input threads
                    if (foregroundThreadId != currentThreadId)
                    {
                        AttachThreadInput(currentThreadId, foregroundThreadId, true);
                        SetForegroundWindow(menuHandle);
                        AttachThreadInput(currentThreadId, foregroundThreadId, false);
                    }
                    else
                    {
                        SetForegroundWindow(menuHandle);
                    }
                }
                
                if(control is Form){
                    ShowWindow(control.Handle, SW_RESTORE);
                }
                
                // Now focus the control
                control.Focus();
            }
            catch
            {
                // If Win32 calls fail, just try regular focus
                control.Focus();
            }
        }

        /// <summary>
        /// Creates a search control for the popup menu
        /// </summary>
        /// <returns>A tuple containing the ToolStripControlHost and the TextBox</returns>
        private Tuple<ToolStripControlHost, TextBox> CreateSearchControl()
        {
            TextBox searchBox = new TextBox();
            searchBox.Width = 200;
            searchBox.Text = "Search...";
            searchBox.ForeColor = Color.Gray;
            
            // Handle focus to clear placeholder text
            searchBox.GotFocus += (s, e) =>
            {
                if (searchBox.Text == "Search..." && searchBox.ForeColor == Color.Gray)
                {
                    searchBox.Text = "";
                    searchBox.ForeColor = Color.Black;
                }
            };
            
            searchBox.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(searchBox.Text))
                {
                    searchBox.Text = "Search...";
                    searchBox.ForeColor = Color.Gray;
                }
            };
            
            // Handle text changes for real-time filtering
            TextBox capturedSearchBox = searchBox;
            searchBox.TextChanged += (s, e) =>
            {
                if (capturedSearchBox.ForeColor != Color.Gray)
                {
                    FilterClipMenuItems(capturedSearchBox.Text);
                }
            };

            // Prevent menu from closing when typing in search box
            searchBox.KeyDown += (s, e) =>
            {
                // Prevent menu from handling these keys
                if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || 
                    e.KeyCode == Keys.Enter || e.KeyCode == Keys.Escape)
                {
                    e.SuppressKeyPress = true;
                }
            };

            ToolStripControlHost searchHost = new ToolStripControlHost(searchBox);
            searchHost.AutoSize = false;
            searchHost.Width = 220;
            
            return new Tuple<ToolStripControlHost, TextBox>(searchHost, searchBox);
        }

        /// <summary>
        /// Filters clip menu items based on search text
        /// </summary>
        /// <param name="searchText">The text to filter by</param>
        private void FilterClipMenuItems(string searchText)
        {
            if (currentClipMenu == null || string.IsNullOrEmpty(searchText))
            {
                // Show all items if search is empty
                foreach (ToolStripItem item in currentClipMenu.Items)
                {
                    if (item is ToolStripMenuItem)
                    {
                        item.Visible = true;
                    }
                }
                return;
            }

            // Filter items based on search text
            string lowerSearchText = searchText.ToLower();
            
            foreach (ToolStripItem item in currentClipMenu.Items)
            {
                ToolStripMenuItem menuItem = item as ToolStripMenuItem;
                if (menuItem != null)
                {
                    // Check if the menu item text contains the search text
                    string itemText = menuItem.Text.ToLower();
                    menuItem.Visible = itemText.Contains(lowerSearchText);
                }
            }
        }

        /// <summary>
        /// Sets the default selected item in the clip menu based on configuration
        /// </summary>
        /// <param name="menu">The context menu to set selection on</param>
        /// <param name="offset">The offset to account for current clipboard item and separator</param>
        /// <param name="clipCount">The number of clip items displayed</param>
        private void SetDefaultSelectedItem(ContextMenuStrip menu, int offset, int clipCount)
        {
            if (menu == null || clipCount == 0)
            {
                return;
            }

            int selectedIndex = -1;

            // Determine which item to select based on configuration
            if (config.DefaultItem == DefaultMenuItem.LastClipboard)
            {
                // Select the first clip item (most recent)
                selectedIndex = offset;
            }
            else if (config.DefaultItem == DefaultMenuItem.SecondToLastClipboard)
            {
                // Select the second clip item if available, otherwise select the first
                if (clipCount >= 2)
                {
                    selectedIndex = offset + 1;
                }
                else
                {
                    // Edge case: only one item in history, select it
                    selectedIndex = offset;
                }
            }

            // Select the item if we have a valid index
            if (selectedIndex >= 0 && selectedIndex < menu.Items.Count)
            {
                ToolStripMenuItem itemToSelect = menu.Items[selectedIndex] as ToolStripMenuItem;
                if (itemToSelect != null && itemToSelect.Enabled)
                {
                    // Use Select method to highlight the item
                    menu.Items[selectedIndex].Select();
                }
            }
        }

        /// <summary>
        /// Creates a menu item for a clip with appropriate display (text or graphical)
        /// </summary>
        /// <param name="clip">The clip to create a menu item for</param>
        /// <param name="isCurrentClipboard">Whether this is the current clipboard item</param>
        /// <returns>A configured ToolStripMenuItem</returns>
        private ToolStripMenuItem CreateMenuItemForClip(ClipItem clip, bool isCurrentClipboard)
        {
            ToolStripMenuItem menuItem = new CustomToolStripMenuItem();

            // Handle bitmap clips with graphical menu items if enabled
            if (clip.ContentType == ClipContentType.Bitmap && config.UseGraphicalMenuItems)
            {
                try
                {
                    // Convert byte array to bitmap
                    using (System.IO.MemoryStream ms = new System.IO.MemoryStream(clip.BitmapContent))
                    {
                        Bitmap originalBitmap = new Bitmap(ms);
                        
                        // Scale bitmap to fit configured dimensions
                        Bitmap scaledBitmap = ScaleBitmapWithAspectRatio(
                            originalBitmap, 
                            config.GraphicalItemWidth, 
                            config.GraphicalItemHeight
                        );
                        
                        // Store the bitmap in the Tag for owner-draw
                        menuItem.Tag = new MenuItemData { Bitmap = scaledBitmap, IsGraphical = true };
                        menuItem.Text = " "; // Minimal text
                        
                        // Enable owner draw for custom sizing
                        menuItem.Paint += MenuItem_Paint;
                        menuItem.AutoSize = false;
                        menuItem.Size = new Size(scaledBitmap.Width + 10, scaledBitmap.Height + 4);
                    }
                }
                catch
                {
                    // If bitmap loading fails, fall back to text placeholder
                    string preview = clip.GetBitmapPlaceholder();
                    if (isCurrentClipboard)
                    {
                        preview = "📋 " + preview;
                    }
                    menuItem.Text = preview;
                    menuItem.Tag = new MenuItemData { IsGraphical = false };
                }
            }
            else
            {
                // Create text-based menu item
                string preview;
                
                if (clip.ContentType == ClipContentType.Bitmap)
                {
                    // Use text placeholder for bitmaps when graphical items disabled
                    preview = clip.GetBitmapPlaceholder();
                }
                else
                {
                    // Use configured menu width for text truncation
                    preview = clip.GetPreview(config.MenuWidthChars);
                }
                
                if (isCurrentClipboard)
                {
                    preview = "📋 " + preview;
                }
                
                menuItem.Text = preview;
                menuItem.Tag = new MenuItemData { IsGraphical = false };
            }

            return menuItem;
        }

        /// <summary>
        /// Custom paint handler for menu items to support different heights
        /// </summary>
        private void MenuItem_Paint(object sender, PaintEventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            if (item == null) return;

            MenuItemData data = item.Tag as MenuItemData;
            if (data == null || !data.IsGraphical || data.Bitmap == null) return;

            // Fill background
            Color backColor = item.Selected ? SystemColors.Highlight : SystemColors.Menu;
            using (SolidBrush brush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(brush, e.ClipRectangle);
            }

            // Draw the bitmap centered
            int x = (item.Width - data.Bitmap.Width) / 2;
            int y = (item.Height - data.Bitmap.Height) / 2;
            e.Graphics.DrawImage(data.Bitmap, x, y);
        }

        /// <summary>
        /// Helper class to store menu item data
        /// </summary>
        private class MenuItemData
        {
            public Bitmap Bitmap { get; set; }
            public bool IsGraphical { get; set; }
        }

        /// <summary>
        /// Scales a bitmap to fit within specified dimensions while maintaining aspect ratio
        /// </summary>
        /// <param name="original">The original bitmap to scale</param>
        /// <param name="maxWidth">Maximum width in pixels</param>
        /// <param name="maxHeight">Maximum height in pixels</param>
        /// <returns>A new scaled bitmap</returns>
        private Bitmap ScaleBitmapWithAspectRatio(Bitmap original, int maxWidth, int maxHeight)
        {
            // If bitmap is already within limits, return a copy
            if (original.Width <= maxWidth && original.Height <= maxHeight)
            {
                return new Bitmap(original);
            }

            // Calculate scaling factor to fit within both dimensions
            double widthRatio = (double)maxWidth / original.Width;
            double heightRatio = (double)maxHeight / original.Height;
            double scaleFactor = Math.Min(widthRatio, heightRatio);

            // Calculate new dimensions
            int newWidth = (int)(original.Width * scaleFactor);
            int newHeight = (int)(original.Height * scaleFactor);

            // Create scaled bitmap
            Bitmap scaledBitmap = new Bitmap(newWidth, newHeight);
            
            using (Graphics g = Graphics.FromImage(scaledBitmap))
            {
                // Use high quality scaling
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                
                g.DrawImage(original, 0, 0, newWidth, newHeight);
            }

            return scaledBitmap;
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
        /// Handles clip selection from the menu and moves it to the top of history
        /// </summary>
        private void OnClipSelectedAndMoveToTop(ClipItem clip)
        {
            if (clip != null)
            {
                bool success = clipboardWriter.WriteToClipboard(clip);
                
                if (success)
                {
                    // Move the clip to the top of history by removing and re-adding it
                    clipHistory.MoveToTop(clip);
                }
                else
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
        /// Handles clip selection with paste operation (sends WM_PASTE to target window)
        /// </summary>
        private void OnClipSelectedWithPaste(ClipItem clip)
        {
            if (clip != null)
            {
                bool success = clipboardWriter.WriteToClipboard(clip);
                
                if (success && hotkeyManager.TargetWindowHandle != IntPtr.Zero)
                {
                    // Send WM_PASTE message to the target window
                    SendMessage(hotkeyManager.TargetWindowHandle, WM_PASTE, IntPtr.Zero, IntPtr.Zero);
                    hotkeyManager.ResetTargetWindowHandle(); // Reset after use
                }
                else if (!success)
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
        /// Handles clip selection from the menu, moves it to the top of history, and sends paste
        /// </summary>
        private void OnClipSelectedAndMoveToTopWithPaste(ClipItem clip)
        {
            if (clip != null)
            {
                bool success = clipboardWriter.WriteToClipboard(clip);
                
                if (success)
                {
                    // Move the clip to the top of history by removing and re-adding it
                    clipHistory.MoveToTop(clip);
                    
                    // Send WM_PASTE message to the target window if available
                    if (hotkeyManager.TargetWindowHandle != IntPtr.Zero)
                    {
                        SendMessage(hotkeyManager.TargetWindowHandle, WM_PASTE, IntPtr.Zero, IntPtr.Zero);
                        hotkeyManager.ResetTargetWindowHandle(); // Reset after use
                    }
                }
                else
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
        /// Shows the search dialog or adds search to popup based on configuration
        /// </summary>
        private void ShowSearchDialog(bool ShowClipListMenu)
        {
            /*if (ShowClipListMenu)
            {
                // Add search item to popup menu
                ShowClipListMenuWithSearch(true);
            }
            else
            {
                // Open separate search window
                SearchForm searchForm = new SearchForm(clipHistory, clipboardWriter);
                searchForm.ShowDialog();
            }*/

            if(searchForm != null && searchForm.Visible){
              return;
            }

            if(searchForm == null || searchForm.IsDisposed){
              searchForm = new SearchForm(clipHistory, clipboardWriter);
              //this.FormClosing += SearchFormOnClosing;              
            } 

            searchForm.Show();
            searchForm.TopMost = true;
            searchForm.BringToFront();
            searchForm.Activate();
            //SetActiveWindow(searchForm.Handle);
            ForceControlFocus(searchForm);

        }

        private void SearchFormOnClosing(object sender, FormClosingEventArgs e)
        {
            // Cancel the closing event, which prevents the form from being disposed
            e.Cancel = true; 

            // Hide the form instead of closing it
            //this.Hide(); 
        }

        /// <summary>
        /// Performs primary paste operation
        /// </summary>
        private void PerformPrimaryPaste()
        {
            // Primary paste shows the clip list at cursor position
            ShowClipListMenu();
        }

        /// <summary>
        /// Performs secondary paste operation
        /// </summary>
        private void PerformSecondaryPaste()
        {
            // Secondary paste shows the clip list at cursor position
            // ShowClipListMenu();
            ShowClipListMenuWithSearch(true);
        }

        /// <summary>
        /// Performs navigate operation
        /// </summary>
        private void PerformNavigate()
        {
            // Try to get current clipboard content
            ClipItem currentClip = null;
            try
            {
                currentClip = clipboardMonitor.GetClipboardContent();
            }
            catch
            {
                // Clipboard access failed, fall through to showing clip list
            }

            // Check if current clip is text
            if (currentClip != null && 
                currentClip.ContentType == ClipContentType.Text && 
                !string.IsNullOrWhiteSpace(currentClip.TextContent))
            {
                string text = currentClip.TextContent.Trim();
                
                // Check if it's a valid URL
                Uri uriResult;
                if (Uri.TryCreate(text, UriKind.Absolute, out uriResult) &&
                    (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps))
                {
                    try
                    {
                        // Navigate to the URL
                        System.Diagnostics.Process.Start(text);
                        return; // Exit after successful navigation
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            string.Format("Failed to navigate to URL: {0}", ex.Message),
                            "ClipManager",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
                
                // Check if it's an existing file path
                if (File.Exists(text))
                {
                    try
                    {
                        // Open the file with default application
                        System.Diagnostics.Process.Start(text);
                        return; // Exit after successful open
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            string.Format("Failed to open file: {0}", ex.Message),
                            "ClipManager",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
                
                // Check if it's an existing directory path
                if (Directory.Exists(text))
                {
                    try
                    {
                        // Open the directory in Explorer
                        System.Diagnostics.Process.Start("explorer.exe", text);
                        return; // Exit after successful open
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            string.Format("Failed to open directory: {0}", ex.Message),
                            "ClipManager",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
                
                // Check if it's an executable in PATH
                string executablePath = FindExecutableInPath(text);
                if (executablePath != null)
                {
                    try
                    {
                        // Execute the program
                        System.Diagnostics.Process.Start(executablePath);
                        return; // Exit after successful execution
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            string.Format("Failed to execute: {0}", ex.Message),
                            "ClipManager",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }

            // If not a valid URL, file, or executable, show the clip list
            ShowClipListMenu();
        }

        /// <summary>
        /// Searches for an executable in the system PATH
        /// </summary>
        /// <param name="fileName">The executable name to search for</param>
        /// <returns>Full path to the executable if found, null otherwise</returns>
        private string FindExecutableInPath(string fileName)
        {
            // If already has an extension, search as-is
            // Otherwise, try common executable extensions
            string[] extensions = Path.HasExtension(fileName) 
                ? new[] { "" } 
                : new[] { ".exe", ".bat", ".cmd", ".com" };

            // Get PATH environment variable
            string pathEnv = Environment.GetEnvironmentVariable("PATH");
            if (string.IsNullOrEmpty(pathEnv))
            {
                return null;
            }

            // Split PATH into directories
            string[] pathDirs = pathEnv.Split(';');

            // Search each directory in PATH
            foreach (string dir in pathDirs)
            {
                if (string.IsNullOrWhiteSpace(dir))
                {
                    continue;
                }

                try
                {
                    foreach (string ext in extensions)
                    {
                        string fullPath = Path.Combine(dir.Trim(), fileName + ext);
                        if (File.Exists(fullPath))
                        {
                            return fullPath;
                        }
                    }
                }
                catch
                {
                    // Skip invalid paths
                    continue;
                }
            }

            return null;
        }

        /// <summary>
        /// Performs Google search with auto quotes and auto navigate options
        /// </summary>
        private void PerformGoogleSearch()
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

            // Apply auto quotes if enabled
            if (config.GoogleSearchAutoQuotes)
            {
                searchText = "\"" + searchText + "\"";
            }

            // Construct Google search URL
            string encodedSearchText = Uri.EscapeDataString(searchText);
            string searchUrl = string.Format("https://www.google.com/search?q={0}", encodedSearchText);

            try
            {
                if (config.GoogleSearchAutoNavigate)
                {
                    // Auto navigate: Launch browser with search URL
                    System.Diagnostics.Process.Start(searchUrl);
                }
                else
                {
                    // No auto navigate: Copy search URL to clipboard
                    Clipboard.SetText(searchUrl);
                    
                    // Show notification
                    trayIcon.ShowBalloonTip(
                        2000,
                        "ClipManager",
                        "Search URL copied to clipboard.",
                        ToolTipIcon.Info
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format("Failed to perform Google search: {0}", ex.Message),
                    "ClipManager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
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
        /// Refreshes the system tray icon based on current configuration
        /// </summary>
        private void RefreshTrayIcon()
        {
            if (trayIcon == null)
            {
                return;
            }

            // Update icon visibility
            trayIcon.Visible = config.ShowTrayIcon;

            // Update icon image if visible
            if (config.ShowTrayIcon)
            {
                try
                {
                    Icon newIcon = IconManager.GetIcon(config.SelectedTrayIconIndex);
                    if (newIcon != null)
                    {
                        trayIcon.Icon = newIcon;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to update tray icon: {0}", ex.Message);
                    // Keep existing icon on error
                }
            }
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
                string errorMessage;
                config = configManager.Load(out errorMessage);
                
                // Display error message if load failed
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    MessageBox.Show(
                        errorMessage,
                        "Configuration Load Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }

                // Update clipboard history max count
                clipHistory.SetMaxClipCount(config.MaxClipCount);

                // Update system tray icon visibility and selection
                RefreshTrayIcon();

                // Update history manager with new configuration
                historyManager = new HistoryManager(clipSetManager, config);

                // Re-register hotkeys with new configuration
                if (hotkeyManager != null)
                {
                    hotkeyManager.UnregisterAll();
                    hotkeyManager.Dispose();
                }
                InitializeHotkeys();

                // Show success message
                trayIcon.ShowBalloonTip(
                    2000,
                    "ClipManager",
                    "Configuration saved successfully.",
                    ToolTipIcon.Info
                );
            }
            else if (result == DialogResult.Abort)
            {
                // Exit ClipX was clicked - close the application
                //this.Close();
            }
        }

        /// <summary>
        /// Handles manage menu item click
        /// </summary>
        private void AddFixedItem_Click(object sender, EventArgs e)
        {

              if (addFixedItemDialog == null){
                    addFixedItemDialog = new AddFixedItemDialog(clipHistory);
              }

              addFixedItemDialog.Show();
              addFixedItemDialog.BringToFront();
        }

        /// <summary>
        /// Handles manage menu item click
        /// </summary>
        private void ManageFixedItems_Click(object sender, EventArgs e)
        {
          
              if (manageFixedItemsDialog == null){
                    manageFixedItemsDialog = new ManageFixedItemsDialog(clipHistory);
              }
              
              manageFixedItemsDialog.Show();
              manageFixedItemsDialog.BringToFront();
        }

        /// <summary>
        /// Handles manage menu item click
        /// </summary>
        private void ManageItem_Click(object sender, EventArgs e)
        {
            ShowSearchDialog(false);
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

                if (!success)
                {
                    MessageBox.Show(
                        "Failed to save clip set. Please check the file path and try again.",
                        "ClipManager",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }

                /*if (success)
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
                }*/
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

                    /*MessageBox.Show(
                        string.Format("Clip set loaded successfully. {0} clips restored.", loadedClips.Count),
                        "ClipManager",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );*/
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

        private void SelectFirstClip()
        {
            if(clipHistory.Count > 0){

                bool success = clipboardWriter.WriteToClipboard(clipHistory.GetClip(0));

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
        /// Handles clear all bitmaps menu item click
        /// </summary>
        private void ClearBitmapsItem_Click(object sender, EventArgs e)
        {
            // Confirm with user before clearing
            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear all bitmap entries from the clipboard history?",
                "Clear All Bitmaps",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // Remove all bitmap clips from history
                int removedCount = clipHistory.RemoveClipsByType(ClipContentType.Bitmap);
                this.SelectFirstClip();
                
                /*MessageBox.Show(
                    string.Format("{0} bitmap(s) removed from clipboard history.", removedCount),
                    "ClipManager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );*/
            }
        }

        /// <summary>
        /// Handles clear all file entries menu item click
        /// </summary>
        private void ClearFileEntriesItem_Click(object sender, EventArgs e)
        {
            // Confirm with user before clearing
            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear all file list entries from the clipboard history?",
                "Clear All File Entries",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // Remove all file list clips from history
                int removedCount = clipHistory.RemoveClipsByType(ClipContentType.FileList);
                this.SelectFirstClip();

                /*MessageBox.Show(
                    string.Format("{0} file entry(s) removed from clipboard history.", removedCount),
                    "ClipManager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );*/
            }
        }

        /// <summary>
        /// Handles clear all empty entries menu item click
        /// </summary>
        private void ClearEmptyEntriesItem_Click(object sender, EventArgs e)
        {
            // Confirm with user before clearing
            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear all empty entries from the clipboard history?",
                "Clear All Empty Entries",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // Remove all empty clips from history
                int removedCount = clipHistory.RemoveEmptyClips();
                this.SelectFirstClip();
                
                /*MessageBox.Show(
                    string.Format("{0} empty entry(s) removed from clipboard history.", removedCount),
                    "ClipManager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );*/
            }
        }

        /// <summary>
        /// Handles exit menu item click
        /// </summary>
        private void ExitItem_Click(object sender, EventArgs e)
        {
            // Close the form, which will trigger OnFormClosing for cleanup
            //this.Close();
            Application.Exit();
        }

        /// <summary>
        /// Calculates the popup position based on configuration settings
        /// </summary>
        /// <param name="menuSize">The size of the menu to be displayed</param>
        /// <returns>The screen coordinates where the menu should appear</returns>
        private Point CalculatePopupPosition(Size menuSize)
        {
            Point position = Point.Empty;

            // Try caret position first if enabled
            if (config.UseCaretPosition)
            {
                Point caretPosition;
                if (CaretPositionDetector.TryGetCaretPosition(out caretPosition))
                {
                    position = caretPosition;
                    // Adjust for screen bounds and return
                    return AdjustPositionForScreenBounds(position, menuSize);
                }
                // If caret detection fails, fall through to configured position
            }

            // Use configured position mode
            if (config.PopupPositionMode == PopupPosition.MousePosition)
            {
                // Get current mouse cursor position
                position = Control.MousePosition;
            }
            else if (config.PopupPositionMode == PopupPosition.ScreenCorner)
            {
                // Get screen corner position based on configuration
                position = GetScreenCornerPosition(config.PopupScreenCorner);
            }

            // Adjust position to keep menu on screen
            return AdjustPositionForScreenBounds(position, menuSize);
        }

        /// <summary>
        /// Gets the screen coordinates for a specific screen corner
        /// </summary>
        /// <param name="corner">The screen corner to get coordinates for</param>
        /// <returns>The screen coordinates of the specified corner</returns>
        private Point GetScreenCornerPosition(ScreenCorner corner)
        {
            // Get the working area of the primary screen (excludes taskbar)
            Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;

            switch (corner)
            {
                case ScreenCorner.TopLeft:
                    return new Point(workingArea.Left, workingArea.Top);

                case ScreenCorner.TopRight:
                    return new Point(workingArea.Right, workingArea.Top);

                case ScreenCorner.BottomLeft:
                    return new Point(workingArea.Left, workingArea.Bottom);

                case ScreenCorner.BottomRight:
                    return new Point(workingArea.Right, workingArea.Bottom);

                default:
                    // Default to top-left if unknown corner
                    return new Point(workingArea.Left, workingArea.Top);
            }
        }

        /// <summary>
        /// Adjusts menu position to ensure it stays within screen bounds
        /// </summary>
        /// <param name="position">The desired menu position</param>
        /// <param name="menuSize">The size of the menu</param>
        /// <returns>Adjusted position that keeps menu fully visible on screen</returns>
        private Point AdjustPositionForScreenBounds(Point position, Size menuSize)
        {
            // Get the screen that contains the position point
            Screen screen = Screen.FromPoint(position);
            Rectangle workingArea = screen.WorkingArea;

            // Calculate the menu bounds if placed at the desired position
            Rectangle menuBounds = new Rectangle(position, menuSize);

            // Adjust X coordinate if menu extends beyond right edge
            if (menuBounds.Right > workingArea.Right)
            {
                position.X = workingArea.Right - menuSize.Width;
            }

            // Adjust X coordinate if menu extends beyond left edge
            if (position.X < workingArea.Left)
            {
                position.X = workingArea.Left;
            }

            // Adjust Y coordinate if menu extends beyond bottom edge
            if (menuBounds.Bottom > workingArea.Bottom)
            {
                position.Y = workingArea.Bottom - menuSize.Height;
            }

            // Adjust Y coordinate if menu extends beyond top edge
            if (position.Y < workingArea.Top)
            {
                position.Y = workingArea.Top;
            }

            return position;
        }

        /// <summary>
        /// Auto-saves clipboard history using HistoryManager
        /// </summary>
        private void AutoSaveHistory()
        {
            try
            {
                historyManager.SaveHistory(clipHistory);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during auto-save: {0}", ex.Message);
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
        /*protected override void OnFormClosing(FormClosingEventArgs e)
        {

        }*/

        // This method automatically runs during Application.Exit()
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // 1. Run your custom cleanup code first
            }

            // 3. Let the base class finish disposal
            base.Dispose(disposing);
        }

	    private void OnApplicationExit(object sender, EventArgs e)
	    {
            // Stop and dispose timer
            if (menuCloseTimer != null)
            {
                menuCloseTimer.Stop();
                menuCloseTimer.Dispose();
            }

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

            // Hide and dispose searchForm
            if (searchForm != null)
            {
                searchForm.Visible = false;
                searchForm.Dispose();
            }

            //base.OnFormClosing(e);
            
            // Ensure application exits
            Application.Exit();
	    }
    }
}