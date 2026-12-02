using System;
using System.Drawing;
using System.Windows.Forms;
using ClipManager.Models;

namespace ClipManager
{
    /// <summary>
    /// Dialog that lets the user view, add, edit, and remove fixed (pinned) clipboard items.
    /// Double-clicking a list item loads it into the edit fields.
    /// </summary>
    public class ManageFixedItemsDialog : CustomInputDialog
    {
        private readonly ClipHistory _clipHistory;

        private ListBox  _fixedClipList;
        private Label    _labelDisplayLabel;
        private TextBox  _inputDisplayLabel;
        private Label    _labelValue;
        private TextBox  _inputValue;
        private Button   _addFixedItemButton;
        private Button   _removeFixedItemButton;
        private Button   _moveUpButton;
        private Button   _moveDownButton;
        private Button   _hideDialogButton;

        // The item currently loaded into the edit fields (null = adding new)
        private ClipItem _selectedItem;

        public ManageFixedItemsDialog(ClipHistory clipHistory)
        {
            if (clipHistory == null) throw new ArgumentNullException("clipHistory");
            _clipHistory = clipHistory;

            Text       = "Manage Fixed Items";
            ClientSize = new Size(400, 420);

            BuildControls();
            WireEvents();
        }

        // ─── Build UI ──────────────────────────────────────────────────

        private void BuildControls()
        {
            // List
            _fixedClipList = new ListBox
            {
                Name     = "FixedClipList",
                Location = new Point(12, 12),
                Size     = new Size(376, 140),
                DisplayMember = "DisplayLabel",
                ValueMember = "TextContent"
            };

            // Edit section
            _labelDisplayLabel = new Label
            {
                Text     = "Display label:",
                Location = new Point(12, 164),
                AutoSize = true
            };

            _inputDisplayLabel = new TextBox
            {
                Name     = "InputDisplayLabel",
                Location = new Point(12, 184),
                Width    = 376
            };

            _labelValue = new Label
            {
                Text     = "Value (text to copy):",
                Location = new Point(12, 214),
                AutoSize = true
            };

            _inputValue = new TextBox
            {
                Name     = "InputValue",
                Location = new Point(12, 234),
                Width    = 376
            };

            // Buttons - Row 1: Add/Save and Remove
            _addFixedItemButton = new Button
            {
                Name     = "AddFixedItemButton",
                Text     = "✚",
                Location = new Point(12, 276),
                Width    = 182,
                Enabled  = false
            };

            _removeFixedItemButton = new Button
            {
                Name     = "RemoveFixedItemButton",
                Text     = "🗑️",
                Location = new Point(206, 276),
                Width    = 182,
                Enabled  = false
            };

            // Buttons - Row 2: Move Up, Move Down, and Hide
            _moveUpButton = new Button
            {
                Name     = "MoveUpButton",
                Text     = "▲",
                Location = new Point(12, 310),
                Width    = 90,
                Enabled  = false
            };

            _moveDownButton = new Button
            {
                Name     = "MoveDownButton",
                Text     = "▼",
                Location = new Point(110, 310),
                Width    = 90,
                Enabled  = false
            };

            _hideDialogButton = new Button
            {
                Name     = "HideDialogButton",
                Text     = "➜]",
                Location = new Point(268, 310),
                Width    = 120
            };

            Controls.AddRange(new Control[]
            {
                _fixedClipList,
                _labelDisplayLabel,
                _inputDisplayLabel,
                _labelValue,
                _inputValue,
                _addFixedItemButton,
                _removeFixedItemButton,
                _moveUpButton,
                _moveDownButton,
                _hideDialogButton
            });
        }

        // ─── Event wiring ──────────────────────────────────────────────

        private void WireEvents()
        {
            _fixedClipList.DoubleClick     += FixedClipList_DoubleClick;
            _fixedClipList.SelectedIndexChanged += FixedClipList_SelectedIndexChanged;
            _inputDisplayLabel.TextChanged += (s, e) => UpdateButtonState();
            _inputValue.TextChanged        += (s, e) => UpdateButtonState();
            _addFixedItemButton.Click      += AddFixedItemButton_Click;
            _removeFixedItemButton.Click   += RemoveFixedItemButton_Click;
            _moveUpButton.Click            += MoveUpButton_Click;
            _moveDownButton.Click          += MoveDownButton_Click;
            _hideDialogButton.Click        += (s, e) => HideDialog();
        }

