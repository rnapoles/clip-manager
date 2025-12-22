using System;
using System.Collections.Generic;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test for Task 19: Update search form functionality
/// Tests the new ClipHistory methods for removing and editing clips
/// </summary>
class TestTask19
{
    static void Main()
    {
        Console.WriteLine("Testing Task 19: Update search form functionality");
        Console.WriteLine("=================================================\n");

        bool allTestsPassed = true;

        // Test 1: Remove clip functionality
        Console.WriteLine("Test 1: Remove clip from history");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem item1 = new ClipItem
            {
                Id = Guid.NewGuid(),
                ContentType = ClipContentType.Text,
                TextContent = "First clip",
                Timestamp = DateTime.Now
            };
            
            ClipItem item2 = new ClipItem
            {
                Id = Guid.NewGuid(),
                ContentType = ClipContentType.Text,
                TextContent = "Second clip",
                Timestamp = DateTime.Now
            };
            
            history.AddClip(item1);
            history.AddClip(item2);
            
            int countBefore = history.Count;
            bool removed = history.RemoveClip(item1);
            int countAfter = history.Count;
            
            if (removed && countBefore == 2 && countAfter == 1)
            {
                Console.WriteLine("  PASS: Clip removed successfully");
            }
            else
            {
                Console.WriteLine("  FAIL: Clip removal failed");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 2: Update clip text functionality
        Console.WriteLine("\nTest 2: Update clip text content");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem item = new ClipItem
            {
                Id = Guid.NewGuid(),
                ContentType = ClipContentType.Text,
                TextContent = "Original text",
                Timestamp = DateTime.Now
            };
            
            history.AddClip(item);
            
            string newText = "Updated text";
            bool updated = history.UpdateClipText(item, newText);
            
            var clips = history.GetClips();
            string actualText = clips[0].TextContent;
            
            if (updated && actualText == newText)
            {
                Console.WriteLine("  PASS: Clip text updated successfully");
            }
            else
            {
                Console.WriteLine("  FAIL: Clip text update failed");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 3: Cannot update bitmap clip text
        Console.WriteLine("\nTest 3: Cannot update bitmap clip text");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem bitmapItem = new ClipItem
            {
                Id = Guid.NewGuid(),
                ContentType = ClipContentType.Bitmap,
                BitmapContent = new byte[] { 1, 2, 3 },
                Timestamp = DateTime.Now
            };
            
            history.AddClip(bitmapItem);
            
            bool updated = history.UpdateClipText(bitmapItem, "Should not work");
            
            if (!updated)
            {
                Console.WriteLine("  PASS: Bitmap clip text update correctly rejected");
            }
            else
            {
                Console.WriteLine("  FAIL: Bitmap clip text update should have been rejected");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 4: Remove non-existent clip
        Console.WriteLine("\nTest 4: Remove non-existent clip");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem item = new ClipItem
            {
                Id = Guid.NewGuid(),
                ContentType = ClipContentType.Text,
                TextContent = "Test clip",
                Timestamp = DateTime.Now
            };
            
            ClipItem nonExistentItem = new ClipItem
            {
                Id = Guid.NewGuid(),
                ContentType = ClipContentType.Text,
                TextContent = "Non-existent",
                Timestamp = DateTime.Now
            };
            
            history.AddClip(item);
            
            bool removed = history.RemoveClip(nonExistentItem);
            
            if (!removed && history.Count == 1)
            {
                Console.WriteLine("  PASS: Non-existent clip removal correctly returned false");
            }
            else
            {
                Console.WriteLine("  FAIL: Non-existent clip removal should return false");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 5: Clear history functionality
        Console.WriteLine("\nTest 5: Clear history");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            for (int i = 0; i < 5; i++)
            {
                ClipItem item = new ClipItem
                {
                    Id = Guid.NewGuid(),
                    ContentType = ClipContentType.Text,
                    TextContent = "Clip " + i,
                    Timestamp = DateTime.Now
                };
                history.AddClip(item);
            }
            
            int countBefore = history.Count;
            history.Clear();
            int countAfter = history.Count;
            
            if (countBefore == 5 && countAfter == 0)
            {
                Console.WriteLine("  PASS: History cleared successfully");
            }
            else
            {
                Console.WriteLine("  FAIL: History clear failed");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Summary
        Console.WriteLine("\n=================================================");
        if (allTestsPassed)
        {
            Console.WriteLine("All tests PASSED!");
            Environment.Exit(0);
        }
        else
        {
            Console.WriteLine("Some tests FAILED!");
            Environment.Exit(1);
        }
    }
}
