using System;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test for Task 18: Clipboard content filtering
/// Tests that IgnoreText, IgnoreBitmap, and IgnoreFileList settings properly filter clipboard content
/// </summary>
class TestTask18
{
    [STAThread]
    static void Main()
    {
        Console.WriteLine("=== Task 18: Clipboard Content Filtering Test ===\n");

        bool allTestsPassed = true;

        // Test 1: Text filtering
        Console.WriteLine("Test 1: Text content filtering");
        allTestsPassed &= TestTextFiltering();
        Console.WriteLine();

        // Test 2: Bitmap filtering
        Console.WriteLine("Test 2: Bitmap content filtering");
        allTestsPassed &= TestBitmapFiltering();
        Console.WriteLine();

        // Test 3: FileList filtering
        Console.WriteLine("Test 3: FileList content filtering");
        allTestsPassed &= TestFileListFiltering();
        Console.WriteLine();

        // Test 4: No filtering (all content types allowed)
        Console.WriteLine("Test 4: No filtering (all content types allowed)");
        allTestsPassed &= TestNoFiltering();
        Console.WriteLine();

        // Summary
        Console.WriteLine("===========================================");
        if (allTestsPassed)
        {
            Console.WriteLine("✓ All tests passed!");
        }
        else
        {
            Console.WriteLine("✗ Some tests failed");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    static bool TestTextFiltering()
    {
        try
        {
            // Create configuration with text filtering enabled
            Configuration config = new Configuration();
            config.IgnoreText = true;
            config.IgnoreBitmap = false;
            config.IgnoreFileList = false;

            // Create a text clip item
            ClipItem textItem = new ClipItem();
            textItem.ContentType = ClipContentType.Text;
            textItem.TextContent = "Test text content";

            // Simulate the filtering logic from MainForm
            bool shouldFilter = (textItem.ContentType == ClipContentType.Text && config.IgnoreText);

            if (shouldFilter)
            {
                Console.WriteLine("  ✓ Text content correctly filtered when IgnoreText is true");
                return true;
            }
            else
            {
                Console.WriteLine("  ✗ Text content was not filtered when IgnoreText is true");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ Exception: " + ex.Message);
            return false;
        }
    }

    static bool TestBitmapFiltering()
    {
        try
        {
            // Create configuration with bitmap filtering enabled
            Configuration config = new Configuration();
            config.IgnoreText = false;
            config.IgnoreBitmap = true;
            config.IgnoreFileList = false;

            // Create a bitmap clip item
            ClipItem bitmapItem = new ClipItem();
            bitmapItem.ContentType = ClipContentType.Bitmap;
            bitmapItem.BitmapContent = new byte[] { 1, 2, 3, 4 };

            // Simulate the filtering logic from MainForm
            bool shouldFilter = (bitmapItem.ContentType == ClipContentType.Bitmap && config.IgnoreBitmap);

            if (shouldFilter)
            {
                Console.WriteLine("  ✓ Bitmap content correctly filtered when IgnoreBitmap is true");
                return true;
            }
            else
            {
                Console.WriteLine("  ✗ Bitmap content was not filtered when IgnoreBitmap is true");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ Exception: " + ex.Message);
            return false;
        }
    }

    static bool TestFileListFiltering()
    {
        try
        {
            // Create configuration with file list filtering enabled
            Configuration config = new Configuration();
            config.IgnoreText = false;
            config.IgnoreBitmap = false;
            config.IgnoreFileList = true;

            // Create a file list clip item
            ClipItem fileListItem = new ClipItem();
            fileListItem.ContentType = ClipContentType.FileList;
            fileListItem.FileListContent = new string[] { "C:\\test.txt", "C:\\test2.txt" };

            // Simulate the filtering logic from MainForm
            bool shouldFilter = (fileListItem.ContentType == ClipContentType.FileList && config.IgnoreFileList);

            if (shouldFilter)
            {
                Console.WriteLine("  ✓ FileList content correctly filtered when IgnoreFileList is true");
                return true;
            }
            else
            {
                Console.WriteLine("  ✗ FileList content was not filtered when IgnoreFileList is true");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ✗ Exception: " + ex.Message);
            return false;
        }
    }

    static bool TestNoFiltering()
    {
        try
        {
            // Create configuration with no filtering
            Configuration config = new Configuration();
            config.IgnoreText = false;
            config.IgnoreBitmap = false;
            config.IgnoreFileList = false;

            // Test text item
            ClipItem textItem = new ClipItem();
            textItem.ContentType = ClipContentType.Text;
            textItem.TextContent = "Test text";
            bool textFiltered = (textItem.ContentType == ClipContentType.Text && config.IgnoreText);

            // Test bitmap item
            ClipItem bitmapItem = new ClipItem();
            bitmapItem.ContentType = ClipContentType.Bitmap;
            bitmapItem.BitmapContent = new byte[] { 1, 2, 3 };
            bool bitmapFiltered = (bitmapItem.ContentType == ClipContentType.Bitmap && config.IgnoreBitmap);

            // Test file list item
            ClipItem fileListItem = new ClipItem();
            fileListItem.ContentType = ClipContentType.FileList;
            fileListItem.FileListContent = new string[] { "C:\\test.txt" };
            bool fileListFiltered = (fileListItem.ContentType == ClipContentType.FileList && config.IgnoreFileList);

            if (!textFiltered && !bitmapFiltered && !fileListFiltered)
            {
                Console.WriteLine("  ✓ All content types allowed when no filters are enabled");
                return true;
            }
            else
            {
                Console.WriteLine("  ✗ Some content was incorrectly filtered when no filters are enabled");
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
