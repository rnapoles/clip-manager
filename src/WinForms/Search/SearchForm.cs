using System;
using System.Drawing;
using System.Windows.Forms;
using ClipManager.Models;

namespace ClipManager
{
    /// <summary>
    /// Search form for filtering and selecting clipboard history items
    /// </summary>
    public class SearchForm : Form
    {
        private TextBox searchTextBox;
        private ListBox resultsListBox;
        private Button clearHistoryButton;
        private Button clearBitmapsButton;
        private Button moveToTopButton;
        private Button moveUpButton;
        private Button moveDownButton;
        private Button moveToBottomButton;
        private Button editButton;
        private Button removeButton;
        private Label itemCountLabel;
        private ClipHistory clipHistory;
        private ClipboardWriter clipboardWriter;

        /// <summary>
        /// Initializes a new instance of SearchForm
        /// </summary>
        /// <param name="clipHistory">The clipboard history to search</param>
        /// <param name="clipboardWriter">Writer for placing clips on clipboard</param>
        public SearchForm(ClipHistory clipHistory, ClipboardWriter clipboardWriter)
        {
            if (clipHistory == null)
            {
                throw new ArgumentNullException("clipHistory");
            }

            if (clipboardWriter == null)
            {
                throw new ArgumentNullException("clipboardWriter");
            }

            this.clipHistory = clipHistory;
            this.clipboardWriter = clipboardWriter;
            this.ShowInTaskbar = false;

            InitializeComponents();
            LoadAllClips();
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
        /// Initializes the form components
        /// </summary>
        private void InitializeComponents()
        {
            // Configure form
            this.Text = "ClipManager - Search";
            this.Width = 650;
            this.Height = 450;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;

            // Create search label
            Label searchLabel = new Label();
            searchLabel.Text = "Search:";
            searchLabel.Location = new Point(10, 15);
            searchLabel.AutoSize = true;
            this.Controls.Add(searchLabel);

            // Create search text box
            searchTextBox = new TextBox();
            searchTextBox.Location = new Point(70, 12);
            searchTextBox.Width = 400;
            searchTextBox.TextChanged += SearchTextBox_TextChanged;
            this.Controls.Add(searchTextBox);

            // Create clear history button
            clearHistoryButton = new Button();
            clearHistoryButton.Text = "Clear History";
            clearHistoryButton.Location = new Point(480, 10);
            clearHistoryButton.Width = 140;
            clearHistoryButton.Click += ClearHistoryButton_Click;
            this.Controls.Add(clearHistoryButton);

            // Create clear bitmaps button
            clearBitmapsButton = new Button();
            clearBitmapsButton.Text = "Clear Bitmaps";
            clearBitmapsButton.Location = new Point(480, 40);
            clearBitmapsButton.Width = 140;
            clearBitmapsButton.Click += ClearBitmapsButton_Click;
            this.Controls.Add(clearBitmapsButton);

            // Create results label
            Label resultsLabel = new Label();
            resultsLabel.Text = "Results:";
            resultsLabel.Location = new Point(10, 45);
            resultsLabel.AutoSize = true;
            this.Controls.Add(resultsLabel);

            // Create results list box
            resultsListBox = new ListBox();
            resultsListBox.Location = new Point(10, 70);
            resultsListBox.Width = 460;
            resultsListBox.Height = 290;
            resultsListBox.SelectionMode = SelectionMode.MultiExtended; // Enable multi-selection
            resultsListBox.DoubleClick += ResultsListBox_DoubleClick;
            resultsListBox.KeyDown += ResultsListBox_KeyDown;
            resultsListBox.SelectedIndexChanged += ResultsListBox_SelectedIndexChanged;
            this.Controls.Add(resultsListBox);

            // Create item count label
            itemCountLabel = new Label();
            itemCountLabel.Location = new Point(10, 370);
            itemCountLabel.Width = 460;
            itemCountLabel.Height = 20;
            itemCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            itemCountLabel.Text = "0 items";
            this.Controls.Add(itemCountLabel);

            // Create button panel for reordering and editing
            int buttonX = 480;
            int buttonY = 80;
            int buttonWidth = 140;
            int buttonHeight = 30;
            int buttonSpacing = 10;

            // Move to Top button
            moveToTopButton = new Button();
            moveToTopButton.Text = "Move to Top";
            moveToTopButton.Location = new Point(buttonX, buttonY);
            moveToTopButton.Width = buttonWidth;
            moveToTopButton.Height = buttonHeight;
            moveToTopButton.Click += MoveToTopButton_Click;
            moveToTopButton.Enabled = false;
            this.Controls.Add(moveToTopButton);

            // Move Up button
            moveUpButton = new Button();
            moveUpButton.Text = "Move Up";
            moveUpButton.Location = new Point(buttonX, buttonY + (buttonHeight + buttonSpacing));
            moveUpButton.Width = buttonWidth;
            moveUpButton.Height = buttonHeight;
            moveUpButton.Click += MoveUpButton_Click;
            moveUpButton.Enabled = false;
            this.Controls.Add(moveUpButton);

            // Move Down button
            moveDownButton = new Button();
            moveDownButton.Text = "Move Down";
            moveDownButton.Location = new Point(buttonX, buttonY + (buttonHeight + buttonSpacing) * 2);
            moveDownButton.Width = buttonWidth;
            moveDownButton.Height = buttonHeight;
            moveDownButton.Click += MoveDownButton_Click;
            moveDownButton.Enabled = false;
            this.Controls.Add(moveDownButton);

            // Move to Bottom button
            moveToBottomButton = new Button();
            moveToBottomButton.Text = "Move to Bottom";
            moveToBottomButton.Location = new Point(buttonX, buttonY + (buttonHeight + buttonSpacing) * 3);
            moveToBottomButton.Width = buttonWidth;
            moveToBottomButton.Height = buttonHeight;
            moveToBottomButton.Click += MoveToBottomButton_Click;
            moveToBottomButton.Enabled = false;
            this.Controls.Add(moveToBottomButton);

            // Edit button
            editButton = new Button();
            editButton.Text = "Edit Text";
            editButton.Location = new Point(buttonX, buttonY + (buttonHeight + buttonSpacing) * 4);
            editButton.Width = buttonWidth;
            editButton.Height = buttonHeight;
            editButton.Click += EditButton_Click;
            editButton.Enabled = false;
            this.Controls.Add(editButton);

            // Remove button
            removeButton = new Button();
            removeButton.Text = "Remove";
            removeButton.Location = new Point(buttonX, buttonY + (buttonHeight + buttonSpacing) * 5);
            removeButton.Width = buttonWidth;
            removeButton.Height = buttonHeight;
            removeButton.Click += RemoveButton_Click;
            removeButton.Enabled = false;
            this.Controls.Add(removeButton);

            // Set focus to search box
            this.ActiveControl = searchTextBox;
            
            // Enable key preview to capture ESC key
            this.KeyPreview = true;
            this.KeyDown += SearchForm_KeyDown;
            
            clipHistory.AutoSaveRequested += ClipHistory_AutoSaveRequested;
            clipHistory.Changed += ClipHistory_Changed;
            
            UpdateClearBitmapsButton();
        }

        /// <summary>
        /// Handles key down events for the form (ESC to close)
        /// </summary>
        private void SearchForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
                e.Handled = true;
            }
        }

