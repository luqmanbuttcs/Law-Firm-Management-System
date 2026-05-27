using System;
using System.Configuration;
using System.Data.SqlClient;

namespace LawFirm.Core.Utility
{
    /// <summary>
    /// Provides centralized database configuration and connection management.
    /// Reads the connection string from App.config using the key "LawFirmDB".
    /// </summary>
    public static class Configuration
    {
        /// <summary>
        /// The connection string key as defined in App.config.
        /// </summary>
        private static readonly string ConnectionStringKey = "LawFirmDB";

        /// <summary>
        /// Creates and returns a new <see cref="SqlConnection"/> instance
        /// using the "LawFirmDB" connection string from App.config.
        /// </summary>
        /// <returns>
        /// A new <see cref="SqlConnection"/> object. The caller is responsible
        /// for opening and disposing of this connection.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the "LawFirmDB" connection string is not found in App.config.
        /// </exception>
        /// <example>
        /// <code>
        /// using (SqlConnection conn = Configuration.GetConnection())
        /// {
        ///     conn.Open();
        ///     // Execute queries...
        /// }
        /// </code>
        /// </example>
        public static SqlConnection GetConnection()
        {
            string connectionString = GetConnectionString();
            return new SqlConnection(connectionString);
        }

        /// <summary>
        /// Retrieves the raw connection string value from App.config.
        /// </summary>
        /// <returns>The connection string associated with the "LawFirmDB" key.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the "LawFirmDB" connection string is not found or is empty.
        /// </exception>
        public static string GetConnectionString()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionStringKey];

            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new InvalidOperationException(
                    $"Connection string '{ConnectionStringKey}' not found in App.config. " +
                    "Ensure the App.config file contains a valid <connectionStrings> entry with this key.");
            }

            return settings.ConnectionString;
        }
    }
}
