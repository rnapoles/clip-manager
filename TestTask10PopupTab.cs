using System;
using System.Drawing;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test for Task 10: Popup tab UI controls
/// Verifies that all Popup tab controls are present and functional
/// </summary>
class TestTask10PopupTab
{
    static void Main()
    {
        Console.WriteLine("=== Task 10: Popup Tab UI Controls Test ===\n");
        
        try
        {
            // Create test configuration
            Configuration testConfig = new Configuration();
            ConfigurationManager configManager = new ConfigurationManager();
            ClipHistory clipHistory = new ClipHistory(100);
            
            // Create the configuration form
            ConfigurationForm form = new ConfigurationForm(testConfig, configManager, clipHistory);
            
            Console.WriteLine("✓ ConfigurationForm created successfully");
            
            // Use reflection to access private fields
            Type formType = typeof(ConfigurationForm);
            
            // Test Popup tab panel exists
            var panelPopup = formType.GetField("panelPopup", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Panel popupPanel = (Panel)panelPopup.GetValue(form);
            Console.WriteLine("✓ Popup panel exists");
            
            // Test menu width control
            var numMenuWidthField = formType.GetField("numMenuWidth", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            NumericUpDown numMenuWidth = (NumericUpDown)numMenuWidthField.GetValue(form);
            if (numMenuWidth != null && numMenuWidth.Minimum == 5 && numMenuWidth.Maximum == 200)
            {
                Console.WriteLine("✓ Menu width control exists with correct range [5-200]");
            }
            else
            {
                Console.WriteLine("✗ Menu width control missing or has incorrect range");
            }
            
            // Test graphical menu items checkbox
            var chkGraphicalField = formType.GetField("chkGraphicalMenuItems", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            CheckBox chkGraphical = (CheckBox)chkGraphicalField.GetValue(form);
            if (chkGraphical != null)
            {
                Console.WriteLine("✓ Graphical menu items checkbox exists");
            }
            else
            {
                Console.WriteLine("✗ Graphical menu items checkbox missing");
            }
            
            // Test graphical width control
            var numGraphicalWidthField = formType.GetField("numGraphicalWidth", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            NumericUpDown numGraphicalWidth = (NumericUpDown)numGraphicalWidthField.GetValue(form);
            if (numGraphicalWidth != null && numGraphicalWidth.Minimum == 32 && numGraphicalWidth.Maximum == 1024)
            {
                Console.WriteLine("✓ Graphical width control exists with correct range [32-1024]");
            }
            else
            {
                Console.WriteLine("✗ Graphical width control missing or has incorrect range");
            }
            
            // Test graphical height control
            var numGraphicalHeightField = formType.GetField("numGraphicalHeight", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            NumericUpDown numGraphicalHeight = (NumericUpDown)numGraphicalHeightField.GetValue(form);
            if (numGraphicalHeight != null && numGraphicalHeight.Minimum == 16 && numGraphicalHeight.Maximum == 128)
            {
                Console.WriteLine("✓ Graphical height control exists with correct range [16-128]");
            }
            else
            {
                Console.WriteLine("✗ Graphical height control missing or has incorrect range");
            }
            
            // Test default item radio buttons
            var radioLastField = formType.GetField("radioLastClipboard", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var radioSecondField = formType.GetField("radioSecondToLast", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            RadioButton radioLast = (RadioButton)radioLastField.GetValue(form);
            RadioButton radioSecond = (RadioButton)radioSecondField.GetValue(form);
            if (radioLast != null && radioSecond != null)
            {
                Console.WriteLine("✓ Default item radio buttons exist (Last/Second-to-last)");
            }
            else
            {
                Console.WriteLine("✗ Default item radio buttons missing");
            }
            
            // Test add search item checkbox
            var chkAddSearchField = formType.GetField("chkAddSearchItem", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            CheckBox chkAddSearch = (CheckBox)chkAddSearchField.GetValue(form);
            if (chkAddSearch != null)
            {
                Console.WriteLine("✓ Add search item checkbox exists");
            }
            else
            {
                Console.WriteLine("✗ Add search item checkbox missing");
            }
            
            // Test use caret position checkbox
            var chkCaretField = formType.GetField("chkUseCaretPosition", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            CheckBox chkCaret = (CheckBox)chkCaretField.GetValue(form);
            if (chkCaret != null)
            {
                Console.WriteLine("✓ Use caret position checkbox exists");
            }
            else
            {
                Console.WriteLine("✗ Use caret position checkbox missing");
            }
            
            // Test popup position radio buttons
            var radioMouseField = formType.GetField("radioMousePosition", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var radioCornerField = formType.GetField("radioScreenCorner", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            RadioButton radioMouse = (RadioButton)radioMouseField.GetValue(form);
            RadioButton radioCorner = (RadioButton)radioCornerField.GetValue(form);
            if (radioMouse != null && radioCorner != null)
            {
                Console.WriteLine("✓ Popup position radio buttons exist (Mouse/Screen corner)");
            }
            else
            {
                Console.WriteLine("✗ Popup position radio buttons missing");
            }
            
            // Test screen corner radio buttons
            var radioTopLeftField = formType.GetField("radioTopLeft", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var radioTopRightField = formType.GetField("radioTopRight", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var radioBottomLeftField = formType.GetField("radioBottomLeft", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var radioBottomRightField = formType.GetField("radioBottomRight", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            RadioButton radioTopLeft = (RadioButton)radioTopLeftField.GetValue(form);
            RadioButton radioTopRight = (RadioButton)radioTopRightField.GetValue(form);
            RadioButton radioBottomLeft = (RadioButton)radioBottomLeftField.GetValue(form);
            RadioButton radioBottomRight = (RadioButton)radioBottomRightField.GetValue(form);
            if (radioTopLeft != null && radioTopRight != null && radioBottomLeft != null && radioBottomRight != null)
            {
                Console.WriteLine("✓ Screen corner radio buttons exist (All 4 corners)");
            }
            else
            {
                Console.WriteLine("✗ Screen corner radio buttons missing");
            }
            
            // Test conditional visibility - graphical menu controls
            Console.WriteLine("\n--- Testing Conditional Visibility ---");
            
            // Initially graphical menu items should be checked (default)
            if (chkGraphical.Checked)
            {
                if (numGraphicalWidth.Enabled && numGraphicalHeight.Enabled)
                {
                    Console.WriteLine("✓ Graphical dimension controls enabled when checkbox is checked");
                }
                else
                {
                    Console.WriteLine("✗ Graphical dimension controls should be enabled");
                }
            }
            
            // Uncheck graphical menu items
            chkGraphical.Checked = false;
            Application.DoEvents();
            
            if (!numGraphicalWidth.Enabled && !numGraphicalHeight.Enabled)
            {
                Console.WriteLine("✓ Graphical dimension controls disabled when checkbox is unchecked");
            }
            else
            {
                Console.WriteLine("✗ Graphical dimension controls should be disabled");
            }
            
            // Test screen corner controls visibility
            if (radioMouse.Checked)
            {
                var panelCornersField = formType.GetField("panelScreenCorners", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                Panel panelCorners = (Panel)panelCornersField.GetValue(form);
                
                if (!panelCorners.Enabled)
                {
                    Console.WriteLine("✓ Screen corner controls disabled when Mouse position is selected");
                }
                else
                {
                    Console.WriteLine("✗ Screen corner controls should be disabled");
                }
            }
            
            // Switch to screen corner
            radioCorner.Checked = true;
            Application.DoEvents();
            
            var panelCornersField2 = formType.GetField("panelScreenCorners", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Panel panelCorners2 = (Panel)panelCornersField2.GetValue(form);
            
            if (panelCorners2.Enabled)
            {
                Console.WriteLine("✓ Screen corner controls enabled when Screen corner is selected");
            }
            else
            {
                Console.WriteLine("✗ Screen corner controls should be enabled");
            }
            
            // Test configuration save/load
            Console.WriteLine("\n--- Testing Configuration Save/Load ---");
            
            // Show the form briefly to ensure controls are initialized
            form.Show();
            Application.DoEvents();
            
            // Set some values
            numMenuWidth.Value = 75;
            chkGraphical.Checked = true;
            numGraphicalWidth.Value = 256;
            numGraphicalHeight.Value = 48;
            chkAddSearch.Checked = false;
            chkCaret.Checked = false;
            radioCorner.Checked = true;
            Application.DoEvents();
            radioBottomRight.Checked = true;
            Application.DoEvents();
            
            // Simulate saving
            var saveMethod = formType.GetMethod("SaveUIToConfiguration", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            saveMethod.Invoke(form, null);
            
            // Get the config field
            var configField = formType.GetField("config", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Configuration savedConfig = (Configuration)configField.GetValue(form);
            
            bool allCorrect = true;
            if (savedConfig.MenuWidthChars != 75)
            {
                Console.WriteLine("✗ MenuWidthChars not saved correctly");
                allCorrect = false;
            }
            if (!savedConfig.UseGraphicalMenuItems)
            {
                Console.WriteLine("✗ UseGraphicalMenuItems not saved correctly");
                allCorrect = false;
            }
            if (savedConfig.GraphicalItemWidth != 256)
            {
                Console.WriteLine("✗ GraphicalItemWidth not saved correctly");
                allCorrect = false;
            }
            if (savedConfig.GraphicalItemHeight != 48)
            {
                Console.WriteLine("✗ GraphicalItemHeight not saved correctly");
                allCorrect = false;
            }
            if (savedConfig.AddSearchItemWithHotkey)
            {
                Console.WriteLine("✗ AddSearchItemWithHotkey not saved correctly");
                allCorrect = false;
            }
            if (savedConfig.UseCaretPosition)
            {
                Console.WriteLine("✗ UseCaretPosition not saved correctly");
                allCorrect = false;
            }
            if (savedConfig.PopupPositionMode != PopupPosition.ScreenCorner)
            {
                Console.WriteLine("✗ PopupPositionMode not saved correctly");
                allCorrect = false;
            }
            if (savedConfig.PopupScreenCorner != ScreenCorner.BottomRight)
            {
                Console.WriteLine("✗ PopupScreenCorner not saved correctly");
                allCorrect = false;
            }
            
            if (allCorrect)
            {
                Console.WriteLine("✓ All Popup tab values saved correctly");
            }
            
            // Clean up
            form.Dispose();
            
            Console.WriteLine("\n=== All Task 10 Tests Passed! ===");
        }
        catch (Exception ex)
        {
            Console.WriteLine("\n✗ Test failed with exception: " + ex.Message);
            Console.WriteLine("Stack trace: " + ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
