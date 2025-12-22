using System.Windows.Forms;

namespace ClipManager.Models
{
    /// <summary>
    /// Application configuration settings
    /// </summary>
    public class Configuration
    {
        public int MaxClipCount { get; set; }
        public bool IgnoreText { get; set; }
        public bool IgnoreBitmap { get; set; }
        public int MaxTrayMenuItems { get; set; }
        public HotkeyConfig ShowClipsHotkey { get; set; }
        public HotkeyConfig SearchHotkey { get; set; }
        public HotkeyConfig OnlineSearchHotkey { get; set; }

        /// <summary>
        /// Creates a configuration with default values
        /// </summary>
        public Configuration()
        {
            MaxClipCount = 25;
            IgnoreText = false;
            IgnoreBitmap = false;
            MaxTrayMenuItems = 15;
            
            // Default hotkeys: Ctrl+Shift+V, Ctrl+Shift+F, Ctrl+Shift+S
            ShowClipsHotkey = new HotkeyConfig(Keys.V, KeyModifiers.Control | KeyModifiers.Shift);
            SearchHotkey = new HotkeyConfig(Keys.F, KeyModifiers.Control | KeyModifiers.Shift);
            OnlineSearchHotkey = new HotkeyConfig(Keys.S, KeyModifiers.Control | KeyModifiers.Shift);
        }
    }
}
