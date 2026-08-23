using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using ClipManager.Models;

namespace ClipManager
{
    /// <summary>
    /// Writes clip items back to the Windows clipboard with retry logic
    /// </summary>
    public class ClipboardWriter
    {
        private readonly ClipboardMonitor _monitor;
        private const int MaxRetries = 3;
        private const int RetryDelayMs = 100;

        /// <summary>
        /// Initializes a new instance of ClipboardWriter
        /// </summary>
        /// <param name="monitor">ClipboardMonitor instance to coordinate with</param>
        public ClipboardWriter(ClipboardMonitor monitor)
        {
            _monitor = monitor;
        }

        /// <summary>
        /// Writes a clip item to the Windows clipboard with retry logic
        /// </summary>
        /// <param name="item">The clip item to write to clipboard</param>
        /// <returns>True if successful, false otherwise</returns>
        public bool WriteToClipboard(ClipItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item");
            }

            // Suspend monitoring to prevent capturing our own write
            SuspendMonitoring();

            try
            {
                // Attempt to write with retry logic
                for (int attempt = 0; attempt < MaxRetries; attempt++)
                {
                    try
                    {
                        if (item.ContentType == ClipContentType.Text)
                        {
                            WriteTextToClipboard(item.TextContent);
                        }
                        else if (item.ContentType == ClipContentType.Bitmap)
                        {
                            WriteBitmapToClipboard(item.BitmapContent);
                        }
                        else if (item.ContentType == ClipContentType.FileList)
                        {
                            WriteFileListToClipboard(item.FileListContent);
                        }
                        else
                        {
                            return false;
                        }

                        // Success
                        return true;
                    }
                    catch (Exception)
                    {
                        // Clipboard is likely locked by another application
                        if (attempt < MaxRetries - 1)
                        {
                            // Wait before retrying with exponential backoff
                            Thread.Sleep(RetryDelayMs * (attempt + 1));
                        }
                    }
                }

                // All retries failed
                return false;
            }
            finally
            {
                // Always resume monitoring
                ResumeMonitoring();
            }
        }

        /// <summary>
        /// Writes text content to the clipboard
        /// </summary>
        private void WriteTextToClipboard(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                Clipboard.Clear();
                return;
            }

            Clipboard.SetText(text, TextDataFormat.UnicodeText);
        }

        /// <summary>
        /// Writes bitmap content to the clipboard
        /// </summary>
        private void WriteBitmapToClipboard(byte[] bitmapData)
        {
            if (bitmapData == null || bitmapData.Length == 0)
            {
                Clipboard.Clear();
                return;
            }

            using (MemoryStream ms = new MemoryStream(bitmapData))
            {
                using (Image image = Image.FromStream(ms))
                {
                    Clipboard.SetImage(image);
                }
            }
        }

        /// <summary>
        /// Writes file list content to the clipboard
        /// </summary>
        private void WriteFileListToClipboard(string[] fileList)
        {
            if (fileList == null || fileList.Length == 0)
            {
                Clipboard.Clear();
                return;
            }

            System.Collections.Specialized.StringCollection files = new System.Collections.Specialized.StringCollection();
            files.AddRange(fileList);
            Clipboard.SetFileDropList(files);
        }

        /// <summary>
        /// Suspends clipboard monitoring temporarily
        /// </summary>
        private void SuspendMonitoring()
        {
            if (_monitor != null)
            {
                _monitor.SuspendCapture();
            }
        }

        /// <summary>
        /// Resumes clipboard monitoring
        /// </summary>
        private void ResumeMonitoring()
        {
            if (_monitor != null)
            {
                // Add a small delay to ensure clipboard operation completes
                Thread.Sleep(50);
                _monitor.ResumeCapture();
            }
        }
    }
}
