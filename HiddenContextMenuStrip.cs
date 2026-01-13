using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ClipManager
{
    /// <summary>
    /// A ContextMenuStrip that never appears in the taskbar
    /// </summary>
    public class HiddenContextMenuStrip : ContextMenuStrip
    {
        // Win32 constants
        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_APPWINDOW = 0x00040000;
        private const int WS_EX_NOACTIVATE = 0x08000000;

        // Win32 API imports
        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        public HiddenContextMenuStrip()
        {
            // Subscribe to Opened event to hide from taskbar when shown
            this.Opened += HiddenContextMenuStrip_Opened;
        }

        private void HiddenContextMenuStrip_Opened(object sender, EventArgs e)
        {
            HideFromTaskbar();
        }

        /// <summary>
        /// Hides this menu's window from the taskbar
        /// </summary>
        private void HideFromTaskbar()
        {
            if (this.Handle != IntPtr.Zero)
            {
                IntPtr hWnd = this.Handle;

                // Get current extended style
                int currentStyle = GetWindowLong(hWnd, GWL_EXSTYLE);

                // Set WS_EX_TOOLWINDOW and WS_EX_NOACTIVATE, remove WS_EX_APPWINDOW
                int newStyle = (currentStyle | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE) & ~WS_EX_APPWINDOW;

                // Apply the new style
                SetWindowLong(hWnd, GWL_EXSTYLE, newStyle);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.Opened -= HiddenContextMenuStrip_Opened;
            }
            base.Dispose(disposing);
        }
    }
}
