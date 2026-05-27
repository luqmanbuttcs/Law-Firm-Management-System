using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.Core.Utility;

namespace LawFirm.Core.DL.DB
{
    /// <summary>
    /// SQL Server implementation of <see cref="IDocumentRepository"/>.
    /// Manages document metadata in the database. Physical file operations
    /// are delegated to the injected <see cref="IDocumentStorageService"/>.
    /// </summary>
    /// <remarks>
    /// DIP: This class depends on the <see cref="IDocumentStorageService"/>
    /// abstraction, not on <c>DocumentStorageFH</c> directly.
    /// </remarks>
    public class DocumentRepositoryDB : IDocumentRepository
    {
        private readonly IDocumentStorageService storageService;

        private const string FullSelect =
            @"SELECT d.DocumentID, d.CaseID, cs.CaseNumber,
                     d.FileName, d.FilePath, d.UploadedByUserID,
                     u.Name AS UploadedByName, d.UploadedAt, d.Category
              FROM Documents d
              INNER JOIN Cases cs ON d.CaseID = cs.CaseID
              INNER JOIN Users u ON d.UploadedByUserID = u.UserID";

        /// <summary>
        /// Constructor with injected storage service.
        /// </summary>
        /// <param name="storageService">The file storage service.</param>
        public DocumentRepositoryDB(IDocumentStorageService storageService)
        {
            this.storageService = storageService;
        }

        /// <summary>
        /// Inserts a document metadata record.
        /// </summary>
        public bool UploadDocument(DocumentBL doc)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Documents 
                        (CaseID, FileName, FilePath, UploadedByUserID, UploadedAt, Category)
                        VALUES 
                        (@CaseID, @FileName, @FilePath, @UploadedByUserID, SYSDATETIME(), @Category)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CaseID", doc.GetCaseID());
                        cmd.Parameters.AddWithValue("@FileName", doc.GetFileName());
                        cmd.Parameters.AddWithValue("@FilePath", doc.GetFilePath());
                        cmd.Parameters.AddWithValue("@UploadedByUserID", doc.GetUploadedByUserID());
                        cmd.Parameters.AddWithValue("@Category", doc.GetCategory());
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Retrieves all documents for a case with uploader names.
        /// </summary>
        public List<DocumentBL> GetDocumentsByCase(int caseID)
        {
            return ExecuteDocList(
                FullSelect + " WHERE d.CaseID = @CaseID ORDER BY d.UploadedAt DESC",
                cmd => cmd.Parameters.AddWithValue("@CaseID", caseID));
        }

        /// <summary>
        /// Retrieves a single document by ID.
        /// </summary>
        public DocumentBL GetDocumentByID(int documentID)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    string query = FullSelect + " WHERE d.DocumentID = @DocumentID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DocumentID", documentID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                                return BuildFromReader(reader);
                        }
                    }
                }
            }
            catch (Exception) { }
            return null;
        }

        /// <summary>
        /// Deletes the document record AND the physical file from disk.
        /// </summary>
        public bool DeleteDocument(int documentID)
        {
            try
            {
                // First, get the file path so we can delete it from disk
                DocumentBL doc = GetDocumentByID(documentID);
                if (doc == null) return false;

                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM Documents WHERE DocumentID = @DocumentID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DocumentID", documentID);
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            // Delete physical file (best effort — DB record is already gone)
                            storageService.DeleteFile(doc.GetFilePath());
                            return true;
                        }
                    }
                }
            }
            catch (Exception) { }
            return false;
        }

        /// <summary>
        /// Searches documents within a case by file name or category.
        /// </summary>
        public List<DocumentBL> SearchDocuments(int caseID, string keyword)
        {
            return ExecuteDocList(
                FullSelect + @" WHERE d.CaseID = @CaseID 
                                AND (d.FileName LIKE @Keyword OR d.Category LIKE @Keyword)
                                ORDER BY d.UploadedAt DESC",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@CaseID", caseID);
                    cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                });
        }

        // ── Private Helpers ──

        private List<DocumentBL> ExecuteDocList(string query, Action<SqlCommand> addParams)
        {
            List<DocumentBL> list = new List<DocumentBL>();
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        addParams?.Invoke(cmd);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                                list.Add(BuildFromReader(reader));
                        }
                    }
                }
            }
            catch (Exception) { }
            return list;
        }

        private DocumentBL BuildFromReader(SqlDataReader reader)
        {
            return new DocumentBL(
                Convert.ToInt32(reader["DocumentID"]),
                Convert.ToInt32(reader["CaseID"]),
                reader["CaseNumber"].ToString(),
                reader["FileName"].ToString(),
                reader["FilePath"].ToString(),
                Convert.ToInt32(reader["UploadedByUserID"]),
                reader["UploadedByName"].ToString(),
                Convert.ToDateTime(reader["UploadedAt"]),
                reader["Category"].ToString()
            );
        }
    }
}
