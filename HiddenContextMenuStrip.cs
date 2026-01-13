using System;
using System.Windows.Forms;

namespace ClipManager
{
    /// <summary>
    /// A ContextMenuStrip that never appears in the taskbar
    /// </summary>
    public class HiddenContextMenuStrip : ContextMenuStrip
    {
        // Win32 constants
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_APPWINDOW = 0x00040000;
        private const int WS_EX_NOACTIVATE = 0x08000000;

        /// <summary>
        /// Override CreateParams to set window styles that prevent taskbar appearance
        /// </summary>
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // Set WS_EX_TOOLWINDOW and WS_EX_NOACTIVATE to hide from taskbar
                // Remove WS_EX_APPWINDOW to prevent taskbar button
                cp.ExStyle |= WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
                cp.ExStyle &= ~WS_EX_APPWINDOW;
                return cp;
            }
        }
    }
}
