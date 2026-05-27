using System;

namespace LawFirm.Core.BL
{
    /// <summary>
    /// Represents a user in the Law Firm Management System.
    /// Serves as the base class for all user roles (Client, Lawyer, Admin, Receptionist).
    /// </summary>
    /// <remarks>
    /// <para>SRP: This class is solely responsible for holding user identity data
    /// and providing access to it. It contains no business rules or persistence logic.</para>
    /// <para>LSP: All subclasses (ClientBL, LawyerBL, AdminBL, ReceptionistBL) can be
    /// used wherever a UserBL is expected without breaking behavior.</para>
    /// </remarks>
    public class UserBL
    {
        // ────────────────────────────────────────────
        // Protected Fields
        // ────────────────────────────────────────────

        /// <summary>Unique identifier for the user.</summary>
        protected int userID;

        /// <summary>Full name of the user.</summary>
        protected string name;

        /// <summary>Login username (unique across the system).</summary>
        protected string username;

        /// <summary>BCrypt-hashed password.</summary>
        protected string passwordHash;

        /// <summary>Email address (unique across the system).</summary>
        protected string email;

        /// <summary>Contact phone number.</summary>
        protected string phone;

        /// <summary>Pakistani CNIC number (format: XXXXX-XXXXXXX-X).</summary>
        protected string cnic;

        /// <summary>User role: Admin, Lawyer, Client, or Receptionist.</summary>
        protected string role;

        /// <summary>Whether the user account is active.</summary>
        protected bool isActive;

        /// <summary>Timestamp when the user account was created.</summary>
        protected DateTime createdAt;

        // ────────────────────────────────────────────
        // Constructors
        // ────────────────────────────────────────────

        /// <summary>
        /// Initializes a new instance of <see cref="UserBL"/> with default values.
        /// </summary>
        public UserBL()
        {
            this.userID = 0;
            this.name = string.Empty;
            this.username = string.Empty;
            this.passwordHash = string.Empty;
            this.email = string.Empty;
            this.phone = string.Empty;
            this.cnic = string.Empty;
            this.role = string.Empty;
            this.isActive = true;
            this.createdAt = DateTime.Now;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="UserBL"/> with core profile fields.
        /// Typically used when creating or displaying a user record.
        /// </summary>
        /// <param name="userID">The unique user identifier.</param>
        /// <param name="name">The full name of the user.</param>
        /// <param name="username">The login username.</param>
        /// <param name="email">The email address.</param>
        /// <param name="phone">The phone number.</param>
        /// <param name="cnic">The CNIC number.</param>
        /// <param name="role">The user role.</param>
        public UserBL(int userID, string name, string username, string email,
                      string phone, string cnic, string role)
        {
            this.userID = userID;
            this.name = name;
            this.username = username;
            this.passwordHash = string.Empty;
            this.email = email;
            this.phone = phone;
            this.cnic = cnic;
            this.role = role;
            this.isActive = true;
            this.createdAt = DateTime.Now;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="UserBL"/> for sign-in purposes.
        /// Contains only the credentials needed for authentication.
        /// </summary>
        /// <param name="username">The login username.</param>
        /// <param name="passwordHash">The password (plain text or hash, depending on caller context).</param>
        public UserBL(string username, string passwordHash)
        {
            this.userID = 0;
            this.name = string.Empty;
            this.username = username;
            this.passwordHash = passwordHash;
            this.email = string.Empty;
            this.phone = string.Empty;
            this.cnic = string.Empty;
            this.role = string.Empty;
            this.isActive = true;
            this.createdAt = DateTime.Now;
        }

        // ────────────────────────────────────────────
        // Get / Set Methods
        // ────────────────────────────────────────────

        /// <summary>Gets the user ID.</summary>
        /// <returns>The unique user identifier.</returns>
        public int GetUserID() { return this.userID; }

        /// <summary>Sets the user ID.</summary>
        /// <param name="userID">The unique user identifier to set.</param>
        public void SetUserID(int userID) { this.userID = userID; }

        /// <summary>Gets the full name.</summary>
        /// <returns>The user's full name.</returns>
        public string GetName() { return this.name; }

        /// <summary>Sets the full name.</summary>
        /// <param name="name">The full name to set.</param>
        public void SetName(string name) { this.name = name; }

        /// <summary>Gets the username.</summary>
        /// <returns>The login username.</returns>
        public string GetUsername() { return this.username; }

        /// <summary>Sets the username.</summary>
        /// <param name="username">The login username to set.</param>
        public void SetUsername(string username) { this.username = username; }

        /// <summary>Gets the password hash.</summary>
        /// <returns>The BCrypt-hashed password.</returns>
        public string GetPasswordHash() { return this.passwordHash; }

        /// <summary>Sets the password hash.</summary>
        /// <param name="passwordHash">The hashed password to set.</param>
        public void SetPasswordHash(string passwordHash) { this.passwordHash = passwordHash; }

        /// <summary>Gets the email address.</summary>
        /// <returns>The user's email address.</returns>
        public string GetEmail() { return this.email; }

        /// <summary>Sets the email address.</summary>
        /// <param name="email">The email address to set.</param>
        public void SetEmail(string email) { this.email = email; }

        /// <summary>Gets the phone number.</summary>
        /// <returns>The user's phone number.</returns>
        public string GetPhone() { return this.phone; }

        /// <summary>Sets the phone number.</summary>
        /// <param name="phone">The phone number to set.</param>
        public void SetPhone(string phone) { this.phone = phone; }

        /// <summary>Gets the CNIC number.</summary>
        /// <returns>The Pakistani CNIC number.</returns>
        public string GetCNIC() { return this.cnic; }

        /// <summary>Sets the CNIC number.</summary>
        /// <param name="cnic">The CNIC number to set.</param>
        public void SetCNIC(string cnic) { this.cnic = cnic; }

        /// <summary>
        /// Gets the user role. Subclasses override this to return their specific role.
        /// </summary>
        /// <returns>The role string (e.g., "Admin", "Lawyer", "Client", "Receptionist").</returns>
        public virtual string GetRole() { return this.role; }

        /// <summary>Sets the user role.</summary>
        /// <param name="role">The role to set.</param>
        public void SetRole(string role) { this.role = role; }

        /// <summary>Gets whether the user account is active.</summary>
        /// <returns><c>true</c> if the account is active; otherwise, <c>false</c>.</returns>
        public bool GetIsActive() { return this.isActive; }

        /// <summary>Sets whether the user account is active.</summary>
        /// <param name="isActive"><c>true</c> to activate; <c>false</c> to deactivate.</param>
        public void SetIsActive(bool isActive) { this.isActive = isActive; }

        /// <summary>Gets the account creation timestamp.</summary>
        /// <returns>The <see cref="DateTime"/> when the account was created.</returns>
        public DateTime GetCreatedAt() { return this.createdAt; }

        /// <summary>Sets the account creation timestamp.</summary>
        /// <param name="createdAt">The creation timestamp to set.</param>
        public void SetCreatedAt(DateTime createdAt) { this.createdAt = createdAt; }
    }
}
