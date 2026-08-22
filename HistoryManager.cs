using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClipManager.Models;

namespace ClipManager
{
    /// <summary>
    /// Manages clipboard history persistence with support for session management,
    /// bitmap purging, and multi-user storage paths
    /// </summary>
    public class HistoryManager
    {
        private readonly ClipSetManager clipSetManager;
        private readonly Configuration config;
        private readonly IMessenger messenger;
        
        /// <summary>
        /// Initializes a new instance of HistoryManager
        /// </summary>
        /// <param name="clipSetManager">ClipSetManager for serialization</param>
        /// <param name="config">Configuration settings</param>
        public HistoryManager(ClipSetManager clipSetManager, Configuration config)
        {
            if (clipSetManager == null)
            {
                throw new ArgumentNullException("clipSetManager");
            }
            if (config == null)
            {
                throw new ArgumentNullException("config");
            }
            
            this.clipSetManager = clipSetManager;
            this.config = config;
            this.messenger = MessengerFactory.GetInstance();
        }
        
        /// <summary>
        /// Gets the history file path based on multi-user support setting
        /// </summary>
        /// <returns>Full path to history file</returns>
        public string GetHistoryFilePath()
        {
            if (config.MultiUserSupport)
            {
                // Store in shared application directory (./data) for multi-user scenarios
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "history.xml");
            }
            else
            {
                // Store in user's AppData folder for single-user scenarios
                string appDataFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "ClipManager"
                );
                return Path.Combine(appDataFolder, "history.xml");
            }

        }
        
        /// <summary>
        /// Loads clipboard history from disk if SaveHistoryAcrossSessions is enabled
        /// </summary>
        /// <param name="clipHistory">ClipHistory instance to populate</param>
        /// <returns>True if history was loaded successfully, false otherwise</returns>
        public bool LoadHistory(ClipHistory clipHistory)
        {
            if (clipHistory == null)
            {
                throw new ArgumentNullException("clipHistory");
            }
            
            // Only load history if SaveHistoryAcrossSessions is enabled
            if (!config.SaveHistoryAcrossSessions)
            {
                return false;
            }
            
            try
            {
                string historyPath = GetHistoryFilePath();
                
                if (!File.Exists(historyPath))
                {
                    return false;
                }
                
                ClipSet clipSet = clipSetManager.LoadClipSet(historyPath);
                
                if (clipSet == null)
                {
                    return false;
                }

                bool loaded = false;

                // Restore rolling history
                // Clips are saved in reverse chronological order (most recent first)
                // We need to add them in reverse order so they end up in the correct order
                if (clipSet.Clips != null && clipSet.Clips.Count > 0)
                {
                    for (int i = clipSet.Clips.Count - 1; i >= 0; i--)
                    {
                        clipHistory.AddClip(clipSet.Clips[i]);
                    }
                    loaded = true;
                }

                // Restore fixed clips
                if (clipSet.FixedClips != null && clipSet.FixedClips.Count > 0)
                {
                    foreach (ClipItem fixedClip in clipSet.FixedClips)
                    {
                        clipHistory.AddFixedClip(fixedClip);
                    }
                    loaded = true;
                }

                if (loaded)
                {
                    // Reset the auto-save counter since we just loaded
                    clipHistory.ResetAutoSaveCounter();
                    //messenger.Info(string.Format("Loaded {0} clips from history", clipSet.Clips.Count));
                }
                
                return loaded;
            }
            catch (Exception ex)
            {
                messenger.Error(string.Format("Failed to load history: {0}", ex.Message));
                return false;
            }
        }
        
        /// <summary>
        /// Saves clipboard history to disk based on configuration settings
        /// </summary>
        /// <param name="clipHistory">ClipHistory instance to save</param>
        /// <returns>True if history was saved successfully, false otherwise</returns>
        public bool SaveHistory(ClipHistory clipHistory)
        {
            if (clipHistory == null)
            {
                throw new ArgumentNullException("clipHistory");
            }
            
            // Only save history if SaveHistoryAcrossSessions is enabled
            if (!config.SaveHistoryAcrossSessions)
            {
                // Clear history file if it exists
                return ClearHistoryFile();
            }
            
            try
            {
                string historyPath = GetHistoryFilePath();
                //messenger.Info(string.Format("History: {0}", historyPath));

                // Ensure directory exists
                string directory = Path.GetDirectoryName(historyPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                
                var clips = clipHistory.GetClips();
                var fixedClips = clipHistory.GetFixedClips();
                
                // Apply bitmap purging if enabled
                if (config.PurgeBitmapsBetweenSessions)
                {
                    clips = PurgeBitmaps(clips);
                }
                
                bool success = clipSetManager.SaveClipSet(historyPath, clips, fixedClips);
                
                if (success)
                {
                    clipHistory.ResetAutoSaveCounter();
                    //messenger.Info(string.Format("Saved {0} clips to history", clips.Count));
                }
                else
                {
                    messenger.Warn("Failed to save history");
                }
                
                return success;
            }
            catch (Exception ex)
            {
                messenger.Error(string.Format("Error saving history: {0}", ex.Message));
                return false;
            }
        }
        
        /// <summary>
        /// Removes bitmap entries from the clip list, preserving text and file list entries
        /// </summary>
        /// <param name="clips">List of clips to filter</param>
        /// <returns>Filtered list containing only non-bitmap clips</returns>
        private List<ClipItem> PurgeBitmaps(List<ClipItem> clips)
        {
            if (clips == null)
            {
                return new List<ClipItem>();
            }
            
            return clips.Where(clip => clip.ContentType != ClipContentType.Bitmap).ToList();
        }
        
        /// <summary>
        /// Clears the history file (used when SaveHistoryAcrossSessions is disabled)
        /// </summary>
        /// <returns>True if file was cleared or didn't exist, false on error</returns>
        private bool ClearHistoryFile()
        {
            try
            {
                string historyPath = GetHistoryFilePath();
                
                if (File.Exists(historyPath))
                {
                    File.Delete(historyPath);
                    messenger.Info("Cleared history file");
                }
                
                return true;
            }
            catch (Exception ex)
            {
                messenger.Error(string.Format("Error clearing history file: {0}", ex.Message));
                return false;
            }
        }
        
        /// <summary>
        /// Migrates history data from one storage location to another
        /// (used when MultiUserSupport setting changes)
        /// </summary>
        /// <param name="fromMultiUser">Previous multi-user setting</param>
        /// <param name="toMultiUser">New multi-user setting</param>
        /// <returns>True if migration was successful or not needed, false on error</returns>
        public bool MigrateHistoryLocation(bool fromMultiUser, bool toMultiUser)
        {
            // No migration needed if setting didn't change
            if (fromMultiUser == toMultiUser)
            {
                return true;
            }
            
            try
            {
                // Determine source and destination paths
                string sourcePath;
                string destPath;
                
                if (fromMultiUser)
                {
                    // Moving from shared directory to user AppData
                    sourcePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "history.xml");
                    destPath = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                        "ClipManager",
                        "history.xml"
                    );
                }
                else
                {
                    // Moving from user AppData to shared directory
                    sourcePath = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                        "ClipManager",
                        "history.xml"
                    );
                    destPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "history.xml");
                }
                
                // Only migrate if source file exists
                if (!File.Exists(sourcePath))
                {
                    messenger.Info("No history file to migrate");
                    return true;
                }
                
                // Ensure destination directory exists
                string destDirectory = Path.GetDirectoryName(destPath);
                if (!string.IsNullOrEmpty(destDirectory) && !Directory.Exists(destDirectory))
                {
                    Directory.CreateDirectory(destDirectory);
                }
                
                // Copy the file to new location
                File.Copy(sourcePath, destPath, true);
                
                // Delete the old file
                File.Delete(sourcePath);
                
                messenger.Info(string.Format("Migrated history from {0} to {1}", sourcePath, destPath));
                return true;
            }
            catch (Exception ex)
            {
                messenger.Error(string.Format("Error migrating history: {0}", ex.Message));
                return false;
            }
        }
    }
}
