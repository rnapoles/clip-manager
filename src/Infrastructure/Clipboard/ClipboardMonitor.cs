using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using ClipManager.Models;

namespace ClipManager
{
    /// <summary>
    /// Monitors Windows clipboard changes and notifies subscribers
    /// </summary>
    public class ClipboardMonitor : Form
    {
        // Win32 API constants
        private const int WM_DRAWCLIPBOARD = 0x0308;
        private const int WM_CHANGECBCHAIN = 0x030D;

        // Win32 API imports
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetClipboardViewer(IntPtr hWndNewViewer);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool ChangeClipboardChain(IntPtr hWndRemove, IntPtr hWndNewNext);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        private IntPtr _nextClipboardViewer;
        private bool _isMonitoring;
        private bool _suspendCapture;

        /// <summary>
        /// Event raised when clipboard content changes
        /// </summary>
        public event EventHandler<ClipItem> ClipboardChanged;

        public ClipboardMonitor()
        {
            _isMonitoring = false;
            _suspendCapture = false;
            
            // Create a hidden form to receive messages
            this.ShowInTaskbar = false;
            this.CreateHandle();
        }

        /// <summary>
        /// Override CreateParams to set extended window style to prevent taskbar appearance
        /// </summary>
        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_EX_TOOLWINDOW = 0x00000080;
                const int WS_EX_APPWINDOW = 0x00040000;
                
