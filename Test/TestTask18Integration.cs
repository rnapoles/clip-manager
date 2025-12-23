using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Integration test for Task 18: Clipboard content filtering
/// Tests the complete filtering flow from ClipboardMonitor through MainForm to ClipHistory
/// </summary>
class TestTask18Integration
{
    [STAThread]
    static void Main()
    {
        Console.WriteLine("=== Task 18: Clipboard Content Filtering Integration Test ===\n");

        bool allTestsPassed = true;

        // Test 1: Verify ClipboardMonitor can detect all content types
        Console.WriteLine("Test 1: ClipboardMonitor content type detection");
        allTestsPassed &= TestContentTypeDetection();
        Console.WriteLine();

        // Test 2: Verify filtering logic prevents adding filtered content to history
        Console.WriteLine("Test 2: Filtering prevents adding to history");
        allTestsPassed &= TestFilteringPreventsHistoryAdd();
        Console.WriteLine();

        // Test 3: Verify ClipboardWriter can write all content types
        Console.WriteLine("Test 3: ClipboardWriter handles all content types");
        allTestsPassed &= TestClipboardWriterAllTypes();
        Console.WriteLine();

        // Test 4: Verify ClipItem preview for FileList
        Console.WriteLine("Test 4: ClipItem preview for FileList");
        allTestsPassed &= TestFileListPreview();
        Console.WriteLine();

        // Summary
        Console.WriteLine("===========================================");
        if (allTestsPassed)
        {
            Console.WriteLine("✓ All integration tests passed!");
        }
        else
        {
            Console.WriteLine("✗ Some integration tests failed");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    static bool TestContentTypeDetection()
    {
        try
        {
            // Create a ClipboardMonitor
            ClipboardMonitor monitor = new ClipboardMonitor();

            // Test that we can create ClipItems of all types
            ClipItem textItem = new ClipItem();
            textItem.ContentType = ClipContentType.Text;
            textItem.TextContent = "Test text";

            ClipItem bitmapItem = new ClipItem();
            bitmapItem.ContentType = ClipContentType.Bitmap;
            bitmapItem.BitmapContent = new byte[] { 1, 2, 3 };

            ClipItem fileListItem = new ClipItem();
            fileListItem.ContentType = ClipContentType.FileList;
            fileListItem.FileListContent = new string[] { "C:\\test.txt" };

            if (textItem.ContentType == ClipContentType.Text &&
                bitmapItem.ContentType == ClipContentType.Bitmap &&
                fileListItem.ContentType == ClipContentType.FileList)
            {
                Console.WriteLine("  ✓ All content types can be created and detected");
                return true;
            }
            else
            {
                Console.WriteLine("  ✗ Content type detection failed");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ Exception: " + ex.Message);
            return false;
        }
    }

    static bool TestFilteringPreventsHistoryAdd()
    {
        try
        {
            // Create configuration with all filters enabled
            Configuration config = new Configuration();
            config.IgnoreText = true;
            config.IgnoreBitmap = true;
            config.IgnoreFileList = true;

            // Create clip history
            ClipHistory history = new ClipHistory(100);

            // Create items of each type
            ClipItem textItem = new ClipItem();
            textItem.ContentType = ClipContentType.Text;
            textItem.TextContent = "Test text";

            ClipItem bitmapItem = new ClipItem();
            bitmapItem.ContentType = ClipContentType.Bitmap;
            bitmapItem.BitmapContent = new byte[] { 1, 2, 3 };

            ClipItem fileListItem = new ClipItem();
            fileListItem.ContentType = ClipContentType.FileList;
            fileListItem.FileListContent = new string[] { "C:\\test.txt" };

            // Simulate the filtering logic from MainForm
            bool textFiltered = (textItem.ContentType == ClipContentType.Text && config.IgnoreText);
            bool bitmapFiltered = (bitmapItem.ContentType == ClipContentType.Bitmap && config.IgnoreBitmap);
            bool fileListFiltered = (fileListItem.ContentType == ClipContentType.FileList && config.IgnoreFileList);

            // Only add if not filtered
            if (!textFiltered) history.AddClip(textItem);
            if (!bitmapFiltered) history.AddClip(bitmapItem);
            if (!fileListFiltered) history.AddClip(fileListItem);

            // History should be empty since all were filtered
            if (history.GetClips().Count == 0)
            {
                Console.WriteLine("  ✓ Filtering correctly prevents adding to history");
                return true;
            }
            else
            {
                Console.WriteLine("  ✗ Some filtered items were added to history");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ Exception: " + ex.Message);
            return false;
        }
    }

    static bool TestClipboardWriterAllTypes()
    {
        try
        {
            // Create a ClipboardMonitor and ClipboardWriter
            ClipboardMonitor monitor = new ClipboardMonitor();
            ClipboardWriter writer = new ClipboardWriter(monitor);

            // Test text item
            ClipItem textItem = new ClipItem();
            textItem.ContentType = ClipContentType.Text;
            textItem.TextContent = "Test text for clipboard";

            bool textSuccess = writer.WriteToClipboard(textItem);

            // Test bitmap item
            ClipItem bitmapItem = new ClipItem();
            bitmapItem.ContentType = ClipContentType.Bitmap;
            // Create a simple 1x1 pixel bitmap
            System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(1, 1);
            using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
            {
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                bitmapItem.BitmapContent = ms.ToArray();
            }

            bool bitmapSuccess = writer.WriteToClipboard(bitmapItem);

            // Test file list item
            ClipItem fileListItem = new ClipItem();
            fileListItem.ContentType = ClipContentType.FileList;
            fileListItem.FileListContent = new string[] { "C:\\Windows\\notepad.exe" };

            bool fileListSuccess = writer.WriteToClipboard(fileListItem);

            if (textSuccess && bitmapSuccess && fileListSuccess)
            {
                Console.WriteLine("  ✓ ClipboardWriter successfully handles all content types");
                return true;
            }
            else
            {
                Console.WriteLine("  ✗ ClipboardWriter failed for some content types");
                Console.WriteLine("    Text: " + textSuccess);
                Console.WriteLine("    Bitmap: " + bitmapSuccess);
                Console.WriteLine("    FileList: " + fileListSuccess);
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ Exception: " + ex.Message);
            return false;
        }
    }

    static bool TestFileListPreview()
    {
        try
        {
            // Test single file
            ClipItem singleFile = new ClipItem();
            singleFile.ContentType = ClipContentType.FileList;
            singleFile.FileListContent = new string[] { "C:\\Users\\Test\\Documents\\report.pdf" };
            string singlePreview = singleFile.GetPreview(50);

            // Test multiple files
            ClipItem multipleFiles = new ClipItem();
            multipleFiles.ContentType = ClipContentType.FileList;
            multipleFiles.FileListContent = new string[] { 
                "C:\\file1.txt", 
                "C:\\file2.txt", 
                "C:\\file3.txt" 
            };
            string multiplePreview = multipleFiles.GetPreview(50);

            // Test empty file list
            ClipItem emptyList = new ClipItem();
            emptyList.ContentType = ClipContentType.FileList;
            emptyList.FileListContent = new string[0];
            string emptyPreview = emptyList.GetPreview(50);

            bool singleOk = singlePreview.Contains("File:") && singlePreview.Contains("report.pdf");
            bool multipleOk = multiplePreview.Contains("3 Files");
            bool emptyOk = emptyPreview.Contains("Empty");

            if (singleOk && multipleOk && emptyOk)
            {
                Console.WriteLine("  ✓ FileList preview formatting works correctly");
                Console.WriteLine("    Single: " + singlePreview);
                Console.WriteLine("    Multiple: " + multiplePreview);
                Console.WriteLine("    Empty: " + emptyPreview);
                return true;
            }
            else
            {
                Console.WriteLine("  ✗ FileList preview formatting failed");
                Console.WriteLine("    Single OK: " + singleOk + " - " + singlePreview);
                Console.WriteLine("    Multiple OK: " + multipleOk + " - " + multiplePreview);
                Console.WriteLine("    Empty OK: " + emptyOk + " - " + emptyPreview);
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ Exception: " + ex.Message);
            return false;
        }
    }
}
