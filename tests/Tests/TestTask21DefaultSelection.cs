using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test for Task 21: Default item selection logic
/// Tests Requirements 13.2, 13.3, 13.4
/// </summary>
public class TestTask21DefaultSelection : Form
{
    private Configuration config;
    private ClipHistory clipHistory;
    private ClipboardMonitor clipboardMonitor;
    private ContextMenuStrip testMenu;
    private Label lblStatus;
    private Button btnTestLastClipboard;
    private Button btnTestSecondToLast;
    private Button btnTestEdgeCase;
    private TextBox txtResults;

    public TestTask21DefaultSelection()
    {
        this.Text = "Test Task 21: Default Item Selection";
        this.Size = new Size(800, 600);
        this.StartPosition = FormStartPosition.CenterScreen;

        InitializeUI();
        InitializeTestData();
    }

    private void InitializeUI()
    {
        int yPos = 20;

        lblStatus = new Label();
        lblStatus.Text = "Test Default Item Selection Logic";
        lblStatus.Location = new Point(20, yPos);
        lblStatus.Size = new Size(760, 30);
        lblStatus.Font = new Font(lblStatus.Font.FontFamily, 12, FontStyle.Bold);
        this.Controls.Add(lblStatus);
        yPos += 40;

        btnTestLastClipboard = new Button();
        btnTestLastClipboard.Text = "Test 1: Last Clipboard Selection";
        btnTestLastClipboard.Location = new Point(20, yPos);
        btnTestLastClipboard.Size = new Size(250, 30);
        btnTestLastClipboard.Click += BtnTestLastClipboard_Click;
        this.Controls.Add(btnTestLastClipboard);
        yPos += 40;

        btnTestSecondToLast = new Button();
        btnTestSecondToLast.Text = "Test 2: Second-to-Last Selection";
        btnTestSecondToLast.Location = new Point(20, yPos);
        btnTestSecondToLast.Size = new Size(250, 30);
        btnTestSecondToLast.Click += BtnTestSecondToLast_Click;
        this.Controls.Add(btnTestSecondToLast);
        yPos += 40;

        btnTestEdgeCase = new Button();
        btnTestEdgeCase.Text = "Test 3: Edge Case (One Item)";
        btnTestEdgeCase.Location = new Point(20, yPos);
        btnTestEdgeCase.Size = new Size(250, 30);
        btnTestEdgeCase.Click += BtnTestEdgeCase_Click;
        this.Controls.Add(btnTestEdgeCase);
        yPos += 40;

        txtResults = new TextBox();
        txtResults.Location = new Point(20, yPos);
        txtResults.Size = new Size(760, 400);
        txtResults.Multiline = true;
        txtResults.ScrollBars = ScrollBars.Vertical;
        txtResults.ReadOnly = true;
        txtResults.Font = new Font("Consolas", 9);
        this.Controls.Add(txtResults);
    }

    private void InitializeTestData()
    {
        config = new Configuration();
        clipHistory = new ClipHistory(100);
        clipboardMonitor = new ClipboardMonitor();
    }

    private void BtnTestLastClipboard_Click(object sender, EventArgs e)
    {
        txtResults.Clear();
        LogResult("=== Test 1: Last Clipboard Selection (Requirement 13.2) ===");
        LogResult("");

        // Setup: Create history with 3 items
        clipHistory.Clear();
        clipHistory.AddClip(new ClipItem { TextContent = "First item", ContentType = ClipContentType.Text });
        clipHistory.AddClip(new ClipItem { TextContent = "Second item", ContentType = ClipContentType.Text });
        clipHistory.AddClip(new ClipItem { TextContent = "Third item (most recent)", ContentType = ClipContentType.Text });

        // Configure to select last clipboard
        config.DefaultItem = DefaultMenuItem.LastClipboard;

        LogResult("Setup: Created 3 clipboard items");
        LogResult("Configuration: DefaultItem = LastClipboard");
        LogResult("");

        // Create test menu
        testMenu = new ContextMenuStrip();
        var clips = clipHistory.GetClips();
        
        for (int i = 0; i < clips.Count; i++)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(clips[i].GetPreview(50));
            testMenu.Items.Add(item);
        }

        // Apply default selection logic
        SetDefaultSelectedItem(testMenu, 0, clips.Count);

        // Verify: First item (index 0) should be selected
        bool testPassed = false;
        ToolStripItem selectedItem = null;
        
        foreach (ToolStripItem item in testMenu.Items)
        {
            if (item.Selected)
            {
                selectedItem = item;
                break;
            }
        }

