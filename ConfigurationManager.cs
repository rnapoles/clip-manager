using System;
using System.IO;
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
        /// <returns>Configuration object</returns>
        public Configuration Load()
        {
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
                    return config ?? new Configuration();
                }
            }
            catch (Exception ex)
            {
                // Log error and return default configuration
                Console.WriteLine("Error loading configuration: " + ex.Message);
                return new Configuration();
            }
        }

        /// <summary>
        /// Saves configuration to disk
        /// </summary>
        /// <param name="config">Configuration object to save</param>
        /// <returns>True if save was successful, false otherwise</returns>
        public bool Save(Configuration config)
        {
            try
            {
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

                return true;
            }
            catch (Exception ex)
            {
                // Log error and return false
                Console.WriteLine("Error saving configuration: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Gets the path where configuration is stored
        /// </summary>
        /// <returns>Full path to configuration file</returns>
        public string GetConfigFilePath()
        {
            return ConfigFilePath;
        }
    }
}
