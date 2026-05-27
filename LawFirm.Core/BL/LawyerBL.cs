using System;

namespace LawFirm.Core.BL
{
    /// <summary>
    /// Represents a lawyer in the Law Firm Management System.
    /// Inherits all user fields from <see cref="UserBL"/> and adds
    /// lawyer-specific data (specialization, bar number, hourly rate).
    /// </summary>
    /// <remarks>
    /// <para>LSP: LawyerBL can be used anywhere a UserBL is expected.
    /// The overridden <see cref="GetRole"/> always returns "Lawyer".</para>
    /// <para>SRP: Holds lawyer identity data only — no persistence or business rules.</para>
    /// </remarks>
    public class LawyerBL : UserBL
    {
        // ────────────────────────────────────────────
        // Additional Protected Fields
        // ────────────────────────────────────────────

        /// <summary>Unique identifier for the lawyer record.</summary>
        protected int lawyerID;

        /// <summary>Area of legal specialization (e.g., Criminal, Corporate, Family).</summary>
        protected string specialization;

        /// <summary>Bar council registration number (unique).</summary>
        protected string barNumber;

        /// <summary>Hourly billing rate in the local currency.</summary>
        protected decimal hourlyRate;

        // ────────────────────────────────────────────
        // Constructors
        // ────────────────────────────────────────────

        /// <summary>
        /// Initializes a new instance of <see cref="LawyerBL"/> with default values.
        /// </summary>
        public LawyerBL() : base()
        {
            this.lawyerID = 0;
            this.specialization = string.Empty;
            this.barNumber = string.Empty;
            this.hourlyRate = 0.00m;
            this.role = "Lawyer";
        }

        /// <summary>
        /// Initializes a new instance of <see cref="LawyerBL"/> with all fields.
        /// Used when loading a full lawyer record from the database.
        /// </summary>
        /// <param name="lawyerID">The unique lawyer identifier.</param>
        /// <param name="userID">The associated user identifier.</param>
        /// <param name="name">The lawyer's full name.</param>
        /// <param name="username">The login username.</param>
        /// <param name="email">The email address.</param>
        /// <param name="phone">The phone number.</param>
        /// <param name="cnic">The CNIC number.</param>
        /// <param name="specialization">The area of legal specialization.</param>
        /// <param name="barNumber">The bar council registration number.</param>
        /// <param name="hourlyRate">The hourly billing rate.</param>
        public LawyerBL(int lawyerID, int userID, string name, string username,
                        string email, string phone, string cnic,
                        string specialization, string barNumber, decimal hourlyRate)
            : base(userID, name, username, email, phone, cnic, "Lawyer")
        {
            this.lawyerID = lawyerID;
            this.specialization = specialization;
            this.barNumber = barNumber;
            this.hourlyRate = hourlyRate;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="LawyerBL"/> for lookup by user ID.
        /// Used when you need to fetch lawyer details by the associated user record.
        /// </summary>
        /// <param name="userID">The associated user identifier to look up.</param>
        public LawyerBL(int userID) : base()
        {
            this.userID = userID;
            this.lawyerID = 0;
            this.specialization = string.Empty;
            this.barNumber = string.Empty;
            this.hourlyRate = 0.00m;
            this.role = "Lawyer";
        }

        // ────────────────────────────────────────────
        // Get / Set Methods (Lawyer-Specific)
        // ────────────────────────────────────────────

        /// <summary>Gets the lawyer ID.</summary>
        /// <returns>The unique lawyer identifier.</returns>
        public int GetLawyerID() { return this.lawyerID; }

        /// <summary>Sets the lawyer ID.</summary>
        /// <param name="lawyerID">The unique lawyer identifier to set.</param>
        public void SetLawyerID(int lawyerID) { this.lawyerID = lawyerID; }

        /// <summary>Gets the area of specialization.</summary>
        /// <returns>The lawyer's legal specialization.</returns>
        public string GetSpecialization() { return this.specialization; }

        /// <summary>Sets the area of specialization.</summary>
        /// <param name="specialization">The specialization to set.</param>
        public void SetSpecialization(string specialization) { this.specialization = specialization; }

        /// <summary>Gets the bar council registration number.</summary>
        /// <returns>The unique bar number.</returns>
        public string GetBarNumber() { return this.barNumber; }

        /// <summary>Sets the bar council registration number.</summary>
        /// <param name="barNumber">The bar number to set.</param>
        public void SetBarNumber(string barNumber) { this.barNumber = barNumber; }

        /// <summary>Gets the hourly billing rate.</summary>
        /// <returns>The hourly rate in local currency.</returns>
        public decimal GetHourlyRate() { return this.hourlyRate; }

        /// <summary>Sets the hourly billing rate.</summary>
        /// <param name="hourlyRate">The hourly rate to set.</param>
        public void SetHourlyRate(decimal hourlyRate) { this.hourlyRate = hourlyRate; }

        // ────────────────────────────────────────────
        // Overridden Methods
        // ────────────────────────────────────────────

        /// <summary>
        /// Returns the role for this user type.
        /// Always returns "Lawyer" regardless of the base class role field.
        /// </summary>
        /// <returns>The string "Lawyer".</returns>
        public override string GetRole()
        {
            return "Lawyer";
        }
    }
}