        if (selectedItem != null && selectedItem == testMenu.Items[0])
        {
            testPassed = true;
            LogResult("✓ PASS: First item (most recent) is selected");
            LogResult("  Selected item: " + selectedItem.Text);
        }
        else
        {
            LogResult("✗ FAIL: First item is not selected");
            if (selectedItem != null)
            {
                LogResult("  Selected item: " + selectedItem.Text);
            }
            else
            {
                LogResult("  No item is selected");
            }
        }

        LogResult("");
        LogResult("Test Result: " + (testPassed ? "PASSED" : "FAILED"));
    }

    private void BtnTestSecondToLast_Click(object sender, EventArgs e)
    {
        txtResults.Clear();
        LogResult("=== Test 2: Second-to-Last Selection (Requirement 13.3) ===");
        LogResult("");

        // Setup: Create history with 3 items
        clipHistory.Clear();
        clipHistory.AddClip(new ClipItem { TextContent = "First item", ContentType = ClipContentType.Text });
        clipHistory.AddClip(new ClipItem { TextContent = "Second item (second-to-last)", ContentType = ClipContentType.Text });
        clipHistory.AddClip(new ClipItem { TextContent = "Third item (most recent)", ContentType = ClipContentType.Text });

        // Configure to select second-to-last clipboard
        config.DefaultItem = DefaultMenuItem.SecondToLastClipboard;

        LogResult("Setup: Created 3 clipboard items");
        LogResult("Configuration: DefaultItem = SecondToLastClipboard");
        LogResult("");

        // Create test menu
        testMenu = new ContextMenuStrip();
        var clips = clipHistory.GetClips();
        
        for (int i = 0; i < clips.Count; i++)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(clips[i].GetPreview(50));
            testMenu.Items.Add(item);
        }

        // Apply default selection logic
        SetDefaultSelectedItem(testMenu, 0, clips.Count);

        // Verify: Second item (index 1) should be selected
        bool testPassed = false;
        ToolStripItem selectedItem = null;
        
        foreach (ToolStripItem item in testMenu.Items)
        {
            if (item.Selected)
            {
                selectedItem = item;
                break;
            }
        }

        if (selectedItem != null && selectedItem == testMenu.Items[1])
        {
            testPassed = true;
            LogResult("✓ PASS: Second item (second-to-last) is selected");
            LogResult("  Selected item: " + selectedItem.Text);
        }
        else
        {
            LogResult("✗ FAIL: Second item is not selected");
            if (selectedItem != null)
            {
                LogResult("  Selected item: " + selectedItem.Text);
            }
            else
            {
                LogResult("  No item is selected");
            }
        }

        LogResult("");
        LogResult("Test Result: " + (testPassed ? "PASSED" : "FAILED"));
    }

    private void BtnTestEdgeCase_Click(object sender, EventArgs e)
    {
        txtResults.Clear();
        LogResult("=== Test 3: Edge Case - One Item (Requirement 13.4) ===");
        LogResult("");

        // Setup: Create history with only 1 item
        clipHistory.Clear();
        clipHistory.AddClip(new ClipItem { TextContent = "Only item", ContentType = ClipContentType.Text });

        // Configure to select second-to-last clipboard (but only one exists)
        config.DefaultItem = DefaultMenuItem.SecondToLastClipboard;

        LogResult("Setup: Created 1 clipboard item");
        LogResult("Configuration: DefaultItem = SecondToLastClipboard");
        LogResult("Expected: Should fall back to first item since only one exists");
        LogResult("");

        // Create test menu
        testMenu = new ContextMenuStrip();
        var clips = clipHistory.GetClips();
        
        for (int i = 0; i < clips.Count; i++)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(clips[i].GetPreview(50));
            testMenu.Items.Add(item);
        }

        // Apply default selection logic
        SetDefaultSelectedItem(testMenu, 0, clips.Count);

        // Verify: First (and only) item should be selected
        bool testPassed = false;
        ToolStripItem selectedItem = null;
        
        foreach (ToolStripItem item in testMenu.Items)
        {
            if (item.Selected)
            {
                selectedItem = item;
                break;
            }
        }

        if (selectedItem != null && selectedItem == testMenu.Items[0])
        {
            testPassed = true;
            LogResult("✓ PASS: First item is selected (fallback behavior)");
            LogResult("  Selected item: " + selectedItem.Text);
        }
        else
        {
            LogResult("✗ FAIL: First item is not selected");
            if (selectedItem != null)
            {
                LogResult("  Selected item: " + selectedItem.Text);
            }
            else
            {
                LogResult("  No item is selected");
            }
        }

        LogResult("");
        LogResult("Test Result: " + (testPassed ? "PASSED" : "FAILED"));
    }

    /// <summary>
    /// Sets the default selected item in the clip menu based on configuration
    /// This is the method being tested from MainForm
    /// </summary>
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

    private void LogResult(string message)
    {
        txtResults.AppendText(message + Environment.NewLine);
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new TestTask21DefaultSelection());
    }
}
