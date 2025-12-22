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

            InitializeComponents();
            LoadAllClips();
        }

        /// <summary>
        /// Initializes the form components
        /// </summary>
        private void InitializeComponents()
        {
            // Configure form
            this.Text = "ClipManager - Search";
            this.Width = 500;
            this.Height = 400;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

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
            resultsListBox.Height = 280;
            resultsListBox.DoubleClick += ResultsListBox_DoubleClick;
            resultsListBox.KeyDown += ResultsListBox_KeyDown;
            this.Controls.Add(resultsListBox);

            // Set focus to search box
            this.ActiveControl = searchTextBox;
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
                return;
            }

            foreach (var clip in clips)
            {
                string preview = clip.GetPreview(80);
                resultsListBox.Items.Add(new ClipListItem(clip, preview));
            }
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

        /// <summary>
        /// Writes the currently selected clip to the clipboard
        /// </summary>
        private void SelectCurrentClip()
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
                this.Close();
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
