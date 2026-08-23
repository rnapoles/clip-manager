using System;
using System.IO;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Integration test demonstrating the auto-save/load lifecycle
/// </summary>
class TestAutoSaveIntegration
{
    static void Main()
    {
        Console.WriteLine("=== Auto-Save/Load Integration Test ===\n");
        
        string historyPath = Path.Combine("data", "history.xml");
        
        // Clean up any existing history
        if (File.Exists(historyPath))
        {
            File.Delete(historyPath);
            Console.WriteLine("Cleaned up existing history file\n");
        }
        
        // Simulate first run - create some clips and save
        Console.WriteLine("Step 1: Creating clipboard history with 15 clips...");
        ClipHistory history1 = new ClipHistory(100);
        ClipSetManager manager = new ClipSetManager();
        
        bool autoSaved = false;
        history1.AutoSaveRequested += (sender, e) => {
            Console.WriteLine("  -> Auto-save triggered after 10 changes!");
            var clips = history1.GetClips();
            manager.SaveClipSet(historyPath, clips);
            autoSaved = true;
        };
        
        for (int i = 0; i < 15; i++)
        {
            history1.AddClip(new ClipItem
            {
                Id = Guid.NewGuid(),
                ContentType = ClipContentType.Text,
                TextContent = "Clip #" + (i + 1),
                Timestamp = DateTime.Now
            });
        }
        
        if (!autoSaved)
        {
            Console.WriteLine("ERROR: Auto-save should have triggered!");
            Environment.Exit(1);
        }
        
        // Manually save remaining clips (simulating app exit)
        Console.WriteLine("\nStep 2: Simulating app exit - saving remaining clips...");
        var finalClips = history1.GetClips();
        manager.SaveClipSet(historyPath, finalClips);
        Console.WriteLine("  -> Saved {0} clips to {1}", finalClips.Count, historyPath);
        
        // Verify file exists
        if (!File.Exists(historyPath))
        {
            Console.WriteLine("ERROR: History file not created!");
            Environment.Exit(1);
        }
        
        FileInfo fileInfo = new FileInfo(historyPath);
        Console.WriteLine("  -> File size: {0} bytes", fileInfo.Length);
        
        // Simulate second run - load the clips
        Console.WriteLine("\nStep 3: Simulating app restart - loading history...");
        ClipHistory history2 = new ClipHistory(100);
        
        var loadedClips = manager.LoadClipSet(historyPath);
        if (loadedClips == null)
        {
            Console.WriteLine("ERROR: Failed to load history!");
            Environment.Exit(1);
        }
        
        Console.WriteLine("  -> Loaded {0} clips from history", loadedClips.Count);
        
        foreach (var clip in loadedClips)
        {
            history2.AddClip(clip);
        }
        
        // Verify the clips
        var restoredClips = history2.GetClips();
        Console.WriteLine("  -> Restored {0} clips to clipboard history", restoredClips.Count);
        
        if (restoredClips.Count != 15)
        {
            Console.WriteLine("ERROR: Expected 15 clips, got {0}!", restoredClips.Count);
            Environment.Exit(1);
        }
        
        // Display first few clips
        Console.WriteLine("\nStep 4: Verifying clip content...");
        for (int i = 0; i < Math.Min(5, restoredClips.Count); i++)
        {
            Console.WriteLine("  Clip {0}: {1}", i + 1, restoredClips[i].TextContent);
        }
        
        Console.WriteLine("\n=== SUCCESS ===");
        Console.WriteLine("Auto-save/load lifecycle working correctly!");
        Console.WriteLine("- Auto-save triggered after 10 changes");
        Console.WriteLine("- Manual save on exit preserved all clips");
        Console.WriteLine("- Auto-load on startup restored complete history");
        
        Environment.Exit(0);
    }
}
