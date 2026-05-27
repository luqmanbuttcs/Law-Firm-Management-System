using System;

namespace LawFirm.Core.BL
{
    /// <summary>
    /// Represents a document attached to a case.
    /// </summary>
    /// <remarks>
    /// SRP: Holds document metadata only — no file I/O or persistence logic.
    /// </remarks>
    public class DocumentBL
    {
        // ────────────────────────────────────────────
        // Protected Fields
        // ────────────────────────────────────────────

        protected int documentID;
        protected int caseID;
        protected string caseNumber;
        protected string fileName;
        protected string filePath;
        protected int uploadedByUserID;
        protected string uploadedByName;
        protected DateTime uploadedAt;
        protected string category;

        // ────────────────────────────────────────────
        // Constructors
        // ────────────────────────────────────────────

        /// <summary>
        /// Default constructor.
        /// </summary>
        public DocumentBL()
        {
            this.documentID = 0;
            this.caseID = 0;
            this.caseNumber = string.Empty;
            this.fileName = string.Empty;
            this.filePath = string.Empty;
            this.uploadedByUserID = 0;
            this.uploadedByName = string.Empty;
            this.uploadedAt = DateTime.Now;
            this.category = "Other";
        }

        /// <summary>
        /// Full constructor for loading from the database.
        /// </summary>
        public DocumentBL(int documentID, int caseID, string caseNumber,
                          string fileName, string filePath,
                          int uploadedByUserID, string uploadedByName,
                          DateTime uploadedAt, string category)
        {
            this.documentID = documentID;
            this.caseID = caseID;
            this.caseNumber = caseNumber;
            this.fileName = fileName;
            this.filePath = filePath;
            this.uploadedByUserID = uploadedByUserID;
            this.uploadedByName = uploadedByName;
            this.uploadedAt = uploadedAt;
            this.category = category;
        }

        /// <summary>
        /// Constructor for creating a new document upload.
        /// </summary>
        public DocumentBL(int caseID, string fileName, string filePath,
                          int uploadedByUserID, string category)
        {
            this.documentID = 0;
            this.caseID = caseID;
            this.caseNumber = string.Empty;
            this.fileName = fileName;
            this.filePath = filePath;
            this.uploadedByUserID = uploadedByUserID;
            this.uploadedByName = string.Empty;
            this.uploadedAt = DateTime.Now;
            this.category = category;
        }

        // ────────────────────────────────────────────
        // Get / Set Methods
        // ────────────────────────────────────────────

        /// <summary>Gets the document ID.</summary>
        public int GetDocumentID() { return this.documentID; }
        /// <summary>Sets the document ID.</summary>
        public void SetDocumentID(int documentID) { this.documentID = documentID; }

        /// <summary>Gets the case ID.</summary>
        public int GetCaseID() { return this.caseID; }
        /// <summary>Sets the case ID.</summary>
        public void SetCaseID(int caseID) { this.caseID = caseID; }

        /// <summary>Gets the case number (denormalized).</summary>
        public string GetCaseNumber() { return this.caseNumber; }
        /// <summary>Sets the case number.</summary>
        public void SetCaseNumber(string caseNumber) { this.caseNumber = caseNumber; }

        /// <summary>Gets the file name.</summary>
        public string GetFileName() { return this.fileName; }
        /// <summary>Sets the file name.</summary>
        public void SetFileName(string fileName) { this.fileName = fileName; }

        /// <summary>Gets the stored file path on disk.</summary>
        public string GetFilePath() { return this.filePath; }
        /// <summary>Sets the stored file path.</summary>
        public void SetFilePath(string filePath) { this.filePath = filePath; }

        /// <summary>Gets the uploader's user ID.</summary>
        public int GetUploadedByUserID() { return this.uploadedByUserID; }
        /// <summary>Sets the uploader's user ID.</summary>
        public void SetUploadedByUserID(int uploadedByUserID) { this.uploadedByUserID = uploadedByUserID; }

        /// <summary>Gets the uploader's display name.</summary>
        public string GetUploadedByName() { return this.uploadedByName; }
        /// <summary>Sets the uploader's display name.</summary>
        public void SetUploadedByName(string uploadedByName) { this.uploadedByName = uploadedByName; }

        /// <summary>Gets the upload timestamp.</summary>
        public DateTime GetUploadedAt() { return this.uploadedAt; }
        /// <summary>Sets the upload timestamp.</summary>
        public void SetUploadedAt(DateTime uploadedAt) { this.uploadedAt = uploadedAt; }

        /// <summary>Gets the document category (Contract, Evidence, Pleading, Correspondence, Other).</summary>
        public string GetCategory() { return this.category; }
        /// <summary>Sets the document category.</summary>
        public void SetCategory(string category) { this.category = category; }
    }
}
