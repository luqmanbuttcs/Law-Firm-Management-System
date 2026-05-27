using System.Collections.Generic;
using LawFirm.Core.BL;

namespace LawFirm.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for document metadata CRUD in the Data Access layer.
    /// </summary>
    /// <remarks>
    /// ISP: Contains only document metadata operations.
    /// Physical file I/O is handled by <see cref="IDocumentStorageService"/>.
    /// </remarks>
    public interface IDocumentRepository
    {
        /// <summary>
        /// Inserts a document metadata record into the database.
        /// The file itself should already be saved via <see cref="IDocumentStorageService"/>.
        /// </summary>
        bool UploadDocument(DocumentBL doc);

        /// <summary>
        /// Retrieves all documents for a specific case with uploader names.
        /// </summary>
        List<DocumentBL> GetDocumentsByCase(int caseID);

        /// <summary>
        /// Retrieves a single document by its ID.
        /// </summary>
        DocumentBL GetDocumentByID(int documentID);

        /// <summary>
        /// Deletes a document record from the database AND the physical file from disk.
        /// </summary>
        bool DeleteDocument(int documentID);

        /// <summary>
        /// Searches documents within a case by file name or category.
        /// </summary>
        List<DocumentBL> SearchDocuments(int caseID, string keyword);
    }
}
