using System.Windows.Forms;

namespace ClipManager.Models
{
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
    }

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
}
