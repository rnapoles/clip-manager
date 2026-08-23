using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using ClipManager.Models;

namespace ClipManager
{
    /// <summary>
    /// Manages saving and loading of clip sets for persistence across sessions
    /// </summary>
    public class ClipSetManager
    {
        private static readonly string DefaultClipSetFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ClipManager",
            "clipsets"
        );

        private readonly IMessenger messenger;

        public ClipSetManager()
        {
            messenger = MessengerFactory.GetInstance();
        }

        /// <summary>
        /// Gets the default path for storing clip sets
        /// </summary>
        /// <returns>Full path to the default clip sets directory</returns>
        public string GetDefaultClipSetPath()
        {
            return DefaultClipSetFolder;
        }

        /// <summary>
        /// Saves a collection of clip items to a file
        /// </summary>
        /// <param name="filePath">Full path where the clip set should be saved</param>
        /// <param name="clips">List of clip items to save</param>
        /// <returns>True if save was successful, false otherwise</returns>
        public bool SaveClipSet(string filePath, List<ClipItem> clips, List<ClipItem> fixedClips = null)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(filePath))
                {
                    throw new ArgumentException("File path cannot be null or empty", "filePath");
                }

                if (clips == null)
                {
                    throw new ArgumentNullException("clips", "Clips list cannot be null");
                }

                // Ensure the directory exists
                string directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Create clip set with name from filename
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                ClipSet clipSet = new ClipSet(fileName, clips, fixedClips);

                // Serialize and write the clip set file
                XmlSerializer serializer = new XmlSerializer(typeof(ClipSet));
                using (FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                {
                    serializer.Serialize(stream, clipSet);
                }

                return true;
            }
            catch (ArgumentException ex)
            {
                // User-friendly error message for invalid arguments
                messenger.Error("Invalid input", ex);
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                // User-friendly error message for permission issues
                messenger.Error("Access denied: Unable to save clip set. Please check file permissions.", ex);
                return false;
            }
            catch (IOException ex)
            {
                // User-friendly error message for I/O errors
                messenger.Error("File error: Unable to save clip set", ex);
                return false;
            }
            catch (Exception ex)
            {
                // Generic error handling
                messenger.Error("Error saving clip set", ex);
                return false;
            }
        }

        /// <summary>
        /// Loads a clip set from a file
        /// </summary>
        /// <param name="filePath">Full path to the clip set file</param>
        /// <returns>The loaded ClipSet, or null if load failed</returns>
        public ClipSet LoadClipSet(string filePath)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(filePath))
                {
                    throw new ArgumentException("File path cannot be null or empty", "filePath");
                }

                // Check if file exists
                if (!File.Exists(filePath))
                {
                    messenger.Warn("File not found: " + filePath);
                    return null;
                }

                // Read and deserialize the clip set file
                XmlSerializer serializer = new XmlSerializer(typeof(ClipSet));
                using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    ClipSet clipSet = (ClipSet)serializer.Deserialize(stream);

                    if (clipSet == null)
                    {
                        messenger.Warn("Invalid clip set file: File contains no data");
                        return null;
                    }

                    // Ensure collections are never null
                    if (clipSet.Clips == null)
                    {
                        clipSet.Clips = new List<ClipItem>();
                    }
                    if (clipSet.FixedClips == null)
                    {
                        clipSet.FixedClips = new List<ClipItem>();
                    }

                    return clipSet;
                }
            }
            catch (ArgumentException ex)
            {
                // User-friendly error message for invalid arguments
                messenger.Error("Invalid input", ex);
                return null;
            }
            catch (UnauthorizedAccessException ex)
            {
                // User-friendly error message for permission issues
                messenger.Error("Access denied: Unable to load clip set. Please check file permissions.", ex);
                return null;
            }
            catch (IOException ex)
            {
                // User-friendly error message for I/O errors
                messenger.Error("File error: Unable to load clip set", ex);
                return null;
            }
            catch (InvalidOperationException ex)
            {
                // User-friendly error message for corrupted/invalid XML
                messenger.Error("Invalid file format: The clip set file is corrupted or in an invalid format.", ex);
                return null;
            }
            catch (Exception ex)
            {
                // Generic error handling
                messenger.Error("Error loading clip set", ex);
                return null;
            }
        }
    }
}
