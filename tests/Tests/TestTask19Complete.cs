using System;
using System.Collections.Generic;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Complete workflow test for Task 19 enhancements
/// </summary>
class TestTask19Complete
{
    static void Main()
    {
        Console.WriteLine("Testing Task 19: Complete workflow");
        Console.WriteLine("===================================\n");

        bool allTestsPassed = true;

        // Test complete workflow: Add, Move, Edit, Remove
        Console.WriteLine("Test: Complete workflow");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            // Add 5 clips
            ClipItem clip1 = CreateTextClip("Clip 1");
            ClipItem clip2 = CreateTextClip("Clip 2");
            ClipItem clip3 = CreateTextClip("Clip 3");
            ClipItem clip4 = CreateTextClip("Clip 4");
            ClipItem clip5 = CreateTextClip("Clip 5");
            
            history.AddClip(clip1);
            history.AddClip(clip2);
            history.AddClip(clip3);
            history.AddClip(clip4);
            history.AddClip(clip5);
            
            Console.WriteLine("  Step 1: Added 5 clips");
            var clips = history.GetClips();
            Console.WriteLine("    Order: " + GetOrder(clips));
            
            // Move clip 1 to top
            history.MoveToTop(clip1);
            clips = history.GetClips();
            Console.WriteLine("  Step 2: Moved Clip 1 to top");
            Console.WriteLine("    Order: " + GetOrder(clips));
            
            if (clips[0].TextContent != "Clip 1")
            {
                Console.WriteLine("  FAIL: Clip 1 should be at top");
                allTestsPassed = false;
            }
            
            // Move clip 5 down one position
            history.MoveDownOne(clip5);
            clips = history.GetClips();
            Console.WriteLine("  Step 3: Moved Clip 5 down one position");
            Console.WriteLine("    Order: " + GetOrder(clips));
            
            if (clips[2].TextContent != "Clip 5")
            {
                Console.WriteLine("  FAIL: Clip 5 should be at position 2");
                allTestsPassed = false;
            }
            
            // Move clip 2 up one position
            history.MoveUpOne(clip2);
            clips = history.GetClips();
            Console.WriteLine("  Step 4: Moved Clip 2 up one position");
            Console.WriteLine("    Order: " + GetOrder(clips));
            
            // Update clip 3 text
            history.UpdateClipText(clip3, "Clip 3 Updated");
            clips = history.GetClips();
            Console.WriteLine("  Step 5: Updated Clip 3 text");
            
            bool foundUpdated = false;
            foreach (var clip in clips)
            {
                if (clip.TextContent == "Clip 3 Updated")
                {
                    foundUpdated = true;
                    break;
                }
            }
            
            if (!foundUpdated)
            {
                Console.WriteLine("  FAIL: Clip 3 text not updated");
                allTestsPassed = false;
            }
            
            // Move clip 4 to bottom
            history.MoveToBottom(clip4);
            clips = history.GetClips();
            Console.WriteLine("  Step 6: Moved Clip 4 to bottom");
            Console.WriteLine("    Order: " + GetOrder(clips));
            
            if (clips[clips.Count - 1].TextContent != "Clip 4")
            {
                Console.WriteLine("  FAIL: Clip 4 should be at bottom");
                allTestsPassed = false;
            }
            
            // Remove clip 2
            history.RemoveClip(clip2);
            clips = history.GetClips();
            Console.WriteLine("  Step 7: Removed Clip 2");
            Console.WriteLine("    Order: " + GetOrder(clips));
            Console.WriteLine("    Count: " + clips.Count);
            
            if (clips.Count != 4)
            {
                Console.WriteLine("  FAIL: Should have 4 clips after removal");
                allTestsPassed = false;
            }
            
            // Clear all
            history.Clear();
            clips = history.GetClips();
            Console.WriteLine("  Step 8: Cleared all clips");
            Console.WriteLine("    Count: " + clips.Count);
            
            if (clips.Count != 0)
            {
                Console.WriteLine("  FAIL: Should have 0 clips after clear");
                allTestsPassed = false;
            }
            
            if (allTestsPassed)
            {
                Console.WriteLine("\n  PASS: Complete workflow successful");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            Console.WriteLine("  Stack: " + ex.StackTrace);
            allTestsPassed = false;
        }

        // Summary
        Console.WriteLine("\n===================================");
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

    static ClipItem CreateTextClip(string text)
    {
        return new ClipItem
        {
            Id = Guid.NewGuid(),
            ContentType = ClipContentType.Text,
            TextContent = text,
            Timestamp = DateTime.Now
        };
    }

    static string GetOrder(List<ClipItem> clips)
    {
        if (clips.Count == 0) return "(empty)";
        
        string result = clips[0].TextContent;
        for (int i = 1; i < clips.Count; i++)
        {
            result += ", " + clips[i].TextContent;
        }
        return result;
    }
}
