using System.Windows.Forms;

namespace ClipManager.Models
{
    /// <summary>
    /// Application configuration settings
    /// </summary>
    public class Configuration
    {
        // Existing properties
        public int MaxClipCount { get; set; }
        public bool IgnoreText { get; set; }
        public bool IgnoreBitmap { get; set; }
        public int MaxTrayMenuItems { get; set; }
        //public HotkeyConfig ShowClipsHotkey { get; set; }
        public HotkeyConfig SearchHotkey { get; set; }
        public HotkeyConfig OnlineSearchHotkey { get; set; }

        // New properties for enhanced UI
        public bool SaveHistoryAcrossSessions { get; set; }
        public bool PurgeBitmapsBetweenSessions { get; set; }
        public bool MultiUserSupport { get; set; }
        public bool IgnoreFileList { get; set; }
        public bool ShowTrayIcon { get; set; }
        public int SelectedTrayIconIndex { get; set; }
        public bool RunOnStartup { get; set; }
        
        public HotkeyConfig PrimaryPasteHotkey { get; set; }
        public HotkeyConfig SecondaryPasteHotkey { get; set; }
        public HotkeyConfig NavigateHotkey { get; set; }
        public HotkeyConfig GoogleSearchHotkey { get; set; }
        public bool GoogleSearchAutoQuotes { get; set; }
        public bool GoogleSearchAutoNavigate { get; set; }
        
        public int MenuWidthChars { get; set; }
        public bool UseGraphicalMenuItems { get; set; }
        public int GraphicalItemWidth { get; set; }
        public int GraphicalItemHeight { get; set; }
        public DefaultMenuItem DefaultItem { get; set; }
        public bool AddSearchItemWithHotkey { get; set; }
        public PopupPosition PopupPositionMode { get; set; }
        public bool UseCaretPosition { get; set; }
        public ScreenCorner PopupScreenCorner { get; set; }

        /// <summary>
        /// Creates a configuration with default values
        /// </summary>
        public Configuration()
        {
            // Set existing default values
            MaxClipCount = 100;
            IgnoreText = false;
            IgnoreBitmap = false;
            IgnoreFileList = false;
            MaxTrayMenuItems = 100;
            
            // History and session settings
            SaveHistoryAcrossSessions = true;
            PurgeBitmapsBetweenSessions = false;
            MultiUserSupport = true;
            ShowTrayIcon = true;
            SelectedTrayIconIndex = 0;
            RunOnStartup = false;
            
            // Default hotkeys
            //ShowClipsHotkey = new HotkeyConfig(Keys.V, KeyModifiers.Control | KeyModifiers.Shift);
            SearchHotkey = new HotkeyConfig(Keys.F3, KeyModifiers.Control | KeyModifiers.Shift);
            OnlineSearchHotkey = new HotkeyConfig(Keys.S, KeyModifiers.Control | KeyModifiers.Shift);
            PrimaryPasteHotkey = new HotkeyConfig(Keys.Insert, KeyModifiers.Control | KeyModifiers.Shift);
            SecondaryPasteHotkey = new HotkeyConfig(Keys.V, KeyModifiers.Control | KeyModifiers.Shift);
            NavigateHotkey = new HotkeyConfig(Keys.N, KeyModifiers.Control | KeyModifiers.Shift);
            GoogleSearchHotkey = new HotkeyConfig(Keys.G, KeyModifiers.Control | KeyModifiers.Shift);
            GoogleSearchAutoQuotes = false;
            GoogleSearchAutoNavigate = true;
            
            // Popup menu settings
            MenuWidthChars = 45;
            UseGraphicalMenuItems = true;
            GraphicalItemWidth = 512;
            GraphicalItemHeight = 64;
            DefaultItem = DefaultMenuItem.SecondToLastClipboard;
            AddSearchItemWithHotkey = true;
            PopupPositionMode = PopupPosition.MousePosition;
            UseCaretPosition = true;
            PopupScreenCorner = ScreenCorner.TopLeft;
        }
    }
}
