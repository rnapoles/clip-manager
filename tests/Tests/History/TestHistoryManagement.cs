using System;
using System.Collections.Generic;
using System.IO;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Tests for history management features including persistence, bitmap purging, and multi-user storage
/// </summary>
class TestHistoryManagement
{
    static void Main()
    {
        Console.WriteLine("=== Testing History Management Features ===\n");
        
        bool allTestsPassed = true;
        
        allTestsPassed &= TestHistoryPersistence();
        allTestsPassed &= TestBitmapPurging();
        allTestsPassed &= TestMultiUserStorage();
        allTestsPassed &= TestHistoryMigration();
        allTestsPassed &= TestSaveHistoryDisabled();
        
        Console.WriteLine("\n=== Test Summary ===");
        if (allTestsPassed)
        {
            Console.WriteLine("All tests PASSED!");
        }
        else
        {
            Console.WriteLine("Some tests FAILED!");
            Environment.Exit(1);
        }
    }
    
    static bool TestHistoryPersistence()
    {
        Console.WriteLine("Test 1: History Persistence with SaveHistoryAcrossSessions");
        
        try
        {
            // Create configuration with SaveHistoryAcrossSessions enabled
            Configuration config = new Configuration();
            config.SaveHistoryAcrossSessions = true;
            config.MultiUserSupport = false; // Use shared directory for testing
            
            ClipSetManager clipSetManager = new ClipSetManager();
            HistoryManager historyManager = new HistoryManager(clipSetManager, config);
            
            // Create history with some clips
            ClipHistory history = new ClipHistory(100);
            history.AddClip(new ClipItem { ContentType = ClipContentType.Text, TextContent = "Test 1" });
            history.AddClip(new ClipItem { ContentType = ClipContentType.Text, TextContent = "Test 2" });
            history.AddClip(new ClipItem { ContentType = ClipContentType.Bitmap, BitmapContent = new byte[] { 1, 2, 3 } });
            
            // Save history
            bool saveSuccess = historyManager.SaveHistory(history);
            if (!saveSuccess)
            {
                Console.WriteLine("  FAILED: Could not save history");
                return false;
            }
            
            // Create new history and load
            ClipHistory loadedHistory = new ClipHistory(100);
            bool loadSuccess = historyManager.LoadHistory(loadedHistory);
            
            if (!loadSuccess)
            {
                Console.WriteLine("  FAILED: Could not load history");
                return false;
            }
            
            if (loadedHistory.Count != 3)
            {
                Console.WriteLine("  FAILED: Expected 3 clips, got " + loadedHistory.Count);
                return false;
            }
            
            // Verify content
            var clips = loadedHistory.GetClips();
            if (clips[0].ContentType != ClipContentType.Bitmap)
            {
                Console.WriteLine("  FAILED: First clip should be bitmap");
                return false;
            }
            if (clips[1].TextContent != "Test 2")
            {
                Console.WriteLine("  FAILED: Second clip text mismatch");
                return false;
            }
            if (clips[2].TextContent != "Test 1")
            {
                Console.WriteLine("  FAILED: Third clip text mismatch");
                return false;
            }
            
            // Cleanup
            string historyPath = historyManager.GetHistoryFilePath();
            if (File.Exists(historyPath))
            {
                File.Delete(historyPath);
            }
            
            Console.WriteLine("  PASSED");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAILED: " + ex.Message);
            return false;
        }
    }
    
    static bool TestBitmapPurging()
    {
        Console.WriteLine("\nTest 2: Bitmap Purging with PurgeBitmapsBetweenSessions");
        
        try
        {
            // Create configuration with bitmap purging enabled
            Configuration config = new Configuration();
            config.SaveHistoryAcrossSessions = true;
            config.PurgeBitmapsBetweenSessions = true;
            config.MultiUserSupport = false;
            
            ClipSetManager clipSetManager = new ClipSetManager();
            HistoryManager historyManager = new HistoryManager(clipSetManager, config);
            
            // Create history with mixed content
            ClipHistory history = new ClipHistory(100);
            history.AddClip(new ClipItem { ContentType = ClipContentType.Text, TextContent = "Text 1" });
            history.AddClip(new ClipItem { ContentType = ClipContentType.Bitmap, BitmapContent = new byte[] { 1, 2, 3 } });
            history.AddClip(new ClipItem { ContentType = ClipContentType.Text, TextContent = "Text 2" });
            history.AddClip(new ClipItem { ContentType = ClipContentType.Bitmap, BitmapContent = new byte[] { 4, 5, 6 } });
            
            // Save history (should purge bitmaps)
            bool saveSuccess = historyManager.SaveHistory(history);
            if (!saveSuccess)
            {
                Console.WriteLine("  FAILED: Could not save history");
                return false;
            }
            
            // Load history
            ClipHistory loadedHistory = new ClipHistory(100);
            bool loadSuccess = historyManager.LoadHistory(loadedHistory);
            
            if (!loadSuccess)
            {
                Console.WriteLine("  FAILED: Could not load history");
                return false;
            }
            
            // Should only have text clips
            if (loadedHistory.Count != 2)
            {
                Console.WriteLine("  FAILED: Expected 2 clips (text only), got " + loadedHistory.Count);
                return false;
            }
            
            var clips = loadedHistory.GetClips();
            foreach (var clip in clips)
            {
                if (clip.ContentType != ClipContentType.Text)
                {
                    Console.WriteLine("  FAILED: Found non-text clip after purging");
                    return false;
                }
            }
            
            // Cleanup
            string historyPath = historyManager.GetHistoryFilePath();
            if (File.Exists(historyPath))
            {
                File.Delete(historyPath);
            }
            
            Console.WriteLine("  PASSED");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAILED: " + ex.Message);
            return false;
        }
    }
    
