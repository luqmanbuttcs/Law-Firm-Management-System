using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.Core.Utility;

namespace LawFirm.Core.DL.DB
{
    /// <summary>
    /// SQL Server implementation of <see cref="IClientRepository"/>.
    /// Handles all client-related database operations using ADO.NET
    /// with parameterized queries.
    /// </summary>
    /// <remarks>
    /// SRP: This class only handles database I/O for Clients + associated Users rows.
    /// All input validation is delegated to <see cref="Validations"/>.
    /// </remarks>
    public class ClientRepositoryDB : IClientRepository
    {
        // ────────────────────────────────────────────
        // IClientRepository Implementation
        // ────────────────────────────────────────────

        /// <summary>
        /// Registers a new client by inserting into Users then Clients (transaction).
        /// Password is hashed with BCrypt before storage.
        /// </summary>
        public bool AddClient(ClientBL client, string plainPassword)
        {
            try
            {
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(plainPassword);

                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Insert into Users
                            string insertUser = @"INSERT INTO Users 
                                (Name, Username, PasswordHash, Email, Phone, CNIC, Role, IsActive, CreatedAt)
                                VALUES 
                                (@Name, @Username, @PasswordHash, @Email, @Phone, @CNIC, 'Client', 1, SYSDATETIME());
                                SELECT SCOPE_IDENTITY();";

                            int newUserID;

                            using (SqlCommand cmd = new SqlCommand(insertUser, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Name", client.GetName());
                                cmd.Parameters.AddWithValue("@Username", client.GetUsername());
                                cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                                cmd.Parameters.AddWithValue("@Email", client.GetEmail());
                                cmd.Parameters.AddWithValue("@Phone", (object)client.GetPhone() ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@CNIC", (object)client.GetCNIC() ?? DBNull.Value);

                                newUserID = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // 2. Insert into Clients
                            string insertClient = @"INSERT INTO Clients (UserID, Address, Notes) 
                                                     VALUES (@UserID, @Address, @Notes)";

                            using (SqlCommand cmd = new SqlCommand(insertClient, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@UserID", newUserID);
                                cmd.Parameters.AddWithValue("@Address", (object)client.GetAddress() ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@Notes", (object)client.GetNotes() ?? DBNull.Value);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Retrieves a single client by ClientID, joining Users and Clients.
        /// </summary>
        public ClientBL GetClientByID(int clientID)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT c.ClientID, u.UserID, u.Name, u.Username, u.Email, 
                                            u.Phone, u.CNIC, c.Address, c.Notes,
                                            u.IsActive, u.CreatedAt
                                     FROM Clients c
                                     INNER JOIN Users u ON c.UserID = u.UserID
                                     WHERE c.ClientID = @ClientID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClientID", clientID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return BuildClientFromReader(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }

            return null;
        }

        /// <summary>
        /// Retrieves all clients where Users.IsActive = 1.
        /// </summary>
        public List<ClientBL> GetAllActiveClients()
        {
            List<ClientBL> clients = new List<ClientBL>();

            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT c.ClientID, u.UserID, u.Name, u.Username, u.Email, 
                                            u.Phone, u.CNIC, c.Address, c.Notes,
                                            u.IsActive, u.CreatedAt
                                     FROM Clients c
                                     INNER JOIN Users u ON c.UserID = u.UserID
                                     WHERE u.IsActive = 1
                                     ORDER BY u.Name";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                clients.Add(BuildClientFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Return whatever was collected before the error
            }

            return clients;
        }

        /// <summary>
        /// Searches active clients by Name or Email containing the keyword.
        /// </summary>
        public List<ClientBL> SearchClients(string keyword)
        {
            List<ClientBL> clients = new List<ClientBL>();

            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT c.ClientID, u.UserID, u.Name, u.Username, u.Email, 
                                            u.Phone, u.CNIC, c.Address, c.Notes,
                                            u.IsActive, u.CreatedAt
                                     FROM Clients c
                                     INNER JOIN Users u ON c.UserID = u.UserID
                                     WHERE u.IsActive = 1
                                       AND (u.Name LIKE @Keyword OR u.Email LIKE @Keyword)
                                     ORDER BY u.Name";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                clients.Add(BuildClientFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Return whatever was collected before the error
            }

            return clients;
        }

        /// <summary>
        /// Updates client profile in both Users and Clients tables (transaction).
        /// </summary>
        public bool UpdateClient(ClientBL client)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Update Users table
                            string updateUser = @"UPDATE Users 
                                                   SET Name = @Name, Email = @Email, 
                                                       Phone = @Phone, CNIC = @CNIC
                                                   WHERE UserID = @UserID";

                            using (SqlCommand cmd = new SqlCommand(updateUser, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Name", client.GetName());
                                cmd.Parameters.AddWithValue("@Email", client.GetEmail());
                                cmd.Parameters.AddWithValue("@Phone", (object)client.GetPhone() ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@CNIC", (object)client.GetCNIC() ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@UserID", client.GetUserID());
                                cmd.ExecuteNonQuery();
                            }

                            // 2. Update Clients table
                            string updateClient = @"UPDATE Clients 
                                                     SET Address = @Address, Notes = @Notes
                                                     WHERE ClientID = @ClientID";

                            using (SqlCommand cmd = new SqlCommand(updateClient, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Address", (object)client.GetAddress() ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@Notes", (object)client.GetNotes() ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@ClientID", client.GetClientID());
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Soft-deletes a client by setting Users.IsActive = 0.
        /// Uses the ClientID to locate the associated UserID.
        /// </summary>
        public bool DeactivateClient(int clientID)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();

                    string query = @"UPDATE Users 
                                     SET IsActive = 0 
                                     WHERE UserID = (SELECT UserID FROM Clients WHERE ClientID = @ClientID)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClientID", clientID);
                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        // ────────────────────────────────────────────
        // Private Helpers
        // ────────────────────────────────────────────

        /// <summary>
        /// Builds a <see cref="ClientBL"/> from a <see cref="SqlDataReader"/>
        /// positioned on a valid joined Users+Clients row.
        /// </summary>
        private ClientBL BuildClientFromReader(SqlDataReader reader)
        {
            ClientBL client = new ClientBL(
                Convert.ToInt32(reader["ClientID"]),
                Convert.ToInt32(reader["UserID"]),
                reader["Name"].ToString(),
                reader["Username"].ToString(),
                reader["Email"].ToString(),
                reader["Phone"] == DBNull.Value ? string.Empty : reader["Phone"].ToString(),
                reader["CNIC"] == DBNull.Value ? string.Empty : reader["CNIC"].ToString(),
                reader["Address"] == DBNull.Value ? string.Empty : reader["Address"].ToString(),
                reader["Notes"] == DBNull.Value ? string.Empty : reader["Notes"].ToString()
            );

            client.SetIsActive(Convert.ToBoolean(reader["IsActive"]));
            client.SetCreatedAt(Convert.ToDateTime(reader["CreatedAt"]));
            return client;
        }
    }
}
