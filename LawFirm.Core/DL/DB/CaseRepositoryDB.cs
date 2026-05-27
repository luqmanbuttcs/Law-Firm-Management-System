using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.Core.Utility;

namespace LawFirm.Core.DL.DB
{
    /// <summary>
    /// SQL Server implementation of <see cref="ICaseRepository"/>.
    /// All queries join Clients→Users and Lawyers→Users to resolve display names.
    /// </summary>
    public class CaseRepositoryDB : ICaseRepository
    {
        private const string FullSelectColumns =
            @"cs.CaseID, cs.CaseNumber, cs.Title, cs.Description, cs.Status,
              cs.OpenedDate, cs.ClosedDate, cs.ClientID, cs.LawyerID,
              uc.Name AS ClientName, ul.Name AS LawyerName";

        private const string BaseJoin =
            @"FROM Cases cs
              INNER JOIN Clients cl ON cs.ClientID = cl.ClientID
              INNER JOIN Users uc ON cl.UserID = uc.UserID
              INNER JOIN Lawyers lw ON cs.LawyerID = lw.LawyerID
              INNER JOIN Users ul ON lw.UserID = ul.UserID";

        // ────────────────────────────────────────────
        // ICaseRepository Implementation
        // ────────────────────────────────────────────

        /// <summary>
        /// Creates a new case with an auto-generated case number.
        /// </summary>
        public bool CreateCase(CaseBL c)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();

                    // Generate case number
                    int year = DateTime.Now.Year;
                    int nextSeq = GetNextCaseSequenceInternal(conn, year);
                    string caseNumber = CaseBL.GenerateCaseNumber(nextSeq, year);