                CreateParams cp = base.CreateParams;
                // Set WS_EX_TOOLWINDOW to hide from taskbar and remove WS_EX_APPWINDOW
                cp.ExStyle |= WS_EX_TOOLWINDOW;
                cp.ExStyle &= ~WS_EX_APPWINDOW;
                return cp;
            }
        }

        /// <summary>
        /// Starts monitoring clipboard changes
        /// </summary>
        public void StartMonitoring()
        {
            if (_isMonitoring)
            {
                return;
            }

            _nextClipboardViewer = SetClipboardViewer(this.Handle);
            _isMonitoring = true;
        }

        /// <summary>
        /// Stops monitoring clipboard changes
        /// </summary>
        public void StopMonitoring()
        {
            if (!_isMonitoring)
            {
                return;
            }

            ChangeClipboardChain(this.Handle, _nextClipboardViewer);
            _isMonitoring = false;
        }

        /// <summary>
        /// Suspends clipboard capture temporarily (used when writing to clipboard)
        /// </summary>
        public void SuspendCapture()
        {
            _suspendCapture = true;
        }

        /// <summary>
        /// Resumes clipboard capture
        /// </summary>
        public void ResumeCapture()
        {
            _suspendCapture = false;
        }

        /// <summary>
        /// Overrides WndProc to handle clipboard messages
        /// </summary>
        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case WM_DRAWCLIPBOARD:
                    // Clipboard content has changed
                    if (!_suspendCapture)
                    {
                        OnClipboardContentChanged();
                    }
                    
                    // Pass the message to the next viewer
                    if (_nextClipboardViewer != IntPtr.Zero)
                    {
                        SendMessage(_nextClipboardViewer, m.Msg, m.WParam, m.LParam);
                    }
                    break;

                case WM_CHANGECBCHAIN:
                    // Another window is removing itself from the chain
                    if (m.WParam == _nextClipboardViewer)
                    {
                        _nextClipboardViewer = m.LParam;
                    }
                    else if (_nextClipboardViewer != IntPtr.Zero)
                    {
                        SendMessage(_nextClipboardViewer, m.Msg, m.WParam, m.LParam);
                    }
                    break;

                default:
                    base.WndProc(ref m);
                    break;
            }
        }

        /// <summary>
        /// Handles clipboard content changes
        /// </summary>
        private void OnClipboardContentChanged()
        {
            try
            {
                ClipItem clipItem = GetClipboardContent();
                if (clipItem != null && ClipboardChanged != null)
                {
                    ClipboardChanged(this, clipItem);
                }
            }
            catch (Exception)
            {
                // Ignore errors when accessing clipboard
                // (clipboard may be locked by another application)
            }
        }

        /// <summary>
        /// Extracts current clipboard content and returns a ClipItem
        /// </summary>
        /// <returns>ClipItem containing clipboard content, or null if clipboard is empty or unsupported format</returns>
        public ClipItem GetClipboardContent()
        {
            if (!Clipboard.ContainsText() && !Clipboard.ContainsImage() && !Clipboard.ContainsFileDropList())
            {
                return null;
            }

            ClipItem item = new ClipItem();

            // Check for file list content first
            if (Clipboard.ContainsFileDropList())
            {
                item.ContentType = ClipContentType.FileList;
                
                var fileDropList = Clipboard.GetFileDropList();
                if (fileDropList != null && fileDropList.Count > 0)
                {
                    item.FileListContent = new string[fileDropList.Count];
                    fileDropList.CopyTo(item.FileListContent, 0);
                }
            }
            // Check for bitmap content
            else if (Clipboard.ContainsImage())
            {
                item.ContentType = ClipContentType.Bitmap;
                
                // Convert image to byte array
                using (Image image = Clipboard.GetImage())
                {
                    if (image != null)
                    {
                        item.BitmapContent = ImageToByteArray(image);
                    }
                }
            }
            // Check for text content
            else if (Clipboard.ContainsText())
            {
                item.ContentType = ClipContentType.Text;
                
                // Get plain text, stripping any formatting
                string text = GetPlainText();
                item.TextContent = text;
            }
            else
            {
                return null;
            }

            return item;
        }

        /// <summary>
        /// Gets plain text from clipboard, stripping formatting
        /// </summary>
        /// <returns>Plain text string</returns>
        private string GetPlainText()
        {

            // Fall back to Unicode text
            if (Clipboard.ContainsText(TextDataFormat.UnicodeText))
            {
                return Clipboard.GetText(TextDataFormat.UnicodeText);
            }
            
            // Try to get plain text format first
            if (Clipboard.ContainsText(TextDataFormat.Text))
            {
                return Clipboard.GetText(TextDataFormat.Text);
            }

            // If RTF is available, extract plain text
            if (Clipboard.ContainsText(TextDataFormat.Rtf))
            {
                string rtf = Clipboard.GetText(TextDataFormat.Rtf);
                return StripRtfFormatting(rtf);
            }

            // If HTML is available, extract plain text
            if (Clipboard.ContainsText(TextDataFormat.Html))
            {
                string html = Clipboard.GetText(TextDataFormat.Html);
                return StripHtmlFormatting(html);
            }

            // Default to any text format
            return Clipboard.GetText();
        }

        /// <summary>
        /// Strips RTF formatting and returns plain text
        /// </summary>
        private string StripRtfFormatting(string rtf)
        {
            try
            {
                // Use RichTextBox to convert RTF to plain text
                using (RichTextBox rtb = new RichTextBox())
                {
                    rtb.Rtf = rtf;
                    return rtb.Text;
                }
            }
            catch
            {
                // If RTF parsing fails, return as-is
                return rtf;
            }
        }

        /// <summary>
        /// Strips HTML formatting and returns plain text
        /// </summary>
        private string StripHtmlFormatting(string html)
        {
            try
            {
                // Simple HTML stripping - remove tags
                string text = System.Text.RegularExpressions.Regex.Replace(html, "<[^>]*>", "");
                
                // Decode HTML entities
                text = System.Net.WebUtility.HtmlDecode(text);
                
                return text.Trim();
            }
            catch
            {
                // If HTML parsing fails, return as-is
                return html;
            }
        }

        /// <summary>
        /// Converts an Image to a byte array
        /// </summary>
        private byte[] ImageToByteArray(Image image)
        {
            using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        /// <summary>
        /// Cleanup resources
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                StopMonitoring();
            }
            base.Dispose(disposing);
        }
    }
}
