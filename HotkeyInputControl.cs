using System;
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
            Text = FormatHotkeyDisplay(capturedKey, capturedModifiers);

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
        /// Formats a hotkey combination for display as "CTRL + SHIFT + KEY"
        /// </summary>
        public string FormatHotkeyDisplay(Keys key, KeyModifiers modifiers)
        {
            if (key == Keys.None)
            {
                return string.Empty;
            }

            StringBuilder display = new StringBuilder();

            // Add modifiers in consistent order
            if ((modifiers & KeyModifiers.Control) != 0)
            {
                display.Append("CTRL + ");
            }
            if ((modifiers & KeyModifiers.Alt) != 0)
            {
                display.Append("ALT + ");
            }
            if ((modifiers & KeyModifiers.Shift) != 0)
            {
                display.Append("SHIFT + ");
            }
            if ((modifiers & KeyModifiers.Windows) != 0)
            {
                display.Append("WIN + ");
            }

            // Add the key name
            display.Append(GetKeyName(key));

            return display.ToString();
        }

        /// <summary>
        /// Gets a friendly name for a key
        /// </summary>
        private string GetKeyName(Keys key)
        {
            // Handle special keys
            switch (key)
            {
                case Keys.Insert:
                    return "INSERT";
                case Keys.Delete:
                    return "DELETE";
                case Keys.Home:
                    return "HOME";
                case Keys.End:
                    return "END";
                case Keys.PageUp:
                    return "PAGE UP";
                case Keys.PageDown:
                    return "PAGE DOWN";
                case Keys.Space:
                    return "SPACE";
                case Keys.Back:
                    return "BACKSPACE";
                case Keys.Return:
                    return "ENTER";
                case Keys.Escape:
                    return "ESC";
                case Keys.Tab:
                    return "TAB";
                case Keys.Up:
                    return "UP";
                case Keys.Down:
                    return "DOWN";
                case Keys.Left:
                    return "LEFT";
                case Keys.Right:
                    return "RIGHT";
                default:
                    // For alphanumeric and function keys, use the key name
                    return key.ToString().ToUpper();
            }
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
                Text = FormatHotkeyDisplay(capturedKey, capturedModifiers);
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