                    string query = @"INSERT INTO Cases 
                        (CaseNumber, Title, Description, Status, OpenedDate, ClosedDate, ClientID, LawyerID)
                        VALUES 
                        (@CaseNumber, @Title, @Description, @Status, @OpenedDate, @ClosedDate, @ClientID, @LawyerID)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CaseNumber", caseNumber);
                        cmd.Parameters.AddWithValue("@Title", c.GetTitle());
                        cmd.Parameters.AddWithValue("@Description",
                            (object)c.GetDescription() ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Status", c.GetStatus());
                        cmd.Parameters.AddWithValue("@OpenedDate", c.GetOpenedDate());
                        cmd.Parameters.AddWithValue("@ClosedDate",
                            c.GetClosedDate().HasValue ? (object)c.GetClosedDate().Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@ClientID", c.GetClientID());
                        cmd.Parameters.AddWithValue("@LawyerID", c.GetLawyerID());

                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Retrieves a single case by CaseID with client and lawyer names.
        /// </summary>
        public CaseBL GetCaseByID(int caseID)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    string query = $"SELECT {FullSelectColumns} {BaseJoin} WHERE cs.CaseID = @CaseID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CaseID", caseID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                                return BuildCaseFromReader(reader);
                        }
                    }
                }
            }
            catch (Exception) { }
            return null;
        }

        /// <summary>
        /// Retrieves all cases ordered by most recent first.
        /// </summary>
        public List<CaseBL> GetAllCases()
        {
            return ExecuteCaseListQuery(
                $"SELECT {FullSelectColumns} {BaseJoin} ORDER BY cs.OpenedDate DESC",
                null);
        }

        /// <summary>
        /// Retrieves cases for a specific client.
        /// </summary>
        public List<CaseBL> GetCasesByClient(int clientID)
        {
            return ExecuteCaseListQuery(
                $"SELECT {FullSelectColumns} {BaseJoin} WHERE cs.ClientID = @ClientID ORDER BY cs.OpenedDate DESC",
                cmd => cmd.Parameters.AddWithValue("@ClientID", clientID));
        }

        /// <summary>
        /// Retrieves cases assigned to a specific lawyer.
        /// </summary>
        public List<CaseBL> GetCasesByLawyer(int lawyerID)
        {
            return ExecuteCaseListQuery(
                $"SELECT {FullSelectColumns} {BaseJoin} WHERE cs.LawyerID = @LawyerID ORDER BY cs.OpenedDate DESC",
                cmd => cmd.Parameters.AddWithValue("@LawyerID", lawyerID));
        }

        /// <summary>
        /// Searches cases by CaseNumber, Title, or Description.
        /// </summary>
        public List<CaseBL> SearchCases(string keyword)
        {
            return ExecuteCaseListQuery(
                $@"SELECT {FullSelectColumns} {BaseJoin}
                   WHERE cs.CaseNumber LIKE @Keyword 
                      OR cs.Title LIKE @Keyword 
                      OR cs.Description LIKE @Keyword
                   ORDER BY cs.OpenedDate DESC",
                cmd => cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%"));
        }

        /// <summary>
        /// Updates the status of a case.
        /// </summary>
        public bool UpdateCaseStatus(int caseID, string status)
        {
            return ExecuteNonQuerySingle(
                "UPDATE Cases SET Status = @Status WHERE CaseID = @CaseID",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@CaseID", caseID);
                });
        }

        /// <summary>
        /// Reassigns a case to a different lawyer.
        /// </summary>
        public bool AssignLawyer(int caseID, int lawyerID)
        {
            return ExecuteNonQuerySingle(
                "UPDATE Cases SET LawyerID = @LawyerID WHERE CaseID = @CaseID",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@LawyerID", lawyerID);
                    cmd.Parameters.AddWithValue("@CaseID", caseID);
                });
        }

        /// <summary>
        /// Closes a case by setting Status and ClosedDate.
        /// </summary>
        public bool CloseCase(int caseID)
        {
            return ExecuteNonQuerySingle(
                "UPDATE Cases SET Status = 'Closed', ClosedDate = CAST(SYSDATETIME() AS DATE) WHERE CaseID = @CaseID",
                cmd => cmd.Parameters.AddWithValue("@CaseID", caseID));
        }

        /// <summary>
        /// Gets the next sequence number for case number generation in a given year.
        /// </summary>
        public int GetNextCaseSequence(int year)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    return GetNextCaseSequenceInternal(conn, year);
                }
            }
            catch (Exception)
            {
                return 1;
            }
        }

        // ────────────────────────────────────────────
        // Private Helpers
        // ────────────────────────────────────────────

        /// <summary>
        /// Internal sequence generator using an existing open connection.
        /// </summary>
        private int GetNextCaseSequenceInternal(SqlConnection conn, int year)
        {
            string prefix = $"LF-{year}-";
            string query = @"SELECT ISNULL(MAX(CAST(SUBSTRING(CaseNumber, LEN(@Prefix)+1, 4) AS INT)), 0) + 1
                             FROM Cases WHERE CaseNumber LIKE @Pattern";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Prefix", prefix);
                cmd.Parameters.AddWithValue("@Pattern", prefix + "%");
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>
        /// Executes a query that returns a list of cases.
        /// </summary>
        private List<CaseBL> ExecuteCaseListQuery(string query, Action<SqlCommand> addParams)
        {
            List<CaseBL> cases = new List<CaseBL>();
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
                                cases.Add(BuildCaseFromReader(reader));
                        }
                    }
                }
            }
            catch (Exception) { }
            return cases;
        }

        /// <summary>
        /// Executes a single non-query (UPDATE/DELETE) and returns success.
        /// </summary>
        private bool ExecuteNonQuerySingle(string query, Action<SqlCommand> addParams)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        addParams?.Invoke(cmd);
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
        /// Builds a <see cref="CaseBL"/> from a SqlDataReader on a valid joined row.
        /// </summary>
        private CaseBL BuildCaseFromReader(SqlDataReader reader)
        {
            return new CaseBL(
                Convert.ToInt32(reader["CaseID"]),
                reader["CaseNumber"].ToString(),
                reader["Title"].ToString(),
                reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
                reader["Status"].ToString(),
                Convert.ToDateTime(reader["OpenedDate"]),
                reader["ClosedDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["ClosedDate"]),
                Convert.ToInt32(reader["ClientID"]),
                reader["ClientName"].ToString(),
                Convert.ToInt32(reader["LawyerID"]),
                reader["LawyerName"].ToString()
            );
        }
    }
}
