using System;
using System.Drawing;
using System.Windows.Forms;
using ClipManager.Models;

namespace ClipManager
{
    /// <summary>
    /// Configuration dialog for ClipManager settings
    /// </summary>
    public class ConfigurationForm : Form
    {
        private Configuration config;
        private ConfigurationManager configManager;
        private ClipHistory clipHistory;
        private ClipSetManager clipSetManager;
        private bool originalMultiUserSupport;
        
        // Tab navigation controls
        private ListBox tabListBox;
        private Panel panelGeneral;
        private Panel panelHotkeys;
        private Panel panelPopup;
        private Panel panelPlugins;
        private bool isSwitchingTab = false; // Flag to prevent recursive tab switching
        
        // General tab controls
        private NumericUpDown numMaxClipboards;
        private Label lblMaxClipboardsError;
        private NumericUpDown numMaxTrayItems;
        private CheckBox chkSaveHistory;
        private CheckBox chkPurgeBitmaps;
        private CheckBox chkMultiUser;
        private CheckBox chkIgnoreText;
        private CheckBox chkIgnoreBitmap;
        private CheckBox chkIgnoreFileList;
        private CheckBox chkShowTrayIcon;
        private PictureBox picTrayIcon;
        private Button btnPrevIcon;
        private Button btnNextIcon;
        private CheckBox chkRunOnStartup;
        private int currentIconIndex = 0;
        
        // Hotkeys tab controls
        private HotkeyInputControl txtPrimaryPaste;
        private HotkeyInputControl txtSecondaryPaste;
        private HotkeyInputControl txtSearchHistory;
        private HotkeyInputControl txtNavigate;
        private HotkeyInputControl txtGoogleSearch;
        private CheckBox chkAutoQuotes;
        private CheckBox chkAutoNavigate;
        
        // Popup tab controls
        private NumericUpDown numMenuWidth;
        private Label lblMenuWidthError;
        private CheckBox chkGraphicalMenuItems;
        private NumericUpDown numGraphicalWidth;
        private Label lblGraphicalWidthError;
        private NumericUpDown numGraphicalHeight;
        private Label lblGraphicalHeightError;
        private Label lblGraphicalWidth;
        private Label lblGraphicalHeight;
        private RadioButton radioLastClipboard;
        private RadioButton radioSecondToLast;
        private CheckBox chkAddSearchItem;
        private CheckBox chkUseCaretPosition;
        private RadioButton radioMousePosition;
        private RadioButton radioScreenCorner;
        private RadioButton radioTopLeft;
        private RadioButton radioTopRight;
        private RadioButton radioBottomLeft;
        private RadioButton radioBottomRight;
        private Panel panelScreenCorners;
        
        // Button bar controls
        private Button btnOK;
        private Button btnCancel;
        private Button btnApply;
        private Button btnExit;

        /// <summary>
        /// Creates a new configuration form
        /// </summary>
        /// <param name="currentConfig">Current configuration to edit</param>
        /// <param name="configManager">Configuration manager for saving</param>
        /// <param name="clipHistory">Clip history to update if max count changes</param>
        public ConfigurationForm(Configuration currentConfig, ConfigurationManager configManager, ClipHistory clipHistory)
        {
            this.config = new Configuration
            {
                MaxClipCount = currentConfig.MaxClipCount,
                MaxTrayMenuItems = currentConfig.MaxTrayMenuItems,
                IgnoreText = currentConfig.IgnoreText,
                IgnoreBitmap = currentConfig.IgnoreBitmap,
                IgnoreFileList = currentConfig.IgnoreFileList,
                //ShowClipsHotkey = currentConfig.ShowClipsHotkey,
                SearchHotkey = currentConfig.SearchHotkey,
                OnlineSearchHotkey = currentConfig.OnlineSearchHotkey,
                SaveHistoryAcrossSessions = currentConfig.SaveHistoryAcrossSessions,
                PurgeBitmapsBetweenSessions = currentConfig.PurgeBitmapsBetweenSessions,
                MultiUserSupport = currentConfig.MultiUserSupport,
                ShowTrayIcon = currentConfig.ShowTrayIcon,
                SelectedTrayIconIndex = currentConfig.SelectedTrayIconIndex,
                RunOnStartup = currentConfig.RunOnStartup,
                PrimaryPasteHotkey = currentConfig.PrimaryPasteHotkey,
                SecondaryPasteHotkey = currentConfig.SecondaryPasteHotkey,
                NavigateHotkey = currentConfig.NavigateHotkey,
                GoogleSearchHotkey = currentConfig.GoogleSearchHotkey,
                GoogleSearchAutoQuotes = currentConfig.GoogleSearchAutoQuotes,
                GoogleSearchAutoNavigate = currentConfig.GoogleSearchAutoNavigate,
                MenuWidthChars = currentConfig.MenuWidthChars,
                UseGraphicalMenuItems = currentConfig.UseGraphicalMenuItems,
                GraphicalItemWidth = currentConfig.GraphicalItemWidth,
                GraphicalItemHeight = currentConfig.GraphicalItemHeight,
                DefaultItem = currentConfig.DefaultItem,
                AddSearchItemWithHotkey = currentConfig.AddSearchItemWithHotkey,
                PopupPositionMode = currentConfig.PopupPositionMode,
                UseCaretPosition = currentConfig.UseCaretPosition,
                PopupScreenCorner = currentConfig.PopupScreenCorner
            };

            this.ShowInTaskbar = false;
            this.configManager = configManager;
            this.clipHistory = clipHistory;
            this.clipSetManager = new ClipSetManager();
            this.originalMultiUserSupport = currentConfig.MultiUserSupport;
            
            InitializeComponents();
            LoadConfigurationToUI();
        }