        // ─── Show override — refresh list every time the dialog opens ──

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible)
            {
                RefreshList();
                ClearFields();
            }
        }

        // ─── Helpers ───────────────────────────────────────────────────

        private void RefreshList()
        {
            _fixedClipList.DataSource = null;
            _fixedClipList.DisplayMember = "DisplayLabel";
			_fixedClipList.ValueMember = "TextContent";
            _fixedClipList.DataSource = _clipHistory.GetFixedClips();
            _selectedItem = null;
            UpdateButtonState();
        }

        private void ClearFields()
        {
            _inputDisplayLabel.Text = string.Empty;
            _inputValue.Text        = string.Empty;
            _selectedItem           = null;
            _fixedClipList.ClearSelected();
            UpdateButtonState();
        }

        private void UpdateButtonState()
        {
            bool hasText = !string.IsNullOrWhiteSpace(_inputDisplayLabel.Text) &&
                           !string.IsNullOrWhiteSpace(_inputValue.Text);

            _addFixedItemButton.Text    = _selectedItem != null ? "💾" : "✚";
            _addFixedItemButton.Enabled = hasText;
            _removeFixedItemButton.Enabled = _selectedItem != null;

            // Enable move buttons based on selection and position
            int selectedIndex = _fixedClipList.SelectedIndex;
            _moveUpButton.Enabled = selectedIndex > 0;
            _moveDownButton.Enabled = selectedIndex >= 0 && selectedIndex < _fixedClipList.Items.Count - 1;
        }

        // ─── Event handlers ────────────────────────────────────────────

        private void FixedClipList_SelectedIndexChanged(object sender, EventArgs e)
        {
            _selectedItem = _fixedClipList.SelectedItem as ClipItem;
            UpdateButtonState();
        }

        private void FixedClipList_DoubleClick(object sender, EventArgs e)
        {
            ClipItem item = _fixedClipList.SelectedItem as ClipItem;
            if (item == null) return;

            _selectedItem              = item;
            _inputDisplayLabel.Text    = item.DisplayLabel ?? string.Empty;
            _inputValue.Text           = item.TextContent  ?? string.Empty;
            UpdateButtonState();
        }

        private void AddFixedItemButton_Click(object sender, EventArgs e)
        {
            string label = _inputDisplayLabel.Text.Trim();
            string value = _inputValue.Text.Trim();

            if (string.IsNullOrEmpty(label) || string.IsNullOrEmpty(value))
                return;

            if (_selectedItem != null)
            {
                // Update existing item
                _selectedItem.DisplayLabel = label;
                _clipHistory.UpdateFixedClipText(_selectedItem, value);
            }
            else
            {
                // Add new item
                ClipItem newItem = new ClipItem
                {
                    ContentType  = ClipContentType.Text,
                    DisplayLabel = label,
                    TextContent  = value
                };

                bool added = _clipHistory.AddFixedClip(newItem);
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
                _inputDisplayLabel.Focus();

            }

            RefreshList();
            ClearFields();
        }

        private void RemoveFixedItemButton_Click(object sender, EventArgs e)
        {
            if (_selectedItem == null) return;

            _clipHistory.RemoveFixedClip(_selectedItem);
            RefreshList();
            ClearFields();
        }

        private void MoveUpButton_Click(object sender, EventArgs e)
        {
            int selectedIndex = _fixedClipList.SelectedIndex;
            if (selectedIndex <= 0) return;

            ClipItem item = _fixedClipList.SelectedItem as ClipItem;
            if (item == null) return;

            _clipHistory.MoveFixedClip(item, selectedIndex - 1);
            RefreshList();
            _fixedClipList.SelectedIndex = selectedIndex - 1;
        }

        private void MoveDownButton_Click(object sender, EventArgs e)
        {
            int selectedIndex = _fixedClipList.SelectedIndex;
            if (selectedIndex < 0 || selectedIndex >= _fixedClipList.Items.Count - 1) return;

            ClipItem item = _fixedClipList.SelectedItem as ClipItem;
            if (item == null) return;

            _clipHistory.MoveFixedClip(item, selectedIndex + 1);
            RefreshList();
            _fixedClipList.SelectedIndex = selectedIndex + 1;
        }
    }
}
