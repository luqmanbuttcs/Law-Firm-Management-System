using System;

namespace LawFirm.Core.BL
{
    /// <summary>
    /// Represents a legal case in the Law Firm Management System.
    /// Contains case metadata, status tracking, and references to assigned client/lawyer.
    /// </summary>
    /// <remarks>
    /// <para>SRP: Holds case data only — no persistence or business rules.</para>
    /// <para>OCP: New statuses can be used without modifying this class.</para>
    /// </remarks>
    public class CaseBL
    {
        // ────────────────────────────────────────────
        // Protected Fields
        // ────────────────────────────────────────────

        /// <summary>Unique identifier for the case.</summary>
        protected int caseID;

        /// <summary>Auto-generated case number (format: LF-YYYY-NNNN).</summary>
        protected string caseNumber;

        /// <summary>Short title of the case.</summary>
        protected string title;

        /// <summary>Detailed description of the case.</summary>
        protected string description;

        /// <summary>Current status: Open, In Progress, Closed, On Hold, Dismissed.</summary>
        protected string status;

        /// <summary>Date the case was opened.</summary>
        protected DateTime openedDate;

        /// <summary>Date the case was closed (null if still open).</summary>
        protected DateTime? closedDate;

        /// <summary>Foreign key to the Clients table.</summary>
        protected int clientID;

        /// <summary>Client's display name (populated from JOIN queries).</summary>
        protected string clientName;

        /// <summary>Foreign key to the Lawyers table.</summary>
        protected int lawyerID;

        /// <summary>Lawyer's display name (populated from JOIN queries).</summary>
        protected string lawyerName;

        // ────────────────────────────────────────────
        // Constructors
        // ────────────────────────────────────────────

        /// <summary>
        /// Initializes a new instance of <see cref="CaseBL"/> with default values.
        /// </summary>
        public CaseBL()
        {
            this.caseID = 0;
            this.caseNumber = string.Empty;
            this.title = string.Empty;
            this.description = string.Empty;
            this.status = "Open";
            this.openedDate = DateTime.Now;
            this.closedDate = null;
            this.clientID = 0;
            this.clientName = string.Empty;
            this.lawyerID = 0;
            this.lawyerName = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="CaseBL"/> with all fields.
        /// Used when loading a full case record from the database.
        /// </summary>
        public CaseBL(int caseID, string caseNumber, string title, string description,
                      string status, DateTime openedDate, DateTime? closedDate,
                      int clientID, string clientName, int lawyerID, string lawyerName)
        {
            this.caseID = caseID;
            this.caseNumber = caseNumber;
            this.title = title;
            this.description = description;
            this.status = status;
            this.openedDate = openedDate;
            this.closedDate = closedDate;
            this.clientID = clientID;
            this.clientName = clientName;
            this.lawyerID = lawyerID;
            this.lawyerName = lawyerName;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="CaseBL"/> for lookup by CaseID.
        /// </summary>
        /// <param name="caseID">The case identifier to look up.</param>
        public CaseBL(int caseID)
        {
            this.caseID = caseID;
            this.caseNumber = string.Empty;
            this.title = string.Empty;
            this.description = string.Empty;
            this.status = string.Empty;
            this.openedDate = DateTime.Now;
            this.closedDate = null;
            this.clientID = 0;
            this.clientName = string.Empty;
            this.lawyerID = 0;
            this.lawyerName = string.Empty;
        }

        // ────────────────────────────────────────────
        // Get / Set Methods
        // ────────────────────────────────────────────

        /// <summary>Gets the case ID.</summary>
        public int GetCaseID() { return this.caseID; }
        /// <summary>Sets the case ID.</summary>
        public void SetCaseID(int caseID) { this.caseID = caseID; }

        /// <summary>Gets the case number (LF-YYYY-NNNN).</summary>
        public string GetCaseNumber() { return this.caseNumber; }
        /// <summary>Sets the case number.</summary>
        public void SetCaseNumber(string caseNumber) { this.caseNumber = caseNumber; }

        /// <summary>Gets the case title.</summary>
        public string GetTitle() { return this.title; }
        /// <summary>Sets the case title.</summary>
        public void SetTitle(string title) { this.title = title; }

        /// <summary>Gets the case description.</summary>
        public string GetDescription() { return this.description; }
        /// <summary>Sets the case description.</summary>
        public void SetDescription(string description) { this.description = description; }

        /// <summary>Gets the case status.</summary>
        public string GetStatus() { return this.status; }
        /// <summary>Sets the case status.</summary>
        public void SetStatus(string status) { this.status = status; }

        /// <summary>Gets the date the case was opened.</summary>
        public DateTime GetOpenedDate() { return this.openedDate; }
        /// <summary>Sets the date the case was opened.</summary>
        public void SetOpenedDate(DateTime openedDate) { this.openedDate = openedDate; }

        /// <summary>Gets the date the case was closed (null if still open).</summary>
        public DateTime? GetClosedDate() { return this.closedDate; }
        /// <summary>Sets the date the case was closed.</summary>
        public void SetClosedDate(DateTime? closedDate) { this.closedDate = closedDate; }

        /// <summary>Gets the client ID.</summary>
        public int GetClientID() { return this.clientID; }
        /// <summary>Sets the client ID.</summary>
        public void SetClientID(int clientID) { this.clientID = clientID; }

        /// <summary>Gets the client's display name.</summary>
        public string GetClientName() { return this.clientName; }
        /// <summary>Sets the client's display name.</summary>
        public void SetClientName(string clientName) { this.clientName = clientName; }

        /// <summary>Gets the lawyer ID.</summary>
        public int GetLawyerID() { return this.lawyerID; }
        /// <summary>Sets the lawyer ID.</summary>
        public void SetLawyerID(int lawyerID) { this.lawyerID = lawyerID; }

        /// <summary>Gets the lawyer's display name.</summary>
        public string GetLawyerName() { return this.lawyerName; }
        /// <summary>Sets the lawyer's display name.</summary>
        public void SetLawyerName(string lawyerName) { this.lawyerName = lawyerName; }

        // ────────────────────────────────────────────
        // Static Utility
        // ────────────────────────────────────────────

        /// <summary>
        /// Generates a case number in the format LF-YYYY-NNNN.
        /// </summary>
        /// <param name="sequence">The sequence number (1-based).</param>
        /// <param name="year">The 4-digit year.</param>
        /// <returns>A formatted case number string (e.g., "LF-2026-0001").</returns>
        public static string GenerateCaseNumber(int sequence, int year)
        {
            return $"LF-{year:D4}-{sequence:D4}";
        }
    }
}