        /// <summary>
        /// Handles key down events for the form (ESC to close)
        /// </summary>
        private void ConfigurationForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                // Simulate Cancel button click
                BtnCancel_Click(sender, e);
                e.Handled = true;
            }
        }

        /// <summary>
        /// Override CreateParams to set extended window style to prevent taskbar appearance
        /// </summary>
        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_EX_TOOLWINDOW = 0x00000080;
                const int WS_EX_APPWINDOW = 0x00040000;
                
                CreateParams cp = base.CreateParams;
                // Set WS_EX_TOOLWINDOW to hide from taskbar and remove WS_EX_APPWINDOW
                cp.ExStyle |= WS_EX_TOOLWINDOW;
                cp.ExStyle &= ~WS_EX_APPWINDOW;
                return cp;
            }
        }

        /// <summary>
        /// Initializes all form controls
        /// </summary>
        private void InitializeComponents()
        {
            // Form settings - compact size like original ClipX
            this.Text = "Configuration";
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width = 600;
            this.Height = 320;
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.MinimumSize = new Size(500, 280);
            this.ShowInTaskbar = false;

            // Initialize tab control and panels
            InitializeTabControl();
            
            // Initialize tab content
            InitializeGeneralTab();
            InitializeHotkeysTabPlaceholder();
            InitializePopupTabPlaceholder();
            InitializePluginsTabPlaceholder();
            
            // Initialize button bar
            InitializeButtonBar();
            
            // Show General tab by default
            tabListBox.SelectedIndex = 0;
            SwitchTab("General");

            // Enable key preview to capture ESC key
            this.KeyPreview = true;
            this.KeyDown += ConfigurationForm_KeyDown;

            this.Height = 600;
        }
        
        /// <summary>
        /// Initializes the tab control with left-side navigation
        /// </summary>
        private void InitializeTabControl()
        {
            // Create GroupBox container for tab list - compact size with anchoring
            GroupBox tabGroupBox = new GroupBox();
            tabGroupBox.Location = new Point(8, 8);
            tabGroupBox.Size = new Size(110, 210);
            tabGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            tabGroupBox.Text = "";
            this.Controls.Add(tabGroupBox);
            
            // Create ListBox for tab navigation - compact with anchoring
            tabListBox = new ListBox();
            tabListBox.Location = new Point(5, 10);
            tabListBox.Size = new Size(100, 195);
            tabListBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            tabListBox.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            tabListBox.BorderStyle = BorderStyle.FixedSingle;
            tabListBox.BackColor = SystemColors.Window;
            tabListBox.Items.Add("General");
            tabListBox.Items.Add("Hotkeys");
            tabListBox.Items.Add("Popup");
            // Plugins tab hidden for now - will be enabled in future
            // tabListBox.Items.Add("Plugins");
            tabListBox.SelectedIndexChanged += TabListBox_SelectedIndexChanged;
            tabListBox.DrawMode = DrawMode.OwnerDrawFixed;
            tabListBox.ItemHeight = 20;
            tabListBox.DrawItem += TabListBox_DrawItem;
            tabGroupBox.Controls.Add(tabListBox);
            
            // Create GroupBox container for content panels - compact with full anchoring
            GroupBox contentGroupBox = new GroupBox();
            contentGroupBox.Location = new Point(125, 8);
            contentGroupBox.Size = new Size(410, 210);
            contentGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
            contentGroupBox.Text = "";
            this.Controls.Add(contentGroupBox);
            
            // Create panel for General tab - compact with full anchoring
            panelGeneral = new Panel();
            panelGeneral.Location = new Point(8, 12);
            panelGeneral.Size = new Size(395, 192);
            panelGeneral.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
            panelGeneral.BackColor = SystemColors.Control;
            panelGeneral.Visible = false;
            panelGeneral.AutoScroll = true;
            contentGroupBox.Controls.Add(panelGeneral);
            
            // Create panel for Hotkeys tab
            panelHotkeys = new Panel();
            panelHotkeys.Location = new Point(8, 12);
            panelHotkeys.Size = new Size(395, 192);
            panelHotkeys.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
            panelHotkeys.BackColor = SystemColors.Control;
            panelHotkeys.Visible = false;
            panelHotkeys.AutoScroll = true;
            contentGroupBox.Controls.Add(panelHotkeys);
            
            // Create panel for Popup tab
            panelPopup = new Panel();
            panelPopup.Location = new Point(8, 12);
            panelPopup.Size = new Size(395, 192);
            panelPopup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
            panelPopup.BackColor = SystemColors.Control;
            panelPopup.Visible = false;
            panelPopup.AutoScroll = true;
            contentGroupBox.Controls.Add(panelPopup);
            
            // Create panel for Plugins tab
            panelPlugins = new Panel();
            panelPlugins.Location = new Point(8, 12);
            panelPlugins.Size = new Size(395, 192);
            panelPlugins.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
            panelPlugins.BackColor = SystemColors.Control;
            panelPlugins.Visible = false;
            panelPlugins.AutoScroll = true;
            contentGroupBox.Controls.Add(panelPlugins);
            
        }
        
        /// <summary>
        /// Handles custom drawing of tab items for visual highlighting
        /// </summary>
        private void TabListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            
            // Determine if this item is selected
            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            
            // Classic Windows XP/7 style colors
            Color backgroundColor;
            Color textColor;
            
            if (isSelected)
            {
                // Selected item - blue gradient background
                backgroundColor = Color.FromArgb(51, 153, 255);
                textColor = Color.White;
            }
            else
            {
                // Normal item
                backgroundColor = SystemColors.Window;
                textColor = SystemColors.WindowText;
            }
            
            // Draw background
            using (SolidBrush backgroundBrush = new SolidBrush(backgroundColor))
            {
                e.Graphics.FillRectangle(backgroundBrush, e.Bounds);
            }
            
            // Draw text
            string itemText = tabListBox.Items[e.Index].ToString();
            using (SolidBrush textBrush = new SolidBrush(textColor))
            {
                StringFormat format = new StringFormat();
                format.LineAlignment = StringAlignment.Center;
                format.Alignment = StringAlignment.Near;
                
                Rectangle textBounds = new Rectangle(
                    e.Bounds.X + 8,
                    e.Bounds.Y,
                    e.Bounds.Width - 8,
                    e.Bounds.Height
                );
                
                e.Graphics.DrawString(itemText, e.Font, textBrush, textBounds, format);
            }
            
            // Draw focus rectangle if needed
            if ((e.State & DrawItemState.Focus) == DrawItemState.Focus)
            {
                ControlPaint.DrawFocusRectangle(e.Graphics, e.Bounds);
            }
        }
        
        /// <summary>
        /// Handles tab selection changes
        /// </summary>
        private void TabListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabListBox.SelectedItem != null && !isSwitchingTab)
            {
                SwitchTab(tabListBox.SelectedItem.ToString());
            }
        }
        
        /// <summary>
        /// Switches the visible panel based on the selected tab
        /// </summary>
        /// <param name="tabName">Name of the tab to display</param>
        private void SwitchTab(string tabName)
        {
            if (isSwitchingTab) return; // Prevent recursive calls
            
            isSwitchingTab = true;
            try
            {
                // Update ListBox selection first
                if (tabListBox.SelectedItem == null || tabListBox.SelectedItem.ToString() != tabName)
                {
                    tabListBox.SelectedItem = tabName;
                }
                
                // Hide all panels
                panelGeneral.Visible = false;
                panelHotkeys.Visible = false;
                panelPopup.Visible = false;
                panelPlugins.Visible = false;
                
                // Show the selected panel
                switch (tabName)
                {
                    case "General":
                        panelGeneral.Visible = true;
                        break;
                    case "Hotkeys":
                        panelHotkeys.Visible = true;
                        break;
                    case "Popup":
                        panelPopup.Visible = true;
                        break;
                    case "Plugins":
                        panelPlugins.Visible = true;
                        break;
                }
            }
            finally
            {
                isSwitchingTab = false;
            }
        }
        
        /// <summary>
        /// Initializes the General tab with all controls
        /// </summary>
        private void InitializeGeneralTab()
        {
            int yPos = 10;
            int leftMargin = 10;
            
            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "General";
            lblTitle.Location = new Point(leftMargin, yPos);
            lblTitle.Size = new Size(375, 18);
            lblTitle.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.ControlText;
            panelGeneral.Controls.Add(lblTitle);
            yPos += 25;
            
            // Maximum clipboard count
            Label lblMaxClipboards = new Label();
            lblMaxClipboards.Text = "Remember the last";
            lblMaxClipboards.Location = new Point(leftMargin, yPos + 3);
            lblMaxClipboards.Size = new Size(100, 18);
            lblMaxClipboards.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelGeneral.Controls.Add(lblMaxClipboards);
            
            numMaxClipboards = new NumericUpDown();
            numMaxClipboards.Location = new Point(leftMargin + 105, yPos);
            numMaxClipboards.Size = new Size(60, 22);
            numMaxClipboards.Minimum = 4;
            numMaxClipboards.Maximum = 1024;
            numMaxClipboards.Value = 100;
            numMaxClipboards.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            numMaxClipboards.ValueChanged += OnControlValueChanged;
            numMaxClipboards.ValueChanged += NumMaxClipboards_ValueChanged;
            panelGeneral.Controls.Add(numMaxClipboards);
            
            Label lblClipboardsUnit = new Label();
            lblClipboardsUnit.Text = "clipboards [4-1024]";
            lblClipboardsUnit.Location = new Point(leftMargin + 170, yPos + 3);
            lblClipboardsUnit.Size = new Size(120, 18);
            lblClipboardsUnit.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelGeneral.Controls.Add(lblClipboardsUnit);
            yPos += 25;
            
            // Error label for max clipboards
            lblMaxClipboardsError = new Label();
            lblMaxClipboardsError.Location = new Point(leftMargin + 105, yPos);
            lblMaxClipboardsError.Size = new Size(270, 18);
            lblMaxClipboardsError.Font = new Font("Tahoma", 7.5F, FontStyle.Regular);
            lblMaxClipboardsError.ForeColor = Color.Red;
            lblMaxClipboardsError.Text = "";
            lblMaxClipboardsError.Visible = false;
            panelGeneral.Controls.Add(lblMaxClipboardsError);
            yPos += 5;
            
            // Maximum tray menu items
            Label lblMaxTrayItems = new Label();
            lblMaxTrayItems.Text = "Show in tray menu";
            lblMaxTrayItems.Location = new Point(leftMargin, yPos + 3);
            lblMaxTrayItems.Size = new Size(100, 18);
            lblMaxTrayItems.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelGeneral.Controls.Add(lblMaxTrayItems);
            
            numMaxTrayItems = new NumericUpDown();
            numMaxTrayItems.Location = new Point(leftMargin + 105, yPos);
            numMaxTrayItems.Size = new Size(60, 22);
            numMaxTrayItems.Minimum = 4;
            numMaxTrayItems.Maximum = 1024;
            numMaxTrayItems.Value = 15;
            numMaxTrayItems.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            numMaxTrayItems.ValueChanged += OnControlValueChanged;
            panelGeneral.Controls.Add(numMaxTrayItems);
            
            Label lblTrayItemsUnit = new Label();
            lblTrayItemsUnit.Text = "items [4-1024]";
            lblTrayItemsUnit.Location = new Point(leftMargin + 170, yPos + 3);
            lblTrayItemsUnit.Size = new Size(120, 18);
            lblTrayItemsUnit.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelGeneral.Controls.Add(lblTrayItemsUnit);
            yPos += 30;
            
            // Save history across sessions
            chkSaveHistory = new CheckBox();
            chkSaveHistory.Text = "Save history across sessions";
            chkSaveHistory.Location = new Point(leftMargin, yPos);
            chkSaveHistory.Size = new Size(350, 20);
            chkSaveHistory.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            chkSaveHistory.Checked = true;
            chkSaveHistory.CheckedChanged += OnControlValueChanged;
            panelGeneral.Controls.Add(chkSaveHistory);
            yPos += 25;
            
            // Purge bitmap entries between sessions
            chkPurgeBitmaps = new CheckBox();
            chkPurgeBitmaps.Text = "Purge bitmap entries between sessions";
            chkPurgeBitmaps.Location = new Point(leftMargin, yPos);
            chkPurgeBitmaps.Size = new Size(350, 20);
            chkPurgeBitmaps.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            chkPurgeBitmaps.Checked = false;
            chkPurgeBitmaps.CheckedChanged += OnControlValueChanged;
            panelGeneral.Controls.Add(chkPurgeBitmaps);
            yPos += 25;
            
            // Multi-user support
            chkMultiUser = new CheckBox();
            chkMultiUser.Text = "Multi-user support";
            chkMultiUser.Location = new Point(leftMargin, yPos);
            chkMultiUser.Size = new Size(350, 20);
            chkMultiUser.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            chkMultiUser.Checked = true;
            chkMultiUser.CheckedChanged += OnControlValueChanged;
            panelGeneral.Controls.Add(chkMultiUser);
            yPos += 30;
            
            // Content type filters section
            Label lblFilters = new Label();
            lblFilters.Text = "Content Type Filters:";
            lblFilters.Location = new Point(leftMargin, yPos);
            lblFilters.Size = new Size(350, 18);
            lblFilters.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            panelGeneral.Controls.Add(lblFilters);
            yPos += 22;
            
            // Ignore text clipboard entries
            chkIgnoreText = new CheckBox();
            chkIgnoreText.Text = "Ignore text clipboard entries";
            chkIgnoreText.Location = new Point(leftMargin + 10, yPos);
            chkIgnoreText.Size = new Size(350, 20);
            chkIgnoreText.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            chkIgnoreText.Checked = false;
            chkIgnoreText.CheckedChanged += OnControlValueChanged;
            panelGeneral.Controls.Add(chkIgnoreText);
            yPos += 25;
            
            // Ignore bitmap clipboard entries
            chkIgnoreBitmap = new CheckBox();
            chkIgnoreBitmap.Text = "Ignore bitmap clipboard entries";
            chkIgnoreBitmap.Location = new Point(leftMargin + 10, yPos);
            chkIgnoreBitmap.Size = new Size(350, 20);
            chkIgnoreBitmap.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            chkIgnoreBitmap.Checked = false;
            chkIgnoreBitmap.CheckedChanged += OnControlValueChanged;
            panelGeneral.Controls.Add(chkIgnoreBitmap);
            yPos += 25;
            
            // Ignore file list clipboard entries
            chkIgnoreFileList = new CheckBox();
            chkIgnoreFileList.Text = "Ignore file list clipboard entries";
            chkIgnoreFileList.Location = new Point(leftMargin + 10, yPos);
            chkIgnoreFileList.Size = new Size(350, 20);
            chkIgnoreFileList.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            chkIgnoreFileList.Checked = false;
            chkIgnoreFileList.CheckedChanged += OnControlValueChanged;
            panelGeneral.Controls.Add(chkIgnoreFileList);
            yPos += 30;
            
            // Show icon in system tray
            chkShowTrayIcon = new CheckBox();
            chkShowTrayIcon.Text = "Show icon in system tray";
            chkShowTrayIcon.Location = new Point(leftMargin, yPos);
            chkShowTrayIcon.Size = new Size(350, 20);
            chkShowTrayIcon.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            chkShowTrayIcon.Checked = true;
            chkShowTrayIcon.CheckedChanged += OnShowTrayIconChanged;
            panelGeneral.Controls.Add(chkShowTrayIcon);
            yPos += 30;
            
            // System Tray Icon section (indented)
            Label lblTrayIcon = new Label();
            lblTrayIcon.Text = "System Tray Icon:";
            lblTrayIcon.Location = new Point(leftMargin + 20, yPos);
            lblTrayIcon.Size = new Size(100, 18);
            lblTrayIcon.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelGeneral.Controls.Add(lblTrayIcon);
            yPos += 22;
            
            // Previous icon button
            btnPrevIcon = new Button();
            btnPrevIcon.Text = "<";
            btnPrevIcon.Location = new Point(leftMargin + 20, yPos);
            btnPrevIcon.Size = new Size(30, 24);
            btnPrevIcon.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            btnPrevIcon.Click += BtnPrevIcon_Click;
            panelGeneral.Controls.Add(btnPrevIcon);
            
            // Icon preview
            picTrayIcon = new PictureBox();
            picTrayIcon.Location = new Point(leftMargin + 55, yPos);
            picTrayIcon.Size = new Size(32, 32);
            picTrayIcon.BorderStyle = BorderStyle.FixedSingle;
            picTrayIcon.SizeMode = PictureBoxSizeMode.CenterImage;
            panelGeneral.Controls.Add(picTrayIcon);
            
            // Next icon button
            btnNextIcon = new Button();
            btnNextIcon.Text = ">";
            btnNextIcon.Location = new Point(leftMargin + 92, yPos);
            btnNextIcon.Size = new Size(30, 24);
            btnNextIcon.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            btnNextIcon.Click += BtnNextIcon_Click;
            panelGeneral.Controls.Add(btnNextIcon);
            yPos += 40;
            
            // Run ClipX on Startup
            chkRunOnStartup = new CheckBox();
            chkRunOnStartup.Text = "Run on Startup";
            chkRunOnStartup.Location = new Point(leftMargin, yPos);
            chkRunOnStartup.Size = new Size(350, 20);
            chkRunOnStartup.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            chkRunOnStartup.Checked = false;
            chkRunOnStartup.CheckedChanged += OnControlValueChanged;
            panelGeneral.Controls.Add(chkRunOnStartup);
            
            // Update icon preview
            UpdateIconPreview();
        }
        
        /// <summary>
        /// Initializes the Hotkeys tab with all controls
        /// </summary>
        private void InitializeHotkeysTabPlaceholder()
        {
            int yPos = 10;
            int leftMargin = 10;
            int labelWidth = 120;
            int controlWidth = 200;
            
            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "Hotkeys";
            lblTitle.Location = new Point(leftMargin, yPos);
            lblTitle.Size = new Size(375, 18);
            lblTitle.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.ControlText;
            panelHotkeys.Controls.Add(lblTitle);
            yPos += 30;
            
            // Primary Paste hotkey
            Label lblPrimaryPaste = new Label();
            lblPrimaryPaste.Text = "Primary Paste:";
            lblPrimaryPaste.Location = new Point(leftMargin, yPos + 3);
            lblPrimaryPaste.Size = new Size(labelWidth, 18);
            lblPrimaryPaste.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelHotkeys.Controls.Add(lblPrimaryPaste);
            
            txtPrimaryPaste = new HotkeyInputControl();
            txtPrimaryPaste.Location = new Point(leftMargin + labelWidth + 5, yPos);
            txtPrimaryPaste.Size = new Size(controlWidth, 22);
            txtPrimaryPaste.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            txtPrimaryPaste.TextChanged += OnControlValueChanged;
            panelHotkeys.Controls.Add(txtPrimaryPaste);
            yPos += 30;
            
            // Secondary Paste hotkey
            Label lblSecondaryPaste = new Label();
            lblSecondaryPaste.Text = "Secondary Paste:";
            lblSecondaryPaste.Location = new Point(leftMargin, yPos + 3);
            lblSecondaryPaste.Size = new Size(labelWidth, 18);
            lblSecondaryPaste.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelHotkeys.Controls.Add(lblSecondaryPaste);
            
            txtSecondaryPaste = new HotkeyInputControl();
            txtSecondaryPaste.Location = new Point(leftMargin + labelWidth + 5, yPos);
            txtSecondaryPaste.Size = new Size(controlWidth, 22);
            txtSecondaryPaste.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            txtSecondaryPaste.TextChanged += OnControlValueChanged;
            panelHotkeys.Controls.Add(txtSecondaryPaste);
            yPos += 30;
            
            // Search History hotkey
            Label lblSearchHistory = new Label();
            lblSearchHistory.Text = "Search History:";
            lblSearchHistory.Location = new Point(leftMargin, yPos + 3);
            lblSearchHistory.Size = new Size(labelWidth, 18);
            lblSearchHistory.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelHotkeys.Controls.Add(lblSearchHistory);
            
            txtSearchHistory = new HotkeyInputControl();
            txtSearchHistory.Location = new Point(leftMargin + labelWidth + 5, yPos);
            txtSearchHistory.Size = new Size(controlWidth, 22);
            txtSearchHistory.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            txtSearchHistory.TextChanged += OnControlValueChanged;
            panelHotkeys.Controls.Add(txtSearchHistory);
            yPos += 30;
            
            // Navigate hotkey
            Label lblNavigate = new Label();
            lblNavigate.Text = "Navigate:";
            lblNavigate.Location = new Point(leftMargin, yPos + 3);
            lblNavigate.Size = new Size(labelWidth, 18);
            lblNavigate.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelHotkeys.Controls.Add(lblNavigate);
            
            txtNavigate = new HotkeyInputControl();
            txtNavigate.Location = new Point(leftMargin + labelWidth + 5, yPos);
            txtNavigate.Size = new Size(controlWidth, 22);
            txtNavigate.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            txtNavigate.TextChanged += OnControlValueChanged;
            panelHotkeys.Controls.Add(txtNavigate);
            yPos += 30;
            
            // Google Search hotkey
            Label lblGoogleSearch = new Label();
            lblGoogleSearch.Text = "Google Search:";
            lblGoogleSearch.Location = new Point(leftMargin, yPos + 3);
            lblGoogleSearch.Size = new Size(labelWidth, 18);
            lblGoogleSearch.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelHotkeys.Controls.Add(lblGoogleSearch);
            
            txtGoogleSearch = new HotkeyInputControl();
            txtGoogleSearch.Location = new Point(leftMargin + labelWidth + 5, yPos);
            txtGoogleSearch.Size = new Size(controlWidth, 22);
            txtGoogleSearch.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            txtGoogleSearch.TextChanged += OnControlValueChanged;
            panelHotkeys.Controls.Add(txtGoogleSearch);
            yPos += 35;
            
            // Google Search options (indented)
            chkAutoQuotes = new CheckBox();
            chkAutoQuotes.Text = "Auto quotes";
            chkAutoQuotes.Location = new Point(leftMargin + labelWidth + 10, yPos);
            chkAutoQuotes.Size = new Size(controlWidth, 20);
            chkAutoQuotes.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            chkAutoQuotes.Checked = false;
            chkAutoQuotes.CheckedChanged += OnControlValueChanged;
            panelHotkeys.Controls.Add(chkAutoQuotes);
            yPos += 25;
            
            chkAutoNavigate = new CheckBox();
            chkAutoNavigate.Text = "Auto navigate";
            chkAutoNavigate.Location = new Point(leftMargin + labelWidth + 10, yPos);
            chkAutoNavigate.Size = new Size(controlWidth, 20);
            chkAutoNavigate.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            chkAutoNavigate.Checked = true;
            chkAutoNavigate.CheckedChanged += OnControlValueChanged;
            panelHotkeys.Controls.Add(chkAutoNavigate);
        }
        
        /// <summary>
        /// Initializes the Popup tab with all controls
        /// </summary>
        private void InitializePopupTabPlaceholder()
        {
            int yPos = 10;
            int leftMargin = 10;
            int labelWidth = 180;
            
            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "Popup";
            lblTitle.Location = new Point(leftMargin, yPos);
            lblTitle.Size = new Size(375, 18);
            lblTitle.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.ControlText;
            panelPopup.Controls.Add(lblTitle);
            yPos += 30;
            
            // Menu width in characters
            Label lblMenuWidth = new Label();
            lblMenuWidth.Text = "Limit text clipboard menu width to";
            lblMenuWidth.Location = new Point(leftMargin, yPos + 3);
            lblMenuWidth.Size = new Size(labelWidth, 18);
            lblMenuWidth.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelPopup.Controls.Add(lblMenuWidth);
            
            numMenuWidth = new NumericUpDown();
            numMenuWidth.Location = new Point(leftMargin + labelWidth + 5, yPos);
            numMenuWidth.Size = new Size(60, 22);
            numMenuWidth.Minimum = 5;
            numMenuWidth.Maximum = 200;
            numMenuWidth.Value = 45;
            numMenuWidth.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            numMenuWidth.ValueChanged += OnControlValueChanged;
            numMenuWidth.ValueChanged += NumMenuWidth_ValueChanged;
            panelPopup.Controls.Add(numMenuWidth);
            
            Label lblMenuWidthUnit = new Label();
            lblMenuWidthUnit.Text = "chars [5-200]";
            lblMenuWidthUnit.Location = new Point(leftMargin + labelWidth + 70, yPos + 3);
            lblMenuWidthUnit.Size = new Size(100, 18);
            lblMenuWidthUnit.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelPopup.Controls.Add(lblMenuWidthUnit);
            yPos += 25;
            
            // Error label for menu width
            lblMenuWidthError = new Label();
            lblMenuWidthError.Location = new Point(leftMargin + labelWidth + 5, yPos);
            lblMenuWidthError.Size = new Size(200, 18);
            lblMenuWidthError.Font = new Font("Tahoma", 7.5F, FontStyle.Regular);
            lblMenuWidthError.ForeColor = Color.Red;
            lblMenuWidthError.Text = "";
            lblMenuWidthError.Visible = false;
            panelPopup.Controls.Add(lblMenuWidthError);
            yPos += 5;
            
            // Use graphical menu items for bitmap entries
            chkGraphicalMenuItems = new CheckBox();
            chkGraphicalMenuItems.Text = "Use graphical menu items for bitmap entries";
            chkGraphicalMenuItems.Location = new Point(leftMargin, yPos);
            chkGraphicalMenuItems.Size = new Size(350, 20);
            chkGraphicalMenuItems.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            chkGraphicalMenuItems.Checked = true;
            chkGraphicalMenuItems.CheckedChanged += OnGraphicalMenuItemsChanged;
            panelPopup.Controls.Add(chkGraphicalMenuItems);
            yPos += 30;
            
            // Graphical menu settings (indented)
            Label lblGraphicalSettings = new Label();
            lblGraphicalSettings.Text = "Graphical menu settings:";
            lblGraphicalSettings.Location = new Point(leftMargin + 20, yPos);
            lblGraphicalSettings.Size = new Size(350, 18);
            lblGraphicalSettings.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            panelPopup.Controls.Add(lblGraphicalSettings);
            yPos += 22;
            
            // Graphical width
            lblGraphicalWidth = new Label();
            lblGraphicalWidth.Text = "Limit items width to";
            lblGraphicalWidth.Location = new Point(leftMargin + 30, yPos + 3);
            lblGraphicalWidth.Size = new Size(110, 18);
            lblGraphicalWidth.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelPopup.Controls.Add(lblGraphicalWidth);
            
            numGraphicalWidth = new NumericUpDown();
            numGraphicalWidth.Location = new Point(leftMargin + 145, yPos);
            numGraphicalWidth.Size = new Size(60, 22);
            numGraphicalWidth.Minimum = 32;
            numGraphicalWidth.Maximum = 1024;
            numGraphicalWidth.Value = 512;
            numGraphicalWidth.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            numGraphicalWidth.ValueChanged += OnControlValueChanged;
            numGraphicalWidth.ValueChanged += NumGraphicalWidth_ValueChanged;
            panelPopup.Controls.Add(numGraphicalWidth);
            
            Label lblGraphicalWidthUnit = new Label();
            lblGraphicalWidthUnit.Text = "pixels [32-1024]";
            lblGraphicalWidthUnit.Location = new Point(leftMargin + 210, yPos + 3);
            lblGraphicalWidthUnit.Size = new Size(100, 18);
            lblGraphicalWidthUnit.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelPopup.Controls.Add(lblGraphicalWidthUnit);
            yPos += 25;
            
            // Error label for graphical width
            lblGraphicalWidthError = new Label();
            lblGraphicalWidthError.Location = new Point(leftMargin + 145, yPos);
            lblGraphicalWidthError.Size = new Size(200, 18);
            lblGraphicalWidthError.Font = new Font("Tahoma", 7.5F, FontStyle.Regular);
            lblGraphicalWidthError.ForeColor = Color.Red;
            lblGraphicalWidthError.Text = "";
            lblGraphicalWidthError.Visible = false;
            panelPopup.Controls.Add(lblGraphicalWidthError);
            yPos += 3;
            
            // Graphical height
            lblGraphicalHeight = new Label();
            lblGraphicalHeight.Text = "Limit items height to";
            lblGraphicalHeight.Location = new Point(leftMargin + 30, yPos + 3);
            lblGraphicalHeight.Size = new Size(110, 18);
            lblGraphicalHeight.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelPopup.Controls.Add(lblGraphicalHeight);
            
            numGraphicalHeight = new NumericUpDown();
            numGraphicalHeight.Location = new Point(leftMargin + 145, yPos);
            numGraphicalHeight.Size = new Size(60, 22);
            numGraphicalHeight.Minimum = 16;
            numGraphicalHeight.Maximum = 128;
            numGraphicalHeight.Value = 64;
            numGraphicalHeight.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            numGraphicalHeight.ValueChanged += OnControlValueChanged;
            numGraphicalHeight.ValueChanged += NumGraphicalHeight_ValueChanged;
            panelPopup.Controls.Add(numGraphicalHeight);
            
            Label lblGraphicalHeightUnit = new Label();
            lblGraphicalHeightUnit.Text = "pixels [16-128]";
            lblGraphicalHeightUnit.Location = new Point(leftMargin + 210, yPos + 3);
            lblGraphicalHeightUnit.Size = new Size(100, 18);
            lblGraphicalHeightUnit.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelPopup.Controls.Add(lblGraphicalHeightUnit);
            yPos += 25;
            
            // Error label for graphical height
            lblGraphicalHeightError = new Label();
            lblGraphicalHeightError.Location = new Point(leftMargin + 145, yPos);
            lblGraphicalHeightError.Size = new Size(200, 18);
            lblGraphicalHeightError.Font = new Font("Tahoma", 7.5F, FontStyle.Regular);
            lblGraphicalHeightError.ForeColor = Color.Red;
            lblGraphicalHeightError.Text = "";
            lblGraphicalHeightError.Visible = false;
            panelPopup.Controls.Add(lblGraphicalHeightError);
            yPos += 10;
            
            // Default item selection
            GroupBox grpDefaultItem = new GroupBox();
            grpDefaultItem.Text = "Default item";
            grpDefaultItem.Location = new Point(leftMargin, yPos);
            grpDefaultItem.Size = new Size(370, 50);
            grpDefaultItem.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            panelPopup.Controls.Add(grpDefaultItem);
            
            radioLastClipboard = new RadioButton();
            radioLastClipboard.Text = "Last clipboard";
            radioLastClipboard.Location = new Point(10, 20);
            radioLastClipboard.Size = new Size(150, 20);
            radioLastClipboard.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            radioLastClipboard.Checked = false;
            radioLastClipboard.CheckedChanged += OnControlValueChanged;
            grpDefaultItem.Controls.Add(radioLastClipboard);
            
            radioSecondToLast = new RadioButton();
            radioSecondToLast.Text = "Second-to-last clipboard";
            radioSecondToLast.Location = new Point(170, 20);
            radioSecondToLast.Size = new Size(180, 20);
            radioSecondToLast.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            radioSecondToLast.Checked = true;
            radioSecondToLast.CheckedChanged += OnControlValueChanged;
            grpDefaultItem.Controls.Add(radioSecondToLast);
            
            yPos += 60;
            
            // Add search item when triggered with hotkey
            chkAddSearchItem = new CheckBox();
            chkAddSearchItem.Text = "Add search item when triggered with hotkey";
            chkAddSearchItem.Location = new Point(leftMargin, yPos);
            chkAddSearchItem.Size = new Size(350, 20);
            chkAddSearchItem.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            chkAddSearchItem.Checked = true;
            chkAddSearchItem.CheckedChanged += OnControlValueChanged;
            panelPopup.Controls.Add(chkAddSearchItem);
            yPos += 30;
            
            // Use caret position when possible
            chkUseCaretPosition = new CheckBox();
            chkUseCaretPosition.Text = "Use caret position when possible";
            chkUseCaretPosition.Location = new Point(leftMargin, yPos);
            chkUseCaretPosition.Size = new Size(350, 20);
            chkUseCaretPosition.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            chkUseCaretPosition.Checked = true;
            chkUseCaretPosition.CheckedChanged += OnControlValueChanged;
            panelPopup.Controls.Add(chkUseCaretPosition);
            yPos += 30;
            
            // Popup position
            Label lblPopupPosition = new Label();
            lblPopupPosition.Text = "On Hotkey, pop at:";
            lblPopupPosition.Location = new Point(leftMargin, yPos);
            lblPopupPosition.Size = new Size(350, 18);
            lblPopupPosition.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            panelPopup.Controls.Add(lblPopupPosition);
            yPos += 22;
            
            radioMousePosition = new RadioButton();
            radioMousePosition.Text = "Mouse position";
            radioMousePosition.Location = new Point(leftMargin + 10, yPos);
            radioMousePosition.Size = new Size(150, 20);
            radioMousePosition.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            radioMousePosition.Checked = true;
            radioMousePosition.CheckedChanged += OnPopupPositionChanged;
            panelPopup.Controls.Add(radioMousePosition);
            yPos += 25;
            
            radioScreenCorner = new RadioButton();
            radioScreenCorner.Text = "Screen corner:";
            radioScreenCorner.Location = new Point(leftMargin + 10, yPos);
            radioScreenCorner.Size = new Size(150, 20);
            radioScreenCorner.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            radioScreenCorner.Checked = false;
            radioScreenCorner.CheckedChanged += OnPopupPositionChanged;
            panelPopup.Controls.Add(radioScreenCorner);
            yPos += 25;
            
            // Screen corner selection (indented, in a panel for grouping)
            panelScreenCorners = new Panel();
            panelScreenCorners.Location = new Point(leftMargin + 30, yPos);
            panelScreenCorners.Size = new Size(350, 50);
            panelScreenCorners.BackColor = SystemColors.Control;
            panelPopup.Controls.Add(panelScreenCorners);
            
            int cornerYPos = 0;
            radioTopLeft = new RadioButton();
            radioTopLeft.Text = "Top-Left";
            radioTopLeft.Location = new Point(0, cornerYPos);
            radioTopLeft.Size = new Size(80, 20);
            radioTopLeft.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            radioTopLeft.Checked = true;
            radioTopLeft.CheckedChanged += OnControlValueChanged;
            panelScreenCorners.Controls.Add(radioTopLeft);
            
            radioTopRight = new RadioButton();
            radioTopRight.Text = "Top-Right";
            radioTopRight.Location = new Point(90, cornerYPos);
            radioTopRight.Size = new Size(85, 20);
            radioTopRight.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            radioTopRight.Checked = false;
            radioTopRight.CheckedChanged += OnControlValueChanged;
            panelScreenCorners.Controls.Add(radioTopRight);
            cornerYPos += 25;
            
            radioBottomLeft = new RadioButton();
            radioBottomLeft.Text = "Bottom-Left";
            radioBottomLeft.Location = new Point(0, cornerYPos);
            radioBottomLeft.Size = new Size(90, 20);
            radioBottomLeft.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            radioBottomLeft.Checked = false;
            radioBottomLeft.CheckedChanged += OnControlValueChanged;
            panelScreenCorners.Controls.Add(radioBottomLeft);
            
            radioBottomRight = new RadioButton();
            radioBottomRight.Text = "Bottom-Right";
            radioBottomRight.Location = new Point(90, cornerYPos);
            radioBottomRight.Size = new Size(100, 20);
            radioBottomRight.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            radioBottomRight.Checked = false;
            radioBottomRight.CheckedChanged += OnControlValueChanged;
            panelScreenCorners.Controls.Add(radioBottomRight);
            
            // Update initial visibility states
            UpdateGraphicalMenuControlsState();
            UpdateScreenCornerControlsState();
        }
        
        /// <summary>
        /// Initializes placeholder content for Plugins tab
        /// </summary>
        private void InitializePluginsTabPlaceholder()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Plugins";
            lblTitle.Location = new Point(10, 10);
            lblTitle.Size = new Size(375, 18);
            lblTitle.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.ControlText;
            panelPlugins.Controls.Add(lblTitle);
            
            Label lblPlaceholder = new Label();
            lblPlaceholder.Text = "Plugin management functionality will be available in a future update.";
            lblPlaceholder.Location = new Point(10, 35);
            lblPlaceholder.Size = new Size(375, 30);
            lblPlaceholder.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            lblPlaceholder.ForeColor = SystemColors.GrayText;
            panelPlugins.Controls.Add(lblPlaceholder);
        }
        
        /// <summary>
        /// Initializes the button bar at the bottom of the form
        /// </summary>
        private void InitializeButtonBar()
        {
            // Exit ClipX Button - bottom left, anchored to bottom-left
            btnExit = new Button();
            btnExit.Text = "Exit";
            btnExit.Location = new Point(10, 230);
            btnExit.Size = new Size(85, 24);
            btnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnExit.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            btnExit.Click += btnExit_Click;
            this.Controls.Add(btnExit);
            
            // OK Button - bottom right area, anchored to bottom-right
            btnOK = new Button();
            btnOK.Text = "OK";
            btnOK.Location = new Point(310, 230);
            btnOK.Size = new Size(70, 24);
            btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOK.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            btnOK.Click += BtnOK_Click;
            this.Controls.Add(btnOK);
            
            // Cancel Button - compact, anchored to bottom-right
            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(385, 230);
            btnCancel.Size = new Size(70, 24);
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            btnCancel.Click += BtnCancel_Click;
            this.Controls.Add(btnCancel);
            
            // Apply Button - compact, anchored to bottom-right
            btnApply = new Button();
            btnApply.Text = "Apply";
            btnApply.Location = new Point(460, 230);
            btnApply.Size = new Size(70, 24);
            btnApply.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnApply.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            btnApply.Enabled = false; // Disabled by default like in the reference
            btnApply.Click += BtnApply_Click;
            this.Controls.Add(btnApply);
            
            // Set Accept and Cancel buttons
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }
        
        /// <summary>
        /// Adds hover effect to a button
        /// </summary>
        private void AddButtonHoverEffect(Button button, Color normalColor, Color hoverColor)
        {
            // Not needed for classic Windows style
        }
        
        /// <summary>
        /// Handles OK button click - saves and closes
        /// </summary>
        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (ValidateConfiguration())
            {
                try
                {
                    SaveUIToConfiguration();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception)
                {
                    // Error already displayed by SaveUIToConfiguration
                    // Keep form open so user can fix issues
                }
            }
        }
        
        /// <summary>
        /// Handles Apply button click - saves without closing
        /// </summary>
        private void BtnApply_Click(object sender, EventArgs e)
        {
            if (ValidateConfiguration())
            {
                try
                {
                    SaveUIToConfiguration();
                    btnApply.Enabled = false;
                }
                catch (Exception)
                {
                    // Error already displayed by SaveUIToConfiguration
                    // Keep form open so user can fix issues
                }
            }
        }
        
        /// <summary>
        /// Saves UI values to the configuration object
        /// </summary>
        private void SaveUIToConfiguration()
        {
            // Save General tab values
            config.MaxClipCount = (int)numMaxClipboards.Value;
            config.MaxTrayMenuItems = (int)numMaxTrayItems.Value;
            config.SaveHistoryAcrossSessions = chkSaveHistory.Checked;
            config.PurgeBitmapsBetweenSessions = chkPurgeBitmaps.Checked;
            
            // Check if MultiUserSupport is changing
            bool multiUserSupportChanged = config.MultiUserSupport != chkMultiUser.Checked;
            bool newMultiUserSupport = chkMultiUser.Checked;
            
            config.MultiUserSupport = chkMultiUser.Checked;
            config.IgnoreText = chkIgnoreText.Checked;
            config.IgnoreBitmap = chkIgnoreBitmap.Checked;
            config.IgnoreFileList = chkIgnoreFileList.Checked;
            config.ShowTrayIcon = chkShowTrayIcon.Checked;
            config.SelectedTrayIconIndex = currentIconIndex;
            config.RunOnStartup = chkRunOnStartup.Checked;
            
            // Save Hotkeys tab values
            config.PrimaryPasteHotkey = txtPrimaryPaste.GetHotkeyConfig();
            config.SecondaryPasteHotkey = txtSecondaryPaste.GetHotkeyConfig();
            config.SearchHotkey = txtSearchHistory.GetHotkeyConfig();
            config.NavigateHotkey = txtNavigate.GetHotkeyConfig();
            config.GoogleSearchHotkey = txtGoogleSearch.GetHotkeyConfig();
            config.GoogleSearchAutoQuotes = chkAutoQuotes.Checked;
            config.GoogleSearchAutoNavigate = chkAutoNavigate.Checked;
            
            // Save Popup tab values
            config.MenuWidthChars = (int)numMenuWidth.Value;
            config.UseGraphicalMenuItems = chkGraphicalMenuItems.Checked;
            config.GraphicalItemWidth = (int)numGraphicalWidth.Value;
            config.GraphicalItemHeight = (int)numGraphicalHeight.Value;
            config.DefaultItem = radioLastClipboard.Checked ? DefaultMenuItem.LastClipboard : DefaultMenuItem.SecondToLastClipboard;
            config.AddSearchItemWithHotkey = chkAddSearchItem.Checked;
            config.UseCaretPosition = chkUseCaretPosition.Checked;
            config.PopupPositionMode = radioMousePosition.Checked ? PopupPosition.MousePosition : PopupPosition.ScreenCorner;
            
            // Determine which screen corner is selected
            if (radioTopLeft.Checked)
                config.PopupScreenCorner = ScreenCorner.TopLeft;
            else if (radioTopRight.Checked)
                config.PopupScreenCorner = ScreenCorner.TopRight;
            else if (radioBottomLeft.Checked)
                config.PopupScreenCorner = ScreenCorner.BottomLeft;
            else if (radioBottomRight.Checked)
                config.PopupScreenCorner = ScreenCorner.BottomRight;
            
            // Migrate history if MultiUserSupport changed
            if (multiUserSupportChanged)
            {
                HistoryManager historyManager = new HistoryManager(clipSetManager, config);
                bool migrationSuccess = historyManager.MigrateHistoryLocation(originalMultiUserSupport, newMultiUserSupport);
                
                if (!migrationSuccess)
                {
                    DialogResult result = MessageBox.Show(
                        "Failed to migrate history to new storage location. Continue saving configuration?",
                        "Migration Warning",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );
                    
                    if (result == DialogResult.No)
                    {
                        throw new Exception("History migration failed");
                    }
                }
                else
                {
                    // Update the original value for future comparisons
                    originalMultiUserSupport = newMultiUserSupport;
                }
            }
            
            // Save configuration through ConfigurationManager with error handling
            string errorMessage;
            bool success = configManager.Save(config, out errorMessage);
            
            if (!success)
            {
                MessageBox.Show(
                    errorMessage ?? "Failed to save configuration.",
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                throw new Exception("Configuration save failed");
            }
            
            // Update clip history max count if it changed
            if (clipHistory != null)
            {
                clipHistory.SetMaxClipCount(config.MaxClipCount);
            }
        }
        
        /// <summary>
        /// Handles Exit ClipX button click - saves and terminates application
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "This will save configuration and exit. Continue?",
                "Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            
            if (result == DialogResult.Yes)
            {
                if (ValidateConfiguration())
                {
                    try
                    {
                        SaveUIToConfiguration();
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                        // Application exit will be handled by MainForm
                    }
                    catch (Exception)
                    {
                        // Error already displayed by SaveUIToConfiguration
                        // Keep form open so user can fix issues
                    }
                }
            }
        }

        /// <summary>
        /// Loads current configuration values into the form controls
        /// </summary>
        private void LoadConfigurationToUI()
        {
            // Load General tab values with safe defaults
            numMaxClipboards.Value = Math.Max(4, Math.Min(1024, config.MaxClipCount));
            numMaxTrayItems.Value = Math.Max(4, Math.Min(1024, config.MaxTrayMenuItems));
            chkSaveHistory.Checked = config.SaveHistoryAcrossSessions;
            chkPurgeBitmaps.Checked = config.PurgeBitmapsBetweenSessions;
            chkMultiUser.Checked = config.MultiUserSupport;
            chkIgnoreText.Checked = config.IgnoreText;
            chkIgnoreBitmap.Checked = config.IgnoreBitmap;
            chkIgnoreFileList.Checked = config.IgnoreFileList;
            chkShowTrayIcon.Checked = config.ShowTrayIcon;
            currentIconIndex = Math.Max(0, Math.Min(IconManager.GetIconCount() - 1, config.SelectedTrayIconIndex));
            chkRunOnStartup.Checked = config.RunOnStartup;
            
            // Load Hotkeys tab values with null checks
            if (config.PrimaryPasteHotkey != null)
                txtPrimaryPaste.SetHotkeyConfig(config.PrimaryPasteHotkey);
            else
                txtPrimaryPaste.SetHotkeyConfig(new HotkeyConfig(Keys.Insert, KeyModifiers.Control | KeyModifiers.Shift));
                
            if (config.SecondaryPasteHotkey != null)
                txtSecondaryPaste.SetHotkeyConfig(config.SecondaryPasteHotkey);
            else
                txtSecondaryPaste.SetHotkeyConfig(new HotkeyConfig(Keys.V, KeyModifiers.Control | KeyModifiers.Shift));
                
            if (config.SearchHotkey != null)
                txtSearchHistory.SetHotkeyConfig(config.SearchHotkey);
            else
                txtSearchHistory.SetHotkeyConfig(new HotkeyConfig(Keys.F3, KeyModifiers.Control | KeyModifiers.Shift));
                
            if (config.NavigateHotkey != null)
                txtNavigate.SetHotkeyConfig(config.NavigateHotkey);
            else
                txtNavigate.SetHotkeyConfig(new HotkeyConfig(Keys.N, KeyModifiers.Control | KeyModifiers.Shift));
                
            if (config.GoogleSearchHotkey != null)
                txtGoogleSearch.SetHotkeyConfig(config.GoogleSearchHotkey);
            else
                txtGoogleSearch.SetHotkeyConfig(new HotkeyConfig(Keys.G, KeyModifiers.Control | KeyModifiers.Shift));
                
            chkAutoQuotes.Checked = config.GoogleSearchAutoQuotes;
            chkAutoNavigate.Checked = config.GoogleSearchAutoNavigate;
            
            // Load Popup tab values with range validation
            numMenuWidth.Value = Math.Max(5, Math.Min(200, config.MenuWidthChars));
            chkGraphicalMenuItems.Checked = config.UseGraphicalMenuItems;
            numGraphicalWidth.Value = Math.Max(32, Math.Min(1024, config.GraphicalItemWidth));
            numGraphicalHeight.Value = Math.Max(16, Math.Min(128, config.GraphicalItemHeight));
            radioLastClipboard.Checked = (config.DefaultItem == DefaultMenuItem.LastClipboard);
            radioSecondToLast.Checked = (config.DefaultItem == DefaultMenuItem.SecondToLastClipboard);
            chkAddSearchItem.Checked = config.AddSearchItemWithHotkey;
            chkUseCaretPosition.Checked = config.UseCaretPosition;
            radioMousePosition.Checked = (config.PopupPositionMode == PopupPosition.MousePosition);
            radioScreenCorner.Checked = (config.PopupPositionMode == PopupPosition.ScreenCorner);
            
            // Load screen corner selection
            switch (config.PopupScreenCorner)
            {
                case ScreenCorner.TopLeft:
                    radioTopLeft.Checked = true;
                    break;
                case ScreenCorner.TopRight:
                    radioTopRight.Checked = true;
                    break;
                case ScreenCorner.BottomLeft:
                    radioBottomLeft.Checked = true;
                    break;
                case ScreenCorner.BottomRight:
                    radioBottomRight.Checked = true;
                    break;
                default:
                    // Default to TopLeft if invalid value
                    radioTopLeft.Checked = true;
                    break;
            }
            
            // Update icon preview and button states
            UpdateIconPreview();
            UpdateTrayIconControlsState();
            UpdateGraphicalMenuControlsState();
            UpdateScreenCornerControlsState();
        }
        
        /// <summary>
        /// Updates the icon preview picture box
        /// </summary>
        private void UpdateIconPreview()
        {
            try
            {
                Icon icon = IconManager.GetIcon(currentIconIndex);
                if (icon != null)
                {
                    picTrayIcon.Image = icon.ToBitmap();
                }
            }
            catch/* (Exception ex)*/
            {
                // If icon loading fails, just leave the preview empty
                //System.Diagnostics.Debug.WriteLine("Failed to load icon: " + ex.Message);
            }
        }
        
        /// <summary>
        /// Updates the enabled state of tray icon controls
        /// </summary>
        private void UpdateTrayIconControlsState()
        {
            bool enabled = chkShowTrayIcon.Checked;
            btnPrevIcon.Enabled = enabled;
            btnNextIcon.Enabled = enabled;
            picTrayIcon.Enabled = enabled;
        }
        
        /// <summary>
        /// Handles previous icon button click
        /// </summary>
        private void BtnPrevIcon_Click(object sender, EventArgs e)
        {
            int iconCount = IconManager.GetIconCount();
            currentIconIndex--;
            if (currentIconIndex < 0)
            {
                currentIconIndex = iconCount - 1;
            }
            UpdateIconPreview();
            OnControlValueChanged(sender, e);
        }
        
        /// <summary>
        /// Handles next icon button click
        /// </summary>
        private void BtnNextIcon_Click(object sender, EventArgs e)
        {
            int iconCount = IconManager.GetIconCount();
            currentIconIndex++;
            if (currentIconIndex >= iconCount)
            {
                currentIconIndex = 0;
            }
            UpdateIconPreview();
            OnControlValueChanged(sender, e);
        }
        
        /// <summary>
        /// Handles show tray icon checkbox change
        /// </summary>
        private void OnShowTrayIconChanged(object sender, EventArgs e)
        {
            UpdateTrayIconControlsState();
            OnControlValueChanged(sender, e);
        }
        
        /// <summary>
        /// Handles graphical menu items checkbox change
        /// </summary>
        private void OnGraphicalMenuItemsChanged(object sender, EventArgs e)
        {
            UpdateGraphicalMenuControlsState();
            OnControlValueChanged(sender, e);
        }
        
        /// <summary>
        /// Handles popup position radio button change
        /// </summary>
        private void OnPopupPositionChanged(object sender, EventArgs e)
        {
            UpdateScreenCornerControlsState();
            OnControlValueChanged(sender, e);
        }
        
        /// <summary>
        /// Updates the enabled state of graphical menu controls
        /// </summary>
        private void UpdateGraphicalMenuControlsState()
        {
            bool enabled = chkGraphicalMenuItems.Checked;
            lblGraphicalWidth.Enabled = enabled;
            lblGraphicalHeight.Enabled = enabled;
            numGraphicalWidth.Enabled = enabled;
            numGraphicalHeight.Enabled = enabled;
        }
        
        /// <summary>
        /// Updates the enabled state of screen corner controls
        /// </summary>
        private void UpdateScreenCornerControlsState()
        {
            bool enabled = radioScreenCorner.Checked;
            panelScreenCorners.Enabled = enabled;
            radioTopLeft.Enabled = enabled;
            radioTopRight.Enabled = enabled;
            radioBottomLeft.Enabled = enabled;
            radioBottomRight.Enabled = enabled;
        }
        
        /// <summary>
        /// Handles any control value change to enable Apply button
        /// </summary>
        private void OnControlValueChanged(object sender, EventArgs e)
        {
            btnApply.Enabled = true;
        }

        /// <summary>
        /// Handles max clipboards value change for real-time validation
        /// </summary>
        private void NumMaxClipboards_ValueChanged(object sender, EventArgs e)
        {
            ValidateNumericControl(numMaxClipboards, lblMaxClipboardsError, 4, 1024, "Must be between 4 and 1024");
        }

        /// <summary>
        /// Handles menu width value change for real-time validation
        /// </summary>
        private void NumMenuWidth_ValueChanged(object sender, EventArgs e)
        {
            ValidateNumericControl(numMenuWidth, lblMenuWidthError, 5, 200, "Must be between 5 and 200");
        }

        /// <summary>
        /// Handles graphical width value change for real-time validation
        /// </summary>
        private void NumGraphicalWidth_ValueChanged(object sender, EventArgs e)
        {
            ValidateNumericControl(numGraphicalWidth, lblGraphicalWidthError, 32, 1024, "Must be between 32 and 1024");
        }

        /// <summary>
        /// Handles graphical height value change for real-time validation
        /// </summary>
        private void NumGraphicalHeight_ValueChanged(object sender, EventArgs e)
        {
            ValidateNumericControl(numGraphicalHeight, lblGraphicalHeightError, 16, 128, "Must be between 16 and 128");
        }

        /// <summary>
        /// Validates a numeric control and displays inline error message
        /// </summary>
        /// <param name="control">The NumericUpDown control to validate</param>
        /// <param name="errorLabel">The label to display error message</param>
        /// <param name="min">Minimum valid value</param>
        /// <param name="max">Maximum valid value</param>
        /// <param name="errorMessage">Error message to display</param>
        private void ValidateNumericControl(NumericUpDown control, Label errorLabel, decimal min, decimal max, string errorMessage)
        {
            if (control.Value < min || control.Value > max)
            {
                // Show error
                errorLabel.Text = errorMessage;
                errorLabel.Visible = true;
                control.BackColor = Color.FromArgb(255, 230, 230); // Light red background
            }
            else
            {
                // Clear error
                errorLabel.Text = "";
                errorLabel.Visible = false;
                control.BackColor = SystemColors.Window; // Normal background
            }
        }

        /// <summary>
        /// Validates all settings across all tabs
        /// </summary>
        /// <returns>True if all settings are valid, false otherwise</returns>
        private bool ValidateAllSettings()
        {
            bool isValid = true;
            
            // Validate max clipboards
            if (numMaxClipboards.Value < 4 || numMaxClipboards.Value > 1024)
            {
                ValidateNumericControl(numMaxClipboards, lblMaxClipboardsError, 4, 1024, "Must be between 4 and 1024");
                isValid = false;
            }
            
            // Validate menu width
            if (numMenuWidth.Value < 5 || numMenuWidth.Value > 200)
            {
                ValidateNumericControl(numMenuWidth, lblMenuWidthError, 5, 200, "Must be between 5 and 200");
                isValid = false;
            }
            
            // Validate graphical width
            if (numGraphicalWidth.Value < 32 || numGraphicalWidth.Value > 1024)
            {
                ValidateNumericControl(numGraphicalWidth, lblGraphicalWidthError, 32, 1024, "Must be between 32 and 1024");
                isValid = false;
            }
            
            // Validate graphical height
            if (numGraphicalHeight.Value < 16 || numGraphicalHeight.Value > 128)
            {
                ValidateNumericControl(numGraphicalHeight, lblGraphicalHeightError, 16, 128, "Must be between 16 and 128");
                isValid = false;
            }
            
            return isValid;
        }

        /// <summary>
        /// Validates the configuration values
        /// </summary>
        /// <returns>True if valid, false otherwise</returns>
        private bool ValidateConfiguration()
        {
            // First run ValidateAllSettings to show inline errors
            if (!ValidateAllSettings())
            {
                MessageBox.Show(
                    "Please correct the validation errors before saving.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
            
            // Validate max clip count is within range
            if (numMaxClipboards.Value < 4 || numMaxClipboards.Value > 1024)
            {
                MessageBox.Show(
                    "Maximum clipboard count must be between 4 and 1024.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
            
            // Validate menu width is within range
            if (numMenuWidth.Value < 5 || numMenuWidth.Value > 200)
            {
                MessageBox.Show(
                    "Menu width must be between 5 and 200 characters.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
            
            // Validate graphical width is within range
            if (numGraphicalWidth.Value < 32 || numGraphicalWidth.Value > 1024)
            {
                MessageBox.Show(
                    "Graphical item width must be between 32 and 1024 pixels.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
            
            // Validate graphical height is within range
            if (numGraphicalHeight.Value < 16 || numGraphicalHeight.Value > 128)
            {
                MessageBox.Show(
                    "Graphical item height must be between 16 and 128 pixels.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }

            // Warn if all content type filters are enabled
            if (chkIgnoreText.Checked && chkIgnoreBitmap.Checked && chkIgnoreFileList.Checked)
            {
                DialogResult result = MessageBox.Show(
                    "All content type filters are enabled. This will prevent all clipboard captures.\n\nDo you want to continue?",
                    "Warning",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );
                
                if (result == DialogResult.No)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Handles Cancel button click
        /// </summary>
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            // Close the form without saving
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
