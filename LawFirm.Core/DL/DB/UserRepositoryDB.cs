using System;
using System.Data.SqlClient;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.Core.Utility;

namespace LawFirm.Core.DL.DB
{
    /// <summary>
    /// SQL Server implementation of <see cref="IUserRepository"/>.
    /// Handles all user-related database operations: authentication,
    /// lookup, existence checks, and registration.
    /// </summary>
    /// <remarks>
    /// <para>SRP: This class only handles database I/O for the Users table
    /// (and related role tables). All validation is delegated to
    /// <see cref="Validations"/>.</para>
    /// <para>DIP: The UI and BL layers depend on <see cref="IUserRepository"/>,
    /// never on this concrete class directly.</para>
    /// </remarks>
    public class UserRepositoryDB : IUserRepository
    {
        // ────────────────────────────────────────────
        // IUserRepository Implementation
        // ────────────────────────────────────────────

        /// <summary>
        /// Authenticates a user by username and verifies the password using BCrypt.
        /// Returns the correct BL subtype based on the Role column.
        /// </summary>
        /// <param name="user">
        /// A <see cref="UserBL"/> created via the sign-in constructor
        /// (username + plain-text password in the PasswordHash field).
        /// </param>
        /// <returns>
        /// A fully populated <see cref="UserBL"/> subclass if credentials are valid;
        /// otherwise, <c>null</c>.
        /// </returns>
        public UserBL SignIn(UserBL user)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT UserID, Name, Username, PasswordHash, Email, 
                                            Phone, CNIC, Role, IsActive, CreatedAt 
                                     FROM Users 
                                     WHERE Username = @Username AND IsActive = 1";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", user.GetUsername());

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedHash = reader["PasswordHash"].ToString();

                                // Verify password using BCrypt
                                if (!BCrypt.Net.BCrypt.Verify(user.GetPasswordHash(), storedHash))
                                {
                                    return null;
                                }

                                // Build the correct subtype based on Role
                                return BuildUserFromReader(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Log exception in production
                return null;
            }

            return null;
        }

        /// <summary>
        /// Retrieves a user record by username.
        /// </summary>
        /// <param name="username">The unique username to search for.</param>
        /// <returns>
        /// A fully populated <see cref="UserBL"/> if found; otherwise, <c>null</c>.
        /// </returns>
        public UserBL GetByUsername(string username)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT UserID, Name, Username, PasswordHash, Email, 
                                            Phone, CNIC, Role, IsActive, CreatedAt 
                                     FROM Users 
                                     WHERE Username = @Username";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return BuildUserFromReader(reader);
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
        /// Checks whether a given username already exists in the database.
        /// </summary>
        /// <param name="username">The username to check.</param>
        /// <returns>
        /// <c>true</c> if the username exists; otherwise, <c>false</c>.
        /// </returns>
        public bool UsernameExists(string username)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT COUNT(1) FROM Users WHERE Username = @Username";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Registers a new user by inserting into the Users table and the
        /// corresponding role table (Clients or Lawyers). The password is
        /// hashed with BCrypt before storage.
        /// </summary>
        /// <param name="user">A <see cref="UserBL"/> (or subclass) with profile data.</param>
        /// <param name="plainPassword">The plain-text password to hash.</param>
        /// <returns><c>true</c> if registration succeeded; otherwise, <c>false</c>.</returns>
        public bool AddUser(UserBL user, string plainPassword)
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
                            // 1. Insert into Users table
                            string insertUser = @"INSERT INTO Users 
                                                   (Name, Username, PasswordHash, Email, Phone, CNIC, Role, IsActive, CreatedAt)
                                                   VALUES 
                                                   (@Name, @Username, @PasswordHash, @Email, @Phone, @CNIC, @Role, 1, SYSDATETIME());
                                                   SELECT SCOPE_IDENTITY();";

                            int newUserID;

                            using (SqlCommand cmd = new SqlCommand(insertUser, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Name", user.GetName());
                                cmd.Parameters.AddWithValue("@Username", user.GetUsername());
                                cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                                cmd.Parameters.AddWithValue("@Email", user.GetEmail());
                                cmd.Parameters.AddWithValue("@Phone", (object)user.GetPhone() ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@CNIC", (object)user.GetCNIC() ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@Role", user.GetRole());

                                newUserID = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // 2. Insert into the appropriate role table
                            if (user is ClientBL client)
                            {
                                string insertClient = @"INSERT INTO Clients (UserID, Address, Notes) 
                                                        VALUES (@UserID, @Address, @Notes)";

                                using (SqlCommand cmd = new SqlCommand(insertClient, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@UserID", newUserID);
                                    cmd.Parameters.AddWithValue("@Address", (object)client.GetAddress() ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@Notes", (object)client.GetNotes() ?? DBNull.Value);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else if (user is LawyerBL lawyer)
                            {
                                string insertLawyer = @"INSERT INTO Lawyers (UserID, Specialization, BarNumber, HourlyRate) 
                                                        VALUES (@UserID, @Specialization, @BarNumber, @HourlyRate)";

                                using (SqlCommand cmd = new SqlCommand(insertLawyer, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@UserID", newUserID);
                                    cmd.Parameters.AddWithValue("@Specialization", (object)lawyer.GetSpecialization() ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@BarNumber", lawyer.GetBarNumber());
                                    cmd.Parameters.AddWithValue("@HourlyRate", lawyer.GetHourlyRate());
                                    cmd.ExecuteNonQuery();
                                }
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

        // ────────────────────────────────────────────
        // Private Helpers
        // ────────────────────────────────────────────

        /// <summary>
        /// Builds the correct BL subtype (AdminBL, LawyerBL, ClientBL, ReceptionistBL)
        /// from a <see cref="SqlDataReader"/> positioned on a valid Users row.
        /// </summary>
        /// <param name="reader">An open reader positioned on a Users row.</param>
        /// <returns>A populated <see cref="UserBL"/> subclass instance.</returns>
        private UserBL BuildUserFromReader(SqlDataReader reader)
        {
            int userID       = Convert.ToInt32(reader["UserID"]);
            string name      = reader["Name"].ToString();
            string username  = reader["Username"].ToString();
            string email     = reader["Email"].ToString();
            string phone     = reader["Phone"] == DBNull.Value ? string.Empty : reader["Phone"].ToString();
            string cnic      = reader["CNIC"] == DBNull.Value ? string.Empty : reader["CNIC"].ToString();
            string role      = reader["Role"].ToString();
            bool isActive    = Convert.ToBoolean(reader["IsActive"]);
            DateTime created = Convert.ToDateTime(reader["CreatedAt"]);

            UserBL result;

            switch (role)
            {
                case "Admin":
                    result = new AdminBL(userID, name, username, email, phone, cnic);
                    break;

                case "Lawyer":
                    result = new LawyerBL();
                    result.SetUserID(userID);
                    result.SetName(name);
                    result.SetUsername(username);
                    result.SetEmail(email);
                    result.SetPhone(phone);
                    result.SetCNIC(cnic);
                    break;

                case "Client":
                    result = new ClientBL();
                    result.SetUserID(userID);
                    result.SetName(name);
                    result.SetUsername(username);
                    result.SetEmail(email);
                    result.SetPhone(phone);
                    result.SetCNIC(cnic);
                    break;

                case "Receptionist":
                    result = new ReceptionistBL(userID, name, username, email, phone, cnic);
                    break;

                default:
                    result = new UserBL(userID, name, username, email, phone, cnic, role);
                    break;
            }

            result.SetIsActive(isActive);
            result.SetCreatedAt(created);
            return result;
        }
    }
}
