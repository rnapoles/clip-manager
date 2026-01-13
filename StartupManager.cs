using System;
using Microsoft.Win32;

namespace ClipManager
{
    /// <summary>
    /// Manages Windows startup registry integration for automatic application launch
    /// </summary>
    public class StartupManager
    {
        private const string RegistryKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ApplicationName = "ClipManager";
        //private const string ApplicationDescription = "Clipboard Manager - Manages clipboard history and hotkeys";

        /// <summary>
        /// Enables the application to start automatically with Windows by creating a registry entry
        /// </summary>
        /// <param name="applicationPath">Full path to the application executable</param>
        /// <returns>True if the registry entry was created successfully, false otherwise</returns>
        public bool EnableStartup(string applicationPath)
        {
            try
            {
                // Validate the application path
                if (string.IsNullOrWhiteSpace(applicationPath))
                {
                    Console.WriteLine("Error: Application path cannot be null or empty");
                    return false;
                }

                // Open the registry key for writing
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, true))
                {
                    if (key == null)
                    {
                        Console.WriteLine("Error: Unable to open registry key for writing");
                        return false;
                    }

                    // Set the registry value with the application path
                    key.SetValue(ApplicationName, applicationPath);
                    
                    // Set the description for the startup entry (helps users identify it)
                    //key.SetValue(ApplicationName + "Description", ApplicationDescription);
                    
                    return true;
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Error: Access denied when creating startup registry entry: " + ex.Message);
                return false;
            }
            catch (System.Security.SecurityException ex)
            {
                Console.WriteLine("Error: Security exception when creating startup registry entry: " + ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: Failed to create startup registry entry: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Disables automatic startup by removing the registry entry
        /// </summary>
        /// <returns>True if the registry entry was removed successfully or didn't exist, false on error</returns>
        public bool DisableStartup()
        {
            try
            {
                // Open the registry key for writing
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, true))
                {
                    if (key == null)
                    {
                        Console.WriteLine("Error: Unable to open registry key for writing");
                        return false;
                    }

                    // Check if the value exists before trying to delete it
                    object value = key.GetValue(ApplicationName);
                    if (value != null)
                    {
                        key.DeleteValue(ApplicationName);
                    }
                    
                    // Also remove the description if it exists
                    object descValue = key.GetValue(ApplicationName + "Description");
                    if (descValue != null)
                    {
                        key.DeleteValue(ApplicationName + "Description");
                    }
                    
                    // Return true even if the value didn't exist (desired state achieved)
                    return true;
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Error: Access denied when removing startup registry entry: " + ex.Message);
                return false;
            }
            catch (System.Security.SecurityException ex)
            {
                Console.WriteLine("Error: Security exception when removing startup registry entry: " + ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: Failed to remove startup registry entry: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Checks if the application is configured to start automatically with Windows
        /// </summary>
        /// <returns>True if the startup registry entry exists, false otherwise</returns>
        public bool IsStartupEnabled()
        {
            try
            {
                // Open the registry key for reading
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, false))
                {
                    if (key == null)
                    {
                        // Registry key doesn't exist, so startup is not enabled
                        return false;
                    }

                    // Check if our application's value exists
                    object value = key.GetValue(ApplicationName);
                    return value != null;
                }
            }
            catch (System.Security.SecurityException ex)
            {
                Console.WriteLine("Error: Security exception when checking startup registry entry: " + ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: Failed to check startup registry entry: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Gets the full path to the current application executable
        /// </summary>
        /// <returns>Full path to the executable</returns>
        public string GetApplicationPath()
        {
            try
            {
                return System.Reflection.Assembly.GetExecutingAssembly().Location;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: Failed to get application path: " + ex.Message);
                return string.Empty;
            }
        }
    }
}
