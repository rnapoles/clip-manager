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
        
        private static readonly string ConfigFilePath = Path.Combine(AppDataFolder, "config.xml");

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
                // If config file doesn't exist, return default configuration
                if (!File.Exists(ConfigFilePath))
                {
                    return new Configuration();
                }

                // Read and deserialize the configuration file
                XmlSerializer serializer = new XmlSerializer(typeof(Configuration));
                using (FileStream stream = new FileStream(ConfigFilePath, FileMode.Open, FileAccess.Read))
                {
                    Configuration config = (Configuration)serializer.Deserialize(stream);
                    if (config == null)
                    {
                        return new Configuration();
                    }
                    
                    // Migrate configuration to add any missing properties with defaults
                    //config = MigrateConfiguration(config);
                    return config;
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                errorMessage = "Access denied when loading configuration file.\n\n" +
                              "Please ensure you have read permissions to:\n" + ConfigFilePath +
                              "\n\nUsing default configuration.";
                Console.WriteLine("Error loading configuration: " + ex.Message);
                return new Configuration();
            }
            catch (IOException ex)
            {
                errorMessage = "File system error when loading configuration:\n\n" + ex.Message + 
                              "\n\nUsing default configuration.";
                Console.WriteLine("Error loading configuration: " + ex.Message);
                return new Configuration();
            }
            catch (InvalidOperationException ex)
            {
                errorMessage = "Configuration file is corrupted or invalid:\n\n" + ex.Message + 
                              "\n\nUsing default configuration.";
                Console.WriteLine("Error loading configuration: " + ex.Message);
                return new Configuration();
            }
            catch (Exception ex)
            {
                errorMessage = "Unexpected error when loading configuration:\n\n" + ex.Message +
                              "\n\nUsing default configuration.";
                Console.WriteLine("Error loading configuration: " + ex.Message);
                return new Configuration();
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
                    Console.WriteLine("Configuration validation failed:");
                    foreach (var error in validationErrors)
                    {
                        Console.WriteLine("  - " + error);
                    }
                    return false;
                }

                // Ensure the application data folder exists
                if (!Directory.Exists(AppDataFolder))
                {
                    Directory.CreateDirectory(AppDataFolder);
                }

                // Serialize and write the configuration file
                XmlSerializer serializer = new XmlSerializer(typeof(Configuration));
                using (FileStream stream = new FileStream(ConfigFilePath, FileMode.Create, FileAccess.Write))
                {
                    serializer.Serialize(stream, config);
                }

                // Apply startup setting to Windows registry
                ApplyStartupSetting(config.RunOnStartup);

                return true;
            }
            catch (UnauthorizedAccessException ex)
            {
                errorMessage = "Access denied when saving configuration file.\n\n" +
                              "Please ensure you have write permissions to:\n" + ConfigFilePath;
                Console.WriteLine("Error saving configuration: " + ex.Message);
                return false;
            }
            catch (IOException ex)
            {
                errorMessage = "File system error when saving configuration:\n\n" + ex.Message + 
                              "\n\nPlease check disk space and file permissions.";
                Console.WriteLine("Error saving configuration: " + ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Unexpected error when saving configuration:\n\n" + ex.Message;
                Console.WriteLine("Error saving configuration: " + ex.Message);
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
        /// Gets the path where configuration is stored
        /// </summary>
        /// <returns>Full path to configuration file</returns>
        public string GetConfigFilePath()
        {
            return ConfigFilePath;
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
                            Console.WriteLine("Startup enabled successfully");
                        }
                        else
                        {
                            Console.WriteLine("Failed to enable startup");
                        }
                    }
                }
                else
                {
                    bool success = startupManager.DisableStartup();
                    if (success)
                    {
                        Console.WriteLine("Startup disabled successfully");
                    }
                    else
                    {
                        Console.WriteLine("Failed to disable startup");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error applying startup setting: " + ex.Message);
            }
        }
    }
}
