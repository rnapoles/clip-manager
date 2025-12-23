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
        // UI Controls (legacy - will be moved to appropriate tabs)
        private Label lblMaxClipCount;
        private NumericUpDown numMaxClipCount;
        private Label lblMaxTrayMenuItems;
        private NumericUpDown numMaxTrayMenuItems;
        private CheckBox chkIgnoreText;
        private CheckBox chkIgnoreBitmap;
        private Button btnSave;
        private Button btnCancel;
        private GroupBox grpClipSettings;
        private GroupBox grpFilterSettings;
        
        // Button bar controls
        private Button btnOK;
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
                ShowClipsHotkey = currentConfig.ShowClipsHotkey,
                SearchHotkey = currentConfig.SearchHotkey,
                OnlineSearchHotkey = currentConfig.OnlineSearchHotkey
            };
            
            this.configManager = configManager;
            this.clipHistory = clipHistory;
            
            InitializeComponents();
            // LoadConfigurationValues will be implemented in task 8 when General tab controls are added
            // LoadConfigurationValues();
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
            
            // Initialize tab content (placeholder for now - will be implemented in later tasks)
            InitializeGeneralTabPlaceholder();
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
        /// Initializes placeholder content for General tab
        /// </summary>
        private void InitializeGeneralTabPlaceholder()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "General";
            lblTitle.Location = new Point(10, 10);
            lblTitle.Size = new Size(375, 18);
            lblTitle.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.ControlText;
            panelGeneral.Controls.Add(lblTitle);
            
            Label lblPlaceholder = new Label();
            lblPlaceholder.Text = "Configuration options will be available here in task 8.";
            lblPlaceholder.Location = new Point(10, 35);
            lblPlaceholder.Size = new Size(375, 30);
            lblPlaceholder.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            lblPlaceholder.ForeColor = SystemColors.GrayText;
            panelGeneral.Controls.Add(lblPlaceholder);
        }
        
        /// <summary>
        /// Initializes placeholder content for Hotkeys tab
        /// </summary>
        private void InitializeHotkeysTabPlaceholder()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Hotkeys";
            lblTitle.Location = new Point(10, 10);
            lblTitle.Size = new Size(375, 18);
            lblTitle.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.ControlText;
            panelHotkeys.Controls.Add(lblTitle);
            
            Label lblPlaceholder = new Label();
            lblPlaceholder.Text = "Keyboard shortcut configuration will be available here in task 9.";
            lblPlaceholder.Location = new Point(10, 35);
            lblPlaceholder.Size = new Size(375, 30);
            lblPlaceholder.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            lblPlaceholder.ForeColor = SystemColors.GrayText;
            panelHotkeys.Controls.Add(lblPlaceholder);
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
            // TODO: Implement save logic in later tasks
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        
        /// <summary>
        /// Handles Apply button click - saves without closing
        /// </summary>
        private void BtnApply_Click(object sender, EventArgs e)
        {
            // TODO: Implement save logic in later tasks
            // For now, just enable the button when changes are made
        }
        
        /// <summary>
        /// Handles Exit ClipX button click - saves and terminates application
        /// </summary>
        private void BtnExitClipX_Click(object sender, EventArgs e)
        {
            // TODO: Implement save and exit logic in later tasks
            DialogResult result = MessageBox.Show(
                "This will save configuration and exit ClipX. Continue?",
                "Exit ClipX",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            
            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
                // Application exit will be handled by MainForm
            }
        }

        /// <summary>
        /// Loads current configuration values into the form controls
        /// </summary>
        private void LoadConfigurationValues()
        {
            numMaxClipCount.Value = config.MaxClipCount;
            numMaxTrayMenuItems.Value = config.MaxTrayMenuItems;
            chkIgnoreText.Checked = config.IgnoreText;
            chkIgnoreBitmap.Checked = config.IgnoreBitmap;
        }

        /// <summary>
        /// Validates the configuration values
        /// </summary>
        /// <returns>True if valid, false otherwise</returns>
        private bool ValidateConfiguration()
        {
            // Validate max clip count is within range
            if (numMaxClipCount.Value < 1 || numMaxClipCount.Value > 1024)
            {
                MessageBox.Show(
                    "Maximum clip count must be between 1 and 1024.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }

            // Validate max tray menu items is within range
            if (numMaxTrayMenuItems.Value < 1 || numMaxTrayMenuItems.Value > 1024)
            {
                MessageBox.Show(
                    "Maximum tray menu items must be between 1 and 1024.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }

            // Warn if both filters are enabled
            if (chkIgnoreText.Checked && chkIgnoreBitmap.Checked)
            {
                DialogResult result = MessageBox.Show(
                    "Both text and bitmap filters are enabled. This will prevent all clipboard captures.\n\nDo you want to continue?",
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
