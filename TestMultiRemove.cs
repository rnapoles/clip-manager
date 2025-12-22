using System;
using System.Collections.Generic;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test for multi-item removal functionality
/// </summary>
class TestMultiRemove
{
    static void Main()
    {
        Console.WriteLine("Testing Multi-Item Removal");
        Console.WriteLine("==========================\n");

        bool allTestsPassed = true;

        // Test 1: Remove multiple clips at once
        Console.WriteLine("Test 1: Remove multiple clips");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem item1 = CreateTextClip("Clip 1");
            ClipItem item2 = CreateTextClip("Clip 2");
            ClipItem item3 = CreateTextClip("Clip 3");
            ClipItem item4 = CreateTextClip("Clip 4");
            ClipItem item5 = CreateTextClip("Clip 5");
            
            history.AddClip(item1);
            history.AddClip(item2);
            history.AddClip(item3);
            history.AddClip(item4);
            history.AddClip(item5);
            
            int countBefore = history.Count;
            
            // Remove items 2, 3, and 4
            List<ClipItem> toRemove = new List<ClipItem> { item2, item3, item4 };
            int removedCount = history.RemoveClips(toRemove);
            
            int countAfter = history.Count;
            
            if (removedCount == 3 && countBefore == 5 && countAfter == 2)
            {
                Console.WriteLine("  PASS: Removed 3 clips successfully");
                Console.WriteLine("    Before: " + countBefore + ", After: " + countAfter);
            }
            else
            {
                Console.WriteLine("  FAIL: Multi-remove failed");
                Console.WriteLine("    Expected to remove: 3");
                Console.WriteLine("    Actually removed: " + removedCount);
                Console.WriteLine("    Count before: " + countBefore + ", after: " + countAfter);
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 2: Verify remaining clips are correct
        Console.WriteLine("\nTest 2: Verify remaining clips after multi-remove");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem item1 = CreateTextClip("Keep 1");
            ClipItem item2 = CreateTextClip("Remove 1");
            ClipItem item3 = CreateTextClip("Keep 2");
            ClipItem item4 = CreateTextClip("Remove 2");
            
            history.AddClip(item1);
            history.AddClip(item2);
            history.AddClip(item3);
            history.AddClip(item4);
            
            // Remove items 2 and 4
            List<ClipItem> toRemove = new List<ClipItem> { item2, item4 };
            history.RemoveClips(toRemove);
            
            var remaining = history.GetClips();
            
            bool hasKeep1 = false;
            bool hasKeep2 = false;
            bool hasRemove1 = false;
            bool hasRemove2 = false;
            
            foreach (var clip in remaining)
            {
                if (clip.TextContent == "Keep 1") hasKeep1 = true;
                if (clip.TextContent == "Keep 2") hasKeep2 = true;
                if (clip.TextContent == "Remove 1") hasRemove1 = true;
                if (clip.TextContent == "Remove 2") hasRemove2 = true;
            }
            
            if (hasKeep1 && hasKeep2 && !hasRemove1 && !hasRemove2 && remaining.Count == 2)
            {
                Console.WriteLine("  PASS: Correct clips remain after removal");
            }
            else
            {
                Console.WriteLine("  FAIL: Incorrect clips remaining");
                Console.WriteLine("    Has Keep 1: " + hasKeep1);
                Console.WriteLine("    Has Keep 2: " + hasKeep2);
                Console.WriteLine("    Has Remove 1: " + hasRemove1);
                Console.WriteLine("    Has Remove 2: " + hasRemove2);
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 3: Remove empty list
        Console.WriteLine("\nTest 3: Remove empty list");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem item1 = CreateTextClip("Clip 1");
            history.AddClip(item1);
            
            List<ClipItem> emptyList = new List<ClipItem>();
            int removedCount = history.RemoveClips(emptyList);
            
            if (removedCount == 0 && history.Count == 1)
            {
                Console.WriteLine("  PASS: Empty list handled correctly");
            }
            else
            {
                Console.WriteLine("  FAIL: Empty list not handled correctly");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 4: Remove null list
        Console.WriteLine("\nTest 4: Remove null list");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem item1 = CreateTextClip("Clip 1");
            history.AddClip(item1);
            
            int removedCount = history.RemoveClips(null);
            
            if (removedCount == 0 && history.Count == 1)
            {
                Console.WriteLine("  PASS: Null list handled correctly");
            }
            else
            {
                Console.WriteLine("  FAIL: Null list not handled correctly");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 5: Remove all clips
        Console.WriteLine("\nTest 5: Remove all clips at once");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem item1 = CreateTextClip("Clip 1");
            ClipItem item2 = CreateTextClip("Clip 2");
            ClipItem item3 = CreateTextClip("Clip 3");
            
            history.AddClip(item1);
            history.AddClip(item2);
            history.AddClip(item3);
            
            List<ClipItem> allClips = new List<ClipItem> { item1, item2, item3 };
            int removedCount = history.RemoveClips(allClips);
            
            if (removedCount == 3 && history.Count == 0)
            {
                Console.WriteLine("  PASS: All clips removed successfully");
            }
            else
            {
                Console.WriteLine("  FAIL: Not all clips removed");
                Console.WriteLine("    Removed: " + removedCount + ", Remaining: " + history.Count);
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Summary
        Console.WriteLine("\n==========================");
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
}
