using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LawFirm.Core.BL;
using LawFirm.Core.Interfaces;
using LawFirm.Core.Utility;

namespace LawFirm.Core.DL.DB
{
    /// <summary>
    /// SQL Server implementation of <see cref="IHearingRepository"/>.
    /// JOINs on Cases to resolve CaseNumber for display.
    /// </summary>
    public class HearingRepositoryDB : IHearingRepository
    {
        private const string FullSelect =
            @"SELECT h.HearingID, h.CaseID, cs.CaseNumber,
                     h.HearingDate, h.Location, h.Notes, h.Outcome
              FROM Hearings h
              INNER JOIN Cases cs ON h.CaseID = cs.CaseID";

        /// <summary>
        /// Inserts a new hearing record.
        /// </summary>
        public bool ScheduleHearing(HearingBL h)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Hearings (CaseID, HearingDate, Location, Notes, Outcome)
                                     VALUES (@CaseID, @HearingDate, @Location, @Notes, @Outcome)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CaseID", h.GetCaseID());
                        cmd.Parameters.AddWithValue("@HearingDate", h.GetHearingDate());
                        cmd.Parameters.AddWithValue("@Location", h.GetLocation());
                        cmd.Parameters.AddWithValue("@Notes", (object)h.GetNotes() ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Outcome", (object)h.GetOutcome() ?? DBNull.Value);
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
        /// Gets all hearings for a case, newest first.
        /// </summary>
        public List<HearingBL> GetHearingsByCase(int caseID)
        {
            return ExecuteHearingList(
                FullSelect + " WHERE h.CaseID = @CaseID ORDER BY h.HearingDate DESC",
                cmd => cmd.Parameters.AddWithValue("@CaseID", caseID));
        }

        /// <summary>
        /// Gets all upcoming hearings across all cases.
        /// </summary>
        public List<HearingBL> GetUpcomingHearings()
        {
            return ExecuteHearingList(
                FullSelect + " WHERE h.HearingDate >= GETDATE() ORDER BY h.HearingDate ASC",
                null);
        }

        /// <summary>
        /// Updates hearing date, location, and notes.
        /// </summary>
        public bool UpdateHearing(HearingBL h)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Hearings 
                                     SET HearingDate = @HearingDate, 
                                         Location = @Location, 
                                         Notes = @Notes
                                     WHERE HearingID = @HearingID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@HearingDate", h.GetHearingDate());
                        cmd.Parameters.AddWithValue("@Location", h.GetLocation());
                        cmd.Parameters.AddWithValue("@Notes", (object)h.GetNotes() ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@HearingID", h.GetHearingID());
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
        /// Records the outcome of a completed hearing.
        /// </summary>
        public bool RecordOutcome(int hearingID, string outcome)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE Hearings SET Outcome = @Outcome WHERE HearingID = @HearingID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Outcome", outcome);
                        cmd.Parameters.AddWithValue("@HearingID", hearingID);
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
        /// Deletes a hearing record.
        /// </summary>
        public bool DeleteHearing(int hearingID)
        {
            try
            {
                using (SqlConnection conn = Configuration.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM Hearings WHERE HearingID = @HearingID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@HearingID", hearingID);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        // ── Private Helper ──

        private List<HearingBL> ExecuteHearingList(string query, Action<SqlCommand> addParams)
        {
            List<HearingBL> list = new List<HearingBL>();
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
                            {
                                list.Add(new HearingBL(
                                    Convert.ToInt32(reader["HearingID"]),
                                    Convert.ToInt32(reader["CaseID"]),
                                    reader["CaseNumber"].ToString(),
                                    Convert.ToDateTime(reader["HearingDate"]),
                                    reader["Location"].ToString(),
                                    reader["Notes"] == DBNull.Value ? string.Empty : reader["Notes"].ToString(),
                                    reader["Outcome"] == DBNull.Value ? string.Empty : reader["Outcome"].ToString()
                                ));
                            }
                        }
                    }
                }
            }
            catch (Exception) { }
            return list;
        }
    }
}
