using System;
using System.Configuration;
using System.Windows.Forms;
using System.Configuration;

namespace HostelManagementSystem
{
    /// <summary>
    /// Helper class for reading configuration values from App.config
    /// </summary>
    public static class ConfigurationHelper
    {
        #region Connection String Methods

        /// <summary>
        /// Gets a connection string by name from App.config
        /// </summary>
        /// <param name="name">The name of the connection string (default: "HostelDBConnection")</param>
        /// <returns>The connection string value</returns>
        public static string GetConnectionString(string name = "HostelDBConnection")
        {
            try
            {
                // Check if ConfigurationManager is available
                if (ConfigurationManager.ConnectionStrings == null)
                {
                    throw new Exception("ConfigurationManager is not available. Please add reference to System.Configuration.");
                }

                // Check if the requested connection string exists
                if (ConfigurationManager.ConnectionStrings[name] == null)
                {
                    throw new Exception($"Connection string '{name}' not found in configuration file. " +
                                       $"Available connection strings: {GetAvailableConnectionStringNames()}");
                }

                string connectionString = ConfigurationManager.ConnectionStrings[name].ConnectionString;

                // Validate that connection string is not empty
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new Exception($"Connection string '{name}' is empty.");
                }

                return connectionString;
            }
            catch (Exception ex)
            {
                // Show error message to user
                ShowErrorMessage($"Error reading connection string '{name}': {ex.Message}");

                // Return null to indicate failure
                return null;
            }
        }

        /// <summary>
        /// Gets a validated connection string (throws exception if invalid)
        /// </summary>
        public static string GetValidatedConnectionString(string name = "HostelDBConnection")
        {
            string connectionString = GetConnectionString(name);

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new Exception($"Database connection string '{name}' is not configured properly.");
            }

