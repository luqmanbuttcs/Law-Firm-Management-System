using System;

namespace LawFirm.Core.BL
{
    /// <summary>
    /// Represents a court hearing linked to a case.
    /// </summary>
    /// <remarks>
    /// SRP: Holds hearing data only — no persistence or business rules.
    /// </remarks>
    public class HearingBL
    {
        // ────────────────────────────────────────────
        // Protected Fields
        // ────────────────────────────────────────────

        protected int hearingID;
        protected int caseID;
        protected string caseNumber;
        protected DateTime hearingDate;
        protected string location;
        protected string notes;
        protected string outcome;

        // ────────────────────────────────────────────
        // Constructors
        // ────────────────────────────────────────────

        /// <summary>
        /// Default constructor.
        /// </summary>
        public HearingBL()
        {
            this.hearingID = 0;
            this.caseID = 0;
            this.caseNumber = string.Empty;
            this.hearingDate = DateTime.Now.AddDays(1);
            this.location = string.Empty;
            this.notes = string.Empty;
            this.outcome = string.Empty;
        }

        /// <summary>
        /// Full constructor for loading from database.
        /// </summary>
        public HearingBL(int hearingID, int caseID, string caseNumber,
                         DateTime hearingDate, string location,
                         string notes, string outcome)
        {
            this.hearingID = hearingID;
            this.caseID = caseID;
            this.caseNumber = caseNumber;
            this.hearingDate = hearingDate;
            this.location = location;
            this.notes = notes;
            this.outcome = outcome;
        }

        /// <summary>
        /// Constructor for creating a new hearing for a specific case.
        /// </summary>
        /// <param name="caseID">The case this hearing belongs to.</param>
        public HearingBL(int caseID)
        {
            this.hearingID = 0;
            this.caseID = caseID;
            this.caseNumber = string.Empty;
            this.hearingDate = DateTime.Now.AddDays(1);
            this.location = string.Empty;
            this.notes = string.Empty;
            this.outcome = string.Empty;
        }

        // ────────────────────────────────────────────
        // Get / Set Methods
        // ────────────────────────────────────────────

        /// <summary>Gets the hearing ID.</summary>
        public int GetHearingID() { return this.hearingID; }
        /// <summary>Sets the hearing ID.</summary>
        public void SetHearingID(int hearingID) { this.hearingID = hearingID; }

        /// <summary>Gets the case ID this hearing belongs to.</summary>
        public int GetCaseID() { return this.caseID; }
        /// <summary>Sets the case ID.</summary>
        public void SetCaseID(int caseID) { this.caseID = caseID; }

        /// <summary>Gets the case number (denormalized for display).</summary>
        public string GetCaseNumber() { return this.caseNumber; }
        /// <summary>Sets the case number.</summary>
        public void SetCaseNumber(string caseNumber) { this.caseNumber = caseNumber; }

        /// <summary>Gets the hearing date and time.</summary>
        public DateTime GetHearingDate() { return this.hearingDate; }
        /// <summary>Sets the hearing date and time.</summary>
        public void SetHearingDate(DateTime hearingDate) { this.hearingDate = hearingDate; }

        /// <summary>Gets the hearing location (court name/address).</summary>
        public string GetLocation() { return this.location; }
        /// <summary>Sets the hearing location.</summary>
        public void SetLocation(string location) { this.location = location; }

        /// <summary>Gets the hearing notes.</summary>
        public string GetNotes() { return this.notes; }
        /// <summary>Sets the hearing notes.</summary>
        public void SetNotes(string notes) { this.notes = notes; }

        /// <summary>Gets the hearing outcome.</summary>
        public string GetOutcome() { return this.outcome; }
        /// <summary>Sets the hearing outcome.</summary>
        public void SetOutcome(string outcome) { this.outcome = outcome; }
    }
}
