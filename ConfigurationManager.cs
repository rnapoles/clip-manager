using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using ClipManager.Models;

namespace ClipManager
{
    /// <summary>
    /// Manages loading and saving of application configuration settings
    /// </summary>
    public class ConfigurationManager
    {
        private static readonly string AppDataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ClipManager"
        );
        
        private static readonly string SharedDataFolder = "data";
        
        private Configuration currentConfig;
        private readonly IMessenger messenger;

        public ConfigurationManager()
        {
            messenger = MessengerFactory.GetInstance();
        }

        /// <summary>
        /// Gets the configuration file path based on MultiUserSupport setting
        /// </summary>
        /// <param name="multiUserSupport">Whether multi-user support is enabled</param>
        /// <returns>Full path to configuration file</returns>
        private string GetConfigFilePath(bool multiUserSupport)
        {
            if (multiUserSupport)
            {
                // Store in shared application directory (./data) for multi-user scenarios
                return Path.Combine(SharedDataFolder, "config.xml");
            }
            else
            {
                // Store in user's AppData folder for single-user scenarios
                return Path.Combine(AppDataFolder, "config.xml");
            }
        }

        /// <summary>
        /// Loads configuration from disk, or returns default configuration if file doesn't exist
        /// </summary>
        /// <param name="errorMessage">Output parameter containing error message if load fails</param>
        /// <returns>Configuration object</returns>
        public Configuration Load(out string errorMessage)
        {
            errorMessage = null;
            
            try
            {
                // Try loading from both locations (for migration scenarios)
                // Priority: try data/ first (legacy/shared), then AppData (user-specific)
                Configuration config = TryLoadFromLocation(true) ?? TryLoadFromLocation(false);
                
                if (config == null)
                {
                    config = new Configuration();
                    currentConfig = config;
                    return config;
                }
                
                // Check if config file is in wrong location based on MultiUserSupport setting
                string expectedPath = GetConfigFilePath(config.MultiUserSupport);
                string dataPath = GetConfigFilePath(true);
                string appDataPath = GetConfigFilePath(false);
                
                // Determine which location the config was loaded from
                bool loadedFromData = File.Exists(dataPath);
                bool loadedFromAppData = File.Exists(appDataPath);
                
                // Migrate if config is in wrong location
                if (config.MultiUserSupport && loadedFromAppData && !loadedFromData)
                {
                    // MultiUserSupport is true but config is in AppData - migrate to data/
                    messenger.Info("Migrating config from AppData to data/ folder (MultiUserSupport=true)");
                    MigrateConfigLocation(false, true);
                }
                else if (!config.MultiUserSupport && loadedFromData && !loadedFromAppData)
                {
                    // MultiUserSupport is false but config is in data/ - migrate to AppData
                    messenger.Info("Migrating config from data/ to AppData folder (MultiUserSupport=false)");
                    MigrateConfigLocation(true, false);
                }
                
                currentConfig = config;
                return config;
            }
            catch (UnauthorizedAccessException ex)
            {
                errorMessage = "Access denied when loading configuration file.\n\n" +
                              "Please ensure you have read permissions.\n\nUsing default configuration.";
                messenger.Error("Error loading configuration", ex);
                currentConfig = new Configuration();
                return currentConfig;
            }
            catch (IOException ex)
            {
                errorMessage = "File system error when loading configuration:\n\n" + ex.Message + 
                              "\n\nUsing default configuration.";
                messenger.Error("Error loading configuration", ex);
                currentConfig = new Configuration();
                return currentConfig;
            }
            catch (InvalidOperationException ex)
            {
                errorMessage = "Configuration file is corrupted or invalid:\n\n" + ex.Message + 
                              "\n\nUsing default configuration.";
                messenger.Error("Error loading configuration", ex);
                currentConfig = new Configuration();
                return currentConfig;
            }
            catch (Exception ex)
            {
                errorMessage = "Unexpected error when loading configuration:\n\n" + ex.Message +
                              "\n\nUsing default configuration.";
                messenger.Error("Error loading configuration", ex);
                currentConfig = new Configuration();
                return currentConfig;
            }
        }
        
