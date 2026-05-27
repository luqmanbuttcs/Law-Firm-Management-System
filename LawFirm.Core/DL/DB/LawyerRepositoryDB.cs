using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.Core.Utility;

namespace LawFirm.Core.DL.DB
{
    /// <summary>
    /// SQL Server implementation of <see cref="ILawyerRepository"/>.
    /// Handles all lawyer-related database operations using ADO.NET
    /// with parameterized queries.
    /// </summary>
    /// <remarks>
    /// SRP: This class only handles database I/O for Lawyers + associated Users rows.
    /// All input validation is delegated to <see cref="Validations"/>.
    /// </remarks>
    public class LawyerRepositoryDB : ILawyerRepository
    {
        // ── Shared column list for full lawyer queries ──
        private const string FullSelectColumns =
            @"l.LawyerID, u.UserID, u.Name, u.Username, u.Email, 
              u.Phone, u.CNIC, l.Specialization, l.BarNumber, l.HourlyRate,
              u.IsActive, u.CreatedAt";

        private const string BaseJoin =
            @"FROM Lawyers l INNER JOIN Users u ON l.UserID = u.UserID";

        // ────────────────────────────────────────────
        // ILawyerRepository Implementation
        // ────────────────────────────────────────────

        /// <summary>
        /// Registers a new lawyer by inserting into Users then Lawyers (transaction).
        /// Password is hashed with BCrypt before storage.
        /// </summary>
        public bool AddLawyer(LawyerBL lawyer, string plainPassword)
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
                                (@Name, @Username, @PasswordHash, @Email, @Phone, @CNIC, 'Lawyer', 1, SYSDATETIME());
                                SELECT SCOPE_IDENTITY();";

                            int newUserID;

