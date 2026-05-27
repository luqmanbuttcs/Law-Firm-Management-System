using System;

namespace LawFirm.Core.BL
{
    /// <summary>
    /// Represents a client in the Law Firm Management System.
    /// Inherits all user fields from <see cref="UserBL"/> and adds
    /// client-specific data (address, notes).
    /// </summary>
    /// <remarks>
    /// <para>LSP: ClientBL can be used anywhere a UserBL is expected.
    /// The overridden <see cref="GetRole"/> always returns "Client".</para>
    /// <para>SRP: Holds client identity data only — no persistence or business rules.</para>
    /// </remarks>
    public class ClientBL : UserBL
    {
        // ────────────────────────────────────────────
        // Additional Protected Fields
        // ────────────────────────────────────────────

        /// <summary>Unique identifier for the client record.</summary>
        protected int clientID;

        /// <summary>Client's residential or business address.</summary>
        protected string address;

        /// <summary>Additional notes about the client.</summary>
        protected string notes;

        // ────────────────────────────────────────────
        // Constructors
        // ────────────────────────────────────────────

        /// <summary>
        /// Initializes a new instance of <see cref="ClientBL"/> with default values.
        /// </summary>
        public ClientBL() : base()
        {
            this.clientID = 0;
            this.address = string.Empty;
            this.notes = string.Empty;
            this.role = "Client";
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ClientBL"/> with all fields.
        /// Used when loading a full client record from the database.
        /// </summary>
        /// <param name="clientID">The unique client identifier.</param>
        /// <param name="userID">The associated user identifier.</param>
        /// <param name="name">The client's full name.</param>
        /// <param name="username">The login username.</param>
        /// <param name="email">The email address.</param>
        /// <param name="phone">The phone number.</param>
        /// <param name="cnic">The CNIC number.</param>
        /// <param name="address">The client's address.</param>
        /// <param name="notes">Additional notes about the client.</param>
        public ClientBL(int clientID, int userID, string name, string username,
                        string email, string phone, string cnic,
                        string address, string notes)
            : base(userID, name, username, email, phone, cnic, "Client")
        {
            this.clientID = clientID;
            this.address = address;
            this.notes = notes;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ClientBL"/> for lookup by user ID.
        /// Used when you need to fetch client details by the associated user record.
        /// </summary>
        /// <param name="userID">The associated user identifier to look up.</param>
        public ClientBL(int userID) : base()
        {
            this.userID = userID;
            this.clientID = 0;
            this.address = string.Empty;
            this.notes = string.Empty;
            this.role = "Client";
        }

        // ────────────────────────────────────────────
        // Get / Set Methods (Client-Specific)
        // ────────────────────────────────────────────

        /// <summary>Gets the client ID.</summary>
        /// <returns>The unique client identifier.</returns>
        public int GetClientID() { return this.clientID; }

        /// <summary>Sets the client ID.</summary>
        /// <param name="clientID">The unique client identifier to set.</param>
        public void SetClientID(int clientID) { this.clientID = clientID; }

        /// <summary>Gets the client's address.</summary>
        /// <returns>The residential or business address.</returns>
        public string GetAddress() { return this.address; }

        /// <summary>Sets the client's address.</summary>
        /// <param name="address">The address to set.</param>
        public void SetAddress(string address) { this.address = address; }

        /// <summary>Gets the additional notes.</summary>
        /// <returns>Notes about the client.</returns>
        public string GetNotes() { return this.notes; }

        /// <summary>Sets the additional notes.</summary>
        /// <param name="notes">The notes to set.</param>
        public void SetNotes(string notes) { this.notes = notes; }

        // ────────────────────────────────────────────
        // Overridden Methods
        // ────────────────────────────────────────────

        /// <summary>
        /// Returns the role for this user type.
        /// Always returns "Client" regardless of the base class role field.
        /// </summary>
        /// <returns>The string "Client".</returns>
        public override string GetRole()
        {
            return "Client";
        }
    }
}
