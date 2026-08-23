using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ClipManager
{
    /// <summary>
    /// Base dialog form that stays hidden from the taskbar and can be
    /// shown/hidden repeatedly without being destroyed.
    /// </summary>
    public class CustomInputDialog : Form
    {
        private const int GWL_EXSTYLE  = -20;
        private const uint WS_EX_TOOLWINDOW = 0x00000080;
        private const uint WS_EX_APPWINDOW  = 0x00040000;
        private const uint WS_EX_NOACTIVATE = 0x08000000;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        public CustomInputDialog()
        {
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            MinimizeBox     = false;
            ShowInTaskbar   = false;
            StartPosition   = FormStartPosition.CenterScreen;
        }

        /// <summary>
        /// Override CreateParams so the window starts without a taskbar button.
        /// </summary>
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                //cp.ExStyle |=  (int)WS_EX_TOOLWINDOW;
                //cp.ExStyle &= ~(int)WS_EX_APPWINDOW;
                cp.ExStyle |= (int)(WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE);
                cp.ExStyle &= ~(int)WS_EX_APPWINDOW;
                
                return cp;
            }
        }

        /// <summary>
        /// Reapply tool-window style after the handle is created.
        /// </summary>
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int style = GetWindowLong(Handle, GWL_EXSTYLE);
            style = (int)((style | WS_EX_TOOLWINDOW) & ~WS_EX_APPWINDOW);
            SetWindowLong(Handle, GWL_EXSTYLE, style);
        }

        /// <summary>
        /// Hide the dialog instead of closing it so it can be reused.
        /// </summary>
        public void HideDialog()
        {
            Hide();
        }

        /// <summary>
        /// Override FormClosing so clicking the X hides instead of destroying.
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideDialog();
                return;
            }
            base.OnFormClosing(e);
        }
    }
}
