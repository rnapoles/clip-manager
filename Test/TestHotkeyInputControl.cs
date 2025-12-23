using System;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test program to verify HotkeyInputControl functionality
/// </summary>
class TestHotkeyInputControl
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // Create test form
        Form testForm = new Form();
        testForm.Text = "HotkeyInputControl Test";
        testForm.Width = 600;
        testForm.Height = 400;
        testForm.StartPosition = FormStartPosition.CenterScreen;

        // Create instructions label
        Label lblInstructions = new Label();
        lblInstructions.Text = "Click on a hotkey input field and press a key combination.\n" +
                               "Valid combinations require at least one modifier (Ctrl, Alt, Shift).\n" +
                               "Modifier-only combinations are not allowed.";
        lblInstructions.Location = new System.Drawing.Point(20, 20);
        lblInstructions.Size = new System.Drawing.Size(550, 60);
        testForm.Controls.Add(lblInstructions);

        // Create test hotkey input controls
        int yPos = 100;
        
        // Test 1: Primary Paste Hotkey
        Label lbl1 = new Label();
        lbl1.Text = "Primary Paste:";
        lbl1.Location = new System.Drawing.Point(20, yPos);
        lbl1.Size = new System.Drawing.Size(150, 20);
        testForm.Controls.Add(lbl1);

        HotkeyInputControl hotkey1 = new HotkeyInputControl();
        hotkey1.Location = new System.Drawing.Point(180, yPos);
        hotkey1.Size = new System.Drawing.Size(200, 20);
        hotkey1.SetHotkeyConfig(new HotkeyConfig(Keys.Insert, KeyModifiers.Control | KeyModifiers.Shift));
        testForm.Controls.Add(hotkey1);

        yPos += 40;

        // Test 2: Secondary Paste Hotkey
        Label lbl2 = new Label();
        lbl2.Text = "Secondary Paste:";
        lbl2.Location = new System.Drawing.Point(20, yPos);
        lbl2.Size = new System.Drawing.Size(150, 20);
        testForm.Controls.Add(lbl2);

        HotkeyInputControl hotkey2 = new HotkeyInputControl();
        hotkey2.Location = new System.Drawing.Point(180, yPos);
        hotkey2.Size = new System.Drawing.Size(200, 20);
        hotkey2.SetHotkeyConfig(new HotkeyConfig(Keys.V, KeyModifiers.Control | KeyModifiers.Shift));
        testForm.Controls.Add(hotkey2);

        yPos += 40;

        // Test 3: Google Search Hotkey
        Label lbl3 = new Label();
        lbl3.Text = "Google Search:";
        lbl3.Location = new System.Drawing.Point(20, yPos);
        lbl3.Size = new System.Drawing.Size(150, 20);
        testForm.Controls.Add(lbl3);

        HotkeyInputControl hotkey3 = new HotkeyInputControl();
        hotkey3.Location = new System.Drawing.Point(180, yPos);
        hotkey3.Size = new System.Drawing.Size(200, 20);
        hotkey3.SetHotkeyConfig(new HotkeyConfig(Keys.G, KeyModifiers.Control | KeyModifiers.Shift));
        testForm.Controls.Add(hotkey3);

        yPos += 40;

        // Test 4: Empty hotkey (to test capturing new combinations)
        Label lbl4 = new Label();
        lbl4.Text = "Test New Hotkey:";
        lbl4.Location = new System.Drawing.Point(20, yPos);
        lbl4.Size = new System.Drawing.Size(150, 20);
        testForm.Controls.Add(lbl4);

        HotkeyInputControl hotkey4 = new HotkeyInputControl();
        hotkey4.Location = new System.Drawing.Point(180, yPos);
        hotkey4.Size = new System.Drawing.Size(200, 20);
        testForm.Controls.Add(hotkey4);

        yPos += 50;

        // Add buttons to test functionality
        Button btnGetConfig = new Button();
        btnGetConfig.Text = "Get All Configs";
        btnGetConfig.Location = new System.Drawing.Point(20, yPos);
        btnGetConfig.Size = new System.Drawing.Size(120, 30);
        btnGetConfig.Click += (sender, e) =>
        {
            HotkeyConfig config1 = hotkey1.GetHotkeyConfig();
            HotkeyConfig config2 = hotkey2.GetHotkeyConfig();
            HotkeyConfig config3 = hotkey3.GetHotkeyConfig();
            HotkeyConfig config4 = hotkey4.GetHotkeyConfig();

            string message = "Current Hotkey Configurations:\n\n";
            message += "Primary Paste: " + (config1 != null ? hotkey1.Text : "Not set") + "\n";
            message += "Secondary Paste: " + (config2 != null ? hotkey2.Text : "Not set") + "\n";
            message += "Google Search: " + (config3 != null ? hotkey3.Text : "Not set") + "\n";
            message += "Test New Hotkey: " + (config4 != null ? hotkey4.Text : "Not set") + "\n";

            MessageBox.Show(message, "Hotkey Configurations", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };
        testForm.Controls.Add(btnGetConfig);

        Button btnClear = new Button();
        btnClear.Text = "Clear Test Hotkey";
        btnClear.Location = new System.Drawing.Point(150, yPos);
        btnClear.Size = new System.Drawing.Size(120, 30);
        btnClear.Click += (sender, e) =>
        {
            hotkey4.Clear();
            MessageBox.Show("Test hotkey cleared!", "Clear", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };
        testForm.Controls.Add(btnClear);

        Button btnTestFormat = new Button();
        btnTestFormat.Text = "Test Formatting";
        btnTestFormat.Location = new System.Drawing.Point(280, yPos);
        btnTestFormat.Size = new System.Drawing.Size(120, 30);
        btnTestFormat.Click += (sender, e) =>
        {
            HotkeyInputControl testControl = new HotkeyInputControl();
            
            string test1 = testControl.FormatHotkeyDisplay(Keys.F3, KeyModifiers.Control | KeyModifiers.Shift);
            string test2 = testControl.FormatHotkeyDisplay(Keys.Insert, KeyModifiers.Control);
            string test3 = testControl.FormatHotkeyDisplay(Keys.V, KeyModifiers.Control | KeyModifiers.Alt | KeyModifiers.Shift);
            string test4 = testControl.FormatHotkeyDisplay(Keys.None, KeyModifiers.None);

            string message = "Format Tests:\n\n";
            message += "Ctrl+Shift+F3: " + test1 + "\n";
            message += "Ctrl+Insert: " + test2 + "\n";
            message += "Ctrl+Alt+Shift+V: " + test3 + "\n";
            message += "None: '" + test4 + "'\n";

            MessageBox.Show(message, "Format Tests", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };
        testForm.Controls.Add(btnTestFormat);

        // Show the form
        Application.Run(testForm);
    }
}