        private void ClipHistory_AutoSaveRequested(object sender, EventArgs e)
        {
            // Auto-save is handled elsewhere, no action needed here
        }

        private void ClipHistory_Changed(object sender, EventArgs e)
        {
            UpdateCaption();
            UpdateClearBitmapsButton();
        }
        
        private void UpdateCaption()
        {
            this.Text = "ClipManager - Search";
            int count = clipHistory.GetClips().Count;

            if(count > 0){
                this.Text = String.Format("ClipManager - Search - {0} Items.", count);
            }
        }

        /// <summary>
        /// Loads all clips into the results list
        /// </summary>
        private void LoadAllClips()
        {
            var clips = clipHistory.GetClips();
            PopulateResults(clips);
        }

        /// <summary>
        /// Handles text changes in the search box for real-time filtering
        /// </summary>
        private void SearchTextBox_TextChanged(object sender, EventArgs e)
        {
            string searchText = searchTextBox.Text;
            var filteredClips = clipHistory.SearchClips(searchText);
            PopulateResults(filteredClips);
        }

        /// <summary>
        /// Populates the results list box with clips
        /// </summary>
        /// <param name="clips">List of clips to display</param>
        private void PopulateResults(System.Collections.Generic.List<ClipItem> clips)
        {
            resultsListBox.Items.Clear();

            if (clips.Count == 0)
            {
                resultsListBox.Items.Add("No clips found");
                itemCountLabel.Text = "0 items";
                return;
            }

            foreach (var clip in clips)
            {
                string preview = clip.GetPreview(80);
                resultsListBox.Items.Add(new ClipListItem(clip, preview));
            }

            // Update item count label
            itemCountLabel.Text = clips.Count + (clips.Count == 1 ? " item" : " items");
        }

