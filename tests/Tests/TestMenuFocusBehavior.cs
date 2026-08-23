using System;
using System.Drawing;
using System.Windows.Forms;

/// <summary>
/// Interactive test to demonstrate context menu auto-close behavior
/// This creates a simple tray icon with a context menu to test focus loss handling
/// </summary>
class TestMenuFocusBehavior : Form
{
    private NotifyIcon testTrayIcon;
    private ContextMenuStrip testMenu;
    private int menuOpenCount = 0;
    private int menuCloseCount = 0;

    public TestMenuFocusBehavior()
    {
        // Hide the form
        this.WindowState = FormWindowState.Minimized;
        this.ShowInTaskbar = false;
        this.Visible = false;

        InitializeTrayIcon();
    }

    private void InitializeTrayIcon()
    {
        // Create tray icon
        testTrayIcon = new NotifyIcon();
        testTrayIcon.Text = "Menu Focus Test";
        testTrayIcon.Icon = CreateTestIcon();
        testTrayIcon.Visible = true;

        // Wire up click handler
        testTrayIcon.MouseClick += TestTrayIcon_MouseClick;

        // Create context menu
        testMenu = new ContextMenuStrip();
        testMenu.AutoClose = true;

        // Add event handlers to track menu behavior
        testMenu.Opening += (s, e) => 
        {
            menuOpenCount++;
            Console.WriteLine("Menu Opening (Count: {0})", menuOpenCount);
        };

        testMenu.Closed += (s, e) => 
        {
            menuCloseCount++;
            Console.WriteLine("Menu Closed (Count: {0})", menuCloseCount);
        };

        testMenu.LostFocus += (s, e) => 
        {
            Console.WriteLine("Menu Lost Focus");
            if (testMenu.Visible)
            {
                Console.WriteLine("  -> Closing menu due to focus loss");
                testMenu.Close();
            }
        };

        // Build menu items
        BuildMenu();
    }

    private void BuildMenu()
    {
        testMenu.Items.Clear();

        // Add test items
        for (int i = 1; i <= 5; i++)
        {
            ToolStripMenuItem item = new ToolStripMenuItem("Test Item " + i);
            int itemNum = i;
            item.Click += (s, e) => Console.WriteLine("Clicked: Test Item {0}", itemNum);
            testMenu.Items.Add(item);
        }

        testMenu.Items.Add(new ToolStripSeparator());

        // Add status item
        ToolStripMenuItem statusItem = new ToolStripMenuItem("Show Status");
        statusItem.Click += (s, e) => ShowStatus();
        testMenu.Items.Add(statusItem);

        // Add exit item
        ToolStripMenuItem exitItem = new ToolStripMenuItem("Exit Test");
        exitItem.Click += (s, e) => 
        {
            Console.WriteLine("\nTest completed. Exiting...");
            this.Close();
        };
        testMenu.Items.Add(exitItem);
    }

    private void TestTrayIcon_MouseClick(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right)
        {
            Console.WriteLine("\n--- Right-click detected ---");
            testMenu.Show(Cursor.Position);
        }
        else if (e.Button == MouseButtons.Left)
        {
            Console.WriteLine("\n--- Left-click detected ---");
            ShowStatus();
        }
    }

    private void ShowStatus()
    {
        string status = string.Format(
            "Menu Focus Test Status:\n\n" +
            "Menu Opened: {0} times\n" +
            "Menu Closed: {1} times\n" +
            "Currently Visible: {2}\n\n" +
            "Test Instructions:\n" +
            "1. Right-click the tray icon to open menu\n" +
            "2. Click outside the menu - it should close\n" +
            "3. Press Escape - menu should close\n" +
            "4. Click on another window - menu should close\n" +
            "5. Check console for event logs",
            menuOpenCount,
            menuCloseCount,
            testMenu.Visible ? "Yes" : "No"
        );

        MessageBox.Show(status, "Menu Focus Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private Icon CreateTestIcon()
    {
        Bitmap bitmap = new Bitmap(16, 16);
        using (Graphics g = Graphics.FromImage(bitmap))
        {
            g.Clear(Color.Transparent);
            using (Brush brush = new SolidBrush(Color.Yellow))
            {
                g.FillEllipse(brush, 2, 2, 12, 12);
            }
            using (Pen pen = new Pen(Color.Black, 1))
            {
                g.DrawEllipse(pen, 2, 2, 12, 12);
            }
        }

        IntPtr hIcon = bitmap.GetHicon();
        return Icon.FromHandle(hIcon);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (testTrayIcon != null)
        {
            testTrayIcon.Visible = false;
            testTrayIcon.Dispose();
        }

        base.OnFormClosing(e);
        Application.Exit();
    }

    [STAThread]
    static void Main()
    {
        Console.WriteLine("=== Context Menu Focus Behavior Test ===");
        Console.WriteLine("Look for a yellow circle icon in your system tray");
        Console.WriteLine("Right-click it to test the menu behavior\n");

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        
        TestMenuFocusBehavior testForm = new TestMenuFocusBehavior();
        Application.Run(testForm);
    }
}