        /// <summary>
        /// Attempts to load configuration from a specific location
        /// </summary>
        /// <param name="multiUserSupport">Whether to load from multi-user location</param>
        /// <returns>Configuration object if found, null otherwise</returns>
        private Configuration TryLoadFromLocation(bool multiUserSupport)
        {
            try
            {
                string configPath = GetConfigFilePath(multiUserSupport);
                
                if (!File.Exists(configPath))
                {
                    return null;
                }

                XmlSerializer serializer = new XmlSerializer(typeof(Configuration));
                using (FileStream stream = new FileStream(configPath, FileMode.Open, FileAccess.Read))
                {
                    Configuration config = (Configuration)serializer.Deserialize(stream);
                    /*if (config != null)
                    {
                        messenger.Info(string.Format("Loaded configuration from: {0}", configPath));
                    }*/
                    return config;
                }
            }
            catch (Exception ex)
            {
                messenger.Warn(string.Format("Could not load from location (MultiUser={0}): {1}", multiUserSupport, ex.Message));
                return null;
            }
        }
        
        /// <summary>
        /// Loads configuration from disk, or returns default configuration if file doesn't exist (overload for backward compatibility)
        /// </summary>
        /// <returns>Configuration object</returns>
        public Configuration Load()
        {
            string errorMessage;
            return Load(out errorMessage);
        }

