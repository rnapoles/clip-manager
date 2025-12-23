using System;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test for Task 15: Real-time validation feedback
/// Tests validation on NumericUpDown value changes, inline error messages,
/// error styling, and ValidateAllSettings method
/// </summary>
class TestTask15Validation
{
    static void Main()
    {
        Console.WriteLine("=== Task 15: Real-time Validation Feedback Test ===\n");
        
        try
        {
            // Create test configuration
            Configuration testConfig = new Configuration();
            ConfigurationManager configManager = new ConfigurationManager();
            ClipHistory clipHistory = new ClipHistory(100);
            
            // Create the configuration form
            ConfigurationForm form = new ConfigurationForm(testConfig, configManager, clipHistory);
            
            // Show the form (but don't block)
            form.Show();
            Application.DoEvents(); // Process any pending events
            
            Console.WriteLine("✓ ConfigurationForm created successfully\n");
            
            // Test 1: Validate error labels exist
            Console.WriteLine("Test 1: Checking error label fields exist...");
            TestErrorLabelsExist(form);
            Console.WriteLine("✓ All error label fields exist\n");
            
            // Test 2: Test max clipboards validation
            Console.WriteLine("Test 2: Testing max clipboards validation...");
            TestMaxClipboardsValidation(form);
            Console.WriteLine("✓ Max clipboards validation working\n");
            
            // Test 3: Test menu width validation
            Console.WriteLine("Test 3: Testing menu width validation...");
            SwitchToPopupTab(form);
            TestMenuWidthValidation(form);
            Console.WriteLine("✓ Menu width validation working\n");
            
            // Test 4: Test graphical width validation
            Console.WriteLine("Test 4: Testing graphical width validation...");
            TestGraphicalWidthValidation(form);
            Console.WriteLine("✓ Graphical width validation working\n");
            
            // Test 5: Test graphical height validation
            Console.WriteLine("Test 5: Testing graphical height validation...");
            TestGraphicalHeightValidation(form);
            Console.WriteLine("✓ Graphical height validation working\n");
            
            // Test 6: Test ValidateAllSettings method
            Console.WriteLine("Test 6: Testing ValidateAllSettings method...");
            TestValidateAllSettings(form);
            Console.WriteLine("✓ ValidateAllSettings method working\n");
            
            // Test 7: Test validation event handlers
            Console.WriteLine("Test 7: Testing validation event handlers...");
            TestValidationEventHandlers(form);
            Console.WriteLine("✓ Validation event handlers working\n");
            
            form.Close();
            form.Dispose();
            
            Console.WriteLine("\n=== ALL TESTS PASSED ===");
            Console.WriteLine("\nTask 15 Implementation Summary:");
            Console.WriteLine("- Added error label fields for numeric controls");
            Console.WriteLine("- Implemented real-time validation on NumericUpDown value changes");
            Console.WriteLine("- Display inline error messages for invalid values");
            Console.WriteLine("- Highlight invalid controls with error styling (light red background)");
            Console.WriteLine("- Implemented ValidateAllSettings method for pre-save validation");
            Console.WriteLine("- Requirements validated: 1.3, 10.3, 12.4, 18.1");
        }
        catch (Exception ex)
        {
            Console.WriteLine("\n✗ TEST FAILED");
            Console.WriteLine("Error: " + ex.Message);
            Console.WriteLine("Stack trace: " + ex.StackTrace);
            Environment.Exit(1);
        }
    }
    