                            using (SqlCommand cmd = new SqlCommand(insertUser, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Name", lawyer.GetName());
                                cmd.Parameters.AddWithValue("@Username", lawyer.GetUsername());
                                cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                                cmd.Parameters.AddWithValue("@Email", lawyer.GetEmail());
                                cmd.Parameters.AddWithValue("@Phone", (object)lawyer.GetPhone() ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@CNIC", (object)lawyer.GetCNIC() ?? DBNull.Value);

                                newUserID = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // 2. Insert into Lawyers
                            string insertLawyer = @"INSERT INTO Lawyers 
                                (UserID, Specialization, BarNumber, HourlyRate) 
                                VALUES (@UserID, @Specialization, @BarNumber, @HourlyRate)";

                            using (SqlCommand cmd = new SqlCommand(insertLawyer, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@UserID", newUserID);
                                cmd.Parameters.AddWithValue("@Specialization",
                                    (object)lawyer.GetSpecialization() ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@BarNumber", lawyer.GetBarNumber());
                                cmd.Parameters.AddWithValue("@HourlyRate", lawyer.GetHourlyRate());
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
        /// Retrieves a single lawyer by LawyerID, joining Users and Lawyers.
        /// </summary>
        public LawyerBL GetLawyerByID(int lawyerID)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();

                    string query = $"SELECT {FullSelectColumns} {BaseJoin} WHERE l.LawyerID = @LawyerID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@LawyerID", lawyerID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return BuildLawyerFromReader(reader);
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
        /// Retrieves all lawyers where Users.IsActive = 1.
        /// </summary>
        public List<LawyerBL> GetAllActiveLawyers()
        {
            List<LawyerBL> lawyers = new List<LawyerBL>();

            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();

                    string query = $"SELECT {FullSelectColumns} {BaseJoin} WHERE u.IsActive = 1 ORDER BY u.Name";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lawyers.Add(BuildLawyerFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Return whatever was collected
            }

            return lawyers;
        }

        /// <summary>
        /// Retrieves a lightweight list (LawyerID + Name) for ComboBox binding.
        /// </summary>
        public List<LawyerBL> GetAllLawyersForAssignment()
        {
            List<LawyerBL> lawyers = new List<LawyerBL>();

            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT l.LawyerID, u.Name 
                                     FROM Lawyers l 
                                     INNER JOIN Users u ON l.UserID = u.UserID 
                                     WHERE u.IsActive = 1 
                                     ORDER BY u.Name";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                LawyerBL lawyer = new LawyerBL();
                                lawyer.SetLawyerID(Convert.ToInt32(reader["LawyerID"]));
                                lawyer.SetName(reader["Name"].ToString());
                                lawyers.Add(lawyer);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Return whatever was collected
            }

            return lawyers;
        }

        /// <summary>
        /// Searches active lawyers by Name or Specialization containing the keyword.
        /// </summary>
        public List<LawyerBL> SearchLawyers(string keyword)
        {
            List<LawyerBL> lawyers = new List<LawyerBL>();

            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();

                    string query = $@"SELECT {FullSelectColumns} {BaseJoin}
                                      WHERE u.IsActive = 1
                                        AND (u.Name LIKE @Keyword OR l.Specialization LIKE @Keyword)
                                      ORDER BY u.Name";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lawyers.Add(BuildLawyerFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Return whatever was collected
            }

            return lawyers;
        }

        /// <summary>
        /// Updates lawyer profile in both Users and Lawyers tables (transaction).
        /// </summary>
        public bool UpdateLawyer(LawyerBL lawyer)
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
                                cmd.Parameters.AddWithValue("@Name", lawyer.GetName());
                                cmd.Parameters.AddWithValue("@Email", lawyer.GetEmail());
                                cmd.Parameters.AddWithValue("@Phone", (object)lawyer.GetPhone() ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@CNIC", (object)lawyer.GetCNIC() ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@UserID", lawyer.GetUserID());
                                cmd.ExecuteNonQuery();
                            }

                            // 2. Update Lawyers table
                            string updateLawyer = @"UPDATE Lawyers 
                                                     SET Specialization = @Specialization, 
                                                         BarNumber = @BarNumber,
                                                         HourlyRate = @HourlyRate
                                                     WHERE LawyerID = @LawyerID";

                            using (SqlCommand cmd = new SqlCommand(updateLawyer, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Specialization",
                                    (object)lawyer.GetSpecialization() ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@BarNumber", lawyer.GetBarNumber());
                                cmd.Parameters.AddWithValue("@HourlyRate", lawyer.GetHourlyRate());
                                cmd.Parameters.AddWithValue("@LawyerID", lawyer.GetLawyerID());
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
        /// Soft-deletes a lawyer by setting Users.IsActive = 0.
        /// </summary>
        public bool DeactivateLawyer(int lawyerID)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();

                    string query = @"UPDATE Users 
                                     SET IsActive = 0 
                                     WHERE UserID = (SELECT UserID FROM Lawyers WHERE LawyerID = @LawyerID)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@LawyerID", lawyerID);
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
        /// Builds a <see cref="LawyerBL"/> from a <see cref="SqlDataReader"/>
        /// positioned on a valid joined Users+Lawyers row.
        /// </summary>
        private LawyerBL BuildLawyerFromReader(SqlDataReader reader)
        {
            LawyerBL lawyer = new LawyerBL(
                Convert.ToInt32(reader["LawyerID"]),
                Convert.ToInt32(reader["UserID"]),
                reader["Name"].ToString(),
                reader["Username"].ToString(),
                reader["Email"].ToString(),
                reader["Phone"] == DBNull.Value ? string.Empty : reader["Phone"].ToString(),
                reader["CNIC"] == DBNull.Value ? string.Empty : reader["CNIC"].ToString(),
                reader["Specialization"] == DBNull.Value ? string.Empty : reader["Specialization"].ToString(),
                reader["BarNumber"].ToString(),
                Convert.ToDecimal(reader["HourlyRate"])
            );

            lawyer.SetIsActive(Convert.ToBoolean(reader["IsActive"]));
            lawyer.SetCreatedAt(Convert.ToDateTime(reader["CreatedAt"]));
            return lawyer;
        }
    }
}
