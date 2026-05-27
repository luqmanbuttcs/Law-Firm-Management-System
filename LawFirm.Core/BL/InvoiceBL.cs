using System;

namespace LawFirm.Core.BL
{
    /// <summary>
    /// Represents an invoice for a case.
    /// </summary>
    /// <remarks>
    /// SRP: Holds invoice metadata and simple domain logic like IsOverdue().
    /// </remarks>
    public class InvoiceBL
    {
        // ────────────────────────────────────────────
        // Protected Fields
        // ────────────────────────────────────────────

        protected int invoiceID;
        protected int caseID;
        protected string caseNumber;
        protected int clientID;
        protected string clientName;
        protected decimal amount;
        protected DateTime issuedDate;
        protected DateTime dueDate;
        protected string status; // Unpaid, Paid, Overdue, Cancelled
        protected string notes;

        // ────────────────────────────────────────────
        // Constructors
        // ────────────────────────────────────────────

        /// <summary>
        /// Default constructor.
        /// </summary>
        public InvoiceBL()
        {
            this.invoiceID = 0;
            this.caseID = 0;
            this.caseNumber = string.Empty;
            this.clientID = 0;
            this.clientName = string.Empty;
            this.amount = 0m;
            this.issuedDate = DateTime.Today;
            this.dueDate = DateTime.Today.AddDays(30);
            this.status = "Unpaid";
            this.notes = string.Empty;
        }

        /// <summary>
        /// Full constructor for loading from the database.
        /// </summary>
        public InvoiceBL(int invoiceID, int caseID, string caseNumber,
                         int clientID, string clientName, decimal amount,
                         DateTime issuedDate, DateTime dueDate,
                         string status, string notes)
        {
            this.invoiceID = invoiceID;
            this.caseID = caseID;
            this.caseNumber = caseNumber;
            this.clientID = clientID;
            this.clientName = clientName;
            this.amount = amount;
            this.issuedDate = issuedDate;
            this.dueDate = dueDate;
            this.status = status;
            this.notes = notes;
        }

        // ────────────────────────────────────────────
        // Get / Set Methods
        // ────────────────────────────────────────────

        public int GetInvoiceID() { return this.invoiceID; }
        public void SetInvoiceID(int invoiceID) { this.invoiceID = invoiceID; }

        public int GetCaseID() { return this.caseID; }
        public void SetCaseID(int caseID) { this.caseID = caseID; }

        public string GetCaseNumber() { return this.caseNumber; }
        public void SetCaseNumber(string caseNumber) { this.caseNumber = caseNumber; }

        public int GetClientID() { return this.clientID; }
        public void SetClientID(int clientID) { this.clientID = clientID; }

        public string GetClientName() { return this.clientName; }
        public void SetClientName(string clientName) { this.clientName = clientName; }

        public decimal GetAmount() { return this.amount; }
        public void SetAmount(decimal amount) { this.amount = amount; }

        public DateTime GetIssuedDate() { return this.issuedDate; }
        public void SetIssuedDate(DateTime issuedDate) { this.issuedDate = issuedDate; }

        public DateTime GetDueDate() { return this.dueDate; }
        public void SetDueDate(DateTime dueDate) { this.dueDate = dueDate; }

        public string GetStatus() { return this.status; }
        public void SetStatus(string status) { this.status = status; }

        public string GetNotes() { return this.notes; }
        public void SetNotes(string notes) { this.notes = notes; }

        // ────────────────────────────────────────────
        // Domain Logic
        // ────────────────────────────────────────────

        /// <summary>
        /// Checks if the invoice is currently overdue.
        /// </summary>
        /// <returns><c>true</c> if unpaid and past the due date; otherwise, <c>false</c>.</returns>
        public bool IsOverdue()
        {
            return (this.status == "Unpaid" || this.status == "Overdue") && this.dueDate < DateTime.Today;
        }
    }
}
