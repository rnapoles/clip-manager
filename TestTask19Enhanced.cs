using System;
using System.Collections.Generic;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test for enhanced Task 19: Move to Top/Bottom and position-based movement
/// </summary>
class TestTask19Enhanced
{
    static void Main()
    {
        Console.WriteLine("Testing Task 19 Enhanced: Position-based movement");
        Console.WriteLine("==================================================\n");

        bool allTestsPassed = true;

        // Test 1: Move to Top
        Console.WriteLine("Test 1: Move clip to top");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem item1 = CreateTextClip("First");
            ClipItem item2 = CreateTextClip("Second");
            ClipItem item3 = CreateTextClip("Third");
            
            history.AddClip(item1);
            history.AddClip(item2);
            history.AddClip(item3);
            
            // Move first item to top
            history.MoveToTop(item1);
            
            var clips = history.GetClips();
            
            if (clips[0].TextContent == "First" && 
                clips[1].TextContent == "Third" && 
                clips[2].TextContent == "Second")
            {
                Console.WriteLine("  PASS: Clip moved to top successfully");
            }
            else
            {
                Console.WriteLine("  FAIL: Clip not at top position");
                Console.WriteLine("    Order: " + clips[0].TextContent + ", " + 
                                clips[1].TextContent + ", " + clips[2].TextContent);
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 2: Move to Bottom
        Console.WriteLine("\nTest 2: Move clip to bottom");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem item1 = CreateTextClip("First");
            ClipItem item2 = CreateTextClip("Second");
            ClipItem item3 = CreateTextClip("Third");
            
            history.AddClip(item1);
            history.AddClip(item2);
            history.AddClip(item3);
            
            // Move third item (most recent) to bottom
            history.MoveToBottom(item3);
            
            var clips = history.GetClips();
            
            if (clips[0].TextContent == "Second" && 
                clips[1].TextContent == "First" && 
                clips[2].TextContent == "Third")
            {
                Console.WriteLine("  PASS: Clip moved to bottom successfully");
            }
            else
            {
                Console.WriteLine("  FAIL: Clip not at bottom position");
                Console.WriteLine("    Order: " + clips[0].TextContent + ", " + 
                                clips[1].TextContent + ", " + clips[2].TextContent);
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 3: Move Up One Position
        Console.WriteLine("\nTest 3: Move clip up by one position");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem item1 = CreateTextClip("First");
            ClipItem item2 = CreateTextClip("Second");
            ClipItem item3 = CreateTextClip("Third");
            
            history.AddClip(item1);
            history.AddClip(item2);
            history.AddClip(item3);
            
            // Move first item (oldest) up by one
            bool moved = history.MoveUpOne(item1);
            
            var clips = history.GetClips();
            
            if (moved && 
                clips[0].TextContent == "Third" && 
                clips[1].TextContent == "First" && 
                clips[2].TextContent == "Second")
            {
                Console.WriteLine("  PASS: Clip moved up one position successfully");
            }
            else
            {
                Console.WriteLine("  FAIL: Clip not moved up correctly");
                Console.WriteLine("    Moved: " + moved);
                Console.WriteLine("    Order: " + clips[0].TextContent + ", " + 
                                clips[1].TextContent + ", " + clips[2].TextContent);
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 4: Move Down One Position
        Console.WriteLine("\nTest 4: Move clip down by one position");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem item1 = CreateTextClip("First");
            ClipItem item2 = CreateTextClip("Second");
            ClipItem item3 = CreateTextClip("Third");
            
            history.AddClip(item1);
            history.AddClip(item2);
            history.AddClip(item3);
            
            // Move third item (most recent) down by one
            bool moved = history.MoveDownOne(item3);
            
            var clips = history.GetClips();
            
            if (moved && 
                clips[0].TextContent == "Second" && 
                clips[1].TextContent == "Third" && 
                clips[2].TextContent == "First")
            {
                Console.WriteLine("  PASS: Clip moved down one position successfully");
            }
            else
            {
                Console.WriteLine("  FAIL: Clip not moved down correctly");
                Console.WriteLine("    Moved: " + moved);
                Console.WriteLine("    Order: " + clips[0].TextContent + ", " + 
                                clips[1].TextContent + ", " + clips[2].TextContent);
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 5: Cannot move up when already at top
        Console.WriteLine("\nTest 5: Cannot move up when already at top");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem item1 = CreateTextClip("First");
            ClipItem item2 = CreateTextClip("Second");
            
            history.AddClip(item1);
            history.AddClip(item2);
            
            // Try to move most recent item up (already at top)
            bool moved = history.MoveUpOne(item2);
            
            if (!moved)
            {
                Console.WriteLine("  PASS: Correctly prevented moving up from top");
            }
            else
            {
                Console.WriteLine("  FAIL: Should not allow moving up from top");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 6: Cannot move down when already at bottom
        Console.WriteLine("\nTest 6: Cannot move down when already at bottom");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem item1 = CreateTextClip("First");
            ClipItem item2 = CreateTextClip("Second");
            
            history.AddClip(item1);
            history.AddClip(item2);
            
            // Try to move oldest item down (already at bottom)
            bool moved = history.MoveDownOne(item1);
            
            if (!moved)
            {
                Console.WriteLine("  PASS: Correctly prevented moving down from bottom");
            }
            else
            {
                Console.WriteLine("  FAIL: Should not allow moving down from bottom");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Test 7: Multiple position movements
        Console.WriteLine("\nTest 7: Multiple position movements");
        try
        {
            ClipHistory history = new ClipHistory(10);
            
            ClipItem item1 = CreateTextClip("A");
            ClipItem item2 = CreateTextClip("B");
            ClipItem item3 = CreateTextClip("C");
            ClipItem item4 = CreateTextClip("D");
            
            history.AddClip(item1);
            history.AddClip(item2);
            history.AddClip(item3);
            history.AddClip(item4);
            
            // Initial order: D, C, B, A (most recent to oldest)
            
            // Move A up twice
            // After first move: D, C, A, B
            // After second move: D, A, C, B
            history.MoveUpOne(item1);
            history.MoveUpOne(item1);
            
            var clips = history.GetClips();
            
            if (clips[0].TextContent == "D" && 
                clips[1].TextContent == "A" && 
                clips[2].TextContent == "C" && 
                clips[3].TextContent == "B")
            {
                Console.WriteLine("  PASS: Multiple movements work correctly");
            }
            else
            {
                Console.WriteLine("  FAIL: Multiple movements incorrect");
                Console.WriteLine("    Order: " + clips[0].TextContent + ", " + 
                                clips[1].TextContent + ", " + clips[2].TextContent + 
                                ", " + clips[3].TextContent);
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: Exception - " + ex.Message);
            allTestsPassed = false;
        }

        // Summary
        Console.WriteLine("\n==================================================");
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
