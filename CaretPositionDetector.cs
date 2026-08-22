using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace ClipManager
{
    /// <summary>
    /// Detects the text caret position in the active window using Win32 API
    /// </summary>
    public static class CaretPositionDetector
    {
        // Win32 API structures
        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int left;
            public int top;
            public int right;
            public int bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct GUITHREADINFO
        {
            public int cbSize;
            public int flags;
            public IntPtr hwndActive;
            public IntPtr hwndFocus;
            public IntPtr hwndCapture;
            public IntPtr hwndMenuOwner;
            public IntPtr hwndMoveSize;
            public IntPtr hwndCaret;
            public RECT rcCaret;
        }

        // Win32 API imports
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool GetGUIThreadInfo(uint idThread, ref GUITHREADINFO lpgui);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);

        /// <summary>
        /// Attempts to get the current caret position in screen coordinates
        /// </summary>
        /// <param name="position">The caret position in screen coordinates if successful</param>
        /// <returns>True if caret position was successfully detected, false otherwise</returns>
        public static bool TryGetCaretPosition(out Point position)
        {
            position = Point.Empty;

            try
            {
                // Get GUI thread info for the current thread (0 = current thread)
                GUITHREADINFO guiInfo = new GUITHREADINFO();
                guiInfo.cbSize = Marshal.SizeOf(guiInfo);

                if (!GetGUIThreadInfo(0, ref guiInfo))
                {
                    return false;
                }

                // Check if we have a valid caret window
                if (guiInfo.hwndCaret == IntPtr.Zero)
                {
                    return false;
                }

                // Get the caret position from the rectangle
                // The caret position is at the top-left of the caret rectangle
                POINT caretPoint = new POINT
                {
                    x = guiInfo.rcCaret.left,
                    y = guiInfo.rcCaret.top
                };

                // Convert from window coordinates to screen coordinates
                if (!ClientToScreen(guiInfo.hwndCaret, ref caretPoint))
                {
                    return false;
                }

                // Return the screen coordinates
                position = new Point(caretPoint.x, caretPoint.y);
                
                return true;
            }
            catch (Exception)
            {
                // If any error occurs during caret detection, return false
                // This includes access violations, invalid handles, etc.
                return false;
            }
        }

        /// <summary>
        /// Checks if caret position detection is currently possible
        /// </summary>
        /// <returns>True if a caret position can be detected, false otherwise</returns>
        public static bool IsCaretPositionAvailable()
        {
            Point position;
            return TryGetCaretPosition(out position);
        }
    }
}
