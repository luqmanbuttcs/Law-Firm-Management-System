using System;

namespace LawFirm.Core.BL
{
    /// <summary>
    /// Represents an administrator in the Law Firm Management System.
    /// Inherits all user fields from <see cref="UserBL"/> with no additional fields.
    /// </summary>
    /// <remarks>
    /// <para>LSP: AdminBL can be used anywhere a UserBL is expected.
    /// The overridden <see cref="GetRole"/> always returns "Admin".</para>
    /// <para>SRP: Holds admin identity data only — no persistence or business rules.</para>
    /// </remarks>
    public class AdminBL : UserBL
    {
        // ────────────────────────────────────────────
        // Constructors
        // ────────────────────────────────────────────

        /// <summary>
        /// Initializes a new instance of <see cref="AdminBL"/> with default values.
        /// </summary>
        public AdminBL() : base()
        {
            this.role = "Admin";
        }

        /// <summary>
        /// Initializes a new instance of <see cref="AdminBL"/> with core profile fields.
        /// </summary>
        /// <param name="userID">The unique user identifier.</param>
        /// <param name="name">The admin's full name.</param>
        /// <param name="username">The login username.</param>
        /// <param name="email">The email address.</param>
        /// <param name="phone">The phone number.</param>
        /// <param name="cnic">The CNIC number.</param>
        public AdminBL(int userID, string name, string username,
                       string email, string phone, string cnic)
            : base(userID, name, username, email, phone, cnic, "Admin")
        {
        }

        /// <summary>
        /// Initializes a new instance of <see cref="AdminBL"/> for sign-in purposes.
        /// </summary>
        /// <param name="username">The login username.</param>
        /// <param name="passwordHash">The password or hash for authentication.</param>
        public AdminBL(string username, string passwordHash)
            : base(username, passwordHash)
        {
            this.role = "Admin";
        }

        // ────────────────────────────────────────────
        // Overridden Methods
        // ────────────────────────────────────────────

        /// <summary>
        /// Returns the role for this user type.
        /// Always returns "Admin" regardless of the base class role field.
        /// </summary>
        /// <returns>The string "Admin".</returns>
        public override string GetRole()
        {
            return "Admin";
        }
    }
}
