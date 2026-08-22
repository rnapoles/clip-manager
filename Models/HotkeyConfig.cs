using System.Text;
using System.Windows.Forms;

namespace ClipManager.Models
{
	
	/// <summary>
	/// Modifier keys for hotkey combinations
	/// </summary>
	[System.Flags]
	public enum KeyModifiers
	{
		None = 0,
		Alt = 1,
		Control = 2,
		Shift = 4,
		Windows = 8
	}
	
	/// <summary>
	/// Configuration for a global hotkey
	/// </summary>
	public class HotkeyConfig
	{
		public Keys Key { get; set; }
		public KeyModifiers Modifiers { get; set; }

		public HotkeyConfig()
		{
		}

		public HotkeyConfig(Keys key, KeyModifiers modifiers)
		{
			Key = key;
			Modifiers = modifiers;
		}
		
		/// <summary>
		/// Formats a hotkey combination for display as "CTRL + SHIFT + KEY"
		/// </summary>
		public static string FormatHotkeyDisplay(Keys key, KeyModifiers modifiers)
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
		public static string GetKeyName(Keys key)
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
	}
}