    static bool TestMultiUserStorage()
    {
        Console.WriteLine("\nTest 3: Multi-User Storage Paths");
        
        try
        {
            // Test shared storage path
            Configuration sharedConfig = new Configuration();
            sharedConfig.MultiUserSupport = false;
            
            ClipSetManager clipSetManager = new ClipSetManager();
            HistoryManager sharedManager = new HistoryManager(clipSetManager, sharedConfig);
            
            string sharedPath = sharedManager.GetHistoryFilePath();
            if (!sharedPath.Contains("data"))
            {
                Console.WriteLine("  FAILED: Shared path should contain 'data', got: " + sharedPath);
                return false;
            }
            
            // Test multi-user storage path
            Configuration multiUserConfig = new Configuration();
            multiUserConfig.MultiUserSupport = true;
            
            HistoryManager multiUserManager = new HistoryManager(clipSetManager, multiUserConfig);
            
            string multiUserPath = multiUserManager.GetHistoryFilePath();
            if (!multiUserPath.Contains("AppData") && !multiUserPath.Contains("ClipManager"))
            {
                Console.WriteLine("  FAILED: Multi-user path should contain AppData/ClipManager, got: " + multiUserPath);
                return false;
            }
            
            Console.WriteLine("  PASSED");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAILED: " + ex.Message);
            return false;
        }
    }
    
    static bool TestHistoryMigration()
    {
        Console.WriteLine("\nTest 4: History Migration Between Storage Locations");
        
        try
        {
            // Create history in shared location
            Configuration sharedConfig = new Configuration();
            sharedConfig.SaveHistoryAcrossSessions = true;
            sharedConfig.MultiUserSupport = false;
            
            ClipSetManager clipSetManager = new ClipSetManager();
            HistoryManager sharedManager = new HistoryManager(clipSetManager, sharedConfig);
            
            ClipHistory history = new ClipHistory(100);
            history.AddClip(new ClipItem { ContentType = ClipContentType.Text, TextContent = "Migration Test" });
            
            sharedManager.SaveHistory(history);
            
            // Migrate to multi-user location
            Configuration multiUserConfig = new Configuration();
            multiUserConfig.SaveHistoryAcrossSessions = true;
            multiUserConfig.MultiUserSupport = true;
            
            HistoryManager multiUserManager = new HistoryManager(clipSetManager, multiUserConfig);
            
            bool migrationSuccess = multiUserManager.MigrateHistoryLocation(false, true);
            if (!migrationSuccess)
            {
                Console.WriteLine("  FAILED: Migration failed");
                return false;
            }
            
            // Verify file exists in new location
            string multiUserPath = multiUserManager.GetHistoryFilePath();
            if (!File.Exists(multiUserPath))
            {
                Console.WriteLine("  FAILED: History file not found in new location");
                return false;
            }
            
            // Load and verify content
            ClipHistory loadedHistory = new ClipHistory(100);
            multiUserManager.LoadHistory(loadedHistory);
            
            if (loadedHistory.Count != 1)
            {
                Console.WriteLine("  FAILED: Expected 1 clip after migration, got " + loadedHistory.Count);
                return false;
            }
            
            // Cleanup
            string sharedPath = sharedManager.GetHistoryFilePath();
            if (File.Exists(sharedPath))
            {
                File.Delete(sharedPath);
            }
            if (File.Exists(multiUserPath))
            {
                File.Delete(multiUserPath);
            }
            
            Console.WriteLine("  PASSED");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAILED: " + ex.Message);
            return false;
        }
    }
    
    static bool TestSaveHistoryDisabled()
    {
        Console.WriteLine("\nTest 5: History Clearing When SaveHistoryAcrossSessions Disabled");
        
        try
        {
            // Create and save history with SaveHistoryAcrossSessions enabled
            Configuration enabledConfig = new Configuration();
            enabledConfig.SaveHistoryAcrossSessions = true;
            enabledConfig.MultiUserSupport = false;
            
            ClipSetManager clipSetManager = new ClipSetManager();
            HistoryManager enabledManager = new HistoryManager(clipSetManager, enabledConfig);
            
            ClipHistory history = new ClipHistory(100);
            history.AddClip(new ClipItem { ContentType = ClipContentType.Text, TextContent = "Test" });
            
            enabledManager.SaveHistory(history);
            
            string historyPath = enabledManager.GetHistoryFilePath();
            if (!File.Exists(historyPath))
            {
                Console.WriteLine("  FAILED: History file should exist");
                return false;
            }
            
            // Now disable SaveHistoryAcrossSessions and save again
            Configuration disabledConfig = new Configuration();
            disabledConfig.SaveHistoryAcrossSessions = false;
            disabledConfig.MultiUserSupport = false;
            
            HistoryManager disabledManager = new HistoryManager(clipSetManager, disabledConfig);
            disabledManager.SaveHistory(history);
            
            // File should be deleted
            if (File.Exists(historyPath))
            {
                Console.WriteLine("  FAILED: History file should be deleted when SaveHistoryAcrossSessions is disabled");
                return false;
            }
            
            // Try to load - should return false
            ClipHistory loadedHistory = new ClipHistory(100);
            bool loadSuccess = disabledManager.LoadHistory(loadedHistory);
            
            if (loadSuccess)
            {
                Console.WriteLine("  FAILED: Load should return false when SaveHistoryAcrossSessions is disabled");
                return false;
            }
            
            Console.WriteLine("  PASSED");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAILED: " + ex.Message);
            return false;
        }
    }
}