        /// <summary>
        /// Handles double-click on a result item
        /// </summary>
        private void ResultsListBox_DoubleClick(object sender, EventArgs e)
        {
            SelectCurrentClip();
        }

        /// <summary>
        /// Handles key press in results list (Enter key)
        /// </summary>
        private void ResultsListBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SelectCurrentClip();
                e.Handled = true;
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
        /// Writes the currently selected clip to the clipboard
        /// </summary>
        private void SelectCurrentClip(bool closeWindows = true)
        {
            if (resultsListBox.SelectedItem == null)
            {
                return;
            }

            ClipListItem selectedItem = resultsListBox.SelectedItem as ClipListItem;
            if (selectedItem == null || selectedItem.Clip == null)
            {
                return;
            }

            bool success = clipboardWriter.WriteToClipboard(selectedItem.Clip);

            if (success)
            {
                // Close the form after successful selection
                if(closeWindows){
                  this.Close();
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

        /// <summary>
        /// Handles selection changes in the results list to enable/disable buttons
        /// </summary>
        private void ResultsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedCount = resultsListBox.SelectedItems.Count;
            bool hasSelection = selectedCount > 0;
            bool hasSingleSelection = selectedCount == 1;
            
            ClipListItem selectedItem = resultsListBox.SelectedItem as ClipListItem;
            bool isTextClip = hasSingleSelection && selectedItem != null && 
                             selectedItem.Clip != null && 
                             selectedItem.Clip.ContentType == ClipContentType.Text;

            // Enable/disable buttons based on selection
            bool isAtTop = hasSingleSelection && resultsListBox.SelectedIndex == 0;
            bool isAtBottom = hasSingleSelection && resultsListBox.SelectedIndex == resultsListBox.Items.Count - 1;
            
            // Movement buttons only work with single selection
            moveToTopButton.Enabled = hasSingleSelection && !isAtTop;
            moveUpButton.Enabled = hasSingleSelection && !isAtTop;
            moveDownButton.Enabled = hasSingleSelection && !isAtBottom;
            moveToBottomButton.Enabled = hasSingleSelection && !isAtBottom;
            
            // Edit only works with single text clip
            editButton.Enabled = isTextClip;
            
            // Remove works with single or multiple selection
            removeButton.Enabled = hasSelection;
            
            // Update button text to show count
            if (selectedCount > 1)
            {
                removeButton.Text = "Remove (" + selectedCount + ")";
            }
            else
            {
                removeButton.Text = "Remove";
            }
        }

        /// <summary>
        /// Handles the Clear History button click
        /// </summary>
        private void ClearHistoryButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear all clipboard history?",
                "Clear History",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                clipHistory.Clear();
                LoadAllClips();
            }
        }

