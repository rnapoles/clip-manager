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
        
        // UI Controls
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
            LoadConfigurationValues();
        }

        /// <summary>
        /// Initializes all form controls
        /// </summary>
        private void InitializeComponents()
        {
            // Form settings
            this.Text = "ClipManager Configuration";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width = 400;
            this.Height = 340;

            // Clip Settings Group
            grpClipSettings = new GroupBox();
            grpClipSettings.Text = "Clip History Settings";
            grpClipSettings.Location = new Point(10, 10);
            grpClipSettings.Size = new Size(360, 120);

            // Max Clip Count Label
            lblMaxClipCount = new Label();
            lblMaxClipCount.Text = "Maximum Clip Count:";
            lblMaxClipCount.Location = new Point(10, 25);
            lblMaxClipCount.Size = new Size(150, 20);
            grpClipSettings.Controls.Add(lblMaxClipCount);

            // Max Clip Count NumericUpDown
            numMaxClipCount = new NumericUpDown();
            numMaxClipCount.Location = new Point(170, 23);
            numMaxClipCount.Size = new Size(80, 20);
            numMaxClipCount.Minimum = 1;
            numMaxClipCount.Maximum = 1024;
            numMaxClipCount.Value = 25;
            grpClipSettings.Controls.Add(numMaxClipCount);

            // Max Tray Menu Items Label
            lblMaxTrayMenuItems = new Label();
            lblMaxTrayMenuItems.Text = "Max Tray Menu Items:";
            lblMaxTrayMenuItems.Location = new Point(10, 60);
            lblMaxTrayMenuItems.Size = new Size(150, 20);
            grpClipSettings.Controls.Add(lblMaxTrayMenuItems);

            // Max Tray Menu Items NumericUpDown
            numMaxTrayMenuItems = new NumericUpDown();
            numMaxTrayMenuItems.Location = new Point(170, 58);
            numMaxTrayMenuItems.Size = new Size(80, 20);
            numMaxTrayMenuItems.Minimum = 1;
            numMaxTrayMenuItems.Maximum = 1024;
            numMaxTrayMenuItems.Value = 15;
            grpClipSettings.Controls.Add(numMaxTrayMenuItems);

            this.Controls.Add(grpClipSettings);

            // Filter Settings Group
            grpFilterSettings = new GroupBox();
            grpFilterSettings.Text = "Content Filters";
            grpFilterSettings.Location = new Point(10, 140);
            grpFilterSettings.Size = new Size(360, 90);

            // Ignore Text CheckBox
            chkIgnoreText = new CheckBox();
            chkIgnoreText.Text = "Ignore text clips";
            chkIgnoreText.Location = new Point(10, 25);
            chkIgnoreText.Size = new Size(200, 20);
            grpFilterSettings.Controls.Add(chkIgnoreText);

            // Ignore Bitmap CheckBox
            chkIgnoreBitmap = new CheckBox();
            chkIgnoreBitmap.Text = "Ignore bitmap clips";
            chkIgnoreBitmap.Location = new Point(10, 55);
            chkIgnoreBitmap.Size = new Size(200, 20);
            grpFilterSettings.Controls.Add(chkIgnoreBitmap);

            this.Controls.Add(grpFilterSettings);

            // Save Button
            btnSave = new Button();
            btnSave.Text = "Save";
            btnSave.Location = new Point(200, 250);
            btnSave.Size = new Size(80, 30);
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            // Cancel Button
            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(290, 250);
            btnCancel.Size = new Size(80, 30);
            btnCancel.Click += BtnCancel_Click;
            this.Controls.Add(btnCancel);

            // Set Accept and Cancel buttons
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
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
        /// Handles Save button click
        /// </summary>
        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validate configuration
            if (!ValidateConfiguration())
            {
                return;
            }

            // Update configuration object
            int oldMaxClipCount = config.MaxClipCount;
            config.MaxClipCount = (int)numMaxClipCount.Value;
            config.MaxTrayMenuItems = (int)numMaxTrayMenuItems.Value;
            config.IgnoreText = chkIgnoreText.Checked;
            config.IgnoreBitmap = chkIgnoreBitmap.Checked;

            // Save configuration to disk
            bool success = configManager.Save(config);
            
            if (!success)
            {
                MessageBox.Show(
                    "Failed to save configuration. Please check file permissions.",
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            // Update clip history max count if it changed
            if (config.MaxClipCount != oldMaxClipCount && clipHistory != null)
            {
                clipHistory.SetMaxClipCount(config.MaxClipCount);
            }

            // Close the form with OK result
            this.DialogResult = DialogResult.OK;
            this.Close();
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