        /// <summary>
        /// Saves configuration to disk after validation
        /// </summary>
        /// <param name="config">Configuration object to save</param>
        /// <param name="errorMessage">Output parameter containing error message if save fails</param>
        /// <returns>True if save was successful, false otherwise</returns>
        public bool Save(Configuration config, out string errorMessage)
        {
            errorMessage = null;
            
            try
            {
                // Validate configuration before saving
                var validationErrors = ValidateConfiguration(config);
                if (validationErrors.Count > 0)
                {
                    errorMessage = "Configuration validation failed:\n\n" + string.Join("\n", validationErrors);
                    /*
                    messenger.Warn("Configuration validation failed:");
                    foreach (var error in validationErrors)
                    {
                        messenger.Warn("  - " + error);
                    }
                    */
                    return false;
                }

                // Check if MultiUserSupport setting changed and migrate if needed
                if (currentConfig != null && currentConfig.MultiUserSupport != config.MultiUserSupport)
                {
                    MigrateConfigLocation(currentConfig.MultiUserSupport, config.MultiUserSupport);
                }

                // Get the appropriate config file path
                string configPath = GetConfigFilePath(config.MultiUserSupport);
                
                // Ensure the directory exists
                string directory = Path.GetDirectoryName(configPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Serialize and write the configuration file
                XmlSerializer serializer = new XmlSerializer(typeof(Configuration));
                using (FileStream stream = new FileStream(configPath, FileMode.Create, FileAccess.Write))
                {
                    serializer.Serialize(stream, config);
                }

                //messenger.Info(string.Format("Saved configuration to: {0}", configPath));

                // Apply startup setting to Windows registry
                ApplyStartupSetting(config.RunOnStartup);

                // Update current config reference
                currentConfig = config;

                return true;
            }
            catch (UnauthorizedAccessException)
            {
                errorMessage = "Access denied when saving configuration file.\n\n" +
                              "Please ensure you have write permissions.";
                //messenger.Error("Error saving configuration", ex);
                return false;
            }
            catch (IOException ex)
            {
                errorMessage = "File system error when saving configuration:\n\n" + ex.Message + 
                              "\n\nPlease check disk space and file permissions.";
                //messenger.Error("Error saving configuration", ex);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Unexpected error when saving configuration:\n\n" + ex.Message;
                //messenger.Error("Error saving configuration", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Saves configuration to disk after validation (overload for backward compatibility)
        /// </summary>
        /// <param name="config">Configuration object to save</param>
        /// <returns>True if save was successful, false otherwise</returns>
        public bool Save(Configuration config)
        {
            string errorMessage;
            return Save(config, out errorMessage);
        }

        /// <summary>
        /// Validates configuration values against acceptable ranges and rules
        /// </summary>
        /// <param name="config">Configuration to validate</param>
        /// <returns>List of validation error messages (empty if valid)</returns>
        public List<string> ValidateConfiguration(Configuration config)
        {
            var errors = new List<string>();

            // Validate MaxClipCount range (4-1024)
            if (config.MaxClipCount < 4 || config.MaxClipCount > 1024)
            {
                errors.Add("Maximum clipboard count must be between 4 and 1024");
            }

            // Validate MenuWidthChars range (5-200)
            if (config.MenuWidthChars < 5 || config.MenuWidthChars > 200)
            {
                errors.Add("Menu width must be between 5 and 200 characters");
            }

            // Validate GraphicalItemWidth range (32-1024)
            if (config.GraphicalItemWidth < 32 || config.GraphicalItemWidth > 1024)
            {
                errors.Add("Graphical item width must be between 32 and 1024 pixels");
            }

            // Validate GraphicalItemHeight range (16-128)
            if (config.GraphicalItemHeight < 16 || config.GraphicalItemHeight > 128)
            {
                errors.Add("Graphical item height must be between 16 and 128 pixels");
            }

            // Check if all content type filters are enabled (warning condition)
            if (config.IgnoreText && config.IgnoreBitmap && config.IgnoreFileList)
            {
                errors.Add("Warning: All content type filters are enabled - no clipboard content will be captured");
            }

            // Check for conflicting hotkeys
            var hotkeyConflicts = DetectHotkeyConflicts(config);
            if (hotkeyConflicts.Count > 0)
            {
                errors.Add("Warning: Conflicting hotkeys detected:");
                foreach (var conflict in hotkeyConflicts)
                {
                    errors.Add("  - " + conflict);
                }
            }

            return errors;
        }

        /// <summary>
        /// Migrates configuration to add default values for any missing properties
        /// </summary>
        /// <param name="config">Configuration to migrate</param>
        /// <returns>Migrated configuration with all properties set</returns>
        public Configuration MigrateConfiguration(Configuration config)
        {
            // Create a default configuration to get default values
            var defaults = new Configuration();

            // Migrate new properties if they are not set (have default/null values)
            // For value types, we check if they're at their type default
            // For reference types, we check for null

            // History and session settings
            if (config.SaveHistoryAcrossSessions == default(bool) && config.SaveHistoryAcrossSessions != defaults.SaveHistoryAcrossSessions)
            {
                config.SaveHistoryAcrossSessions = defaults.SaveHistoryAcrossSessions;
            }
            
            if (config.PurgeBitmapsBetweenSessions == default(bool) && config.PurgeBitmapsBetweenSessions != defaults.PurgeBitmapsBetweenSessions)
            {
                config.PurgeBitmapsBetweenSessions = defaults.PurgeBitmapsBetweenSessions;
            }
            
            if (config.MultiUserSupport == default(bool) && config.MultiUserSupport != defaults.MultiUserSupport)
            {
                config.MultiUserSupport = defaults.MultiUserSupport;
            }
            
            if (config.ShowTrayIcon == default(bool) && config.ShowTrayIcon != defaults.ShowTrayIcon)
            {
                config.ShowTrayIcon = defaults.ShowTrayIcon;
            }
            
            if (config.RunOnStartup == default(bool) && config.RunOnStartup != defaults.RunOnStartup)
            {
                config.RunOnStartup = defaults.RunOnStartup;
            }

            // Hotkey settings - check for null
            if (config.PrimaryPasteHotkey == null)
            {
                config.PrimaryPasteHotkey = defaults.PrimaryPasteHotkey;
            }
            
            if (config.SecondaryPasteHotkey == null)
            {
                config.SecondaryPasteHotkey = defaults.SecondaryPasteHotkey;
            }
            
            if (config.NavigateHotkey == null)
            {
                config.NavigateHotkey = defaults.NavigateHotkey;
            }
            
            if (config.GoogleSearchHotkey == null)
            {
                config.GoogleSearchHotkey = defaults.GoogleSearchHotkey;
            }

            // Google search settings
            if (config.GoogleSearchAutoQuotes == default(bool) && config.GoogleSearchAutoQuotes != defaults.GoogleSearchAutoQuotes)
            {
                config.GoogleSearchAutoQuotes = defaults.GoogleSearchAutoQuotes;
            }
            
            if (config.GoogleSearchAutoNavigate == default(bool) && config.GoogleSearchAutoNavigate != defaults.GoogleSearchAutoNavigate)
            {
                config.GoogleSearchAutoNavigate = defaults.GoogleSearchAutoNavigate;
            }

            // Popup menu settings - check if values are at type defaults (0 for int, false for bool)
            if (config.MenuWidthChars == 0)
            {
                config.MenuWidthChars = defaults.MenuWidthChars;
            }
            
            if (config.UseGraphicalMenuItems == default(bool) && config.UseGraphicalMenuItems != defaults.UseGraphicalMenuItems)
            {
                config.UseGraphicalMenuItems = defaults.UseGraphicalMenuItems;
            }
            
            if (config.GraphicalItemWidth == 0)
            {
                config.GraphicalItemWidth = defaults.GraphicalItemWidth;
            }
            
            if (config.GraphicalItemHeight == 0)
            {
                config.GraphicalItemHeight = defaults.GraphicalItemHeight;
            }
            
            if (config.AddSearchItemWithHotkey == default(bool) && config.AddSearchItemWithHotkey != defaults.AddSearchItemWithHotkey)
            {
                config.AddSearchItemWithHotkey = defaults.AddSearchItemWithHotkey;
            }
            
            if (config.UseCaretPosition == default(bool) && config.UseCaretPosition != defaults.UseCaretPosition)
            {
                config.UseCaretPosition = defaults.UseCaretPosition;
            }

            return config;
        }

        /// <summary>
        /// Detects conflicting hotkeys in the configuration
        /// </summary>
        /// <param name="config">Configuration to check</param>
        /// <returns>List of conflict descriptions</returns>
        private List<string> DetectHotkeyConflicts(Configuration config)
        {
            var conflicts = new List<string>();
            var hotkeys = new Dictionary<string, List<string>>();

            // Helper function to add hotkey to dictionary
            Action<HotkeyConfig, string> addHotkey = (hotkey, name) =>
            {
                if (hotkey != null)
                {
                    string key = hotkey.Key.ToString() + "|" + hotkey.Modifiers.ToString();
                    if (!hotkeys.ContainsKey(key))
                    {
                        hotkeys[key] = new List<string>();
                    }
                    hotkeys[key].Add(name);
                }
            };

            // Collect all hotkeys
            addHotkey(config.ShowClipsHotkey, "Show Clips");
            addHotkey(config.SearchHotkey, "Search History");
            addHotkey(config.OnlineSearchHotkey, "Online Search");
            addHotkey(config.PrimaryPasteHotkey, "Primary Paste");
            addHotkey(config.SecondaryPasteHotkey, "Secondary Paste");
            addHotkey(config.NavigateHotkey, "Navigate");
            addHotkey(config.GoogleSearchHotkey, "Google Search");

            // Find conflicts (same key combination used by multiple hotkeys)
            foreach (var kvp in hotkeys)
            {
                if (kvp.Value.Count > 1)
                {
                    conflicts.Add(string.Join(" and ", kvp.Value) + " use the same hotkey");
                }
            }

            return conflicts;
        }

        /// <summary>
        /// Gets the path where configuration is stored (uses current config's MultiUserSupport setting)
        /// </summary>
        /// <returns>Full path to configuration file</returns>
        public string GetConfigFilePath()
        {
            bool multiUserSupport = currentConfig != null ? currentConfig.MultiUserSupport : false;
            return GetConfigFilePath(multiUserSupport);
        }
        
        /// <summary>
        /// Migrates configuration file from one storage location to another
        /// (used when MultiUserSupport setting changes)
        /// </summary>
        /// <param name="fromMultiUser">Previous multi-user setting</param>
        /// <param name="toMultiUser">New multi-user setting</param>
        /// <returns>True if migration was successful or not needed, false on error</returns>
        private bool MigrateConfigLocation(bool fromMultiUser, bool toMultiUser)
        {
            // No migration needed if setting didn't change
            if (fromMultiUser == toMultiUser)
            {
                return true;
            }
            
            try
            {
                string sourcePath = GetConfigFilePath(fromMultiUser);
                string destPath = GetConfigFilePath(toMultiUser);
                
                // Only migrate if source file exists
                if (!File.Exists(sourcePath))
                {
                    messenger.Info("No config file to migrate");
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
                
                messenger.Info(string.Format("Migrated config from {0} to {1}", sourcePath, destPath));
                return true;
            }
            catch (Exception ex)
            {
                messenger.Error(string.Format("Error migrating config: {0}", ex.Message));
                return false;
            }
        }

        /// <summary>
        /// Applies the startup setting to Windows registry
        /// </summary>
        /// <param name="enableStartup">True to enable startup, false to disable</param>
        private void ApplyStartupSetting(bool enableStartup)
        {
            try
            {
                var startupManager = new StartupManager();
                
                if (enableStartup)
                {
                    string appPath = startupManager.GetApplicationPath();
                    if (!string.IsNullOrEmpty(appPath))
                    {
                        bool success = startupManager.EnableStartup(appPath);
                        if (success)
                        {
                            messenger.Info("Startup enabled successfully");
                        }
                        else
                        {
                            messenger.Warn("Failed to enable startup");
                        }
                    }
                }
                else
                {
                    bool success = startupManager.DisableStartup();
                    if (success)
                    {
                        messenger.Info("Startup disabled successfully");
                    }
                    else
                    {
                        messenger.Warn("Failed to disable startup");
                    }
                }
            }
            catch (Exception ex)
            {
                messenger.Error("Error applying startup setting", ex);
            }
        }
    }
}
