using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using ClipManager.Models;

namespace ClipManager
{
    /// <summary>
    /// Custom TextBox control for capturing and displaying hotkey combinations
    /// </summary>
    public class HotkeyInputControl : TextBox
    {
        private Keys capturedKey;
        private KeyModifiers capturedModifiers;
	
	    [DllImport("user32.dll")]
	    private static extern short GetAsyncKeyState(int vKey);
	
	    private const int VK_LWIN = 0x5B; // Virtual key code for Left Windows key
        
        public HotkeyInputControl()
        {
            // Make the control read-only to prevent direct text input
            ReadOnly = true;
            
            // Set default appearance
            BackColor = System.Drawing.SystemColors.Window;
            
            capturedKey = Keys.None;
            capturedModifiers = KeyModifiers.None;
        }

        /// <summary>
        /// Captures key combinations when user presses keys
        /// </summary>
        protected override void OnKeyDown(KeyEventArgs e)
        {

            // Prevent the base class from processing the key
            e.SuppressKeyPress = true;
            e.Handled = true;

            // Extract the key without modifiers
            Keys keyCode = e.KeyCode;
            
            // Build the modifiers from the event
            KeyModifiers modifiers = KeyModifiers.None;
            
            if (e.Control)
                modifiers |= KeyModifiers.Control;
            if (e.Shift)
                modifiers |= KeyModifiers.Shift;
            if (e.Alt)
                modifiers |= KeyModifiers.Alt;
            
            //bool isLeftWin = (Control.ModifierKeys & Keys.LWin) == Keys.LWin;
            //bool isRightWin = (Control.ModifierKeys & Keys.RWin) == Keys.RWin;
            bool isLeftWin = (GetAsyncKeyState(VK_LWIN) & 0x8000) != 0;
            
			if (isLeftWin)
			{
				modifiers |= KeyModifiers.Windows;
			}

            // Check if only modifier keys were pressed (invalid combination)
            if (IsModifierKey(keyCode))
            {
                // Don't capture modifier-only combinations
                return;
            }

            // Require at least one modifier key for valid hotkey
            if (modifiers == KeyModifiers.None)
            {
                // Don't capture keys without modifiers
                return;
            }

            // Capture the key combination
            capturedKey = keyCode;
            capturedModifiers = modifiers;

            // Update the display
            Text = HotkeyConfig.FormatHotkeyDisplay(capturedKey, capturedModifiers);

            base.OnKeyDown(e);
        }

        /// <summary>
        /// Checks if a key is a modifier key
        /// </summary>
        private bool IsModifierKey(Keys key)
        {
            return key == Keys.ControlKey || 
                   key == Keys.ShiftKey || 
                   key == Keys.Alt || 
                   key == Keys.Menu ||
                   key == Keys.LWin ||
                   key == Keys.RWin ||
                   key == Keys.LControlKey ||
                   key == Keys.RControlKey ||
                   key == Keys.LShiftKey ||
                   key == Keys.RShiftKey;
        }

        /// <summary>
        /// Gets the currently captured hotkey configuration
        /// </summary>
        public HotkeyConfig GetHotkeyConfig()
        {
            if (capturedKey == Keys.None)
            {
                return null;
            }

            return new HotkeyConfig(capturedKey, capturedModifiers);
        }

        /// <summary>
        /// Sets the hotkey configuration and updates the display
        /// </summary>
        public void SetHotkeyConfig(HotkeyConfig config)
        {
            if (config == null)
            {
                capturedKey = Keys.None;
                capturedModifiers = KeyModifiers.None;
                Text = string.Empty;
            }
            else
            {
                capturedKey = config.Key;
                capturedModifiers = config.Modifiers;
                Text = HotkeyConfig.FormatHotkeyDisplay(capturedKey, capturedModifiers);
            }
        }

    
        /// <summary>
        /// Clears the captured hotkey
        /// </summary>
        public new void Clear()
        {
            SetHotkeyConfig(null);
        }
    }
}
