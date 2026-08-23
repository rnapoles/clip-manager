using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClipManager
{
    /// <summary>
    /// Manages system tray icon resources and selection
    /// </summary>
    public class IconManager
    {
        private static List<Icon> iconCache = null;
        private static readonly object lockObject = new object();

        /// <summary>
        /// Gets the total number of available icons
        /// </summary>
        /// <returns>Number of available icons</returns>
        public static int GetIconCount()
        {
            EnsureIconsLoaded();
            return iconCache.Count;
        }

        /// <summary>
        /// Gets a specific icon by index
        /// </summary>
        /// <param name="index">Zero-based index of the icon</param>
        /// <returns>Icon at the specified index, or default icon if index is out of range</returns>
        public static Icon GetIcon(int index)
        {
            EnsureIconsLoaded();

            // Validate index and wrap around if necessary
            if (index < 0 || index >= iconCache.Count)
            {
                index = 0;
            }

            return iconCache[index];
        }

        /// <summary>
        /// Gets a list of all available icons
        /// </summary>
        /// <returns>List of available icons</returns>
        public static List<Icon> GetAvailableIcons()
        {
            EnsureIconsLoaded();
            return new List<Icon>(iconCache);
        }

        /// <summary>
        /// Ensures icons are loaded into cache
        /// </summary>
        private static void EnsureIconsLoaded()
        {
            if (iconCache == null)
            {
                lock (lockObject)
                {
                    if (iconCache == null)
                    {
                        iconCache = new List<Icon>();
                        LoadIcons();
                    }
                }
            }
        }

        /// <summary>
        /// Loads all icon resources
        /// </summary>
        private static void LoadIcons()
        {
            // Create multiple icon variations
            // Since we don't have embedded .ico files, we'll generate them programmatically
            
            // Icon 0: Classic clipboard (white)
            iconCache.Add(CreateClipboardIcon(Color.White, Color.Transparent));
            
            // Icon 1: Blue clipboard
            iconCache.Add(CreateClipboardIcon(Color.LightBlue, Color.Transparent));
            
            // Icon 2: Green clipboard
            iconCache.Add(CreateClipboardIcon(Color.LightGreen, Color.Transparent));
            
            // Icon 3: Yellow clipboard
            iconCache.Add(CreateClipboardIcon(Color.Yellow, Color.Transparent));
            
            // Icon 4: Red clipboard
            iconCache.Add(CreateClipboardIcon(Color.LightCoral, Color.Transparent));
            
            // Icon 5: Purple clipboard
            iconCache.Add(CreateClipboardIcon(Color.Plum, Color.Transparent));
            
            // Icon 6: Orange clipboard
            iconCache.Add(CreateClipboardIcon(Color.Orange, Color.Transparent));
            
            // Icon 7: Cyan clipboard
            iconCache.Add(CreateClipboardIcon(Color.Cyan, Color.Transparent));
        }

        /// <summary>
        /// Creates a clipboard icon with the specified color
        /// </summary>
        /// <param name="foreColor">Foreground color for the icon</param>
        /// <param name="backColor">Background color for the icon</param>
        /// <returns>Generated icon</returns>
        private static Icon CreateClipboardIcon(Color foreColor, Color backColor)
        {
            // Create a 16x16 bitmap for the icon
            Bitmap bitmap = new Bitmap(16, 16);
            
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(backColor);
                
                // Draw a simple clipboard representation
                using (Pen pen = new Pen(foreColor, 2))
                {
                    // Clipboard body
                    g.DrawRectangle(pen, 3, 4, 10, 11);
                    // Clipboard clip
                    g.DrawRectangle(pen, 6, 2, 4, 3);
                }
            }

            IntPtr hIcon = bitmap.GetHicon();
            Icon icon = Icon.FromHandle(hIcon);
            
            return icon;
        }
    }
}