            return connectionString;
        }

        #endregion

        #region App Settings Methods

        /// <summary>
        /// Gets an application setting by key from App.config
        /// </summary>
        /// <param name="key">The key of the application setting</param>
        /// <returns>The application setting value</returns>
        public static string GetAppSetting(string key)
        {
            try
            {
                // Check if ConfigurationManager is available
                if (ConfigurationManager.AppSettings == null)
                {
                    throw new Exception("ConfigurationManager is not available. Please add reference to System.Configuration.");
                }

                // Check if the requested app setting exists
                if (ConfigurationManager.AppSettings[key] == null)
                {
                    throw new Exception($"Application setting '{key}' not found in configuration file. " +
                                       $"Available settings: {GetAvailableAppSettingKeys()}");
                }

                string value = ConfigurationManager.AppSettings[key];

                // Return the value (can be empty string)
                return value;
            }
            catch (Exception ex)
            {
                // Show error message to user
                ShowErrorMessage($"Error reading application setting '{key}': {ex.Message}");

                // Return empty string to indicate failure
                return string.Empty;
            }
        }

        /// <summary>
        /// Gets an integer application setting with default value
        /// </summary>
        public static int GetIntAppSetting(string key, int defaultValue = 0)
        {
            try
            {
                string value = GetAppSetting(key);
                if (int.TryParse(value, out int result))
                {
                    return result;
                }
                return defaultValue;
            }
            catch
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// Gets a boolean application setting with default value
        /// </summary>
        public static bool GetBoolAppSetting(string key, bool defaultValue = false)
        {
            try
            {
                string value = GetAppSetting(key);
                if (bool.TryParse(value, out bool result))
                {
                    return result;
                }
                return defaultValue;
            }
            catch
            {
                return defaultValue;
            }
        }

        #endregion

        #region Specific Helper Methods

        /// <summary>
        /// Gets the maximum login attempts from configuration
        /// </summary>
        public static int GetMaxLoginAttempts()
        {
            return GetIntAppSetting("MaxLoginAttempts", 3);
        }

        /// <summary>
        /// Gets the session timeout from configuration
        /// </summary>
        public static int GetSessionTimeout()
        {
            return GetIntAppSetting("SessionTimeout", 30);
        }

        /// <summary>
        /// Gets the application name from configuration
        /// </summary>
        public static string GetApplicationName()
        {
            return GetAppSetting("ApplicationName") ?? "Hostel Management System";
        }

        /// <summary>
        /// Gets the application version from configuration
        /// </summary>
        public static string GetVersion()
        {
            return GetAppSetting("Version") ?? "1.0.0";
        }

        /// <summary>
        /// Checks if the configuration is valid
        /// </summary>
        public static bool IsConfigurationValid()
        {
            try
            {
                string connectionString = GetValidatedConnectionString();
                return !string.IsNullOrEmpty(connectionString);
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Debugging and Diagnostic Methods

        /// <summary>
        /// Displays all connection strings in the output window (for debugging)
        /// </summary>
        public static void DisplayAllConnectionStrings()
        {
            try
            {
                Console.WriteLine("=== Available Connection Strings ===");

                if (ConfigurationManager.ConnectionStrings == null || ConfigurationManager.ConnectionStrings.Count == 0)
                {
                    Console.WriteLine("No connection strings found.");
                    return;
                }

                for (int i = 0; i < ConfigurationManager.ConnectionStrings.Count; i++)
                {
                    var conn = ConfigurationManager.ConnectionStrings[i];
                    Console.WriteLine($"[{i}] Name: {conn.Name}");
                    Console.WriteLine($"    Provider: {conn.ProviderName}");
                    Console.WriteLine($"    Connection String: {conn.ConnectionString}");
                    Console.WriteLine("---");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error displaying connection strings: {ex.Message}");
            }
        }

        /// <summary>
        /// Displays all application settings in the output window (for debugging)
        /// </summary>
        public static void DisplayAllAppSettings()
        {
            try
            {
                Console.WriteLine("=== Available Application Settings ===");

                if (ConfigurationManager.AppSettings == null || ConfigurationManager.AppSettings.Count == 0)
                {
                    Console.WriteLine("No application settings found.");
                    return;
                }

                foreach (string key in ConfigurationManager.AppSettings.AllKeys)
                {
                    string value = ConfigurationManager.AppSettings[key];
                    Console.WriteLine($"{key} = {value}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error displaying application settings: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets comma-separated list of available connection string names
        /// </summary>
        private static string GetAvailableConnectionStringNames()
        {
            try
            {
                if (ConfigurationManager.ConnectionStrings == null || ConfigurationManager.ConnectionStrings.Count == 0)
                    return "None";

                var names = new System.Text.StringBuilder();
                for (int i = 0; i < ConfigurationManager.ConnectionStrings.Count; i++)
                {
                    if (i > 0) names.Append(", ");
                    names.Append(ConfigurationManager.ConnectionStrings[i].Name);
                }
                return names.ToString();
            }
            catch
            {
                return "Unable to retrieve";
            }
        }

        /// <summary>
        /// Gets comma-separated list of available application setting keys
        /// </summary>
        private static string GetAvailableAppSettingKeys()
        {
            try
            {
                if (ConfigurationManager.AppSettings == null || ConfigurationManager.AppSettings.Count == 0)
                    return "None";

                return string.Join(", ", ConfigurationManager.AppSettings.AllKeys);
            }
            catch
            {
                return "Unable to retrieve";
            }
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Shows error message to user
        /// </summary>
        private static void ShowErrorMessage(string message)
        {
            // You can customize how errors are displayed
            MessageBox.Show(message, "Configuration Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);

            // Also log to console for debugging
            Console.WriteLine($"Configuration Error: {message}");
        }

        /// <summary>
        /// Tests the configuration and returns results
        /// </summary>
        public static string TestConfiguration()
        {
            var result = new System.Text.StringBuilder();
            result.AppendLine("=== Configuration Test Results ===");

            try
            {
                // Test connection strings
                result.AppendLine("Connection Strings:");
                if (ConfigurationManager.ConnectionStrings != null)
                {
                    for (int i = 0; i < ConfigurationManager.ConnectionStrings.Count; i++)
                    {
                        var conn = ConfigurationManager.ConnectionStrings[i];
                        result.AppendLine($"  {conn.Name}: {(string.IsNullOrEmpty(conn.ConnectionString) ? "EMPTY" : "OK")}");
                    }
                }

                // Test app settings
                result.AppendLine("Application Settings:");
                if (ConfigurationManager.AppSettings != null && ConfigurationManager.AppSettings.Count > 0)
                {
                    foreach (string key in ConfigurationManager.AppSettings.AllKeys)
                    {
                        result.AppendLine($"  {key}: {ConfigurationManager.AppSettings[key]}");
                    }
                }
                else
                {
                    result.AppendLine("  No application settings found");
                }

                // Test specific connection string
                string mainConn = GetConnectionString();
                result.AppendLine($"Main Connection String: {(string.IsNullOrEmpty(mainConn) ? "MISSING" : "OK")}");

                return result.ToString();
            }
            catch (Exception ex)
            {
                result.AppendLine($"Error during configuration test: {ex.Message}");
                return result.ToString();
            }
        }

        #endregion
    }
}