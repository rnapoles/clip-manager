using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Tests for auto-save and auto-load functionality
/// </summary>
class TestAutoSaveLoad
{
    private static readonly string TestHistoryPath = Path.Combine("data", "history.xml");
    
    static void Main()
    {
        Console.WriteLine("=== Testing Auto-Save and Auto-Load Functionality ===\n");
        
        int passed = 0;
        int failed = 0;
        
        // Clean up any existing history file
        CleanupTestFile();
        
        // Test 1: Auto-save every 10 changes
        if (TestAutoSaveEvery10Changes())
        {
            Console.WriteLine("[PASS] Auto-save every 10 changes");
            passed++;
        }
        else
        {
            Console.WriteLine("[FAIL] Auto-save every 10 changes");
            failed++;
        }
        
        // Test 2: Auto-load on startup
        if (TestAutoLoadOnStartup())
        {
            Console.WriteLine("[PASS] Auto-load on startup");
            passed++;
        }
        else
        {
            Console.WriteLine("[FAIL] Auto-load on startup");
            failed++;
        }
        
        // Test 3: Auto-save on exit (simulated)
        if (TestAutoSaveOnExit())
        {
            Console.WriteLine("[PASS] Auto-save on exit");
            passed++;
        }
        else
        {
            Console.WriteLine("[FAIL] Auto-save on exit");
            failed++;
        }
        
        // Test 4: Round-trip preservation
        if (TestRoundTripPreservation())
        {
            Console.WriteLine("[PASS] Round-trip preservation");
            passed++;
        }
        else
        {
            Console.WriteLine("[FAIL] Round-trip preservation");
            failed++;
        }
        
        // Clean up
        CleanupTestFile();
        
        Console.WriteLine("\n=== Test Results ===");
        Console.WriteLine("Passed: {0}", passed);
        Console.WriteLine("Failed: {0}", failed);
        
        Environment.Exit(failed > 0 ? 1 : 0);
    }
    
    static bool TestAutoSaveEvery10Changes()
    {
        try
        {
            ClipHistory history = new ClipHistory(100);
            ClipSetManager manager = new ClipSetManager();
            bool autoSaveTriggered = false;
            
            // Subscribe to auto-save event
            history.AutoSaveRequested += (sender, e) => {
                autoSaveTriggered = true;
                // Perform the save
                var clips = history.GetClips();
                manager.SaveClipSet(TestHistoryPath, clips);
            };
            
            // Add 9 clips - should not trigger auto-save
            for (int i = 0; i < 9; i++)
            {
                history.AddClip(new ClipItem
                {
                    Id = Guid.NewGuid(),
                    ContentType = ClipContentType.Text,
                    TextContent = "Test clip " + i,
                    Timestamp = DateTime.Now
                });
            }
            
            if (autoSaveTriggered)
            {
                Console.WriteLine("  ERROR: Auto-save triggered before 10 changes");
                return false;
            }
            
            // Add 10th clip - should trigger auto-save
            history.AddClip(new ClipItem
            {
                Id = Guid.NewGuid(),
                ContentType = ClipContentType.Text,
                TextContent = "Test clip 9",
                Timestamp = DateTime.Now
            });
            
            if (!autoSaveTriggered)
            {
                Console.WriteLine("  ERROR: Auto-save not triggered after 10 changes");
                return false;
            }
            
            // Verify file was created
            if (!File.Exists(TestHistoryPath))
            {
                Console.WriteLine("  ERROR: History file not created");
                return false;
            }
            
            // Verify file contains 10 clips
            var loadedClips = manager.LoadClipSet(TestHistoryPath);
            if (loadedClips == null || loadedClips.Count != 10)
            {
                int count = (loadedClips != null) ? loadedClips.Count : 0;
                Console.WriteLine("  ERROR: Expected 10 clips, got {0}", count);
                return false;
            }
            
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ERROR: {0}", ex.Message);
            return false;
        }
    }
    