    static void SwitchToPopupTab(ConfigurationForm form)
    {
        Type formType = typeof(ConfigurationForm);
        MethodInfo switchTab = formType.GetMethod("SwitchTab", 
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (switchTab != null)
        {
            switchTab.Invoke(form, new object[] { "Popup" });
            Application.DoEvents();
        }
    }
    
    static void TestErrorLabelsExist(ConfigurationForm form)
    {
        Type formType = typeof(ConfigurationForm);
        
        // Check lblMaxClipboardsError exists
        FieldInfo lblMaxClipboardsError = formType.GetField("lblMaxClipboardsError", 
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (lblMaxClipboardsError == null)
            throw new Exception("lblMaxClipboardsError field not found");
        Console.WriteLine("  ✓ lblMaxClipboardsError field exists");
        
        // Check lblMenuWidthError exists
        FieldInfo lblMenuWidthError = formType.GetField("lblMenuWidthError", 
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (lblMenuWidthError == null)
            throw new Exception("lblMenuWidthError field not found");
        Console.WriteLine("  ✓ lblMenuWidthError field exists");
        
        // Check lblGraphicalWidthError exists
        FieldInfo lblGraphicalWidthError = formType.GetField("lblGraphicalWidthError", 
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (lblGraphicalWidthError == null)
            throw new Exception("lblGraphicalWidthError field not found");
        Console.WriteLine("  ✓ lblGraphicalWidthError field exists");
        
        // Check lblGraphicalHeightError exists
        FieldInfo lblGraphicalHeightError = formType.GetField("lblGraphicalHeightError", 
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (lblGraphicalHeightError == null)
            throw new Exception("lblGraphicalHeightError field not found");
        Console.WriteLine("  ✓ lblGraphicalHeightError field exists");
    }
    
    static void TestMaxClipboardsValidation(ConfigurationForm form)
    {
        Type formType = typeof(ConfigurationForm);
        
        // Get controls
        NumericUpDown numMaxClipboards = GetField<NumericUpDown>(form, "numMaxClipboards");
        Label lblMaxClipboardsError = GetField<Label>(form, "lblMaxClipboardsError");
        
        // Test valid value
        numMaxClipboards.Value = 100;
        if (lblMaxClipboardsError.Visible)
            throw new Exception("Error label should not be visible for valid value");
        if (numMaxClipboards.BackColor != SystemColors.Window)
            throw new Exception("Background should be normal for valid value");
        Console.WriteLine("  ✓ Valid value (100) shows no error");
        
        // Note: NumericUpDown prevents setting values outside Minimum/Maximum
        // So we test by temporarily adjusting the range
        
        // Save original range
        decimal originalMin = numMaxClipboards.Minimum;
        decimal originalMax = numMaxClipboards.Maximum;
        
        // Test invalid value (too low) - expand range temporarily
        numMaxClipboards.Minimum = 0;
        numMaxClipboards.Value = 3;
        // The ValueChanged event should fire automatically
        
        if (!lblMaxClipboardsError.Visible)
            throw new Exception("Error label should be visible for invalid value (3). Visible=" + lblMaxClipboardsError.Visible + ", Text=" + lblMaxClipboardsError.Text);
        if (lblMaxClipboardsError.Text == "")
            throw new Exception("Error label should have text");
        if (numMaxClipboards.BackColor == SystemColors.Window)
            throw new Exception("Background should be highlighted for invalid value");
        Console.WriteLine("  ✓ Invalid value (3) shows error and highlights control");
        
        // Test invalid value (too high)
        numMaxClipboards.Maximum = 2000;
        numMaxClipboards.Value = 1025;
        if (!lblMaxClipboardsError.Visible)
            throw new Exception("Error label should be visible for invalid value");
        Console.WriteLine("  ✓ Invalid value (1025) shows error");
        
        // Restore range
        numMaxClipboards.Minimum = originalMin;
        numMaxClipboards.Maximum = originalMax;
        
        // Test boundary values
        numMaxClipboards.Value = 4;
        if (lblMaxClipboardsError.Visible)
            throw new Exception("Error label should not be visible for boundary value 4");
        Console.WriteLine("  ✓ Boundary value (4) is valid");
        
        numMaxClipboards.Value = 1024;
        if (lblMaxClipboardsError.Visible)
            throw new Exception("Error label should not be visible for boundary value 1024");
        Console.WriteLine("  ✓ Boundary value (1024) is valid");
    }
    
    static void TestMenuWidthValidation(ConfigurationForm form)
    {
        NumericUpDown numMenuWidth = GetField<NumericUpDown>(form, "numMenuWidth");
        Label lblMenuWidthError = GetField<Label>(form, "lblMenuWidthError");
        
        // Save original range
        decimal originalMin = numMenuWidth.Minimum;
        decimal originalMax = numMenuWidth.Maximum;
        
        // Test valid value
        numMenuWidth.Value = 45;
        Application.DoEvents();
        if (lblMenuWidthError.Visible)
            throw new Exception("Error label should not be visible for valid value");
        Console.WriteLine("  ✓ Valid value (45) shows no error");
        
        // Test invalid value (too low)
        numMenuWidth.Minimum = 0;
        numMenuWidth.Value = 4;
        Application.DoEvents();
        if (!lblMenuWidthError.Visible)
            throw new Exception("Error label should be visible for invalid value");
        Console.WriteLine("  ✓ Invalid value (4) shows error");
        
        // Test invalid value (too high)
        numMenuWidth.Maximum = 300;
        numMenuWidth.Value = 201;
        Application.DoEvents();
        if (!lblMenuWidthError.Visible)
            throw new Exception("Error label should be visible for invalid value");
        Console.WriteLine("  ✓ Invalid value (201) shows error");
        
        // Restore range
        numMenuWidth.Minimum = originalMin;
        numMenuWidth.Maximum = originalMax;
        
        // Test boundary values
        numMenuWidth.Value = 5;
        Application.DoEvents();
        if (lblMenuWidthError.Visible)
            throw new Exception("Error label should not be visible for boundary value 5");
        Console.WriteLine("  ✓ Boundary value (5) is valid");
        
        numMenuWidth.Value = 200;
        Application.DoEvents();
        if (lblMenuWidthError.Visible)
            throw new Exception("Error label should not be visible for boundary value 200");
        Console.WriteLine("  ✓ Boundary value (200) is valid");
    }
    
    static void TestGraphicalWidthValidation(ConfigurationForm form)
    {
        NumericUpDown numGraphicalWidth = GetField<NumericUpDown>(form, "numGraphicalWidth");
        Label lblGraphicalWidthError = GetField<Label>(form, "lblGraphicalWidthError");
        
        // Save original range
        decimal originalMin = numGraphicalWidth.Minimum;
        decimal originalMax = numGraphicalWidth.Maximum;
        
        // Test valid value
        numGraphicalWidth.Value = 512;
        Application.DoEvents();
        if (lblGraphicalWidthError.Visible)
            throw new Exception("Error label should not be visible for valid value");
        Console.WriteLine("  ✓ Valid value (512) shows no error");
        
        // Test invalid value (too low)
        numGraphicalWidth.Minimum = 0;
        numGraphicalWidth.Value = 31;
        Application.DoEvents();
        if (!lblGraphicalWidthError.Visible)
            throw new Exception("Error label should be visible for invalid value");
        Console.WriteLine("  ✓ Invalid value (31) shows error");
        
        // Restore range
        numGraphicalWidth.Minimum = originalMin;
        numGraphicalWidth.Maximum = originalMax;
        
        // Test boundary values
        numGraphicalWidth.Value = 32;
        Application.DoEvents();
        if (lblGraphicalWidthError.Visible)
            throw new Exception("Error label should not be visible for boundary value 32");
        Console.WriteLine("  ✓ Boundary value (32) is valid");
        
        numGraphicalWidth.Value = 1024;
        Application.DoEvents();
        if (lblGraphicalWidthError.Visible)
            throw new Exception("Error label should not be visible for boundary value 1024");
        Console.WriteLine("  ✓ Boundary value (1024) is valid");
    }
    
    static void TestGraphicalHeightValidation(ConfigurationForm form)
    {
        NumericUpDown numGraphicalHeight = GetField<NumericUpDown>(form, "numGraphicalHeight");
        Label lblGraphicalHeightError = GetField<Label>(form, "lblGraphicalHeightError");
        
        // Save original range
        decimal originalMin = numGraphicalHeight.Minimum;
        decimal originalMax = numGraphicalHeight.Maximum;
        
        // Test valid value
        numGraphicalHeight.Value = 64;
        Application.DoEvents();
        if (lblGraphicalHeightError.Visible)
            throw new Exception("Error label should not be visible for valid value");
        Console.WriteLine("  ✓ Valid value (64) shows no error");
        
        // Test invalid value (too low)
        numGraphicalHeight.Minimum = 0;
        numGraphicalHeight.Value = 15;
        Application.DoEvents();
        if (!lblGraphicalHeightError.Visible)
            throw new Exception("Error label should be visible for invalid value");
        Console.WriteLine("  ✓ Invalid value (15) shows error");
        
        // Restore range
        numGraphicalHeight.Minimum = originalMin;
        numGraphicalHeight.Maximum = originalMax;
        
        // Test boundary values
        numGraphicalHeight.Value = 16;
        Application.DoEvents();
        if (lblGraphicalHeightError.Visible)
            throw new Exception("Error label should not be visible for boundary value 16");
        Console.WriteLine("  ✓ Boundary value (16) is valid");
        
        numGraphicalHeight.Value = 128;
        Application.DoEvents();
        if (lblGraphicalHeightError.Visible)
            throw new Exception("Error label should not be visible for boundary value 128");
        Console.WriteLine("  ✓ Boundary value (128) is valid");
    }
    
    static void TestValidateAllSettings(ConfigurationForm form)
    {
        Type formType = typeof(ConfigurationForm);
        
        // Switch to General tab for this test
        MethodInfo switchTab = formType.GetMethod("SwitchTab", 
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (switchTab != null)
        {
            switchTab.Invoke(form, new object[] { "General" });
            Application.DoEvents();
        }
        
        // Get ValidateAllSettings method
        MethodInfo validateAllSettings = formType.GetMethod("ValidateAllSettings", 
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (validateAllSettings == null)
            throw new Exception("ValidateAllSettings method not found");
        Console.WriteLine("  ✓ ValidateAllSettings method exists");
        
        // Get controls
        NumericUpDown numMaxClipboards = GetField<NumericUpDown>(form, "numMaxClipboards");
        NumericUpDown numMenuWidth = GetField<NumericUpDown>(form, "numMenuWidth");
        NumericUpDown numGraphicalWidth = GetField<NumericUpDown>(form, "numGraphicalWidth");
        NumericUpDown numGraphicalHeight = GetField<NumericUpDown>(form, "numGraphicalHeight");
        
        // Set all controls to valid values
        numMaxClipboards.Value = 100;
        numMenuWidth.Value = 45;
        numGraphicalWidth.Value = 512;
        numGraphicalHeight.Value = 64;
        Application.DoEvents();
        
        // Call ValidateAllSettings - should return true
        bool result = (bool)validateAllSettings.Invoke(form, null);
        if (!result)
            throw new Exception("ValidateAllSettings should return true for valid values");
        Console.WriteLine("  ✓ ValidateAllSettings returns true for valid values");
        
        // Set one control to invalid value (expand range first)
        numMaxClipboards.Minimum = 0;
        numMaxClipboards.Value = 3;
        Application.DoEvents();
        
        // Call ValidateAllSettings - should return false
        result = (bool)validateAllSettings.Invoke(form, null);
        if (result)
            throw new Exception("ValidateAllSettings should return false for invalid values");
        Console.WriteLine("  ✓ ValidateAllSettings returns false for invalid values");
        
        // Verify error is shown
        Label lblMaxClipboardsError = GetField<Label>(form, "lblMaxClipboardsError");
        if (!lblMaxClipboardsError.Visible)
            throw new Exception("Error label should be visible after ValidateAllSettings");
        Console.WriteLine("  ✓ ValidateAllSettings shows errors for invalid values");
    }
    
    static void TestValidationEventHandlers(ConfigurationForm form)
    {
        Type formType = typeof(ConfigurationForm);
        
        // Check that validation event handlers exist
        MethodInfo numMaxClipboardsHandler = formType.GetMethod("NumMaxClipboards_ValueChanged", 
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (numMaxClipboardsHandler == null)
            throw new Exception("NumMaxClipboards_ValueChanged handler not found");
        Console.WriteLine("  ✓ NumMaxClipboards_ValueChanged handler exists");
        
        MethodInfo numMenuWidthHandler = formType.GetMethod("NumMenuWidth_ValueChanged", 
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (numMenuWidthHandler == null)
            throw new Exception("NumMenuWidth_ValueChanged handler not found");
        Console.WriteLine("  ✓ NumMenuWidth_ValueChanged handler exists");
        
        MethodInfo numGraphicalWidthHandler = formType.GetMethod("NumGraphicalWidth_ValueChanged", 
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (numGraphicalWidthHandler == null)
            throw new Exception("NumGraphicalWidth_ValueChanged handler not found");
        Console.WriteLine("  ✓ NumGraphicalWidth_ValueChanged handler exists");
        
        MethodInfo numGraphicalHeightHandler = formType.GetMethod("NumGraphicalHeight_ValueChanged", 
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (numGraphicalHeightHandler == null)
            throw new Exception("NumGraphicalHeight_ValueChanged handler not found");
        Console.WriteLine("  ✓ NumGraphicalHeight_ValueChanged handler exists");
        
        // Check ValidateNumericControl helper method exists
        MethodInfo validateNumericControl = formType.GetMethod("ValidateNumericControl", 
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (validateNumericControl == null)
            throw new Exception("ValidateNumericControl helper method not found");
        Console.WriteLine("  ✓ ValidateNumericControl helper method exists");
    }
    
    static T GetField<T>(ConfigurationForm form, string fieldName) where T : class
    {
        FieldInfo field = typeof(ConfigurationForm).GetField(
            fieldName,
            BindingFlags.NonPublic | BindingFlags.Instance
        );
        
        if (field == null)
            throw new Exception("Field '" + fieldName + "' not found");
        
        return field.GetValue(form) as T;
    }
}