        /// <summary>
        /// Handles the Clear Bitmaps button click
        /// </summary>
        private void ClearBitmapsButton_Click(object sender, EventArgs e)
        {
            var clips = clipHistory.GetClips();
            int bitmapCount = 0;
            
            foreach (var clip in clips)
            {
                if (clip.ContentType == ClipContentType.Bitmap)
                {
                    bitmapCount++;
                }
            }

            if (bitmapCount == 0)
            {
                MessageBox.Show(
                    "No bitmap entries found in clipboard history.",
                    "Clear Bitmaps",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove all " + bitmapCount + " bitmap entries from clipboard history?",
                "Clear Bitmaps",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                System.Collections.Generic.List<ClipItem> bitmapsToRemove = 
                    new System.Collections.Generic.List<ClipItem>();
                
                foreach (var clip in clips)
                {
                    if (clip.ContentType == ClipContentType.Bitmap)
                    {
                        bitmapsToRemove.Add(clip);
                    }
                }

                int removedCount = 0;
                foreach (var clip in bitmapsToRemove)
                {
                    if (clipHistory.RemoveClip(clip))
                    {
                        removedCount++;
                    }
                }

                RefreshList();

                MessageBox.Show(
                    "Removed " + removedCount + " bitmap entries.",
                    "Clear Bitmaps Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        /// <summary>
        /// Handles the Move to Top button click
        /// </summary>
        private void MoveToTopButton_Click(object sender, EventArgs e)
        {
            if (resultsListBox.SelectedItem == null || resultsListBox.SelectedIndex == 0)
            {
                return;
            }

            ClipListItem selectedItem = resultsListBox.SelectedItem as ClipListItem;
            if (selectedItem == null || selectedItem.Clip == null)
            {
                return;
            }

            // Move the clip to the top (most recent position)
            clipHistory.MoveToTop(selectedItem.Clip);

            // Refresh the list and maintain selection at top
            RefreshList();
            if (resultsListBox.Items.Count > 0)
            {
                resultsListBox.SelectedIndex = 0;
            }

            this.SelectFirstClip();
        }

        /// <summary>
        /// Handles the Move Up button click to shift clip up by one position
        /// </summary>
        private void MoveUpButton_Click(object sender, EventArgs e)
        {
            if (resultsListBox.SelectedItem == null || resultsListBox.SelectedIndex == 0)
            {
                return;
            }

            ClipListItem selectedItem = resultsListBox.SelectedItem as ClipListItem;
            if (selectedItem == null || selectedItem.Clip == null)
            {
                return;
            }

            int currentIndex = resultsListBox.SelectedIndex;

            // Move the clip up by one position
            bool moved = clipHistory.MoveUpOne(selectedItem.Clip);

            if (moved)
            {
                // Refresh the list and update selection
                RefreshList();
                int newIndex = currentIndex - 1;
                if (newIndex >= 0 && newIndex < resultsListBox.Items.Count)
                {
                    resultsListBox.SelectedIndex = newIndex;
                }
                this.SelectFirstClip();
            }
        }

        /// <summary>
        /// Handles the Move Down button click to shift clip down by one position
        /// </summary>
        private void MoveDownButton_Click(object sender, EventArgs e)
        {
            if (resultsListBox.SelectedItem == null || 
                resultsListBox.SelectedIndex >= resultsListBox.Items.Count - 1)
            {
                return;
            }

            ClipListItem selectedItem = resultsListBox.SelectedItem as ClipListItem;
            if (selectedItem == null || selectedItem.Clip == null)
            {
                return;
            }

            int currentIndex = resultsListBox.SelectedIndex;

            // Move the clip down by one position
            bool moved = clipHistory.MoveDownOne(selectedItem.Clip);

            if (moved)
            {
                // Refresh the list and update selection
                RefreshList();
                int newIndex = currentIndex + 1;
                if (newIndex < resultsListBox.Items.Count)
                {
                    resultsListBox.SelectedIndex = newIndex;
                }
                this.SelectFirstClip();
            }
        }

        /// <summary>
        /// Handles the Move to Bottom button click
        /// </summary>
        private void MoveToBottomButton_Click(object sender, EventArgs e)
        {
            if (resultsListBox.SelectedItem == null || 
                resultsListBox.SelectedIndex >= resultsListBox.Items.Count - 1)
            {
                return;
            }

            ClipListItem selectedItem = resultsListBox.SelectedItem as ClipListItem;
            if (selectedItem == null || selectedItem.Clip == null)
            {
                return;
            }

            // Move the clip to the bottom (oldest position)
            clipHistory.MoveToBottom(selectedItem.Clip);

            // Refresh the list and maintain selection at bottom
            RefreshList();
            if (resultsListBox.Items.Count > 0)
            {
                resultsListBox.SelectedIndex = resultsListBox.Items.Count - 1;
            }
            this.SelectFirstClip();
        }

        /// <summary>
        /// Handles the Edit button click to edit text clips
        /// </summary>
        private void EditButton_Click(object sender, EventArgs e)
        {
            if (resultsListBox.SelectedItem == null)
            {
                return;
            }

            ClipListItem selectedItem = resultsListBox.SelectedItem as ClipListItem;
            if (selectedItem == null || selectedItem.Clip == null || 
                selectedItem.Clip.ContentType != ClipContentType.Text)
            {
                return;
            }

            // Show edit dialog
            string currentText = selectedItem.Clip.TextContent ?? string.Empty;
            string newText = ShowEditDialog(currentText);

            if (newText != null && newText != currentText)
            {
                // Update the clip text
                bool success = clipHistory.UpdateClipText(selectedItem.Clip, newText);
                
                if (success)
                {
                    // Refresh the list and maintain selection
                    int selectedIndex = resultsListBox.SelectedIndex;
                    RefreshList();
                    if (selectedIndex < resultsListBox.Items.Count)
                    {
                        resultsListBox.SelectedIndex = selectedIndex;
                    }
                }
            }
        }

        /// <summary>
        /// Handles the Remove button click to delete clips (supports multiple selection)
        /// </summary>
        private void RemoveButton_Click(object sender, EventArgs e)
        {
            if (resultsListBox.SelectedItems.Count == 0)
            {
                return;
            }

            int selectedCount = resultsListBox.SelectedItems.Count;
            string message;
            
            if (selectedCount == 1)
            {
                message = "Are you sure you want to remove this clip?";
            }
            else
            {
                message = "Are you sure you want to remove " + selectedCount + " clips?";
            }

            DialogResult result = MessageBox.Show(
                message,
                "Remove Clip" + (selectedCount > 1 ? "s" : ""),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // Collect all selected clips to remove
                System.Collections.Generic.List<ClipItem> clipsToRemove = 
                    new System.Collections.Generic.List<ClipItem>();
                
                foreach (object item in resultsListBox.SelectedItems)
                {
                    ClipListItem clipListItem = item as ClipListItem;
                    if (clipListItem != null && clipListItem.Clip != null)
                    {
                        clipsToRemove.Add(clipListItem.Clip);
                    }
                }
                
                // Remove all selected clips
                int removedCount = 0;
                foreach (ClipItem clip in clipsToRemove)
                {
                    if (clipHistory.RemoveClip(clip))
                    {
                        removedCount++;
                    }
                }
                
                // Refresh the list
                RefreshList();
                
                if(resultsListBox.Items.Count > 0){
                    resultsListBox.SelectedIndex = 0;
                    this.SelectCurrentClip(false);
                }
                
                // Show result if multiple items
                if (selectedCount > 1)
                {
                    MessageBox.Show(
                        "Removed " + removedCount + " of " + selectedCount + " clips.",
                        "Remove Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                this.SelectFirstClip();
            }
        }

        /// <summary>
        /// Shows a dialog to edit text content
        /// </summary>
        /// <param name="currentText">The current text to edit</param>
        /// <returns>The edited text, or null if cancelled</returns>
        private string ShowEditDialog(string currentText)
        {
            Form editForm = new Form();
            editForm.Text = "Edit Clip Text";
            editForm.Width = 500;
            editForm.Height = 300;
            editForm.StartPosition = FormStartPosition.CenterParent;
            editForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            editForm.MaximizeBox = false;
            editForm.MinimizeBox = false;

            TextBox editTextBox = new TextBox();
            editTextBox.Multiline = true;
            editTextBox.ScrollBars = ScrollBars.Vertical;
            editTextBox.Location = new Point(10, 10);
            editTextBox.Width = 460;
            editTextBox.Height = 200;
            editTextBox.Text = currentText;
            editForm.Controls.Add(editTextBox);

            Button okButton = new Button();
            okButton.Text = "OK";
            okButton.DialogResult = DialogResult.OK;
            okButton.Location = new Point(310, 220);
            okButton.Width = 75;
            editForm.Controls.Add(okButton);

            Button cancelButton = new Button();
            cancelButton.Text = "Cancel";
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(395, 220);
            cancelButton.Width = 75;
            editForm.Controls.Add(cancelButton);

            editForm.AcceptButton = okButton;
            editForm.CancelButton = cancelButton;

            DialogResult result = editForm.ShowDialog(this);
            
            if (result == DialogResult.OK)
            {
                return editTextBox.Text;
            }

            return null;
        }

        /// <summary>
        /// Refreshes the list based on current search text
        /// </summary>
        private void RefreshList()
        {
            string searchText = searchTextBox.Text;
            if (string.IsNullOrEmpty(searchText))
            {
                LoadAllClips();
            }
            else
            {
                var filteredClips = clipHistory.SearchClips(searchText);
                PopulateResults(filteredClips);
            }
        }

        /// <summary>
        /// Updates the Clear Bitmaps button enabled state based on whether bitmaps exist
        /// </summary>
        private void UpdateClearBitmapsButton()
        {
            var clips = clipHistory.GetClips();
            bool hasBitmaps = false;

            foreach (var clip in clips)
            {
                if (clip.ContentType == ClipContentType.Bitmap)
                {
                    hasBitmaps = true;
                    break;
                }
            }

            clearBitmapsButton.Enabled = hasBitmaps;
        }

        /// <summary>
        /// Helper class to store clip items in the list box
        /// </summary>
        private class ClipListItem
        {
            public ClipItem Clip { get; private set; }
            public string Preview { get; private set; }

            public ClipListItem(ClipItem clip, string preview)
            {
                this.Clip = clip;
                this.Preview = preview;
            }

            public override string ToString()
            {
                return Preview;
            }
        }
    }
}