    static bool TestAutoLoadOnStartup()
    {
        try
        {
            // First, create a history file with some clips
            ClipSetManager manager = new ClipSetManager();
            List<ClipItem> testClips = new List<ClipItem>();
            
            for (int i = 0; i < 5; i++)
            {
                testClips.Add(new ClipItem
                {
                    Id = Guid.NewGuid(),
                    ContentType = ClipContentType.Text,
                    TextContent = "Saved clip " + i,
                    Timestamp = DateTime.Now
                });
            }
            
            bool saved = manager.SaveClipSet(TestHistoryPath, testClips);
            if (!saved)
            {
                Console.WriteLine("  ERROR: Failed to save test clips");
                return false;
            }
            
            // Now simulate startup by creating a new history and loading
            ClipHistory history = new ClipHistory(100);
            
            // Load the clips (simulating what MainForm does)
            var loadedClips = manager.LoadClipSet(TestHistoryPath);
            if (loadedClips == null)
            {
                Console.WriteLine("  ERROR: Failed to load clips");
                return false;
            }
            
            foreach (var clip in loadedClips)
            {
                history.AddClip(clip);
            }
            
            // Verify the clips were loaded
            var historyClips = history.GetClips();
            if (historyClips.Count != 5)
            {
                Console.WriteLine("  ERROR: Expected 5 clips, got {0}", historyClips.Count);
                return false;
            }
            
            // Verify content matches
            for (int i = 0; i < 5; i++)
            {
                if (!historyClips[i].TextContent.StartsWith("Saved clip"))
                {
                    Console.WriteLine("  ERROR: Clip content mismatch");
                    return false;
                }
            }
            
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ERROR: {0}", ex.Message);
            return false;
        }
    }
    
    static bool TestAutoSaveOnExit()
    {
        try
        {
            ClipHistory history = new ClipHistory(100);
            ClipSetManager manager = new ClipSetManager();
            
            // Add some clips
            for (int i = 0; i < 7; i++)
            {
                history.AddClip(new ClipItem
                {
                    Id = Guid.NewGuid(),
                    ContentType = ClipContentType.Text,
                    TextContent = "Exit clip " + i,
                    Timestamp = DateTime.Now
                });
            }
            
            // Simulate exit by manually saving
            var clips = history.GetClips();
            bool saved = manager.SaveClipSet(TestHistoryPath, clips);
            
            if (!saved)
            {
                Console.WriteLine("  ERROR: Failed to save on exit");
                return false;
            }
            
            // Verify file exists and contains correct number of clips
            var loadedClips = manager.LoadClipSet(TestHistoryPath);
            if (loadedClips == null || loadedClips.Count != 7)
            {
                int count = (loadedClips != null) ? loadedClips.Count : 0;
                Console.WriteLine("  ERROR: Expected 7 clips after exit save, got {0}", count);
                return false;
            }
            
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ERROR: {0}", ex.Message);
            return false;
        }
    }
    
    static bool TestRoundTripPreservation()
    {
        try
        {
            ClipHistory history = new ClipHistory(100);
            ClipSetManager manager = new ClipSetManager();
            
            // Create clips with specific data
            Guid testId = Guid.NewGuid();
            DateTime testTime = DateTime.Now;
            string testContent = "Round trip test content with special chars: !@#$%^&*()";
            
            history.AddClip(new ClipItem
            {
                Id = testId,
                ContentType = ClipContentType.Text,
                TextContent = testContent,
                Timestamp = testTime
            });
            
            // Save
            var clips = history.GetClips();
            bool saved = manager.SaveClipSet(TestHistoryPath, clips);
            
            if (!saved)
            {
                Console.WriteLine("  ERROR: Failed to save");
                return false;
            }
            
            // Load
            var loadedClips = manager.LoadClipSet(TestHistoryPath);
            if (loadedClips == null || loadedClips.Count != 1)
            {
                Console.WriteLine("  ERROR: Failed to load or wrong count");
                return false;
            }
            
            // Verify data preservation
            ClipItem loadedClip = loadedClips[0];
            if (loadedClip.Id != testId)
            {
                Console.WriteLine("  ERROR: ID not preserved");
                return false;
            }
            
            if (loadedClip.TextContent != testContent)
            {
                Console.WriteLine("  ERROR: Content not preserved");
                return false;
            }
            
            if (loadedClip.ContentType != ClipContentType.Text)
            {
                Console.WriteLine("  ERROR: Content type not preserved");
                return false;
            }
            
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("  ERROR: {0}", ex.Message);
            return false;
        }
    }
    
    static void CleanupTestFile()
    {
        try
        {
            if (File.Exists(TestHistoryPath))
            {
                File.Delete(TestHistoryPath);
            }
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}
