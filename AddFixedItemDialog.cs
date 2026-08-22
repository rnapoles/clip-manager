using System;
using System.Drawing;
using System.Windows.Forms;
using ClipManager.Models;

namespace ClipManager
{
    /// <summary>
    /// Dialog that lets the user add a new fixed (pinned) clipboard item.
    /// Both the label and value fields must be non-empty before the Add button enables.
    /// </summary>
    public class AddFixedItemDialog : CustomInputDialog
    {
        private readonly ClipHistory _clipHistory;

        private Label      _labelDisplayLabel;
        private TextBox    _inputDisplayLabel;
        private Label      _labelValue;
        private TextBox    _inputValue;
        private Button     _addFixedItemButton;
        private Button     _hideDialogButton;

        public AddFixedItemDialog(ClipHistory clipHistory)
        {
            if (clipHistory == null) throw new ArgumentNullException("clipHistory");
            _clipHistory = clipHistory;

            Text            = "Add Fixed Item";
            ClientSize      = new Size(360, 170);

            BuildControls();
            WireEvents();
        }

        private void BuildControls()
        {
            _labelDisplayLabel = new Label
            {
                Text     = "Display label:",
                Location = new Point(12, 18),
                AutoSize = true
            };

            _inputDisplayLabel = new TextBox
            {
                Name     = "InputDisplayLabel",
                Location = new Point(12, 38),
                Width    = 335
            };

            _labelValue = new Label
            {
                Text     = "Value (text to copy):",
                Location = new Point(12, 72),
                AutoSize = true
            };

            _inputValue = new TextBox
            {
                Name     = "InputValue",
                Location = new Point(12, 92),
                Width    = 335
            };

            _addFixedItemButton = new Button
            {
                Name     = "AddFixedItemButton",
                Text     = "Add Fixed Item",
                Location = new Point(12, 132),
                Width    = 130,
                Enabled  = false
            };

            _hideDialogButton = new Button
            {
                Name     = "HideDialogButton",
                Text     = "Cancel",
                Location = new Point(217, 132),
                Width    = 130
            };

            Controls.AddRange(new Control[]
            {
                _labelDisplayLabel,
                _inputDisplayLabel,
                _labelValue,
                _inputValue,
                _addFixedItemButton,
                _hideDialogButton
            });
        }

        private void WireEvents()
        {
            _inputDisplayLabel.TextChanged += (s, e) => UpdateButtonState();
            _inputValue.TextChanged        += (s, e) => UpdateButtonState();
            _addFixedItemButton.Click      += AddFixedItemButton_Click;
            _hideDialogButton.Click        += (s, e) => HideDialog();
        }

        private void UpdateButtonState()
        {
            _addFixedItemButton.Enabled =
                !string.IsNullOrWhiteSpace(_inputDisplayLabel.Text) &&
                !string.IsNullOrWhiteSpace(_inputValue.Text);
        }

        private void AddFixedItemButton_Click(object sender, EventArgs e)
        {
            string label = _inputDisplayLabel.Text.Trim();
            string value = _inputValue.Text.Trim();

            if (string.IsNullOrEmpty(label) || string.IsNullOrEmpty(value))
                return;

            ClipItem item = new ClipItem
            {
                ContentType  = ClipContentType.Text,
                DisplayLabel = label,
                TextContent  = value
            };

            bool added = _clipHistory.AddFixedClip(item);
            if (!added)
            {
                MessageBox.Show(
                    "A fixed item with the same value already exists.",
                    "Duplicate",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            // Clear fields ready for the next entry
            _inputDisplayLabel.Text = string.Empty;
            _inputValue.Text        = string.Empty;
            _inputDisplayLabel.Focus();

            /*MessageBox.Show(
                "Fixed item added successfully.",
                "Added",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );*/

        }
    }
}
