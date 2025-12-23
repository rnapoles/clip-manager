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
        
        // Tab navigation controls
        private ListBox tabListBox;
        private Panel panelGeneral;
        private Panel panelHotkeys;
        private Panel panelPopup;
        private Panel panelPlugins;
        private bool isSwitchingTab = false; // Flag to prevent recursive tab switching
        
        // General tab controls
        private NumericUpDown numMaxClipboards;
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
        
        // Button bar controls
        private Button btnOK;
        private Button btnCancel;
        private Button btnApply;
        private Button btnExitClipX;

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
                ShowClipsHotkey = currentConfig.ShowClipsHotkey,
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
                GoogleSearchAutoNavigate = currentConfig.GoogleSearchAutoNavigate
            };
            
            this.configManager = configManager;
            this.clipHistory = clipHistory;
            this.currentIconIndex = currentConfig.SelectedTrayIconIndex;
            
            InitializeComponents();
            LoadConfigurationToUI();
        }

        /// <summary>
        /// Initializes all form controls
        /// </summary>
        private void InitializeComponents()
        {
            // Form settings - compact size like original ClipX
            this.Text = "ClipX - Configuration";
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width = 550;
            this.Height = 320;
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.MinimumSize = new Size(500, 280);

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
            tabListBox.Items.Add("Plugins");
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
            int controlSpacing = 8;
            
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
            panelGeneral.Controls.Add(numMaxClipboards);
            
            Label lblClipboardsUnit = new Label();
            lblClipboardsUnit.Text = "clipboards [4-1024]";
            lblClipboardsUnit.Location = new Point(leftMargin + 170, yPos + 3);
            lblClipboardsUnit.Size = new Size(120, 18);
            lblClipboardsUnit.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            panelGeneral.Controls.Add(lblClipboardsUnit);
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
            chkRunOnStartup.Text = "Run ClipX on Startup";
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
        /// Initializes placeholder content for Popup tab
        /// </summary>
        private void InitializePopupTabPlaceholder()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Popup";
            lblTitle.Location = new Point(10, 10);
            lblTitle.Size = new Size(375, 18);
            lblTitle.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.ControlText;
            panelPopup.Controls.Add(lblTitle);
            
            Label lblPlaceholder = new Label();
            lblPlaceholder.Text = "Popup menu customization options will be available here in task 10.";
            lblPlaceholder.Location = new Point(10, 35);
            lblPlaceholder.Size = new Size(375, 30);
            lblPlaceholder.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            lblPlaceholder.ForeColor = SystemColors.GrayText;
            panelPopup.Controls.Add(lblPlaceholder);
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
            lblPlaceholder.Text = "Plugin management will be available here in task 11.";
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
            btnExitClipX = new Button();
            btnExitClipX.Text = "Exit ClipX";
            btnExitClipX.Location = new Point(10, 230);
            btnExitClipX.Size = new Size(85, 24);
            btnExitClipX.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnExitClipX.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            btnExitClipX.Click += BtnExitClipX_Click;
            this.Controls.Add(btnExitClipX);
            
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
                SaveUIToConfiguration();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
        
        /// <summary>
        /// Handles Apply button click - saves without closing
        /// </summary>
        private void BtnApply_Click(object sender, EventArgs e)
        {
            if (ValidateConfiguration())
            {
                SaveUIToConfiguration();
                btnApply.Enabled = false;
            }
        }
        
        /// <summary>
        /// Saves UI values to the configuration object
        /// </summary>
        private void SaveUIToConfiguration()
        {
            // Save General tab values
            config.MaxClipCount = (int)numMaxClipboards.Value;
            config.SaveHistoryAcrossSessions = chkSaveHistory.Checked;
            config.PurgeBitmapsBetweenSessions = chkPurgeBitmaps.Checked;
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
            
            // Save configuration through ConfigurationManager
            try
            {
                configManager.Save(config);
                
                // Update clip history max count if it changed
                if (clipHistory != null)
                {
                    clipHistory.SetMaxClipCount(config.MaxClipCount);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to save configuration: " + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        
        /// <summary>
        /// Handles Exit ClipX button click - saves and terminates application
        /// </summary>
        private void BtnExitClipX_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "This will save configuration and exit ClipX. Continue?",
                "Exit ClipX",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            
            if (result == DialogResult.Yes)
            {
                if (ValidateConfiguration())
                {
                    SaveUIToConfiguration();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    // Application exit will be handled by MainForm
                }
            }
        }

        /// <summary>
        /// Loads current configuration values into the form controls
        /// </summary>
        private void LoadConfigurationToUI()
        {
            // Load General tab values
            numMaxClipboards.Value = config.MaxClipCount;
            chkSaveHistory.Checked = config.SaveHistoryAcrossSessions;
            chkPurgeBitmaps.Checked = config.PurgeBitmapsBetweenSessions;
            chkMultiUser.Checked = config.MultiUserSupport;
            chkIgnoreText.Checked = config.IgnoreText;
            chkIgnoreBitmap.Checked = config.IgnoreBitmap;
            chkIgnoreFileList.Checked = config.IgnoreFileList;
            chkShowTrayIcon.Checked = config.ShowTrayIcon;
            currentIconIndex = config.SelectedTrayIconIndex;
            chkRunOnStartup.Checked = config.RunOnStartup;
            
            // Load Hotkeys tab values
            txtPrimaryPaste.SetHotkeyConfig(config.PrimaryPasteHotkey);
            txtSecondaryPaste.SetHotkeyConfig(config.SecondaryPasteHotkey);
            txtSearchHistory.SetHotkeyConfig(config.SearchHotkey);
            txtNavigate.SetHotkeyConfig(config.NavigateHotkey);
            txtGoogleSearch.SetHotkeyConfig(config.GoogleSearchHotkey);
            chkAutoQuotes.Checked = config.GoogleSearchAutoQuotes;
            chkAutoNavigate.Checked = config.GoogleSearchAutoNavigate;
            
            // Update icon preview and button states
            UpdateIconPreview();
            UpdateTrayIconControlsState();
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
            catch (Exception ex)
            {
                // If icon loading fails, just leave the preview empty
                System.Diagnostics.Debug.WriteLine("Failed to load icon: " + ex.Message);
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
        /// Handles any control value change to enable Apply button
        /// </summary>
        private void OnControlValueChanged(object sender, EventArgs e)
        {
            btnApply.Enabled = true;
        }

        /// <summary>
        /// Validates the configuration values
        /// </summary>
        /// <returns>True if valid, false otherwise</returns>
        private bool ValidateConfiguration()
        {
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
