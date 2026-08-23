using System;
using System.Drawing;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

namespace ClipManager.Tests
{
    /// <summary>
    /// Simple test program to verify ClipboardWriter functionality
    /// </summary>
    class TestClipboardWriter
    {
        [STAThread]
        static void Main()
        {
            Console.WriteLine("Testing ClipboardWriter...");
            
            // Create monitor and writer
            ClipboardMonitor monitor = new ClipboardMonitor();
            ClipboardWriter writer = new ClipboardWriter(monitor);
            
            // Test 1: Write text to clipboard
            Console.WriteLine("\nTest 1: Writing text to clipboard...");
            ClipItem textItem = new ClipItem
            {
                ContentType = ClipContentType.Text,
                TextContent = "Hello, ClipManager!"
            };
            
            bool success = writer.WriteToClipboard(textItem);
            Console.WriteLine("Write text result: " + (success ? "SUCCESS" : "FAILED"));
            
            if (success && Clipboard.ContainsText())
            {
                string clipText = Clipboard.GetText();
                Console.WriteLine("Clipboard contains: " + clipText);
                Console.WriteLine("Text match: " + (clipText == textItem.TextContent ? "PASS" : "FAIL"));
            }
            
            // Test 2: Write bitmap to clipboard
            Console.WriteLine("\nTest 2: Writing bitmap to clipboard...");
            using (Bitmap bmp = new Bitmap(100, 100))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.Red);
                }
                
                ClipItem bitmapItem = new ClipItem
                {
                    ContentType = ClipContentType.Bitmap,
                    BitmapContent = ImageToByteArray(bmp)
                };
                
                success = writer.WriteToClipboard(bitmapItem);
                Console.WriteLine("Write bitmap result: " + (success ? "SUCCESS" : "FAILED"));
                
                if (success && Clipboard.ContainsImage())
                {
                    Console.WriteLine("Clipboard contains image: PASS");
                }
            }
            
            // Test 3: Write empty text
            Console.WriteLine("\nTest 3: Writing empty text to clipboard...");
            ClipItem emptyItem = new ClipItem
            {
                ContentType = ClipContentType.Text,
                TextContent = ""
            };
            
            success = writer.WriteToClipboard(emptyItem);
            Console.WriteLine("Write empty text result: " + (success ? "SUCCESS" : "FAILED"));
            
            Console.WriteLine("\nAll tests completed!");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            
            monitor.Dispose();
        }
        
        private static byte[] ImageToByteArray(Image image)
        {
            using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }
    }
}
